using TestesFOILMinimalApi.Abstractions;
using static TestesFOILMinimalApi.Dtos.AncoraDto;

namespace TestesFOILMinimalApi.Endpoints
{
    // Rotas do teste Âncoras de Carreira (mesmos caminhos do backend NestJS, usados pelo frontend).
    public static class AncoraEndpoints
    {
        public static void MapAncoraEndpoints(this WebApplication app)
        {
            app.MapGet("/questao-ancora", async (IAncoraService service) =>
            {
                try
                {
                    var questoes = await service.ListarQuestoesAsync();
                    return Results.Ok(questoes);
                }
                catch (Exception ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: 500,
                        title: "Erro interno no servidor"
                    );
                }
            });

            app.MapPost("/questionario-ancora", async (IAncoraService service, QuestionarioAncoraCreateDto input) =>
            {
                try
                {
                    var questionario = await service.CadastrarAsync(input);
                    return Results.Created($"/questionario-ancora/resultado/{questionario.Hash}", questionario);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
                catch (Exception ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: 500,
                        title: "Erro interno no servidor"
                    );
                }
            });

            app.MapGet("/questionario-ancora/resultado/{hash}", async (IAncoraService service, string hash) =>
            {
                try
                {
                    var resultado = await service.BuscarResultadoAsync(hash);
                    return resultado is null
                        ? Results.NotFound(new { erro = "Sem Registro" })
                        : Results.Ok(resultado);
                }
                catch (Exception ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: 500,
                        title: "Erro interno no servidor"
                    );
                }
            });

            app.MapGet("/questionario-ancora/gabarito/{hash}", async (IAncoraService service, string hash) =>
            {
                try
                {
                    var gabarito = await service.BuscarGabaritoAsync(hash);
                    return gabarito is null
                        ? Results.NotFound(new { erro = "Sem Registro" })
                        : Results.Ok(gabarito);
                }
                catch (Exception ex)
                {
                    return Results.Problem(
                        detail: ex.Message,
                        statusCode: 500,
                        title: "Erro interno no servidor"
                    );
                }
            });
        }
    }
}
