using GestaoObrigacoes.Application.Interfaces;
using GestaoObrigacoes.Domain.Exceptions;
using GestaoObrigacoes.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GestaoObrigacoes.Web.Controllers;

/// <summary>CRUD MVC (Razor) da entidade pai — Empresa.</summary>
public class EmpresasController : Controller
{
    private readonly IEmpresaService _service;

    public EmpresasController(IEmpresaService service)
    {
        _service = service;
    }

    // GET: /Empresas
    public async Task<IActionResult> Index()
    {
        return View(await _service.ListarAsync());
    }

    // GET: /Empresas/Create
    public IActionResult Create()
    {
        return View(new EmpresaViewModel());
    }

    // POST: /Empresas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmpresaViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _service.CriarAsync(model.ParaEntidade());
            TempData["Sucesso"] = "Empresa cadastrada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: /Empresas/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var empresa = await _service.ObterPorIdAsync(id);
        if (empresa is null)
            return NotFound();

        return View(EmpresaViewModel.DeEntidade(empresa));
    }

    // POST: /Empresas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmpresaViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _service.AtualizarAsync(id, model.ParaEntidade());
            TempData["Sucesso"] = "Empresa atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: /Empresas/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var empresa = await _service.ObterPorIdAsync(id);
        if (empresa is null)
            return NotFound();

        return View(empresa);
    }

    // POST: /Empresas/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            TempData["Sucesso"] = "Empresa excluída com sucesso.";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            // RN01 — empresa com obrigações vinculadas
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
