using System.ComponentModel.DataAnnotations;
using GestaoObrigacoes.Domain.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestaoObrigacoes.Web.Models.ViewModels;

public class ObrigacaoViewModel
{
    public int Id { get; set; }

    [Display(Name = "Descrição")]
    [Required(ErrorMessage = "Informe a descrição.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "A descrição deve ter entre 3 e 120 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Display(Name = "Valor (R$)")]
    [Required(ErrorMessage = "Informe o valor.")]
    public decimal? Valor { get; set; }

    [Display(Name = "Data de vencimento")]
    [Required(ErrorMessage = "Informe a data de vencimento.")]
    public DateOnly? DataVencimento { get; set; }

    [Display(Name = "Paga")]
    public bool Paga { get; set; }

    [Display(Name = "Empresa")]
    [Required(ErrorMessage = "Selecione a empresa.")]
    public int? EmpresaId { get; set; }

    /// <summary>Opções do &lt;select&gt; de empresas (SelectList).</summary>
    [ValidateNever]
    public SelectList? Empresas { get; set; }

    public Obrigacao ParaEntidade() => new()
    {
        Id = Id,
        Descricao = Descricao,
        Valor = Valor ?? 0,
        DataVencimento = DataVencimento ?? default,
        Paga = Paga,
        EmpresaId = EmpresaId ?? 0
    };

    public static ObrigacaoViewModel DeEntidade(Obrigacao o) => new()
    {
        Id = o.Id,
        Descricao = o.Descricao,
        Valor = o.Valor,
        DataVencimento = o.DataVencimento,
        Paga = o.Paga,
        EmpresaId = o.EmpresaId
    };
}
