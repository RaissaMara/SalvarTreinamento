using SalvarTreinamentos.DTOs;

namespace SalvarTreinamentos.Interfaces
{
    public interface IProfissionalService
    {
        Task<int> CadastrarAsync(CadastroProfissionalDto dto, CancellationToken ct);
    }
}
