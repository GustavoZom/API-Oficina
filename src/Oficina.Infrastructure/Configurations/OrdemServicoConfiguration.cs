using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Oficina.Domain.Entities;

namespace Oficina.Infrastructure.Configurations;

public class OrdemServicoConfiguration : IEntityTypeConfiguration<OrdemServico>
{
    public void Configure(EntityTypeBuilder<OrdemServico> builder)
    {
        builder.ToTable("OrdensServico");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Descricao).IsRequired().HasMaxLength(300);
        builder.Property(o => o.Valor).HasPrecision(10, 2);

        // Relacionamento 1:N (Veiculo 1 -> N OrdemServico)
        builder.HasOne(o => o.Veiculo)
               .WithMany(v => v.Ordens)
               .HasForeignKey(o => o.VeiculoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
