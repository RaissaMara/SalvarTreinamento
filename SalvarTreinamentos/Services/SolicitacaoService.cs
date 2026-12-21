using SalvarTreinamentos.Data;
using SalvarTreinamentos.DTOs;
using SalvarTreinamentos.Interfaces;
using SalvarTreinamentos.Models;

namespace SalvarTreinamentos.Services;

public class SolicitacaoService(AppDbContext db) : ISolicitacaoService
{
    public async Task<int> CriarAsync(CriarSolicitacaoDto dto, CancellationToken ct)
    {
        var s = new Solicitacao
        {
            Nome = dto.Nome.Trim(),
            Telefone = dto.Telefone.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Cidade = dto.Cidade.Trim(),
            ServicoId = dto.ServicoId,
            Mensagem = dto.Mensagem?.Trim()
        };
        db.Solicitacoes.Add(s);
        await db.SaveChangesAsync(ct);
        return s.Id;
    }
}
