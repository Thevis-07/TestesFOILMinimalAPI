namespace TestesFOILMinimalApi.Models;

// Âncoras de Carreira: valor dado a cada questão (tabela legada "respostas_ancora").
public class RespostaAncoraModel
{
    public Guid Id { get; set; }

    public Guid QuestionarioId { get; set; }
    public QuestionarioAncoraModel Questionario { get; set; } = null!;

    public Guid QuestaoId { get; set; }
    public QuestaoAncoraModel Questao { get; set; } = null!;

    public short ValorResposta { get; set; }
    public bool? QuestaoExtra { get; set; }
}
