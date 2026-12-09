using GestaoObrigacoes.Application.Interfaces;
using GestaoObrigacoes.Domain.Entities;
using GestaoObrigacoes.Domain.Exceptions;
using GestaoObrigacoes.Domain.Interfaces;

namespace GestaoObrigacoes.Application.Services;

/// <summary>
/// Regras de negócio da entidade Obrigação:
///  - RN03: valor deve ser maior que zero (e dentro do limite da coluna);
///  - RN04: não permite data de vencimento retroativa (anterior a hoje);
///  - RN05: a empresa informada deve existir.
/// </summary>
public class ObrigacaoService : IObrigacaoService
{
    private const decimal ValorMaximo = 9_999_999_999.99m; // numeric(12,2)

    private readonly IObrigacaoRepository _repositorio;
    private readonly IEmpresaRepository _empresaRepositorio;

    public ObrigacaoService(IObrigacaoRepository repositorio, IEmpresaRepository empresaRepositorio)
    {
        _repositorio = repositorio;
        _empresaRepositorio = empresaRepositorio;
    }

    public Task<IReadOnlyList<Obrigacao>> ListarAsync() => _repositorio.ObterTodosComEmpresaAsync();

    public Task<Obrigacao?> ObterPorIdAsync(int id) => _repositorio.ObterPorIdComEmpresaAsync(id);

    public async Task<Obrigacao> CriarAsync(Obrigacao obrigacao)
    {
        await ValidarAsync(obrigacao);

        // RN04 — no cadastro, o vencimento não pode ser retroativo
        if (obrigacao.DataVencimento < Hoje())
            throw new RegraNegocioException("A data de vencimento não pode ser anterior à data de hoje.");

        obrigacao.Descricao = obrigacao.Descricao.Trim();
        obrigacao.Empresa = null; // evita inserir/alterar a empresa por engano

        await _repositorio.AdicionarAsync(obrigacao);
        return obrigacao;
    }

    public async Task<Obrigacao> AtualizarAsync(int id, Obrigacao dados)
    {
        var existente = await _repositorio.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException("Obrigação", id);

        await ValidarAsync(dados);

        // RN04 — na edição, só bloqueia se a data for ALTERADA para o passado
        // (permite editar uma obrigação antiga sem mexer no vencimento, ex.: marcar como paga)
        if (dados.DataVencimento != existente.DataVencimento && dados.DataVencimento < Hoje())
            throw new RegraNegocioException("A data de vencimento não pode ser alterada para uma data anterior a hoje.");

        existente.Descricao = dados.Descricao.Trim();
        existente.Valor = dados.Valor;
        existente.DataVencimento = dados.DataVencimento;
        existente.Paga = dados.Paga;
        existente.EmpresaId = dados.EmpresaId;

        await _repositorio.AtualizarAsync(existente);
        return existente;
    }

    public async Task ExcluirAsync(int id)
    {
        var obrigacao = await _repositorio.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException("Obrigação", id);

        await _repositorio.RemoverAsync(obrigacao);
    }

    private async Task ValidarAsync(Obrigacao obrigacao)
    {
        if (string.IsNullOrWhiteSpace(obrigacao.Descricao) || obrigacao.Descricao.Trim().Length < 3)
            throw new RegraNegocioException("A descrição deve ter pelo menos 3 caracteres.");

        // RN03 — valor positivo e dentro do limite
        if (obrigacao.Valor <= 0)
            throw new RegraNegocioException("O valor da obrigação deve ser maior que zero.");

        if (obrigacao.Valor > ValorMaximo)
            throw new RegraNegocioException("O valor da obrigação excede o limite permitido.");

        // RN05 — empresa existente
        if (!await _empresaRepositorio.ExisteAsync(obrigacao.EmpresaId))
            throw new RegraNegocioException($"A empresa de Id {obrigacao.EmpresaId} não existe.");
    }

    private static DateOnly Hoje() => DateOnly.FromDateTime(DateTime.Today);
}
