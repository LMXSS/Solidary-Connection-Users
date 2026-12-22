using Microsoft.AspNetCore.Mvc;
using Users.Domain.Accounts;
using Users.Domain.Accounts.Dtos;

namespace Users.Api.Controllers;

[Route("donors")]
public sealed class DonorsController : ApiControllerBase
{
    private readonly IUserService _userService;

    public DonorsController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    [ProducesResponseType<DonorResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterDonorRequest request, CancellationToken ct)
    {
        var result = await _userService.RegisterDonorAsync(request, ct);

        return result.IsSuccess
            ? Created($"/donors/{result.Value!.Id}", result.Value)
            : Failure(result);
    }
}
