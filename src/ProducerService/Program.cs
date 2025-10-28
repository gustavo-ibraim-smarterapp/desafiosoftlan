using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProducerService.Application.Interfaces;
using ProducerService.Infrastructure;
using Serilog;
using Serilog.Sinks.Elasticsearch;

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Service", "ProducerService")
    .WriteTo.Console()
    .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(builder.Configuration["Elasticsearch:Uri"] ?? "http://localhost:9200"))
    {
        IndexFormat = "desafiobackend-producer-logs",
        AutoRegisterTemplate = true,
        AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv8,
        TypeName = null,
        BatchAction = ElasticOpType.Create,
        FailureCallback = failure => Console.WriteLine($"Elasticsearch error: {failure?.RenderMessage()}"),
        EmitEventFailure = EmitEventFailureHandling.WriteToSelfLog | EmitEventFailureHandling.WriteToFailureSink | EmitEventFailureHandling.RaiseCallback,
        Period = TimeSpan.FromSeconds(10),
        InlineFields = true
    })
    .CreateLogger();

builder.Services.AddSerilog();


builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddHostedService<ProducerWorker>();

var app = builder.Build();

try
{
    Log.Information("ProducerService iniciando...");
    Log.Information("RabbitMQ HostName: {HostName}", builder.Configuration["RabbitMQ:HostName"]);
    Log.Information("RabbitMQ Port: {Port}", builder.Configuration["RabbitMQ:Port"]);
    Log.Information("WebAPI BaseUrl: {BaseUrl}", builder.Configuration["WebAPI:BaseUrl"]);
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "ProducerService terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public class ProducerWorker : BackgroundService
{
    private readonly IConfirmationService _confirmationService;
    private readonly IProducerService _producerService;

    public ProducerWorker(IConfirmationService confirmationService, IProducerService producerService)
    {
        _confirmationService = confirmationService;
        _producerService = producerService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Log.Information("ProducerWorker iniciado");

        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

        _ = Task.Run(() => _confirmationService.StartConsumingAsync(), stoppingToken);

        try
        {
            Log.Information("Executando publicação inicial de estados...");
            await _producerService.PublishEstadosAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Erro durante a publicação inicial de estados");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }
}