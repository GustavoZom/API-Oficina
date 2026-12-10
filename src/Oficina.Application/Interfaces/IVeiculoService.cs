using Oficina.Domain.Entities;

namespace Oficina.Application.Interfaces;

public interface IVeiculoService
{
    Task<IEnumerable<Veiculo>> ListarAsync();
    Task<Veiculo?> ObterAsync(int id);
    Task<Veiculo> CriarAsync(Veiculo veiculo);
    Task AtualizarAsync(Veiculo veiculo);
    Task ExcluirAsync(int id);
}
