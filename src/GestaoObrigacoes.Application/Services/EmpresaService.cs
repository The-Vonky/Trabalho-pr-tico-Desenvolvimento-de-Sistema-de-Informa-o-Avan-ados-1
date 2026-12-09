using GestaoObrigacoes.Application.Interfaces;
using GestaoObrigacoes.Domain.Entities;
using GestaoObrigacoes.Domain.Exceptions;
using GestaoObrigacoes.Domain.Interfaces;

namespace GestaoObrigacoes.Application.Services;

/// <summary>
/// Regras de negócio da entidade Empresa:
///  - RN01: não permite excluir empresa que possua obrigações vinculadas;
///  - RN02: CNPJ deve ser válido (dígitos verificadores) e único.
/// </summary>
public class EmpresaService : IEmpresaService
{
    private readonly IEmpresaRepository _repositorio;

    public EmpresaService(IEmpresaRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<IReadOnlyList<Empresa>> ListarAsync() => _repositorio.ObterTodosAsync();

    public Task<Empresa?> ObterPorIdAsync(int id) => _repositorio.ObterPorIdAsync(id);

    public async Task<Empresa> CriarAsync(Empresa empresa)
    {
        empresa.Cnpj = await ValidarAsync(empresa);
        empresa.DataCadastro = DateTime.UtcNow;

        await _repositorio.AdicionarAsync(empresa);
        return empresa;
    }

    public async Task<Empresa> AtualizarAsync(int id, Empresa dados)
    {
        var existente = await _repositorio.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException("Empresa", id);

        var cnpj = await ValidarAsync(dados, ignorarId: id);

        existente.RazaoSocial = dados.RazaoSocial.Trim();
        existente.Cnpj = cnpj;
        existente.RegimeTributario = dados.RegimeTributario;
        // DataCadastro é preservada

        await _repositorio.AtualizarAsync(existente);
        return existente;
    }

    public async Task ExcluirAsync(int id)
    {
        var empresa = await _repositorio.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException("Empresa", id);

        // RN01 — exclusão de pai com filhos vinculados
        if (await _repositorio.PossuiObrigacoesAsync(id))
        {
            throw new RegraNegocioException(
                $"A empresa \"{empresa.RazaoSocial}\" possui obrigações vinculadas e não pode ser excluída. " +
                "Exclua ou transfira as obrigações antes.");
        }

        await _repositorio.RemoverAsync(empresa);
    }

    /// <summary>Valida os dados e devolve o CNPJ normalizado (só dígitos).</summary>
    private async Task<string> ValidarAsync(Empresa empresa, int? ignorarId = null)
    {
        if (string.IsNullOrWhiteSpace(empresa.RazaoSocial) || empresa.RazaoSocial.Trim().Length < 3)
            throw new RegraNegocioException("A razão social deve ter pelo menos 3 caracteres.");

        empresa.RazaoSocial = empresa.RazaoSocial.Trim();

        if (!Enum.IsDefined(empresa.RegimeTributario))
            throw new RegraNegocioException("Regime tributário inválido.");

        // RN02 — CNPJ válido e único
        var cnpj = SomenteDigitos(empresa.Cnpj);
        if (!CnpjValido(cnpj))
            throw new RegraNegocioException("CNPJ inválido. Verifique os 14 dígitos informados.");

        if (await _repositorio.CnpjJaCadastradoAsync(cnpj, ignorarId))
            throw new RegraNegocioException("Já existe uma empresa cadastrada com este CNPJ.");

        return cnpj;
    }

    private static string SomenteDigitos(string? valor) =>
        new((valor ?? string.Empty).Where(char.IsDigit).ToArray());

    /// <summary>Validação do CNPJ pelo cálculo dos dígitos verificadores (módulo 11).</summary>
    public static bool CnpjValido(string cnpj)
    {
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1)
            return false;

        int[] pesos1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] pesos2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        int CalcularDigito(string baseCnpj, int[] pesos)
        {
            var soma = baseCnpj.Select((c, i) => (c - '0') * pesos[i]).Sum();
            var resto = soma % 11;
            return resto < 2 ? 0 : 11 - resto;
        }

        var digito1 = CalcularDigito(cnpj[..12], pesos1);
        var digito2 = CalcularDigito(cnpj[..13], pesos2);

        return cnpj[12] - '0' == digito1 && cnpj[13] - '0' == digito2;
    }
}
