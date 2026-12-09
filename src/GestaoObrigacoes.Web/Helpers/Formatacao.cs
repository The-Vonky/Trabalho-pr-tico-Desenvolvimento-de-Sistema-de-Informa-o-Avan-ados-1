using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace GestaoObrigacoes.Web.Helpers;

/// <summary>
/// Formatação de exibição em pt-BR (moeda, data, CNPJ e nomes de enum).
/// </summary>
public static class Formatacao
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    public static string Moeda(decimal valor) => valor.ToString("C", PtBr);

    public static string Data(DateOnly data) => data.ToString("dd/MM/yyyy", PtBr);

    public static string Data(DateTime data) => data.ToLocalTime().ToString("dd/MM/yyyy HH:mm", PtBr);

    public static string Cnpj(string? cnpj)
    {
        if (string.IsNullOrEmpty(cnpj) || cnpj.Length != 14)
            return cnpj ?? string.Empty;

        return $"{cnpj[..2]}.{cnpj[2..5]}.{cnpj[5..8]}/{cnpj[8..12]}-{cnpj[12..]}";
    }

    public static string NomeExibicao(this Enum valor)
    {
        var membro = valor.GetType().GetMember(valor.ToString()).FirstOrDefault();
        return membro?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? valor.ToString();
    }
}
