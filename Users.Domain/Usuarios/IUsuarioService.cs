namespace Users.Domain.Usuarios;

public interface IUsuarioService
{
    Task<DoadorResponse> CadastrarDoadorAsync(CadastrarDoadorRequest request, CancellationToken ct);
}
