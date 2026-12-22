using Users.Domain.Accounts.Dtos;
using Users.Domain.Common;

namespace Users.Domain.Accounts;

public sealed class UserService : IUserService
{
    private const string EmailAlreadyRegistered = "E-mail já cadastrado.";

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<DonorResponse>> RegisterDonorAsync(RegisterDonorRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(email, ct))
            return Result<DonorResponse>.Failure(ErrorType.Conflict, EmailAlreadyRegistered);

        User user;
        try
        {
            var cpf = Cpf.Create(request.Cpf);
            var passwordHash = _passwordHasher.Hash(request.Password);
            user = User.CreateDonor(request.FullName, email, cpf, passwordHash);
        }
        catch (DomainException ex)
        {
            return Result<DonorResponse>.Failure(ErrorType.Validation, ex.Message);
        }

        if (!await _userRepository.AddAsync(user, ct))
            return Result<DonorResponse>.Failure(ErrorType.Conflict, EmailAlreadyRegistered);

        return Result<DonorResponse>.Success(new DonorResponse(user.Id, user.FullName, user.Email));
    }
}
