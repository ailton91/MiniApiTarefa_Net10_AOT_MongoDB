namespace TaskManager.Application.TarefaApp.Response;

public sealed record TarefaResponse(Guid Id, string Nome, string Titulo, DateTimeOffset DataCadastro, bool Concluida);
