using Microsoft.EntityFrameworkCore;
using SalvarTreinamentos.Data;
using SalvarTreinamentos.Interfaces;
using SalvarTreinamentos.Models;

namespace SalvarTreinamentos.Services
{
    public class ServicoService(AppDbContext db) : IServicoService
    {
        public Task<List<Servico>> ListarAsync(CancellationToken ct) =>
            db.Servicos.AsNoTracking().Where(s => s.Ativo).OrderBy(s => s.Id).ToListAsync(ct);
        public Task<bool> ExisteAsync(int id, CancellationToken ct) =>
            db.Servicos.AnyAsync(s => s.Id == id && s.Ativo, ct);
    }

}
