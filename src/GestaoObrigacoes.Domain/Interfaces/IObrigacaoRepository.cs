using GestaoObrigacoes.Domain.Entities;

namespace GestaoObrigacoes.Domain.Interfaces;

public interface IObrigacaoRepository : IRepository<Obrigacao>
{
    /// <summary>Lista as obrigações já com a Empresa carregada (.Include).</summary>
    Task<IReadOnlyList<Obrigacao>> ObterTodosComEmpresaAsync();

    /// <summary>Busca uma obrigação já com a Empresa carregada (.Include).</summary>
    Task<Obrigacao?> ObterPorIdComEmpresaAsync(int id);
}
