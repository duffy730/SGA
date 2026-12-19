using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;

namespace SGA.Infrastructure.Configurations;

public class ProjetoConfiguration : IEntityTypeConfiguration<ProjetoEntitie>
{
    public void Configure(EntityTypeBuilder<ProjetoEntitie> builder)
    {
        builder.ToTable("Projetos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Descricao).HasMaxLength(500);
        builder.Property(p => p.UrlRepositorio).HasMaxLength(300);
        builder.Property(p => p.Stack).HasMaxLength(200);
        builder.Property(p => p.UrlNotion).HasMaxLength(300);
        builder.Property(p => p.Status).HasConversion<int>();

        builder.Ignore(p => p.Excluido);
        builder.HasQueryFilter(p => p.DataExcluido == null);

        builder.HasMany(p => p.Tarefas)
               .WithOne(t => t.Projeto)
               .HasForeignKey(t => t.ProjetoId);
    }
}