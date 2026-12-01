using TaskManager.Application.Results;
using TaskManager.Application.TarefaApp.Commands;
using TaskManager.Application.TarefaApp.Response;

namespace TaskManager.Application.TarefaApp.Services
{
    public interface ITarefaAppService
    {
        Task<ResultsAPI<TarefaResponse>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
        Task<ResultsAPI<IEnumerable<TarefaResponse>>> ObterTodosAsync(CancellationToken cancellationToken);
        Task<ResultsAPI<TarefaResponse>> CriarTarefaAsync(CriarTarefaCommand criarTarefaCommand, CancellationToken cancellationToken);
        Task<ResultsAPI<TarefaResponse>> AtualizarAsync(Guid id, AtuaizarTarefasCommand atualizarTarefaCommand, CancellationToken cancellationToken);
        Task<ResultsAPI> DeletarTarefaAsync(Guid id, CancellationToken cancellationToken);
        Task<ResultsAPI> DeletarTodasTarefasAsync(CancellationToken cancellationToken);
    }
}
