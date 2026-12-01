using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestesFOILMinimalApi.Models;

namespace TestesFOILMinimalApi.Configurations
{
    public class QuestaoConfiguration : IEntityTypeConfiguration<QuestaoModel>
    {
        public void Configure(EntityTypeBuilder<QuestaoModel> b)
        {
            b.ToTable("questoes");

            b.HasKey(q => q.Id);

            b.Property(q => q.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            b.Property(q => q.Questao)
                .HasColumnName("questao")
                .IsRequired()
                .HasMaxLength(300);

            b.Property(q => q.Dimensao)
                .HasColumnName("dimensao")
                .IsRequired();

            b.Property(q => q.Numero)
                .HasColumnName("numero")
                .IsRequired();
        }
    }
}
