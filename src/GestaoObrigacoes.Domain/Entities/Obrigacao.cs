namespace GestaoObrigacoes.Domain.Entities;

/// <summary>
/// Entidade filha: obrigação/guia fiscal de uma empresa (DAS, DARF, GPS, FGTS...).
/// </summary>
public class Obrigacao
{
    public int Id { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public DateOnly DataVencimento { get; set; }

    public bool Paga { get; set; }

    // Chave estrangeira + navegação N:1
    public int EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }
}
