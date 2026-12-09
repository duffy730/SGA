using SGA.Domain.Entities;

namespace SGA.Application.Interfaces;

public interface ITarefaRepository
{
    Task<List<TarefaEntitie>> ListarPorProjetoAsync(int projetoId);
    Task<TarefaEntitie?> ObterPorIdAsync(int id);
    Task AdicionarAsync(TarefaEntitie tarefa);
    Task SalvarAsync();
}