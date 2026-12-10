using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Oficina.Application.Interfaces;
using Oficina.Domain.Exceptions;
using Oficina.Web.Models;

namespace Oficina.Web.Controllers;

public class OrdensController : Controller
{
    private readonly IOrdemServicoService _service;
    private readonly IVeiculoService _veiculos;

    public OrdensController(IOrdemServicoService service, IVeiculoService veiculos)
    {
        _service = service;
        _veiculos = veiculos;
    }

    // Listagem com o veículo (Include no repositório)
    public async Task<IActionResult> Index() => View(await _service.ListarAsync());

    public async Task<IActionResult> Create()
    {
        await CarregarVeiculosAsync();
        return View(new OrdemServicoViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdemServicoViewModel vm)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CriarAsync(vm.ToEntity());
                TempData["Sucesso"] = "Ordem de serviço cadastrada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        await CarregarVeiculosAsync(vm.VeiculoId);
        return View(vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ordem = await _service.ObterAsync(id);
        if (ordem is null) return NotFound();
        await CarregarVeiculosAsync(ordem.VeiculoId);
        return View(OrdemServicoViewModel.FromEntity(ordem));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrdemServicoViewModel vm)
    {
        if (id != vm.Id) return BadRequest();
        if (ModelState.IsValid)
        {
            try
            {
                await _service.AtualizarAsync(vm.ToEntity());
                TempData["Sucesso"] = "Ordem de serviço atualizada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (NaoEncontradoException) { return NotFound(); }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        await CarregarVeiculosAsync(vm.VeiculoId);
        return View(vm);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var ordem = await _service.ObterAsync(id);
        return ordem is null ? NotFound() : View(ordem);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            TempData["Sucesso"] = "Ordem de serviço excluída com sucesso.";
        }
        catch (Exception ex) when (ex is RegraNegocioException or NaoEncontradoException)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarVeiculosAsync(int? selecionado = null)
    {
        var lista = (await _veiculos.ListarAsync())
            .Select(v => new { v.Id, Texto = $"{v.Placa} - {v.Modelo}" });
        ViewBag.Veiculos = new SelectList(lista, "Id", "Texto", selecionado);
    }
}
