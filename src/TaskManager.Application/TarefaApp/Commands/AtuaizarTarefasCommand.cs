namespace TaskManager.Application.TarefaApp.Commands
{
    public sealed record AtuaizarTarefasCommand(Guid id, string nome, string titulo, string? descricao);
}
