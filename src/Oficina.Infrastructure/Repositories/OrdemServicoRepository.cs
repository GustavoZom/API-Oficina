using Microsoft.EntityFrameworkCore;
using Oficina.Domain.Entities;
using Oficina.Domain.Interfaces;

namespace Oficina.Infrastructure.Repositories;

public class OrdemServicoRepository : Repository<OrdemServico>, IOrdemServicoRepository
{
    public OrdemServicoRepository(OficinaDbContext context) : base(context) { }

    public override async Task<IEnumerable<OrdemServico>> GetAllAsync()
        => await _set.AsNoTracking()
                     .Include(o => o.Veiculo)
                     .OrderByDescending(o => o.DataEntrada)
                     .ThenBy(o => o.Id)
                     .ToListAsync();

    public override Task<OrdemServico?> GetByIdAsync(int id)
        => _set.AsNoTracking()
               .Include(o => o.Veiculo)
               .FirstOrDefaultAsync(o => o.Id == id);
}
