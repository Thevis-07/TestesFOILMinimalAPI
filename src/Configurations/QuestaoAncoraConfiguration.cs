using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestesFOILMinimalApi.Models;

namespace TestesFOILMinimalApi.Configurations
{
    public class QuestaoAncoraConfiguration : IEntityTypeConfiguration<QuestaoAncoraModel>
    {
        public void Configure(EntityTypeBuilder<QuestaoAncoraModel> b)
        {
            b.ToTable("questoes_ancora");

            b.HasKey(q => q.Id);

            b.Property(q => q.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            b.Property(q => q.Questao)
                .HasColumnName("questao")
                .IsRequired()
                .HasMaxLength(200);

            b.Property(q => q.Dimensao)
                .HasColumnName("dimensao")
                .IsRequired();

            b.Property(q => q.Numero)
                .HasColumnName("numero")
                .IsRequired();
        }
    }
}
