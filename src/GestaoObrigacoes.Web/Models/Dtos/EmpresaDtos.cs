using System.ComponentModel.DataAnnotations;
using GestaoObrigacoes.Domain.Entities;
using GestaoObrigacoes.Domain.Enums;

namespace GestaoObrigacoes.Web.Models.Dtos;

/// <summary>Payload de entrada (POST/PUT) da API de empresas.</summary>
public class EmpresaRequest
{
    [Required(ErrorMessage = "Informe a razão social.")]
    [StringLength(150, ErrorMessage = "A razão social deve ter no máximo 150 caracteres.")]
    public string RazaoSocial { get; set; } = string.Empty;

    /// <summary>Aceita com ou sem máscara. Validado na camada de serviço.</summary>
    [Required(ErrorMessage = "Informe o CNPJ.")]
    public string Cnpj { get; set; } = string.Empty;

    /// <summary>SimplesNacional, LucroPresumido ou LucroReal.</summary>
    [Required(ErrorMessage = "Informe o regime tributário.")]
    public RegimeTributario? RegimeTributario { get; set; }

    public Empresa ParaEntidade() => new()
    {
        RazaoSocial = RazaoSocial,
        Cnpj = Cnpj,
        RegimeTributario = RegimeTributario ?? default
    };
}

/// <summary>Payload de saída da API de empresas.</summary>
public record EmpresaResponse(
    int Id,
    string RazaoSocial,
    string Cnpj,
    RegimeTributario RegimeTributario,
    DateTime DataCadastro)
{
    public static EmpresaResponse DeEntidade(Empresa e) => new(
        e.Id, e.RazaoSocial, e.Cnpj, e.RegimeTributario, e.DataCadastro);
}
