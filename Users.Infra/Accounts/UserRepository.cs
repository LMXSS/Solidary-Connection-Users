using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Users.Domain.Accounts;

namespace Users.Infra.Accounts;

public sealed class UserRepository : IUserRepository
{
    private readonly UsersDbContext _context;

    public UserRepository(UsersDbContext context)
    {
        _context = context;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct)
    {
        const string sql = """SELECT EXISTS (SELECT 1 FROM "Users" WHERE "Email" = @email)""";

        var connection = _context.Database.GetDbConnection();
        return connection.ExecuteScalarAsync<bool>(new CommandDefinition(sql, new { email }, cancellationToken: ct));
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        => _context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<bool> AddAsync(User user, CancellationToken ct)
    {
        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _context.Entry(user).State = EntityState.Detached;
            return false;
        }
    }
}
