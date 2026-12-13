using SGA.Domain.Entities;

namespace SGA.Application.Interfaces;

public interface ITarefaRepository
{
    Task<List<TarefaEntitie>> ListarTodasAsync();
    Task<List<TarefaEntitie>> ListarPorProjetoAsync(int projetoId);
    Task<TarefaEntitie?> ObterPorIdAsync(int id);
    Task AdicionarAsync(TarefaEntitie tarefa);
    Task SalvarAsync();
    Task<List<TarefaEntitie>> ListarExcluidasAsync();
    Task<TarefaEntitie?> ObterExcluidaPorIdAsync(int id);
    void Remover(TarefaEntitie tarefa);
}