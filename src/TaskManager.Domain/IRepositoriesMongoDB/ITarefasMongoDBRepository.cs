using TaskManager.Domain.Entities;

namespace TaskManager.Domain.IRepositoriesMongoDB
{
    public interface ITarefasMongoDBRepository
    {
        Task<Tarefa> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IEnumerable<Tarefa>> ObterTodosAsync(CancellationToken cancellationToken);
        Task<Tarefa> CriarTarefaAsync(Tarefa tarefa, CancellationToken cancellationToken);
        Task<Tarefa> AtualizarAsync(Guid id, Tarefa tarefa, CancellationToken cancellationToken);
        Task RemoverAsync(Guid id, CancellationToken cancellationToken);
    }
}
