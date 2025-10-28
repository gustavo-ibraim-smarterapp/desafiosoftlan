using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProducerService.Application.Interfaces;
using ProducerService.Domain.Entities;
using ProducerService.Domain.Interfaces;
namespace ProducerService.Application.Services;

public class ConfirmationService : IConfirmationService
{
    private readonly IMessageConsumer _messageConsumer;
    private readonly ILogger<ConfirmationService> _logger;

    public ConfirmationService(IMessageConsumer messageConsumer, ILogger<ConfirmationService> logger)
    {
        _messageConsumer = messageConsumer;
        _logger = logger;
    }

    public async Task StartConsumingAsync()
    {
        _logger.LogInformation("ConfirmationService iniciado, aguardando confirmações...");

        await _messageConsumer.ConsumeConfirmationAsync(message =>
        {
            _logger.LogInformation("✓ Confirmação recebida: {Message}", message);
        });
    }
}

public class ProducerServiceApp : IProducerService
{
    private readonly HttpClient _httpClient;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<ProducerServiceApp> _logger;
    private readonly string _webApiBaseUrl;

    public ProducerServiceApp(IHttpClientFactory httpClientFactory, IMessagePublisher messagePublisher, IConfiguration configuration, ILogger<ProducerServiceApp> logger)
    {
        _httpClient = httpClientFactory.CreateClient();
        _messagePublisher = messagePublisher;
        _logger = logger;
        _webApiBaseUrl = configuration["WebAPI:BaseUrl"] ?? "http://localhost:5000";
    }

    public async Task PublishEstadosAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando processo de publicação de estados...");

        try
        {
            _logger.LogInformation("Consultando Web.API em {Url}", $"{_webApiBaseUrl}/api/Sync/estados");

            List<Estado> estados = await GetEstadosFromWebAPI();

            if (estados == null || estados.Count == 0)
            {
                _logger.LogWarning("Nenhum estado retornado da Web.API");
                return;
            }

            _logger.LogInformation("Recebidos {Count} estados da Web.API", estados.Count);

            string correlationId = Domain.ValueObjects.CorrelationId.New();
            string timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

            EstadoMessage mensagem = new()
            {
                CorrelationId = correlationId,
                Timestamp = timestamp,
                Source = "ProducerService",
                Estados = estados
            };

            _logger.LogInformation("Publicando {Count} estados com CorrelationId: {CorrelationId}", estados.Count, correlationId);

            await _messagePublisher.PublishAsync("estados_to_process", correlationId, mensagem);

            _logger.LogInformation("✓ Todos os estados foram publicados no RabbitMQ como JSON completo. Total: {Count}", estados.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao publicar estados no RabbitMQ");
            throw;
        }
    }

    private async Task<List<Estado>> GetEstadosFromWebAPI()
    {
        HttpResponseMessage response = await _httpClient.GetAsync($"{_webApiBaseUrl}/api/Sync/estados");
        response.EnsureSuccessStatusCode();

        string content = await response.Content.ReadAsStringAsync();
        
        System.Text.Json.JsonSerializerOptions options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        
        List<Estado> estados = System.Text.Json.JsonSerializer.Deserialize<List<Estado>>(content, options) ?? new();

        return estados ?? new();
    }
}






