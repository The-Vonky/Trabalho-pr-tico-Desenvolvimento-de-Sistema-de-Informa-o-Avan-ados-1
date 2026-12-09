namespace GestaoObrigacoes.Domain.Exceptions;

/// <summary>
/// Lançada quando um registro não existe. Tratada como 404.
/// </summary>
public class EntidadeNaoEncontradaException : Exception
{
    public EntidadeNaoEncontradaException(string entidade, int id)
        : base($"{entidade} com Id {id} não foi encontrada.")
    {
    }
}
