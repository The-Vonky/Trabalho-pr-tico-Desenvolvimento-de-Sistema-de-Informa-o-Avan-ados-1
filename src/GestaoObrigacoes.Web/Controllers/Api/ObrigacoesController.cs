using GestaoObrigacoes.Application.Interfaces;
using GestaoObrigacoes.Domain.Exceptions;
using GestaoObrigacoes.Web.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestaoObrigacoes.Web.Controllers.Api;

/// <summary>API REST da entidade filha — rota base: api/obrigacoes</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ObrigacoesController : ControllerBase
{
    private readonly IObrigacaoService _service;

    public ObrigacoesController(IObrigacaoService service)
    {
        _service = service;
    }

    /// <summary>Lista todas as obrigações.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ObrigacaoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ObrigacaoResponse>>> Listar()
    {
        var obrigacoes = await _service.ListarAsync();
        return Ok(obrigacoes.Select(ObrigacaoResponse.DeEntidade));
    }

    /// <summary>Busca uma obrigação pelo Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ObrigacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ObrigacaoResponse>> ObterPorId(int id)
    {
        var obrigacao = await _service.ObterPorIdAsync(id);
        if (obrigacao is null)
            return Problema(StatusCodes.Status404NotFound, $"Obrigação com Id {id} não foi encontrada.");

        return Ok(ObrigacaoResponse.DeEntidade(obrigacao));
    }

    /// <summary>Cadastra uma nova obrigação.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ObrigacaoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ObrigacaoResponse>> Criar([FromBody] ObrigacaoRequest request)
    {
        try
        {
            var criada = await _service.CriarAsync(request.ParaEntidade());
            var resposta = await _service.ObterPorIdAsync(criada.Id);
            return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, ObrigacaoResponse.DeEntidade(resposta!));
        }
        catch (RegraNegocioException ex)
        {
            return Problema(StatusCodes.Status400BadRequest, ex.Message);
        }
    }

    /// <summary>Atualiza uma obrigação existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ObrigacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ObrigacaoResponse>> Atualizar(int id, [FromBody] ObrigacaoRequest request)
    {
        try
        {
            await _service.AtualizarAsync(id, request.ParaEntidade());
            var resposta = await _service.ObterPorIdAsync(id);
            return Ok(ObrigacaoResponse.DeEntidade(resposta!));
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

    /// <summary>Remove uma obrigação.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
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
