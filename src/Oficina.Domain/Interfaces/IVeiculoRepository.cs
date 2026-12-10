using Oficina.Domain.Entities;

namespace Oficina.Domain.Interfaces;

public interface IVeiculoRepository : IRepository<Veiculo>
{
    Task<bool> PlacaExisteAsync(string placa, int? ignorarId = null);
    Task<bool> PossuiOrdensAsync(int veiculoId);
}
