using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using ProducerService.Domain.Interfaces;
using RabbitMQ.Client;

namespace ProducerService.Infrastructure.Services;

public class RabbitMQMessagePublisher : IMessagePublisher
{
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQMessagePublisher> _logger;
    private readonly AsyncRetryPolicy _retryPolicy;

    public RabbitMQMessagePublisher(IModel channel, ILogger<RabbitMQMessagePublisher> logger)
    {
        _channel = channel;
        _logger = logger;
        
        _retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    _logger.LogWarning("Tentativa {RetryCount} de publicação no RabbitMQ falhou. Aguardando {Delay}s. Erro: {Message}",
                        retryCount, timeSpan.TotalSeconds, exception.Message);
                });
    }

    public async Task PublishAsync(string queue, string correlationId, object message)
    {
        await _retryPolicy.ExecuteAsync(async () =>
        {
            System.Text.Json.JsonSerializerOptions options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            };
            
            byte[] body = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(message, options);
            IBasicProperties props = _channel.CreateBasicProperties();
            props.Persistent = true;
            props.Headers = new Dictionary<string, object> { ["X-CorrelationId"] = correlationId };

            _channel.BasicPublish(exchange: string.Empty, routingKey: queue, basicProperties: props, body: body);
            
            _logger.LogInformation("Mensagem publicada no RabbitMQ. Queue: {Queue}, CorrelationId: {CorrelationId}", queue, correlationId);
        });
    }
}

