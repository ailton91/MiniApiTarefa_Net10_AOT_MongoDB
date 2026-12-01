using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace TaskManager.API.Serialization
{
    [JsonSerializable(typeof(ProblemDetails))]
    public partial class ResultsAPIJsonSerializerContext : JsonSerializerContext
    {
    }
}
