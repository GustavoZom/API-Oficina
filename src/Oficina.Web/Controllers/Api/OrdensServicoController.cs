using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Enums;
using Oficina.Domain.Exceptions;

namespace Oficina.Web.Controllers.Api;

public record OrdemServicoRequest
{
    [Required, StringLength(300)]
    public string Descricao { get; init; } = string.Empty;
    public DateOnly DataEntrada { get; init; }
    public decimal Valor { get; init; }
    public StatusOrdem Status { get; init; } = StatusOrdem.Aberta;
    public int VeiculoId { get; init; }
}

public record OrdemServicoResponse(
    int Id, string Descricao, DateOnly DataEntrada, decimal Valor,
    StatusOrdem Status, int VeiculoId, string? VeiculoPlaca, string? VeiculoModelo)
{
    public static OrdemServicoResponse From(OrdemServico o) => new(
        o.Id, o.Descricao, o.DataEntrada, o.Valor, o.Status,
        o.VeiculoId, o.Veiculo?.Placa, o.Veiculo?.Modelo);
}

/// <summary>Rota: api/OrdensServico</summary>
[ApiController]
[Route("api/[controller]")]
public class OrdensServicoController : ControllerBase
{
    private readonly IOrdemServicoService _service;

    public OrdensServicoController(IOrdemServicoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponse>>> GetAll()
        => Ok((await _service.ListarAsync()).Select(OrdemServicoResponse.From));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrdemServicoResponse>> GetById(int id)
    {
        var ordem = await _service.ObterAsync(id);
        return ordem is null ? NotFound() : Ok(OrdemServicoResponse.From(ordem));
    }

    [HttpPost]
    public async Task<ActionResult<OrdemServicoResponse>> Post([FromBody] OrdemServicoRequest request)
    {
        try
        {
            var criada = await _service.CriarAsync(ToEntity(request));
            var completa = await _service.ObterAsync(criada.Id);
            return CreatedAtAction(nameof(GetById), new { id = criada.Id }, OrdemServicoResponse.From(completa!));
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] OrdemServicoRequest request)
    {
        try
        {
            var ordem = ToEntity(request);
            ordem.Id = id;
            await _service.AtualizarAsync(ordem);
            return Ok(OrdemServicoResponse.From((await _service.ObterAsync(id))!));
        }
        catch (NaoEncontradoException) { return NotFound(); }
        catch (RegraNegocioException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            return NoContent();
        }
        catch (NaoEncontradoException) { return NotFound(); }
        catch (RegraNegocioException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    private static OrdemServico ToEntity(OrdemServicoRequest r) => new()
    {
        Descricao = r.Descricao, DataEntrada = r.DataEntrada, Valor = r.Valor,
        Status = r.Status, VeiculoId = r.VeiculoId
    };
}
