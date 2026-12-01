using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestesFOILMinimalApi.Migrations
{
    /// <inheritdoc />
    public partial class AdicionadoFormaMentisAncora : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tabelas dos testes Forma Mentis e Âncoras de Carreira, herdadas do backend NestJS.
            // Em bancos que já vieram do NestJS elas existem com dados: por isso tudo é IF NOT EXISTS,
            // e esta migration só cria o que faltar (num banco novo, cria tudo).
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS questoes (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    questao character varying(300) NOT NULL,
    dimensao smallint NOT NULL,
    numero smallint NOT NULL,
    CONSTRAINT ""PK_questoes"" PRIMARY KEY (id)
);

CREATE TABLE IF NOT EXISTS perguntas (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    pergunta character varying(400) NOT NULL,
    resposta_correta boolean NOT NULL,
    questao_id uuid NOT NULL,
    ordem character(1) NOT NULL,
    CONSTRAINT ""PK_perguntas"" PRIMARY KEY (id),
    CONSTRAINT ""FK_perguntas_questoes"" FOREIGN KEY (questao_id) REFERENCES questoes (id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS questionarios (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    hash character varying(20) NOT NULL,
    nome character varying(100) NOT NULL,
    email character varying(100) NOT NULL,
    idade smallint NOT NULL,
    curso smallint NOT NULL,
    semestre smallint NOT NULL,
    data_finalizado timestamp without time zone NOT NULL DEFAULT now(),
    CONSTRAINT ""PK_questionarios"" PRIMARY KEY (id)
);

CREATE TABLE IF NOT EXISTS respostas (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    questao_id uuid NOT NULL,
    resposta_selecionada uuid NOT NULL,
    questionario_id uuid NOT NULL,
    CONSTRAINT ""PK_respostas"" PRIMARY KEY (id),
    CONSTRAINT ""FK_respostas_perguntas"" FOREIGN KEY (resposta_selecionada) REFERENCES perguntas (id) ON DELETE CASCADE,
    CONSTRAINT ""FK_respostas_questionarios"" FOREIGN KEY (questionario_id) REFERENCES questionarios (id) ON DELETE CASCADE,
    CONSTRAINT ""FK_respostas_questoes"" FOREIGN KEY (questao_id) REFERENCES questoes (id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS questoes_ancora (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    questao character varying(200) NOT NULL,
    dimensao smallint NOT NULL,
    numero smallint NOT NULL,
    CONSTRAINT ""PK_questoes_ancora"" PRIMARY KEY (id)
);

CREATE TABLE IF NOT EXISTS questionarios_ancora (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    hash character varying(20) NOT NULL,
    nome character varying(100) NOT NULL,
    idade smallint NOT NULL,
    email character varying(100) NOT NULL,
    curso smallint NOT NULL,
    semestre smallint NOT NULL,
    data_finalizado timestamp without time zone NOT NULL DEFAULT now(),
    CONSTRAINT ""PK_questionarios_ancora"" PRIMARY KEY (id)
);

CREATE TABLE IF NOT EXISTS respostas_ancora (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    questao_id uuid NOT NULL,
    questao_extra boolean DEFAULT false,
    resposta_selecionada smallint NOT NULL,
    questionario_id uuid NOT NULL,
    CONSTRAINT ""PK_respostas_ancora"" PRIMARY KEY (id),
    CONSTRAINT ""FK_respostas_questionario"" FOREIGN KEY (questionario_id) REFERENCES questionarios_ancora (id) ON DELETE CASCADE,
    CONSTRAINT ""FK_respostas_questoes_ancora"" FOREIGN KEY (questao_id) REFERENCES questoes_ancora (id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS ""IX_perguntas_questao_id"" ON perguntas (questao_id);
CREATE INDEX IF NOT EXISTS ""IX_respostas_questao_id"" ON respostas (questao_id);
CREATE INDEX IF NOT EXISTS ""IX_respostas_questionario_id"" ON respostas (questionario_id);
CREATE INDEX IF NOT EXISTS ""IX_respostas_resposta_selecionada"" ON respostas (resposta_selecionada);
CREATE INDEX IF NOT EXISTS ""IX_respostas_ancora_questao_id"" ON respostas_ancora (questao_id);
CREATE INDEX IF NOT EXISTS ""IX_respostas_ancora_questionario_id"" ON respostas_ancora (questionario_id);
CREATE INDEX IF NOT EXISTS ""IX_questionarios_hash"" ON questionarios (hash);
CREATE INDEX IF NOT EXISTS ""IX_questionarios_ancora_hash"" ON questionarios_ancora (hash);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "respostas");

            migrationBuilder.DropTable(
                name: "respostas_ancora");

            migrationBuilder.DropTable(
                name: "perguntas");

            migrationBuilder.DropTable(
                name: "questionarios");

            migrationBuilder.DropTable(
                name: "questionarios_ancora");

            migrationBuilder.DropTable(
                name: "questoes_ancora");

            migrationBuilder.DropTable(
                name: "questoes");
        }
    }
}
