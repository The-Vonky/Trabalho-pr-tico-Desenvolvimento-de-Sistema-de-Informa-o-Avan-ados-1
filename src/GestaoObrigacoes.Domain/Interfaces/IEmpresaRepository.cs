using GestaoObrigacoes.Domain.Entities;

namespace GestaoObrigacoes.Domain.Interfaces;

public interface IEmpresaRepository : IRepository<Empresa>
{
    Task<bool> PossuiObrigacoesAsync(int empresaId);
    Task<bool> CnpjJaCadastradoAsync(string cnpj, int? ignorarId = null);
    Task<bool> ExisteAsync(int id);
}
