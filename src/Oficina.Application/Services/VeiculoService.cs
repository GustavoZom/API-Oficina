using Oficina.Application.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Exceptions;
using Oficina.Domain.Interfaces;

namespace Oficina.Application.Services;

public class VeiculoService : IVeiculoService
{
    private readonly IVeiculoRepository _repository;

    public VeiculoService(IVeiculoRepository repository) => _repository = repository;

    public Task<IEnumerable<Veiculo>> ListarAsync() => _repository.GetAllAsync();

    public Task<Veiculo?> ObterAsync(int id) => _repository.GetByIdAsync(id);

    public async Task<Veiculo> CriarAsync(Veiculo veiculo)
    {
        await ValidarAsync(veiculo);
        await _repository.AddAsync(veiculo);
        return veiculo;
    }

    public async Task AtualizarAsync(Veiculo veiculo)
    {
        if (await _repository.GetByIdAsync(veiculo.Id) is null)
            throw new NaoEncontradoException($"Veículo {veiculo.Id} não encontrado.");

        await ValidarAsync(veiculo);
        await _repository.UpdateAsync(veiculo);
    }

    public async Task ExcluirAsync(int id)
    {
        if (await _repository.GetByIdAsync(id) is null)
            throw new NaoEncontradoException($"Veículo {id} não encontrado.");

        // REGRA DE NEGÓCIO 1: não excluir veículo com ordens de serviço vinculadas
        if (await _repository.PossuiOrdensAsync(id))
            throw new RegraNegocioException(
                "Não é possível excluir o veículo: existem ordens de serviço vinculadas a ele.");

        await _repository.DeleteAsync(id);
    }

    private async Task ValidarAsync(Veiculo veiculo)
    {
        veiculo.Placa = (veiculo.Placa ?? string.Empty).Trim().ToUpperInvariant();
        veiculo.Modelo = (veiculo.Modelo ?? string.Empty).Trim();
        veiculo.Proprietario = (veiculo.Proprietario ?? string.Empty).Trim();

        if (veiculo.Placa.Length == 0 || veiculo.Modelo.Length == 0 || veiculo.Proprietario.Length == 0)
            throw new RegraNegocioException("Placa, modelo e proprietário são obrigatórios.");

        // REGRA DE NEGÓCIO 2: ano dentro de limites válidos
        var anoMaximo = DateTime.Today.Year + 1;
        if (veiculo.Ano < 1900 || veiculo.Ano > anoMaximo)
            throw new RegraNegocioException($"O ano do veículo deve estar entre 1900 e {anoMaximo}.");

        // REGRA DE NEGÓCIO 3: placa única
        if (await _repository.PlacaExisteAsync(veiculo.Placa, veiculo.Id == 0 ? null : veiculo.Id))
            throw new RegraNegocioException($"Já existe um veículo cadastrado com a placa {veiculo.Placa}.");
    }
}
