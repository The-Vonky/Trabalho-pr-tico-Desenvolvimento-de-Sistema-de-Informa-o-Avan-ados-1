using GestaoObrigacoes.Domain.Entities;

namespace GestaoObrigacoes.Application.Interfaces;

public interface IObrigacaoService
{
    Task<IReadOnlyList<Obrigacao>> ListarAsync();
    Task<Obrigacao?> ObterPorIdAsync(int id);
    Task<Obrigacao> CriarAsync(Obrigacao obrigacao);
    Task<Obrigacao> AtualizarAsync(int id, Obrigacao dados);
    Task ExcluirAsync(int id);
}
