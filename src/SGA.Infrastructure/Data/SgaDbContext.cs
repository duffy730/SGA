using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Data;

public class SgaDbContext : DbContext
{
    public SgaDbContext(DbContextOptions<SgaDbContext> options) : base(options) { }

    public DbSet<ProjetoEntitie> Projetos => Set<ProjetoEntitie>();
    public DbSet<TarefaEntitie> Tarefas => Set<TarefaEntitie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SgaDbContext).Assembly);
    }
}