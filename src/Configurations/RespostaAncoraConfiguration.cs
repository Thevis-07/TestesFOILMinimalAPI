using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestesFOILMinimalApi.Models;

namespace TestesFOILMinimalApi.Configurations
{
    public class RespostaAncoraConfiguration : IEntityTypeConfiguration<RespostaAncoraModel>
    {
        public void Configure(EntityTypeBuilder<RespostaAncoraModel> b)
        {
            b.ToTable("respostas_ancora");

            b.HasKey(r => r.Id);

            b.Property(r => r.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            b.Property(r => r.QuestionarioId)
                .HasColumnName("questionario_id")
                .IsRequired();

            b.Property(r => r.QuestaoId)
                .HasColumnName("questao_id")
                .IsRequired();

            b.Property(r => r.ValorResposta)
                .HasColumnName("resposta_selecionada")
                .IsRequired();

            b.Property(r => r.QuestaoExtra)
                .HasColumnName("questao_extra")
                .HasDefaultValue(false);

            b.HasOne(r => r.Questionario)
                .WithMany(q => q.Respostas)
                .HasForeignKey(r => r.QuestionarioId)
                .HasConstraintName("FK_respostas_questionario")
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(r => r.Questao)
                .WithMany()
                .HasForeignKey(r => r.QuestaoId)
                .HasConstraintName("FK_respostas_questoes_ancora")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
