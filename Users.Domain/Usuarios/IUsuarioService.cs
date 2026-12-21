using Users.Domain.Common;

namespace Users.Domain.Usuarios;

public interface IUsuarioService
{
    Task<Resultado<DoadorResponse>> CadastrarDoadorAsync(CadastrarDoadorRequest request, CancellationToken ct);
}
