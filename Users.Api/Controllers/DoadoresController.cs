using Microsoft.AspNetCore.Mvc;
using Users.Domain.Common;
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
        var resultado = await service.CadastrarDoadorAsync(request, ct);

        if (resultado.Sucesso)
            return Created($"/doadores/{resultado.Valor!.Id}", resultado.Valor);

        return resultado.Erro switch
        {
            TipoErro.Conflito => Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflito", detail: resultado.Mensagem),
            _ => Problem(statusCode: StatusCodes.Status400BadRequest, title: "Requisição inválida", detail: resultado.Mensagem)
        };
    }
}
