namespace TaskManager.Application.TarefaApp.Commands
{
    public sealed record CriarTarefaCommand(string nome, string titulo, string? descricao);
}
