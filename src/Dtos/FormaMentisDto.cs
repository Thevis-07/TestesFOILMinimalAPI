namespace TestesFOILMinimalApi.Dtos
{
    // Contratos do teste Forma Mentis — mesmo JSON que o backend NestJS devolvia (o frontend depende deles).
    public class FormaMentisDto
    {
        // GET /questoes
        public record QuestaoReadDto(Guid Id, string Questao, IEnumerable<AlternativaReadDto> Perguntas);
        public record AlternativaReadDto(Guid Id, string Pergunta);

        // POST /questionario
        public record QuestionarioCreateDto(
            string Nome,
            string Email,
            int Idade,
            int Curso,
            int Semestre,
            List<RespostaCreateDto> Respostas,
            string? Pdf
        );

        public record RespostaCreateDto(Guid QuestaoId, Guid RespostaSelecionadaId);

        public record QuestionarioReadDto(
            Guid Id,
            string Hash,
            string Nome,
            string Email,
            int Idade,
            int Curso,
            int Semestre,
            DateTime DataFinalizado
        );

        // GET /questionario/resultado/{hash}
        public record ResultadoReadDto(
            DateTime DataFinalizado,
            string Hash,
            string Nome,
            string Email,
            int Idade,
            int Curso,
            int Semestre,
            Dictionary<string, ResultadoDimensaoDto> Resultado
        );

        public record ResultadoDimensaoDto(int Acertos, int AcertosPrevistos);

        // GET /questionario/gabarito/{hash}
        public record GabaritoReadDto(
            DateTime DataFinalizado,
            string Hash,
            string Nome,
            string Email,
            int Idade,
            int Curso,
            int Semestre,
            IEnumerable<GabaritoQuestaoDto> Gabarito
        );

        public record GabaritoQuestaoDto(string Questao, string Dimensao, int Numero, IEnumerable<GabaritoAlternativaDto> Perguntas);

        public record GabaritoAlternativaDto(string Pergunta, string Ordem, bool RespostaSelecionada, bool RespostaCorreta);
    }
}
