using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SalvarTreinamentos.DTOs;
using SalvarTreinamentos.Interfaces;

namespace SalvarTreinamentos.Controllers;

[ApiController]
[Route("api/profissionais")]
public class ProfissionaisController(IProfissionalService service) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("formularios")]
    public async Task<IActionResult> Cadastrar([FromBody] CadastroProfissionalDto dto, CancellationToken ct)
    {
        var id = await service.CadastrarAsync(dto, ct);
        return StatusCode(StatusCodes.Status201Created, new
        {
            id,
            mensagem = "Cadastro recebido para analise."
        });
    }
    // Listagens de dados pessoais NAO sao publicas. Implementar Identity no painel administrativo.
}
