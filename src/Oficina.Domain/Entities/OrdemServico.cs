using Oficina.Domain.Enums;

namespace Oficina.Domain.Entities;

/// <summary>Entidade FILHA (N) do relacionamento 1:N.</summary>
public class OrdemServico
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateOnly DataEntrada { get; set; }
    public decimal Valor { get; set; }
    public StatusOrdem Status { get; set; } = StatusOrdem.Aberta;

    // Chave estrangeira + navegação
    public int VeiculoId { get; set; }
    public Veiculo? Veiculo { get; set; }
}
