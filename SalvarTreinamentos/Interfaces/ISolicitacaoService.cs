using SalvarTreinamentos.DTOs;

namespace SalvarTreinamentos.Interfaces
{
    public interface ISolicitacaoService
    {
        Task<int> CriarAsync(CriarSolicitacaoDto dto, CancellationToken ct);
    }
}
