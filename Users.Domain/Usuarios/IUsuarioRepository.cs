namespace Users.Domain.Usuarios;

public interface IUsuarioRepository
{
    Task<bool> EmailExisteAsync(string email, CancellationToken ct);
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct);
    Task AdicionarAsync(Usuario usuario, CancellationToken ct);
}
