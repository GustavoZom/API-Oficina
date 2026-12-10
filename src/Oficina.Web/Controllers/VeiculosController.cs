using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Interfaces;
using Oficina.Domain.Exceptions;
using Oficina.Web.Models;

namespace Oficina.Web.Controllers;

public class VeiculosController : Controller
{
    private readonly IVeiculoService _service;

    public VeiculosController(IVeiculoService service) => _service = service;

    public async Task<IActionResult> Index() => View(await _service.ListarAsync());

    public IActionResult Create() => View(new VeiculoViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VeiculoViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        try
        {
            await _service.CriarAsync(vm.ToEntity());
            TempData["Sucesso"] = "Veículo cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var veiculo = await _service.ObterAsync(id);
        return veiculo is null ? NotFound() : View(VeiculoViewModel.FromEntity(veiculo));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VeiculoViewModel vm)
    {
        if (id != vm.Id) return BadRequest();
        if (!ModelState.IsValid) return View(vm);
        try
        {
            await _service.AtualizarAsync(vm.ToEntity());
            TempData["Sucesso"] = "Veículo atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (NaoEncontradoException) { return NotFound(); }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var veiculo = await _service.ObterAsync(id);
        return veiculo is null ? NotFound() : View(veiculo);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            TempData["Sucesso"] = "Veículo excluído com sucesso.";
        }
        catch (Exception ex) when (ex is RegraNegocioException or NaoEncontradoException)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
