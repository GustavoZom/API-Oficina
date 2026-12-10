using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Interfaces;
using Oficina.Domain.Entities;
using Oficina.Domain.Exceptions;

namespace Oficina.Web.Controllers.Api;

public record VeiculoRequest
{
    [Required, StringLength(8)] public string Placa { get; init; } = string.Empty;
    [Required, StringLength(100)] public string Modelo { get; init; } = string.Empty;
    public int Ano { get; init; }
    [Required, StringLength(120)] public string Proprietario { get; init; } = string.Empty;
}

public record VeiculoResponse(int Id, string Placa, string Modelo, int Ano, string Proprietario)
{
    public static VeiculoResponse From(Veiculo v) => new(v.Id, v.Placa, v.Modelo, v.Ano, v.Proprietario);
}

/// <summary>Endpoints opcionais para a entidade pai. Rota: api/veiculos</summary>
[ApiController]
[Route("api/veiculos")]
public class VeiculosApiController : ControllerBase
{
    private readonly IVeiculoService _service;

    public VeiculosApiController(IVeiculoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VeiculoResponse>>> GetAll()
        => Ok((await _service.ListarAsync()).Select(VeiculoResponse.From));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeiculoResponse>> GetById(int id)
    {
        var v = await _service.ObterAsync(id);
        return v is null ? NotFound() : Ok(VeiculoResponse.From(v));
    }

    [HttpPost]
    public async Task<ActionResult<VeiculoResponse>> Post([FromBody] VeiculoRequest r)
    {
        try
        {
            var criado = await _service.CriarAsync(ToEntity(r));
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, VeiculoResponse.From(criado));
        }
        catch (RegraNegocioException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] VeiculoRequest r)
    {
        try
        {
            var v = ToEntity(r);
            v.Id = id;
            await _service.AtualizarAsync(v);
            return Ok(VeiculoResponse.From(v));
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

    private static Veiculo ToEntity(VeiculoRequest r) => new()
    {
        Placa = r.Placa, Modelo = r.Modelo, Ano = r.Ano, Proprietario = r.Proprietario
    };
}
