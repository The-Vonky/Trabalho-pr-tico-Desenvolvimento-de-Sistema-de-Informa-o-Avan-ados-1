using GestaoObrigacoes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoObrigacoes.Infrastructure.Configurations;

public class ObrigacaoConfiguration : IEntityTypeConfiguration<Obrigacao>
{
    public void Configure(EntityTypeBuilder<Obrigacao> builder)
    {
        builder.ToTable("Obrigacoes");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Descricao)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(o => o.Valor)
            .HasPrecision(12, 2);

        builder.Property(o => o.DataVencimento)
            .HasColumnType("date");

        builder.Property(o => o.Paga)
            .IsRequired();

        builder.HasIndex(o => o.EmpresaId);
    }
}
