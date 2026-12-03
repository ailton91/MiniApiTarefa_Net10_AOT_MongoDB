using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using TaskManager.API.Endpoints;
using TaskManager.API.Exceptions;
using TaskManager.API.Serialization;
using TaskManager.Application.TarefaApp.Mappers;
using TaskManager.Application.TarefaApp.Services;
using TaskManager.Domain.IRepositoriesMongoDB;
using TaskManager.Infra.DataMongoDB.ContextMongoDB;
using TaskManager.Infra.DataMongoDB.RepositoriesMongoDB;

// Deve ser a primeira configuração executada antes de qualquer uso do MongoDB
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
BsonSerializer.RegisterSerializer(new DateTimeOffsetSerializer(BsonType.DateTime));

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateSlimBuilder(args);

    // 1. Logs estruturados (Serilog)
    builder.Services.AddSerilog();
    builder.Logging.ClearProviders();
    builder.Logging.AddSerilog();

    // 2. Serialização JSON para Native AOT
    builder.Services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.TypeInfoResolverChain.Insert(0, ResultsAPIJsonSerializerContext.Default);
        options.SerializerOptions.TypeInfoResolverChain.Insert(0, TarefasJsonSerializerContext.Default);
    });

    // 3. Documentação OpenAPI
    builder.Services.AddOpenApi();

    // 4. Tratamento Global de Exceções
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    #region Conexão MongoDB Atlas

    // Faz o bind manual da seção (100% compatível com SlimBuilder / AOT)
    builder.Services.Configure<DatabaseMongoDBContext>(config =>
    {
        config.DatabaseName = builder.Configuration["ConnectionStringsMongoDB:DatabaseName"]
            ?? throw new InvalidOperationException("DatabaseName do Mongo não configurado.");
        config.ConnectionString = builder.Configuration["ConnectionStringsMongoDB:ConnectionString"]
            ?? throw new InvalidOperationException("ConnectionString do Mongo não configurado.");
    });

    // Registra o IMongoClient como Singleton (recomendado pela documentação oficial)
    builder.Services.AddSingleton<IMongoClient>(sp =>
    {
        var settings = sp.GetRequiredService<IOptions<DatabaseMongoDBContext>>().Value;
        return new MongoClient(settings.ConnectionString);
    });

    // Registra o IMongoDatabase pronto para ser injetado nos repositórios
    builder.Services.AddScoped<IMongoDatabase>(sp =>
    {
        var settings = sp.GetRequiredService<IOptions<DatabaseMongoDBContext>>().Value;
        var client = sp.GetRequiredService<IMongoClient>();
        return client.GetDatabase(settings.DatabaseName);
    });

    #endregion

    // 5. Injeção de Dependências (Application e Infra)
    builder.Services.AddScoped<ITarefaAppService, TarefaAppService>();
    builder.Services.AddScoped<ITarefasMongoDBRepository, TarefaMongoDBRepository>();
    builder.Services.AddSingleton<TarefaMapper>();

    var app = builder.Build();

    // Middleware de exceções sempre antes dos endpoints
    app.UseExceptionHandler();

    //if (app.Environment.IsDevelopment())
    //{
    //    app.MapOpenApi();
    //    app.MapScalarApiReference();
    //}
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("API .NET 10 e MongoDB Atlas - Ailton Xavier");
    });

    app.MapGet("/", () => Results.Redirect("/scalar/v1"))
   .ExcludeFromDescription();

    // Mapeamento dos endpoints
    app.MapTarefaEndpoint();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, $"Pode ser IP do MongoDB Atlas / Não foi encontrado DataBase ou Cluster / Injeção de Dependência não declarada / Vamos tentar entender =) ");
    Log.Fatal(ex, $"Falha crítica ao iniciar a aplicação. Vamos tentar entender. {ex.Message}");
}
finally
{
    Log.CloseAndFlush();
}