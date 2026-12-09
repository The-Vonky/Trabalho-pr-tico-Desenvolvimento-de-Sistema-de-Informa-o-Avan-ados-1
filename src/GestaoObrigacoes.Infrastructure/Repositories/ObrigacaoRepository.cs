using GestaoObrigacoes.Domain.Entities;
using GestaoObrigacoes.Domain.Interfaces;
using GestaoObrigacoes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoObrigacoes.Infrastructure.Repositories;

public class ObrigacaoRepository : Repository<Obrigacao>, IObrigacaoRepository
{
    public ObrigacaoRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Obrigacao>> ObterTodosComEmpresaAsync() =>
        await DbSet
            .AsNoTracking()
            .Include(o => o.Empresa)
            .OrderBy(o => o.DataVencimento)
            .ThenBy(o => o.Descricao)
            .ToListAsync();

    public Task<Obrigacao?> ObterPorIdComEmpresaAsync(int id) =>
        DbSet
            .AsNoTracking()
            .Include(o => o.Empresa)
            .FirstOrDefaultAsync(o => o.Id == id);
}
