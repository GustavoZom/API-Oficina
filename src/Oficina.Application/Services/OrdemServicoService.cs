using Oficina.Application.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Exceptions;
using Oficina.Domain.Interfaces;

namespace Oficina.Application.Services;

public class OrdemServicoService : IOrdemServicoService
{
    private readonly IOrdemServicoRepository _ordens;
    private readonly IVeiculoRepository _veiculos;

    public OrdemServicoService(IOrdemServicoRepository ordens, IVeiculoRepository veiculos)
    {
        _ordens = ordens;
        _veiculos = veiculos;
    }

    public Task<IEnumerable<OrdemServico>> ListarAsync() => _ordens.GetAllAsync();

    public Task<OrdemServico?> ObterAsync(int id) => _ordens.GetByIdAsync(id);

    public async Task<OrdemServico> CriarAsync(OrdemServico ordem)
    {
        await ValidarAsync(ordem);

        // REGRA DE NEGÓCIO: não permitir data de entrada retroativa
        if (ordem.DataEntrada < DateOnly.FromDateTime(DateTime.Today))
            throw new RegraNegocioException("A data de entrada não pode ser anterior à data de hoje.");

        ordem.Veiculo = null;
        await _ordens.AddAsync(ordem);
        return ordem;
    }

    public async Task AtualizarAsync(OrdemServico ordem)
    {
        var existente = await _ordens.GetByIdAsync(ordem.Id)
            ?? throw new NaoEncontradoException($"Ordem de serviço {ordem.Id} não encontrada.");

        await ValidarAsync(ordem);

        // Só valida data retroativa se a data foi alterada
        if (ordem.DataEntrada != existente.DataEntrada &&
            ordem.DataEntrada < DateOnly.FromDateTime(DateTime.Today))
            throw new RegraNegocioException("A data de entrada não pode ser anterior à data de hoje.");

        ordem.Veiculo = null;
        await _ordens.UpdateAsync(ordem);
    }

    public async Task ExcluirAsync(int id)
    {
        if (await _ordens.GetByIdAsync(id) is null)
            throw new NaoEncontradoException($"Ordem de serviço {id} não encontrada.");

        await _ordens.DeleteAsync(id);
    }

    private async Task ValidarAsync(OrdemServico ordem)
    {
        ordem.Descricao = (ordem.Descricao ?? string.Empty).Trim();

        if (ordem.Descricao.Length == 0)
            throw new RegraNegocioException("A descrição do serviço é obrigatória.");

        // REGRA DE NEGÓCIO: valor deve ser positivo
        if (ordem.Valor <= 0)
            throw new RegraNegocioException("O valor da ordem de serviço deve ser maior que zero.");

        if (await _veiculos.GetByIdAsync(ordem.VeiculoId) is null)
            throw new RegraNegocioException("O veículo informado não existe.");
    }
}
