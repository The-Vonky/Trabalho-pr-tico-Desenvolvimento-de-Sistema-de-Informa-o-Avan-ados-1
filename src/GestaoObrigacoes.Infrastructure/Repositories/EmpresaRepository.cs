using GestaoObrigacoes.Domain.Entities;
using GestaoObrigacoes.Domain.Interfaces;
using GestaoObrigacoes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoObrigacoes.Infrastructure.Repositories;

public class EmpresaRepository : Repository<Empresa>, IEmpresaRepository
{
    public EmpresaRepository(AppDbContext context) : base(context)
    {
    }

    /// <summary>Lista ordenada por razão social, já com as obrigações (para exibir a quantidade).</summary>
    public override async Task<IReadOnlyList<Empresa>> ObterTodosAsync() =>
        await DbSet
            .AsNoTracking()
            .Include(e => e.Obrigacoes)
            .OrderBy(e => e.RazaoSocial)
            .ToListAsync();

    public Task<bool> PossuiObrigacoesAsync(int empresaId) =>
        Context.Obrigacoes.AnyAsync(o => o.EmpresaId == empresaId);

    public Task<bool> CnpjJaCadastradoAsync(string cnpj, int? ignorarId = null) =>
        DbSet.AnyAsync(e => e.Cnpj == cnpj && (ignorarId == null || e.Id != ignorarId));

    public Task<bool> ExisteAsync(int id) =>
        DbSet.AnyAsync(e => e.Id == id);
}
