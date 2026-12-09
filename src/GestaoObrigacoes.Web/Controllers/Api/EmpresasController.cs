using GestaoObrigacoes.Application.Interfaces;
using GestaoObrigacoes.Domain.Exceptions;
using GestaoObrigacoes.Web.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestaoObrigacoes.Web.Controllers.Api;

/// <summary>API REST de empresas.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EmpresasController : ControllerBase
{
    private readonly IEmpresaService _service;

    public EmpresasController(IEmpresaService service)
    {
        _service = service;
    }

    /// <summary>Lista todas as empresas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmpresaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<EmpresaResponse>>> Listar()
    {
        var empresas = await _service.ListarAsync();
        return Ok(empresas.Select(EmpresaResponse.DeEntidade));
    }

    /// <summary>Busca uma empresa pelo Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmpresaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmpresaResponse>> ObterPorId(int id)
    {
        var empresa = await _service.ObterPorIdAsync(id);
        if (empresa is null)
            return Problema(StatusCodes.Status404NotFound, $"Empresa com Id {id} não foi encontrada.");

        return Ok(EmpresaResponse.DeEntidade(empresa));
    }

    /// <summary>Cadastra uma nova empresa.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(EmpresaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmpresaResponse>> Criar([FromBody] EmpresaRequest request)
    {
        try
        {
            var criada = await _service.CriarAsync(request.ParaEntidade());
            return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, EmpresaResponse.DeEntidade(criada));
        }
        catch (RegraNegocioException ex)
        {
            return Problema(StatusCodes.Status400BadRequest, ex.Message);
        }
    }

    /// <summary>Atualiza uma empresa existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(EmpresaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmpresaResponse>> Atualizar(int id, [FromBody] EmpresaRequest request)
    {
        try
        {
            var atualizada = await _service.AtualizarAsync(id, request.ParaEntidade());
            return Ok(EmpresaResponse.DeEntidade(atualizada));
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return Problema(StatusCodes.Status404NotFound, ex.Message);
        }
        catch (RegraNegocioException ex)
        {
            return Problema(StatusCodes.Status400BadRequest, ex.Message);
        }
    }

    /// <summary>Remove uma empresa (bloqueado se houver obrigações vinculadas).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            return NoContent();
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return Problema(StatusCodes.Status404NotFound, ex.Message);
        }
        catch (RegraNegocioException ex)
        {
            return Problema(StatusCodes.Status400BadRequest, ex.Message);
        }
    }

    private ObjectResult Problema(int status, string detalhe) =>
        Problem(detail: detalhe, statusCode: status,
            title: status == StatusCodes.Status404NotFound ? "Registro não encontrado" : "Regra de negócio violada");
}
