using static TestesFOILMinimalApi.Dtos.AncoraDto;

namespace TestesFOILMinimalApi.Abstractions
{
    public interface IAncoraService
    {
        Task<List<QuestaoAncoraReadDto>> ListarQuestoesAsync();
        Task<QuestionarioAncoraReadDto> CadastrarAsync(QuestionarioAncoraCreateDto dto);
        Task<ResultadoAncoraReadDto?> BuscarResultadoAsync(string hash);
        Task<GabaritoAncoraReadDto?> BuscarGabaritoAsync(string hash);
    }
}
