using System.ComponentModel.DataAnnotations;
using GestaoObrigacoes.Domain.Entities;

namespace GestaoObrigacoes.Web.Models.Dtos;

/// <summary>Payload de entrada (POST/PUT) da API de obrigações.</summary>
public class ObrigacaoRequest
{
    [Required(ErrorMessage = "Informe a descrição.")]
    [StringLength(120, ErrorMessage = "A descrição deve ter no máximo 120 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Validado na camada de serviço (deve ser maior que zero).</summary>
    public decimal Valor { get; set; }

    /// <summary>Formato "yyyy-MM-dd". Validado na camada de serviço (não pode ser retroativa).</summary>
    public DateOnly DataVencimento { get; set; }

    public bool Paga { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe o Id de uma empresa válida.")]
    public int EmpresaId { get; set; }

    public Obrigacao ParaEntidade() => new()
    {
        Descricao = Descricao,
        Valor = Valor,
        DataVencimento = DataVencimento,
        Paga = Paga,
        EmpresaId = EmpresaId
    };
}

/// <summary>Payload de saída da API de obrigações (sem referências circulares).</summary>
public record ObrigacaoResponse(
    int Id,
    string Descricao,
    decimal Valor,
    DateOnly DataVencimento,
    bool Paga,
    int EmpresaId,
    string? EmpresaRazaoSocial)
{
    public static ObrigacaoResponse DeEntidade(Obrigacao o) => new(
        o.Id, o.Descricao, o.Valor, o.DataVencimento, o.Paga, o.EmpresaId, o.Empresa?.RazaoSocial);
}
