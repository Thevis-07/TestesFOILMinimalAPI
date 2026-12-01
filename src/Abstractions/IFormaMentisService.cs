using static TestesFOILMinimalApi.Dtos.FormaMentisDto;

namespace TestesFOILMinimalApi.Abstractions
{
    public interface IFormaMentisService
    {
        Task<List<QuestaoReadDto>> ListarQuestoesAsync();
        Task<QuestionarioReadDto> CadastrarAsync(QuestionarioCreateDto dto);
        Task<ResultadoReadDto?> BuscarResultadoAsync(string hash);
        Task<GabaritoReadDto?> BuscarGabaritoAsync(string hash);
    }
}
