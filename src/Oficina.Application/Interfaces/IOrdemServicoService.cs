using Oficina.Domain.Entities;

namespace Oficina.Application.Interfaces;

public interface IOrdemServicoService
{
    Task<IEnumerable<OrdemServico>> ListarAsync();
    Task<OrdemServico?> ObterAsync(int id);
    Task<OrdemServico> CriarAsync(OrdemServico ordem);
    Task AtualizarAsync(OrdemServico ordem);
    Task ExcluirAsync(int id);
}
