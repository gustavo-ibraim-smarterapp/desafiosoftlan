using ConsumerService.Application.Interfaces;
using ConsumerService.Domain.Entities;
using ConsumerService.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Serilog;
using Serilog.Sinks.Elasticsearch;

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Service", "ConsumerService")
    .WriteTo.Console()
    .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(builder.Configuration["Elasticsearch:Uri"] ?? "http://localhost:9200"))
    {
        IndexFormat = "desafiobackend-consumer-logs",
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

builder.Services.AddHostedService<ConsumerWorker>();

var app = builder.Build();

try
{
    Log.Information("ConsumerService iniciando...");
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "ConsumerService terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public class ConsumerWorker : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly IEstadosProcessor _estadosProcessor;
    private readonly ILogger<ConsumerWorker> _logger;

    public ConsumerWorker(IConnection connection, IModel channel, IEstadosProcessor estadosProcessor, ILogger<ConsumerWorker> logger)
    {
        _connection = connection;
        _channel = channel;
        _estadosProcessor = estadosProcessor;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ConsumerWorker iniciado, aguardando mensagens...");

        EventingBasicConsumer consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (model, ea) =>
        {
            try
            {
                byte[] body = ea.Body.ToArray();
                string bodyText = System.Text.Encoding.UTF8.GetString(body);

                _logger.LogInformation("Mensagem recebida. Tamanho: {Size} bytes. Preview: {Preview}",
                    body.Length, bodyText.Substring(0, Math.Min(200, bodyText.Length)));

                System.Text.Json.JsonSerializerOptions options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                EstadosMessage message = System.Text.Json.JsonSerializer.Deserialize<EstadosMessage>(body, options);

                if (message != null)
                {
                    string correlationId = null;

                    if (ea.BasicProperties.Headers?.ContainsKey("X-CorrelationId") == true)
                    {
                        object correlationIdHeader = ea.BasicProperties.Headers["X-CorrelationId"];

                        _logger.LogInformation("CorrelationId Header Type: {Type}, Value: {Value}",
                            correlationIdHeader?.GetType().Name, correlationIdHeader);

                        if (correlationIdHeader is byte[] bytes)
                        {
                            correlationId = System.Text.Encoding.UTF8.GetString(bytes);
                            _logger.LogInformation("CorrelationId from byte[]: {CorrelationId}", correlationId);
                        }
                        else
                        {
                            correlationId = correlationIdHeader?.ToString();
                            _logger.LogInformation("CorrelationId from string: {CorrelationId}", correlationId);
                        }
                    }

                    message.CorrelationId = correlationId ?? message.CorrelationId ?? Guid.NewGuid().ToString();

                    _logger.LogInformation("Processando mensagem. CorrelationId: {CorrelationId}, Estados Count: {Count}",
                        message.CorrelationId, message.Estados?.Count ?? 0);

                    await _estadosProcessor.ProcessEstadosAsync(message);
                }
                else
                {
                    _logger.LogError("Falha ao deserializar mensagem");
                }

                _channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar mensagem");
                _channel.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        _channel.BasicConsume(queue: "estados_to_process", autoAck: false, consumer: consumer);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }
}