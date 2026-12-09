namespace GestaoObrigacoes.Domain.Interfaces;

/// <summary>
/// Contrato genérico do Repository Pattern.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<IReadOnlyList<T>> ObterTodosAsync();
    Task<T?> ObterPorIdAsync(int id);
    Task AdicionarAsync(T entidade);
    Task AtualizarAsync(T entidade);
    Task RemoverAsync(T entidade);
}
