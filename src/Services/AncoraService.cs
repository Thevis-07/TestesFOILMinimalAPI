using Microsoft.EntityFrameworkCore;
using TestesFOILMinimalApi.Abstractions;
using TestesFOILMinimalApi.Data;
using TestesFOILMinimalApi.Enums;
using TestesFOILMinimalApi.Helpers;
using TestesFOILMinimalApi.Models;
using static TestesFOILMinimalApi.Dtos.AncoraDto;

namespace TestesFOILMinimalApi.Services
{
    public class AncoraService(AppDbContext db, IEmailService email, ILogger<AncoraService> logger) : IAncoraService
    {
        public async Task<List<QuestaoAncoraReadDto>> ListarQuestoesAsync()
        {
            var questoes = await db.QuestoesAncora
                .AsNoTracking()
                .ToListAsync();

            // Ordem aleatória a cada carregamento, como no backend antigo.
            var embaralhadas = questoes.ToArray();
            Random.Shared.Shuffle(embaralhadas);

            return embaralhadas
                .Select(q => new QuestaoAncoraReadDto(q.Id, q.Questao, q.Numero))
                .ToList();
        }

        public async Task<QuestionarioAncoraReadDto> CadastrarAsync(QuestionarioAncoraCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email é obrigatório.");
            if (dto.Respostas is null || dto.Respostas.Count == 0)
                throw new ArgumentException("Respostas são obrigatórias.");

            var questionario = new QuestionarioAncoraModel
            {
                Id = Guid.NewGuid(),
                Hash = HashGenerator.Gerar(10),
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim(),
                Idade = (short)dto.Idade,
                Curso = (short)dto.Curso,
                Semestre = (short)dto.Semestre,
                DataFinalizado = DateTime.UtcNow,
                Respostas = dto.Respostas.Select(r => new RespostaAncoraModel
                {
                    Id = Guid.NewGuid(),
                    QuestaoId = r.Id,
                    ValorResposta = (short)r.ValorResposta,
                    QuestaoExtra = r.QuestaoExtra ?? false
                }).ToList()
            };

            db.QuestionariosAncora.Add(questionario);
            await db.SaveChangesAsync();

            // O e-mail com o resultado não segura a resposta (no backend antigo também era disparado sem aguardar).
            var resultado = await BuscarResultadoAsync(questionario.Hash);
            if (resultado is not null)
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await email.SendResultadoAncoraAsync(resultado);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Falha ao enviar o resultado da Âncora para {Email}", resultado.Email);
                    }
                });
            }

            return new QuestionarioAncoraReadDto(
                questionario.Id,
                questionario.Hash,
                questionario.Nome,
                questionario.Email,
                questionario.Idade,
                questionario.Curso,
                questionario.Semestre,
                ComoUtc(questionario.DataFinalizado));
        }

        public async Task<ResultadoAncoraReadDto?> BuscarResultadoAsync(string hash)
        {
            var questionario = await db.QuestionariosAncora
                .AsNoTracking()
                .FirstOrDefaultAsync(q => q.Hash == hash);

            if (questionario is null)
                return null;

            var totalPorDimensao = await db.RespostasAncora
                .AsNoTracking()
                .Where(r => r.QuestionarioId == questionario.Id)
                .GroupBy(r => r.Questao.Dimensao)
                .Select(g => new { Dimensao = g.Key, Total = g.Sum(r => (int)r.ValorResposta) })
                .ToDictionaryAsync(x => (int)x.Dimensao, x => x.Total);

            var resultado = Enum.GetValues<DimensaoAncora>()
                .ToDictionary(
                    d => d.ToString(),
                    d => new ResultadoDimensaoAncoraDto(totalPorDimensao.GetValueOrDefault((int)d)));

            return new ResultadoAncoraReadDto(
                ComoUtc(questionario.DataFinalizado),
                questionario.Hash,
                questionario.Nome,
                questionario.Email,
                questionario.Idade,
                questionario.Curso,
                questionario.Semestre,
                resultado);
        }

        public async Task<GabaritoAncoraReadDto?> BuscarGabaritoAsync(string hash)
        {
            var questionario = await db.QuestionariosAncora
                .AsNoTracking()
                .Include(q => q.Respostas)
                .FirstOrDefaultAsync(q => q.Hash == hash);

            if (questionario is null)
                return null;

            var questoes = await db.QuestoesAncora
                .AsNoTracking()
                .OrderBy(q => q.Numero)
                .ToListAsync();

            var respostaPorQuestao = questionario.Respostas
                .GroupBy(r => r.QuestaoId)
                .ToDictionary(g => g.Key, g => g.First());

            var gabarito = questoes.Select(q =>
            {
                var selecionada = respostaPorQuestao.TryGetValue(q.Id, out var r)
                    ? new List<GabaritoRespostaAncoraDto> { new(r.ValorResposta, r.QuestaoExtra) }
                    : new List<GabaritoRespostaAncoraDto>();

                return new GabaritoQuestaoAncoraDto(q.Questao, q.Id, q.Numero, selecionada);
            }).ToList();

            return new GabaritoAncoraReadDto(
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
