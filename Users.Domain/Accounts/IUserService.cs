using Users.Domain.Accounts.Dtos;
using Users.Domain.Common;

namespace Users.Domain.Accounts;

public interface IUserService
{
    Task<Result<DonorResponse>> RegisterDonorAsync(RegisterDonorRequest request, CancellationToken ct);
}
