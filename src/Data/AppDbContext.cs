using Microsoft.EntityFrameworkCore;
using TestesFOILMinimalApi.Models;

namespace TestesFOILMinimalApi.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PerguntaModel> Perguntas => Set<PerguntaModel>();
    public DbSet<CategoriaPerguntaModel> Categorias => Set<CategoriaPerguntaModel>();
    public DbSet<RespostaModel> Respostas => Set<RespostaModel>();
    public DbSet<ResultadoModel> Resultados => Set<ResultadoModel>();
    public DbSet<AlunoModel> Alunos => Set<AlunoModel>();

    // Forma Mentis
    public DbSet<QuestaoModel> Questoes => Set<QuestaoModel>();
    public DbSet<QuestaoAlternativaModel> QuestaoAlternativas => Set<QuestaoAlternativaModel>();
    public DbSet<QuestionarioModel> Questionarios => Set<QuestionarioModel>();
    public DbSet<QuestionarioRespostaModel> QuestionarioRespostas => Set<QuestionarioRespostaModel>();

    // Âncoras de Carreira
    public DbSet<QuestaoAncoraModel> QuestoesAncora => Set<QuestaoAncoraModel>();
    public DbSet<QuestionarioAncoraModel> QuestionariosAncora => Set<QuestionarioAncoraModel>();
    public DbSet<RespostaAncoraModel> RespostasAncora => Set<RespostaAncoraModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
