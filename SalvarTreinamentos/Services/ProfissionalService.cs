using SalvarTreinamentos.Data;
using SalvarTreinamentos.DTOs;
using SalvarTreinamentos.Interfaces;
using SalvarTreinamentos.Models;

namespace SalvarTreinamentos.Services;

public class ProfissionalService(AppDbContext db) : IProfissionalService
{
    public async Task<int> CadastrarAsync(CadastroProfissionalDto dto, CancellationToken ct)
    {
        var p = new Profissional
        {
            Nome = dto.Nome.Trim(),
            Telefone = dto.Telefone.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Cidade = dto.Cidade.Trim(),
            Profissao = dto.Profissao.Trim(),
            RegistroProfissional = dto.RegistroProfissional?.Trim(),
            Mensagem = dto.Mensagem?.Trim()
        };
        db.Profissionais.Add(p);
        await db.SaveChangesAsync(ct);
        return p.Id;
    }
}
