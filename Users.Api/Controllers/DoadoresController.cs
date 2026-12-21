using Microsoft.AspNetCore.Mvc;
using Users.Domain.Usuarios;

namespace Users.Api.Controllers;

[ApiController]
[Route("doadores")]
public sealed class DoadoresController(IUsuarioService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<DoadorResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cadastrar(CadastrarDoadorRequest request, CancellationToken ct)
    {
        var resposta = await service.CadastrarDoadorAsync(request, ct);
        return Created($"/doadores/{resposta.Id}", resposta);
    }
}
