namespace TestesFOILMinimalApi.Enums;

// Dimensões do teste Forma Mentis. Os nomes são devolvidos como chave no resultado (o frontend depende deles).
public enum DimensaoQuestao
{
    SentimentoResponsabilidade = 1,
    Autonomia = 2,
    Vontade = 3,
    EspiritoIniciativaResolucaoProblemas = 4,
    RelacaoFuncionalTime = 5,
}

public static class DimensaoQuestaoExtensions
{
    public static int AcertosPrevistos(this DimensaoQuestao dimensao) => dimensao switch
    {
        DimensaoQuestao.SentimentoResponsabilidade => 16,
        DimensaoQuestao.Autonomia => 13,
        DimensaoQuestao.Vontade => 12,
        DimensaoQuestao.EspiritoIniciativaResolucaoProblemas => 13,
        DimensaoQuestao.RelacaoFuncionalTime => 8,
        _ => 0
    };
}
