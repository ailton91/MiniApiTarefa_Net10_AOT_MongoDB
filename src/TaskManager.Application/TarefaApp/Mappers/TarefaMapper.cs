using Riok.Mapperly.Abstractions;
using TaskManager.Application.TarefaApp.Commands;
using TaskManager.Application.TarefaApp.Response;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.TarefaApp.Mappers;

[Mapper]
public partial class TarefaMapper
{
    public Tarefa CriarToEntity(CriarTarefaCommand command)
        => new(command.nome, command.titulo, command.descricao ?? string.Empty);

    public Tarefa AtualizarToEntity(AtuaizarTarefasCommand command)
        => new(command.nome, command.titulo, command.descricao ?? string.Empty);

    public TarefaResponse ToResponse(Tarefa entity)
        => new(entity.Id, entity.Nome, entity.Titulo, entity.DataCadastro, entity.Concluida);

    public partial IEnumerable<TarefaResponse> ToResponse(IEnumerable<Tarefa> entities);
}