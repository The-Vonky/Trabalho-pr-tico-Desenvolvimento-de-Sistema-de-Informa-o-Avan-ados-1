using System.ComponentModel.DataAnnotations;

namespace GestaoObrigacoes.Domain.Enums;

public enum RegimeTributario
{
    [Display(Name = "Simples Nacional")]
    SimplesNacional = 1,

    [Display(Name = "Lucro Presumido")]
    LucroPresumido = 2,

    [Display(Name = "Lucro Real")]
    LucroReal = 3
}
