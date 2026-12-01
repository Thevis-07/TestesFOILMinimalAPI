namespace TestesFOILMinimalApi.Models;

// Âncoras de Carreira: questão (tabela legada "questoes_ancora").
public class QuestaoAncoraModel
{
    public Guid Id { get; set; }
    public string Questao { get; set; } = string.Empty;
    public short Dimensao { get; set; }
    public short Numero { get; set; }
}
