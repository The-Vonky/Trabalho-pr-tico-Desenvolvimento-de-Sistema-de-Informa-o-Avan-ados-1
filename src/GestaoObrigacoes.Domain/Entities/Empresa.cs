using GestaoObrigacoes.Domain.Enums;

namespace GestaoObrigacoes.Domain.Entities;

/// <summary>
/// Entidade pai: empresa cliente do escritório contábil.
/// </summary>
public class Empresa
{
    public int Id { get; set; }

    public string RazaoSocial { get; set; } = string.Empty;

    /// <summary>CNPJ armazenado somente com dígitos (14 caracteres).</summary>
    public string Cnpj { get; set; } = string.Empty;

    public RegimeTributario RegimeTributario { get; set; }

    /// <summary>Data/hora (UTC) em que a empresa foi cadastrada.</summary>
    public DateTime DataCadastro { get; set; }

    // Navegação 1:N
    public ICollection<Obrigacao> Obrigacoes { get; set; } = new List<Obrigacao>();
}
