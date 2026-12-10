using System.ComponentModel.DataAnnotations;
using Oficina.Domain.Entities;

namespace Oficina.Web.Models;

public class VeiculoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe a placa."), StringLength(8)]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o modelo."), StringLength(100)]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o ano.")]
    public int Ano { get; set; } = DateTime.Today.Year;

    [Required(ErrorMessage = "Informe o proprietário."), StringLength(120)]
    [Display(Name = "Proprietário")]
    public string Proprietario { get; set; } = string.Empty;

    public Veiculo ToEntity() => new()
    {
        Id = Id, Placa = Placa, Modelo = Modelo, Ano = Ano, Proprietario = Proprietario
    };

    public static VeiculoViewModel FromEntity(Veiculo v) => new()
    {
        Id = v.Id, Placa = v.Placa, Modelo = v.Modelo, Ano = v.Ano, Proprietario = v.Proprietario
    };
}
