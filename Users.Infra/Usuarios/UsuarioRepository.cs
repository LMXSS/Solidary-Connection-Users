using Microsoft.EntityFrameworkCore;
using Npgsql;
using Users.Domain.Usuarios;

namespace Users.Infra.Usuarios;

public sealed class UsuarioRepository(UsersDbContext db) : IUsuarioRepository
{
    public Task<bool> EmailExisteAsync(string email, CancellationToken ct)
        => db.Usuarios.AnyAsync(u => u.Email == email, ct);

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct)
        => db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<bool> AdicionarAsync(Usuario usuario, CancellationToken ct)
    {
        db.Usuarios.Add(usuario);

        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            db.Entry(usuario).State = EntityState.Detached;
            return false;
        }
    }
}
