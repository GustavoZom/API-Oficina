using System.ComponentModel.DataAnnotations;
using Oficina.Domain.Entities;
using Oficina.Domain.Enums;

namespace Oficina.Web.Models;

public class OrdemServicoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe a descrição do serviço."), StringLength(300)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de entrada.")]
    [Display(Name = "Data de entrada")]
    public DateOnly DataEntrada { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Informe o valor.")]
    [Display(Name = "Valor (R$)")]
    public decimal Valor { get; set; }

    public StatusOrdem Status { get; set; } = StatusOrdem.Aberta;

    [Required(ErrorMessage = "Selecione um veículo.")]
    [Display(Name = "Veículo")]
    public int? VeiculoId { get; set; }

    public OrdemServico ToEntity() => new()
    {
        Id = Id, Descricao = Descricao, DataEntrada = DataEntrada,
        Valor = Valor, Status = Status, VeiculoId = VeiculoId ?? 0
    };

    public static OrdemServicoViewModel FromEntity(OrdemServico o) => new()
    {
        Id = o.Id, Descricao = o.Descricao, DataEntrada = o.DataEntrada,
        Valor = o.Valor, Status = o.Status, VeiculoId = o.VeiculoId
    };
}
