using System.Text.Json.Serialization;
using TaskManager.Application.TarefaApp.Commands;
using TaskManager.Application.TarefaApp.Queries;
using TaskManager.Application.TarefaApp.Response;

namespace TaskManager.API.Serialization
{
    [JsonSerializable(typeof(TarefaResponse))]
    [JsonSerializable(typeof(IEnumerable<TarefaResponse>))]
    //[JsonSerializable(typeof(ResultsAPI<TarefaResponse>))]
    [JsonSerializable(typeof(CriarTarefaCommand))]
    [JsonSerializable(typeof(AtuaizarTarefasCommand))]
    [JsonSerializable(typeof(ObterTarefaQuery))]
    public partial class TarefasJsonSerializerContext : JsonSerializerContext
    {
    }
}
