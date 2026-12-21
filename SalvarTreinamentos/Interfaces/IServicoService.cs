using SalvarTreinamentos.Models;

namespace SalvarTreinamentos.Interfaces
{
    public interface IServicoService
    {
            Task<List<Servico>> ListarAsync(CancellationToken ct);
            Task<bool> ExisteAsync(int id, CancellationToken ct);
      
    }
}
