using System.Text.Json.Serialization;

namespace TestesFOILMinimalApi.Dtos
{
    // Contratos do teste Âncoras de Carreira — mesmo JSON que o backend NestJS devolvia (o frontend depende deles,
    // inclusive das chaves em snake_case "questao_extra" e "questao_id").
    public class AncoraDto
    {
        // GET /questao-ancora
        public record QuestaoAncoraReadDto(Guid Id, string QuestaoAncora, int Numero);

        // POST /questionario-ancora
        public record QuestionarioAncoraCreateDto(
            string Nome,
            string Email,
            int Idade,
            int Curso,
            int Semestre,
            List<RespostaAncoraCreateDto> Respostas,
            string? Pdf
        );

        public record RespostaAncoraCreateDto(
            Guid Id,
            int ValorResposta,
            [property: JsonPropertyName("questao_extra")] bool? QuestaoExtra
        );

        public record QuestionarioAncoraReadDto(
            Guid Id,
            string Hash,
            string Nome,
            string Email,
            int Idade,
            int Curso,
            int Semestre,
            DateTime DataFinalizado
        );

        // GET /questionario-ancora/resultado/{hash}
        public record ResultadoAncoraReadDto(
            DateTime DataFinalizado,
            string Hash,
            string Nome,
            string Email,
            int Idade,
            int Curso,
            int Semestre,
            Dictionary<string, ResultadoDimensaoAncoraDto> Resultado
        );

        public record ResultadoDimensaoAncoraDto(int ValorTotal);

        // GET /questionario-ancora/gabarito/{hash}
        public record GabaritoAncoraReadDto(
            DateTime DataFinalizado,
            string Hash,
            string Nome,
            string Email,
            int Idade,
            int Curso,
            int Semestre,
            IEnumerable<GabaritoQuestaoAncoraDto> Gabarito
        );

        public record GabaritoQuestaoAncoraDto(
            string Questao,
            [property: JsonPropertyName("questao_id")] Guid QuestaoId,
            int Numero,
            IEnumerable<GabaritoRespostaAncoraDto> RespostaSelecionada
        );

        public record GabaritoRespostaAncoraDto(
            int ValorResposta,
            [property: JsonPropertyName("questao_extra")] bool? QuestaoExtra
        );
    }
}
