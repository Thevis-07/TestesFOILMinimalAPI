using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestesFOILMinimalApi.Models;

namespace TestesFOILMinimalApi.Configurations
{
    public class QuestionarioRespostaConfiguration : IEntityTypeConfiguration<QuestionarioRespostaModel>
    {
        public void Configure(EntityTypeBuilder<QuestionarioRespostaModel> b)
        {
            b.ToTable("respostas");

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

            b.Property(r => r.RespostaSelecionadaId)
                .HasColumnName("resposta_selecionada")
                .IsRequired();

            b.HasOne(r => r.Questionario)
                .WithMany(q => q.Respostas)
                .HasForeignKey(r => r.QuestionarioId)
                .HasConstraintName("FK_respostas_questionarios")
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(r => r.Questao)
                .WithMany()
                .HasForeignKey(r => r.QuestaoId)
                .HasConstraintName("FK_respostas_questoes")
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(r => r.RespostaSelecionada)
                .WithMany()
                .HasForeignKey(r => r.RespostaSelecionadaId)
                .HasConstraintName("FK_respostas_perguntas")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
