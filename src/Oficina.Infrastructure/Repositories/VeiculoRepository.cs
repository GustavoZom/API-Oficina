using Microsoft.EntityFrameworkCore;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces;

namespace Oficina.Infrastructure.Repositories;

public class VeiculoRepository : Repository<Veiculo>, IVeiculoRepository
{
    public VeiculoRepository(OficinaDbContext context) : base(context) { }

    public override async Task<IEnumerable<Veiculo>> GetAllAsync()
        => await _set.AsNoTracking().OrderBy(v => v.Placa).ToListAsync();

    public Task<bool> PlacaExisteAsync(string placa, int? ignorarId = null)
        => _set.AnyAsync(v => v.Placa == placa && (ignorarId == null || v.Id != ignorarId));

    public Task<bool> PossuiOrdensAsync(int veiculoId)
        => _context.OrdensServico.AnyAsync(o => o.VeiculoId == veiculoId);
}
