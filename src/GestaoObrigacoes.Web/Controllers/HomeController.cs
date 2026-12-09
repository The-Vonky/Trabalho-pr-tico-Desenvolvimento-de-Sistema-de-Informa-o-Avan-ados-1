using System.Diagnostics;
using GestaoObrigacoes.Application.Interfaces;
using GestaoObrigacoes.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoObrigacoes.Web.Controllers;

public class HomeController : Controller
{
    private readonly IEmpresaService _empresaService;
    private readonly IObrigacaoService _obrigacaoService;

    public HomeController(IEmpresaService empresaService, IObrigacaoService obrigacaoService)
    {
        _empresaService = empresaService;
        _obrigacaoService = obrigacaoService;
    }

    public async Task<IActionResult> Index()
    {
        var empresas = await _empresaService.ListarAsync();
        var obrigacoes = await _obrigacaoService.ListarAsync();
        var hoje = DateOnly.FromDateTime(DateTime.Today);

        ViewBag.TotalEmpresas = empresas.Count;
        ViewBag.TotalObrigacoes = obrigacoes.Count;
        ViewBag.Pendentes = obrigacoes.Count(o => !o.Paga && o.DataVencimento >= hoje);
        ViewBag.Vencidas = obrigacoes.Count(o => !o.Paga && o.DataVencimento < hoje);
        ViewBag.ValorEmAberto = obrigacoes.Where(o => !o.Paga).Sum(o => o.Valor);

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
