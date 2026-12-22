using Microsoft.AspNetCore.Mvc;
using Users.Domain.Common;

namespace Users.Api.Controllers;

[ApiController]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult Failure<T>(Result<T> result) => result.Error switch
    {
        ErrorType.Conflict => Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflict", detail: result.Message),
        ErrorType.Unauthorized => Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Unauthorized", detail: result.Message),
        _ => Problem(statusCode: StatusCodes.Status400BadRequest, title: "Bad request", detail: result.Message)
    };
}
