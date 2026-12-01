namespace TestesFOILMinimalApi.Models;

// Forma Mentis: alternativa escolhida em cada questão (tabela legada "respostas").
public class QuestionarioRespostaModel
{
    public Guid Id { get; set; }

    public Guid QuestionarioId { get; set; }
    public QuestionarioModel Questionario { get; set; } = null!;

    public Guid QuestaoId { get; set; }
    public QuestaoModel Questao { get; set; } = null!;

    public Guid RespostaSelecionadaId { get; set; }
    public QuestaoAlternativaModel RespostaSelecionada { get; set; } = null!;
}
