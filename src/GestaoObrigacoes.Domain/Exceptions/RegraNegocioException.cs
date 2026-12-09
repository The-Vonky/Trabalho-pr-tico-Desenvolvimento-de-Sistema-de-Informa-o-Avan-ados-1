namespace GestaoObrigacoes.Domain.Exceptions;

/// <summary>
/// Lançada quando uma regra de negócio é violada.
/// Tratada como 400 (API) ou mensagem de validação (MVC).
/// </summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem)
    {
    }
}
