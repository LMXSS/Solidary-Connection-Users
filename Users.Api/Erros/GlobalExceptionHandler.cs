using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Users.Domain.Common;
using Users.Domain.Usuarios;

namespace Users.Api.Erros;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, titulo) = ex switch
        {
            DomainException => (StatusCodes.Status400BadRequest, "Requisição inválida"),
            EmailJaCadastradoException => (StatusCodes.Status409Conflict, "E-mail já cadastrado"),
            _ => (0, "")
        };

        if (status == 0)
            return false;

        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = titulo, Detail = ex.Message }, ct);
        return true;
    }
}
