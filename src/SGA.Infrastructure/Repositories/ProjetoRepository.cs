using SGA.Application.Interfaces;
using SGA.Infrastructure.Data;
using SGA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace SGA.Infrastructure.Repositories;

public class ProjetoRepository : IProjetoRepository
{
    private readonly SgaDbContext _context;

    public ProjetoRepository(SgaDbContext context)
    {
        _context = context;
    }

    public Task<List<ProjetoEntitie>> ListarAsync() =>
        _context.Projetos
            .OrderBy(p => p.Nome)
            .ToListAsync();
    
    public Task<ProjetoEntitie?> ObterPorIdAsync(int id) =>
        _context.Projetos
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task AdicionarAsync(ProjetoEntitie projeto) =>
        await _context.Projetos.AddAsync(projeto);

    public async Task SalvarAsync() =>
        await _context.SaveChangesAsync();

    public Task<List<ProjetoEntitie>> ListarExcluidosAsync() =>
        _context.Projetos
            .IgnoreQueryFilters()
            .Where(p => p.DataExcluido != null)
            .OrderBy(p => p.Nome)
            .ToListAsync();

    public Task<ProjetoEntitie?> ObterExcluidoPorIdAsync(int id) =>
        _context.Projetos
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id && p.DataExcluido != null);

    public Task<bool> ExisteNomeAsync(string nome, int? ignorarId = null) =>
        _context.Projetos
            .AnyAsync(p => p.Nome == nome.Trim() && (ignorarId == null || p.Id != ignorarId));
}