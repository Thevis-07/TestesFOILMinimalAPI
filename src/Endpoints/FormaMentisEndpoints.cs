using TestesFOILMinimalApi.Abstractions;
using static TestesFOILMinimalApi.Dtos.FormaMentisDto;

namespace TestesFOILMinimalApi.Endpoints
{
    // Rotas do teste Forma Mentis (mesmos caminhos do backend NestJS, usados pelo frontend).
    public static class FormaMentisEndpoints
    {
        public static void MapFormaMentisEndpoints(this WebApplication app)
        {
            app.MapGet("/questoes", async (IFormaMentisService service) =>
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

            app.MapPost("/questionario", async (IFormaMentisService service, QuestionarioCreateDto input) =>
            {
                try
                {
                    var questionario = await service.CadastrarAsync(input);
                    return Results.Created($"/questionario/resultado/{questionario.Hash}", questionario);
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

            app.MapGet("/questionario/resultado/{hash}", async (IFormaMentisService service, string hash) =>
            {
                try
                {
                    var resultado = await service.BuscarResultadoAsync(hash);
                    return resultado is null
                        ? Results.NotFound(new { erro = "Sem registro" })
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

            app.MapGet("/questionario/gabarito/{hash}", async (IFormaMentisService service, string hash) =>
            {
                try
                {
                    var gabarito = await service.BuscarGabaritoAsync(hash);
                    return gabarito is null
                        ? Results.NotFound(new { erro = "Sem registro" })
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
