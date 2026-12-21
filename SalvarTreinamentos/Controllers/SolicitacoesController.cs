using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SalvarTreinamentos.DTOs;
using SalvarTreinamentos.Interfaces;

namespace SalvarTreinamentos.Controllers;

[ApiController]
[Route("api/solicitacoes")]
public class SolicitacoesController(ISolicitacaoService service, IServicoService servicos) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("formularios")]
    public async Task<IActionResult> Criar([FromBody] CriarSolicitacaoDto dto, CancellationToken ct)
    {
        if (!await servicos.ExisteAsync(dto.ServicoId, ct))
            return BadRequest(new { mensagem = "Servico selecionado nao existe ou esta indisponivel." });
        var id = await service.CriarAsync(dto, ct);
        return StatusCode(StatusCodes.Status201Created, new
        {
            id,
            mensagem = "Solicitacao recebida. A equipe podera entrar em contato."
        });
    }
}
