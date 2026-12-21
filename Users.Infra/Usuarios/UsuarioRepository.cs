using Microsoft.EntityFrameworkCore;
using Users.Domain.Usuarios;

namespace Users.Infra.Usuarios;

public sealed class UsuarioRepository(UsersDbContext db) : IUsuarioRepository
{
    public Task<bool> EmailExisteAsync(string email, CancellationToken ct)
        => db.Usuarios.AnyAsync(u => u.Email == email, ct);

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct)
        => db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task AdicionarAsync(Usuario usuario, CancellationToken ct)
    {
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);
    }
}
