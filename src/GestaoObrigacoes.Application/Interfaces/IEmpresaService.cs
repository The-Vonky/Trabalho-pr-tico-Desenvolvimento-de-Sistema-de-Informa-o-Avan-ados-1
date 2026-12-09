using GestaoObrigacoes.Domain.Entities;

namespace GestaoObrigacoes.Application.Interfaces;

public interface IEmpresaService
{
    Task<IReadOnlyList<Empresa>> ListarAsync();
    Task<Empresa?> ObterPorIdAsync(int id);
    Task<Empresa> CriarAsync(Empresa empresa);
    Task<Empresa> AtualizarAsync(int id, Empresa dados);
    Task ExcluirAsync(int id);
}
