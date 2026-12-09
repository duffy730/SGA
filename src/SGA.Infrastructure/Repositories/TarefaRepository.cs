using Microsoft.EntityFrameworkCore;
using SGA.Application.Interfaces;
using SGA.Domain.Entities;
using SGA.Infrastructure.Data;

namespace SGA.Infrastructure.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly SgaDbContext _context;

    public TarefaRepository(SgaDbContext context)
    {
        _context = context;
    }

    public Task<List<TarefaEntitie>> ListarPorProjetoAsync(int projetoId) =>
        _context.Tarefas
            .Where(t => t.ProjetoId == projetoId)
            .OrderBy(t => t.Prioridade)
            .ToListAsync();

    public Task<TarefaEntitie?> ObterPorIdAsync(int id) =>
        _context.Tarefas
            .FirstOrDefaultAsync(t => t.Id == id);
            
    public async Task AdicionarAsync(TarefaEntitie tarefa) =>
        await _context.Tarefas.AddAsync(tarefa);

    public async Task SalvarAsync() =>
        await _context.SaveChangesAsync();
}
