namespace Users.Domain.Accounts;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<bool> AddAsync(User user, CancellationToken ct);
}
