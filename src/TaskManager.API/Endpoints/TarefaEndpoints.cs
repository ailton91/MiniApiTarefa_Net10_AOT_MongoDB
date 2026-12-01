using Microsoft.AspNetCore.Http.HttpResults;
using TaskManager.Application.Results;
using TaskManager.Application.TarefaApp.Commands;
using TaskManager.Application.TarefaApp.Response;
using TaskManager.Application.TarefaApp.Services;

namespace TaskManager.API.Endpoints
{
    public static class TarefaEndpoints
    {
        public static async Task<IEndpointRouteBuilder> MapTarefaEndpoint(this IEndpointRouteBuilder endpoints)
        {
            RouteGroupBuilder group = endpoints.MapGroup("api/tarefas").WithTags("Tarefas");

            group.MapGet("/", ObterTodosAsync).WithName("ObterTodasTarefasAsync");
            group.MapGet("/{id:guid}", ObterPorIdAsync).WithName("ObterTarefaPorIdAsync");
            group.MapPost("/", CriarTarefaAsync).WithName("CriarTarefaAsync");
            group.MapDelete("/{id:guid}", DeletarTarefaPorIdAsync).WithName("DeletarTarefaPorIdAsync");
            group.MapDelete("/", DeletarTodasTarefasPorIdAsync).WithName("DeletarTodasTarefasPorIdAsync");
            group.MapPut("/{id:guid}", AtuaizarTarefaPorIdAsync).WithName("AtuaizarTarefaPorIdAsync");

            return endpoints;
        }

        private static async Task<Results<Ok<IEnumerable<TarefaResponse>>, ProblemHttpResult>>
        ObterTodosAsync(ITarefaAppService tarefaAppService, CancellationToken cancellationToken)
        {
            ResultsAPI<IEnumerable<TarefaResponse>> resultado = await tarefaAppService.ObterTodosAsync(cancellationToken);

            return resultado.IsSuccess
                ? TypedResults.Ok(resultado.Value!)
                : TypedResults.Problem(detail: resultado.ErrorMessage, statusCode: StatusCodes.Status400BadRequest);
        }

        private static async Task<Results<Ok<TarefaResponse>, NotFound, ProblemHttpResult>>
        ObterPorIdAsync(Guid id, ITarefaAppService tarefaAppService, CancellationToken cancellationToken)
        {
            ResultsAPI<TarefaResponse> response = await tarefaAppService.ObterPorIdAsync(id, cancellationToken);

            if (response.IsNotFound)
                return TypedResults.NotFound();

            if (response.IsFailure)
                return TypedResults.Problem(detail: response.ErrorMessage, statusCode: StatusCodes.Status400BadRequest);

            return TypedResults.Ok(response.Value!);
        }

        private static async Task<Results<Created<TarefaResponse>, ProblemHttpResult>>
        CriarTarefaAsync(CriarTarefaCommand criarTarefaCommand, ITarefaAppService tarefaAppService, CancellationToken cancellationToken)
        {
            ResultsAPI<TarefaResponse> response = await tarefaAppService.CriarTarefaAsync(criarTarefaCommand, cancellationToken);
            
            if (response.IsFailure)
                return TypedResults.Problem(detail: response.ErrorMessage, statusCode: StatusCodes.Status400BadRequest);

            return TypedResults.Created($"/api/tarefas/{response.Value!.Id}", response.Value);
        }

        private static async Task<Results<Ok<TarefaResponse>, NotFound, ProblemHttpResult>>
        AtuaizarTarefaPorIdAsync(Guid id, AtuaizarTarefasCommand atuaizarTarefasCommand, ITarefaAppService tarefaAppService, CancellationToken cancellationToken)
        {
            ResultsAPI<TarefaResponse> response = await tarefaAppService.AtualizarAsync(id, atuaizarTarefasCommand, cancellationToken);

            if (response == null || response.IsNotFound)
                return TypedResults.NotFound();

            if (response.IsFailure)
                return TypedResults.Problem(detail: response.ErrorMessage, statusCode: StatusCodes.Status400BadRequest);

            return TypedResults.Ok(response.Value!);
        }

        private static async Task<Results<NoContent, ProblemHttpResult>>
        DeletarTarefaPorIdAsync(Guid id, ITarefaAppService tarefaAppService, CancellationToken cancellationToken)
        {
            ResultsAPI response = await tarefaAppService.DeletarTarefaAsync(id, cancellationToken);

            return TypedResults.NoContent();
        }

        private static async Task<Results<NoContent, ProblemHttpResult>>
        DeletarTodasTarefasPorIdAsync(ITarefaAppService tarefaAppService, CancellationToken cancellationToken)
        {
            ResultsAPI response = await tarefaAppService.DeletarTodasTarefasAsync(cancellationToken);

            return TypedResults.NoContent();
        }

    }
}
