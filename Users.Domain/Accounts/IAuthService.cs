using Users.Domain.Accounts.Dtos;
using Users.Domain.Common;

namespace Users.Domain.Accounts;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct);
}
