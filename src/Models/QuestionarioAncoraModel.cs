namespace TestesFOILMinimalApi.Models;

// Âncoras de Carreira: questionário respondido (tabela legada "questionarios_ancora").
public class QuestionarioAncoraModel
{
    public Guid Id { get; set; }
    public string Hash { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public short Idade { get; set; }
    public short Curso { get; set; }
    public short Semestre { get; set; }
    public DateTime DataFinalizado { get; set; }

    public ICollection<RespostaAncoraModel> Respostas { get; set; } = new List<RespostaAncoraModel>();
}
