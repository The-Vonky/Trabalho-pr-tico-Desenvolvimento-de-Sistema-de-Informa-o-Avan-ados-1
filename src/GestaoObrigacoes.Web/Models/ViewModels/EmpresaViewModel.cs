using System.ComponentModel.DataAnnotations;
using GestaoObrigacoes.Domain.Entities;
using GestaoObrigacoes.Domain.Enums;
using GestaoObrigacoes.Web.Helpers;

namespace GestaoObrigacoes.Web.Models.ViewModels;

public class EmpresaViewModel
{
    public int Id { get; set; }

    [Display(Name = "Razão social")]
    [Required(ErrorMessage = "Informe a razão social.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "A razão social deve ter entre 3 e 150 caracteres.")]
    public string RazaoSocial { get; set; } = string.Empty;

    [Display(Name = "CNPJ")]
    [Required(ErrorMessage = "Informe o CNPJ.")]
    [StringLength(18, ErrorMessage = "CNPJ com formato inválido.")]
    public string Cnpj { get; set; } = string.Empty;

    [Display(Name = "Regime tributário")]
    [Required(ErrorMessage = "Selecione o regime tributário.")]
    public RegimeTributario? RegimeTributario { get; set; }

    public Empresa ParaEntidade() => new()
    {
        Id = Id,
        RazaoSocial = RazaoSocial,
        Cnpj = Cnpj,
        RegimeTributario = RegimeTributario ?? default
    };

    public static EmpresaViewModel DeEntidade(Empresa e) => new()
    {
        Id = e.Id,
        RazaoSocial = e.RazaoSocial,
        Cnpj = Formatacao.Cnpj(e.Cnpj),
        RegimeTributario = e.RegimeTributario
    };
}
