namespace TestesFOILMinimalApi.Models;

// Forma Mentis: questão com suas alternativas (tabela legada "questoes").
public class QuestaoModel
{
    public Guid Id { get; set; }
    public string Questao { get; set; } = string.Empty;
    public short Dimensao { get; set; }
    public short Numero { get; set; }

    public ICollection<QuestaoAlternativaModel> Alternativas { get; set; } = new List<QuestaoAlternativaModel>();
}
