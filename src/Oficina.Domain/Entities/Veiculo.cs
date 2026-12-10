namespace Oficina.Domain.Entities;

/// <summary>Entidade PAI (1) do relacionamento 1:N.</summary>
public class Veiculo
{
    public int Id { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string Proprietario { get; set; } = string.Empty;

    // Navegação 1:N
    public ICollection<OrdemServico> Ordens { get; set; } = new List<OrdemServico>();
}
