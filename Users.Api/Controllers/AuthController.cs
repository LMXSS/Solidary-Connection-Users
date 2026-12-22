using Microsoft.AspNetCore.Mvc;
using Users.Domain.Accounts;
using Users.Domain.Accounts.Dtos;

namespace Users.Api.Controllers;

[Route("auth")]
public sealed class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(request, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : Failure(result);
    }
}
