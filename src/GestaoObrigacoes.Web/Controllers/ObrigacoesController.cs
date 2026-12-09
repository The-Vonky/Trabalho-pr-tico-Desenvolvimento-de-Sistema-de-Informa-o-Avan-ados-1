using GestaoObrigacoes.Application.Interfaces;
using GestaoObrigacoes.Domain.Exceptions;
using GestaoObrigacoes.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestaoObrigacoes.Web.Controllers;

/// <summary>CRUD MVC (Razor) da entidade filha — Obrigação.</summary>
public class ObrigacoesController : Controller
{
    private readonly IObrigacaoService _service;
    private readonly IEmpresaService _empresaService;

    public ObrigacoesController(IObrigacaoService service, IEmpresaService empresaService)
    {
        _service = service;
        _empresaService = empresaService;
    }

    // GET: /Obrigacoes
    public async Task<IActionResult> Index()
    {
        return View(await _service.ListarAsync());
    }

    // GET: /Obrigacoes/Create
    public async Task<IActionResult> Create()
    {
        var model = new ObrigacaoViewModel { DataVencimento = DateOnly.FromDateTime(DateTime.Today) };
        await CarregarEmpresasAsync(model);
        return View(model);
    }

    // POST: /Obrigacoes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ObrigacaoViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CriarAsync(model.ParaEntidade());
                TempData["Sucesso"] = "Obrigação cadastrada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarEmpresasAsync(model);
        return View(model);
    }

    // GET: /Obrigacoes/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var obrigacao = await _service.ObterPorIdAsync(id);
        if (obrigacao is null)
            return NotFound();

        var model = ObrigacaoViewModel.DeEntidade(obrigacao);
        await CarregarEmpresasAsync(model);
        return View(model);
    }

    // POST: /Obrigacoes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ObrigacaoViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            try
            {
                await _service.AtualizarAsync(id, model.ParaEntidade());
                TempData["Sucesso"] = "Obrigação atualizada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (EntidadeNaoEncontradaException)
            {
                return NotFound();
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarEmpresasAsync(model);
        return View(model);
    }

    // GET: /Obrigacoes/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var obrigacao = await _service.ObterPorIdAsync(id);
        if (obrigacao is null)
            return NotFound();

        return View(obrigacao);
    }

    // POST: /Obrigacoes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            TempData["Sucesso"] = "Obrigação excluída com sucesso.";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Monta o SelectList de empresas para o &lt;select&gt; do formulário.</summary>
    private async Task CarregarEmpresasAsync(ObrigacaoViewModel model)
    {
        var empresas = await _empresaService.ListarAsync();
        model.Empresas = new SelectList(empresas, "Id", "RazaoSocial", model.EmpresaId);
    }
}
