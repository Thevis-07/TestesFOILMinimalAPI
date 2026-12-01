using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestesFOILMinimalApi.Models;

namespace TestesFOILMinimalApi.Configurations
{
    public class QuestionarioAncoraConfiguration : IEntityTypeConfiguration<QuestionarioAncoraModel>
    {
        public void Configure(EntityTypeBuilder<QuestionarioAncoraModel> b)
        {
            b.ToTable("questionarios_ancora");

            b.HasKey(q => q.Id);

            b.Property(q => q.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            b.Property(q => q.Hash)
                .HasColumnName("hash")
                .IsRequired()
                .HasMaxLength(20);

            b.Property(q => q.Nome)
                .HasColumnName("nome")
                .IsRequired()
                .HasMaxLength(100);

            b.Property(q => q.Email)
                .HasColumnName("email")
                .IsRequired()
                .HasMaxLength(100);

            b.Property(q => q.Idade)
                .HasColumnName("idade")
                .IsRequired();

            b.Property(q => q.Curso)
                .HasColumnName("curso")
                .IsRequired();

            b.Property(q => q.Semestre)
                .HasColumnName("semestre")
                .IsRequired();

            b.Property(q => q.DataFinalizado)
                .HasColumnName("data_finalizado")
                .HasColumnType("timestamp without time zone")
                .HasDefaultValueSql("now()")
                .IsRequired();
        }
    }
}
