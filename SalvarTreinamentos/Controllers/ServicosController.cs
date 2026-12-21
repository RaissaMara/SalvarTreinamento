using Microsoft.AspNetCore.Mvc;
using SalvarTreinamentos.Interfaces;

namespace SalvarTreinamentos.Controllers;

[ApiController]
[Route("api/servicos")]
public class ServicosController(IServicoService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        var lista = await service.ListarAsync(ct);
        return Ok(lista.Select(s => new { s.Id, s.Nome, s.Descricao }));
    }
}
