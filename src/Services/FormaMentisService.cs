using Microsoft.EntityFrameworkCore;
using TestesFOILMinimalApi.Abstractions;
using TestesFOILMinimalApi.Data;
using TestesFOILMinimalApi.Enums;
using TestesFOILMinimalApi.Helpers;
using TestesFOILMinimalApi.Models;
using static TestesFOILMinimalApi.Dtos.FormaMentisDto;

namespace TestesFOILMinimalApi.Services
{
    public class FormaMentisService(AppDbContext db) : IFormaMentisService
    {
        public async Task<List<QuestaoReadDto>> ListarQuestoesAsync()
        {
            var questoes = await db.Questoes
                .AsNoTracking()
                .Include(q => q.Alternativas)
                .ToListAsync();

            // Questões e alternativas em ordem aleatória a cada carregamento, como no backend antigo.
            var embaralhadas = questoes.ToArray();
            Random.Shared.Shuffle(embaralhadas);

            return embaralhadas
                .Select(q =>
                {
                    var alternativas = q.Alternativas.ToArray();
                    Random.Shared.Shuffle(alternativas);
                    return new QuestaoReadDto(
                        q.Id,
                        q.Questao,
                        alternativas.Select(a => new AlternativaReadDto(a.Id, a.Pergunta)).ToList());
                })
                .ToList();
        }

        public async Task<QuestionarioReadDto> CadastrarAsync(QuestionarioCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email é obrigatório.");
            if (dto.Respostas is null || dto.Respostas.Count == 0)
                throw new ArgumentException("Respostas são obrigatórias.");

            var questionario = new QuestionarioModel
            {
                Id = Guid.NewGuid(),
                Hash = HashGenerator.Gerar(20),
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim(),
                Idade = (short)dto.Idade,
                Curso = (short)dto.Curso,
                Semestre = (short)dto.Semestre,
                DataFinalizado = DateTime.UtcNow,
                Respostas = dto.Respostas.Select(r => new QuestionarioRespostaModel
                {
                    Id = Guid.NewGuid(),
                    QuestaoId = r.QuestaoId,
                    RespostaSelecionadaId = r.RespostaSelecionadaId
                }).ToList()
            };

            db.Questionarios.Add(questionario);
            await db.SaveChangesAsync();

            return new QuestionarioReadDto(
                questionario.Id,
                questionario.Hash,
                questionario.Nome,
                questionario.Email,
                questionario.Idade,
                questionario.Curso,
                questionario.Semestre,
                ComoUtc(questionario.DataFinalizado));
        }

        public async Task<ResultadoReadDto?> BuscarResultadoAsync(string hash)
        {
            var questionario = await db.Questionarios
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.Hash == hash);

            if (questionario is null)
                return null;

            // Acerto = alternativa escolhida é a correta da própria questão.
            var acertosPorDimensao = await db.QuestionarioRespostas
                .AsNoTracking()
                .Where(r => r.QuestionarioId == questionario.Id
                            && r.RespostaSelecionada.RespostaCorreta
                            && r.RespostaSelecionada.QuestaoId == r.QuestaoId)
                .GroupBy(r => r.Questao.Dimensao)
                .Select(g => new { Dimensao = g.Key, Acertos = g.Count() })
                .ToDictionaryAsync(x => (int)x.Dimensao, x => x.Acertos);

            var resultado = Enum.GetValues<DimensaoQuestao>()
                .ToDictionary(
                    d => d.ToString(),
                    d => new ResultadoDimensaoDto(
                        acertosPorDimensao.GetValueOrDefault((int)d),
                        d.AcertosPrevistos()));

            return new ResultadoReadDto(
                ComoUtc(questionario.DataFinalizado),
                questionario.Hash,
                questionario.Nome,
                questionario.Email,
                questionario.Idade,
                questionario.Curso,
                questionario.Semestre,
                resultado);
        }

        public async Task<GabaritoReadDto?> BuscarGabaritoAsync(string hash)
        {
            var questionario = await db.Questionarios
                .AsNoTracking()
                .Include(q => q.Respostas)
                .FirstOrDefaultAsync(q => q.Hash == hash);

            if (questionario is null)
                return null;

            var questoes = await db.Questoes
                .AsNoTracking()
                .Include(q => q.Alternativas)
                .OrderBy(q => q.Numero)
                .ToListAsync();

            var respostaPorQuestao = questionario.Respostas
                .GroupBy(r => r.QuestaoId)
                .ToDictionary(g => g.Key, g => g.First().RespostaSelecionadaId);

            var gabarito = questoes.Select(q =>
            {
                respostaPorQuestao.TryGetValue(q.Id, out var selecionada);
                return new GabaritoQuestaoDto(
                    q.Questao,
                    ((DimensaoQuestao)q.Dimensao).ToString(),
                    q.Numero,
                    q.Alternativas
                        .OrderBy(a => a.Ordem)
                        .Select(a => new GabaritoAlternativaDto(
                            a.Pergunta,
                            a.Ordem,
                            a.Id == selecionada,
                            a.RespostaCorreta))
                        .ToList());
            }).ToList();

            return new GabaritoReadDto(
                ComoUtc(questionario.DataFinalizado),
                questionario.Hash,
                questionario.Nome,
                questionario.Email,
                questionario.Idade,
                questionario.Curso,
                questionario.Semestre,
                gabarito);
        }

        // A coluna é "timestamp without time zone" gravada em UTC; devolve com "Z" como o backend antigo.
        private static DateTime ComoUtc(DateTime data) => DateTime.SpecifyKind(data, DateTimeKind.Utc);
    }
}
