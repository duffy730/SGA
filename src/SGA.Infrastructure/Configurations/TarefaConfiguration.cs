using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Configurations;

public class TarefaConfiguration : IEntityTypeConfiguration<TarefaEntitie>
{
    public void Configure(EntityTypeBuilder<TarefaEntitie> builder)
    {
        builder.ToTable("Tarefas");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Titulo).IsRequired().HasMaxLength(150);
        builder.Property(t => t.Descricao).HasMaxLength(2000);
        builder.Property(t => t.Status).HasConversion<int>();
        builder.Property(t => t.Prioridade).HasConversion<int>();

        builder.Ignore(t => t.Excluido);
        builder.HasQueryFilter(t => t.DataExcluido == null && t.Projeto.DataExcluido == null);
    }
}