using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestesFOILMinimalApi.Models;

namespace TestesFOILMinimalApi.Configurations
{
    public class QuestaoAlternativaConfiguration : IEntityTypeConfiguration<QuestaoAlternativaModel>
    {
        public void Configure(EntityTypeBuilder<QuestaoAlternativaModel> b)
        {
            b.ToTable("perguntas");

            b.HasKey(a => a.Id);

            b.Property(a => a.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            b.Property(a => a.Pergunta)
                .HasColumnName("pergunta")
                .IsRequired()
                .HasMaxLength(400);

            b.Property(a => a.RespostaCorreta)
                .HasColumnName("resposta_correta")
                .IsRequired();

            b.Property(a => a.Ordem)
                .HasColumnName("ordem")
                .IsRequired()
                .HasColumnType("character(1)");

            b.Property(a => a.QuestaoId)
                .HasColumnName("questao_id")
                .IsRequired();

            b.HasOne(a => a.Questao)
                .WithMany(q => q.Alternativas)
                .HasForeignKey(a => a.QuestaoId)
                .HasConstraintName("FK_perguntas_questoes")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
