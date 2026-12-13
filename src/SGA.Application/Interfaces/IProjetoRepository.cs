using SGA.Domain.Entities;

namespace SGA.Application.Interfaces;

public interface IProjetoRepository
{
    Task<List<ProjetoEntitie>> ListarAsync();
    Task<ProjetoEntitie?> ObterPorIdAsync(int id);
    Task AdicionarAsync(ProjetoEntitie projeto);
    Task SalvarAsync();
    Task<List<ProjetoEntitie>> ListarExcluidosAsync();
    Task<ProjetoEntitie?> ObterExcluidoPorIdAsync(int id);
    Task<bool> ExisteNomeAsync(string nome, int? ignorarId = null);
    void Remover(ProjetoEntitie projeto);
}