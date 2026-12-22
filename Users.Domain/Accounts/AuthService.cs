using Users.Domain.Accounts.Dtos;
using Users.Domain.Common;

namespace Users.Domain.Accounts;

public sealed class AuthService : IAuthService
{
    private const string InvalidCredentials = "E-mail ou senha inválidos.";

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;

    public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenGenerator tokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(email, ct);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<LoginResponse>.Failure(ErrorType.Unauthorized, InvalidCredentials);

        var token = _tokenGenerator.Generate(user);
        return Result<LoginResponse>.Success(new LoginResponse(token.Token, token.ExpiresAtUtc));
    }
}
