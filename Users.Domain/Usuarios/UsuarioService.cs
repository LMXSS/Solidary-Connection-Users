using Users.Domain.Common;

namespace Users.Domain.Usuarios;

public sealed class UsuarioService(IUsuarioRepository repositorio, IPasswordHasher hasher) : IUsuarioService
{
    private const string EmailJaCadastrado = "E-mail já cadastrado.";

    public async Task<Resultado<DoadorResponse>> CadastrarDoadorAsync(CadastrarDoadorRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await repositorio.EmailExisteAsync(email, ct))
            return Resultado<DoadorResponse>.Falha(TipoErro.Conflito, EmailJaCadastrado);

        Usuario usuario;
        try
        {
            var cpf = Cpf.Criar(request.Cpf);
            var senhaHash = hasher.Hash(request.Senha);
            usuario = Usuario.CriarDoador(request.NomeCompleto, email, cpf, senhaHash);
        }
        catch (DomainException ex)
        {
            return Resultado<DoadorResponse>.Falha(TipoErro.Validacao, ex.Message);
        }

        if (!await repositorio.AdicionarAsync(usuario, ct))
            return Resultado<DoadorResponse>.Falha(TipoErro.Conflito, EmailJaCadastrado);

        return Resultado<DoadorResponse>.Ok(new DoadorResponse(usuario.Id, usuario.NomeCompleto, usuario.Email));
    }
}
