using Oficina.Domain.Entities;

namespace Oficina.Domain.Interfaces;

public interface IOrdemServicoRepository : IRepository<OrdemServico>
{
    // GetAllAsync / GetByIdAsync devem trazer o Veiculo (Include).
}
