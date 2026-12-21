using Users.Domain.Common;

namespace Users.Domain.Usuarios;

public sealed class UsuarioService(IUsuarioRepository repositorio, IPasswordHasher hasher) : IUsuarioService
{
    public async Task<DoadorResponse> CadastrarDoadorAsync(CadastrarDoadorRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await repositorio.EmailExisteAsync(email, ct))
            throw new EmailJaCadastradoException(email);

        var cpf = Cpf.Criar(request.Cpf);
        var senhaHash = hasher.Hash(request.Senha);
        var usuario = Usuario.CriarDoador(request.NomeCompleto, email, cpf, senhaHash);

        await repositorio.AdicionarAsync(usuario, ct);

        return new DoadorResponse(usuario.Id, usuario.NomeCompleto, usuario.Email);
    }
}
