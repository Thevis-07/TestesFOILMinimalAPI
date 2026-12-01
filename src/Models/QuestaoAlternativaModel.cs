namespace TestesFOILMinimalApi.Models;

// Forma Mentis: alternativa de uma questão (tabela legada "perguntas").
public class QuestaoAlternativaModel
{
    public Guid Id { get; set; }
    public string Pergunta { get; set; } = string.Empty;
    public bool RespostaCorreta { get; set; }
    public string Ordem { get; set; } = string.Empty;

    public Guid QuestaoId { get; set; }
    public QuestaoModel Questao { get; set; } = null!;
}
