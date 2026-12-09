using GestaoObrigacoes.Domain.Interfaces;
using GestaoObrigacoes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoObrigacoes.Infrastructure.Repositories;

/// <summary>
/// Implementação genérica do Repository Pattern com EF Core.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<IReadOnlyList<T>> ObterTodosAsync() =>
        await DbSet.AsNoTracking().ToListAsync();

    public virtual async Task<T?> ObterPorIdAsync(int id) =>
        await DbSet.FindAsync(id);

    public virtual async Task AdicionarAsync(T entidade)
    {
        await DbSet.AddAsync(entidade);
        await Context.SaveChangesAsync();
    }

    public virtual async Task AtualizarAsync(T entidade)
    {
        DbSet.Update(entidade);
        await Context.SaveChangesAsync();
    }

    public virtual async Task RemoverAsync(T entidade)
    {
        DbSet.Remove(entidade);
        await Context.SaveChangesAsync();
    }
}
