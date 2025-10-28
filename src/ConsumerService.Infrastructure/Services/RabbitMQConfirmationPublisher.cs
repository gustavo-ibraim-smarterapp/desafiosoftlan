using ConsumerService.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace ConsumerService.Infrastructure.Services;

public class RabbitMQConfirmationPublisher : IConfirmationPublisher
{
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQConfirmationPublisher> _logger;

    public RabbitMQConfirmationPublisher(IModel channel, ILogger<RabbitMQConfirmationPublisher> logger)
    {
        _channel = channel;
        _logger = logger;
    }

    public async Task PublishConfirmationAsync(string correlationId, string bucket, string objectKey)
    {
        try
        {
            object message = new
            {
                CorrelationId = correlationId,
                Timestamp = DateTime.UtcNow.ToString("o"),
                Status = "Success",
                Bucket = bucket,
                ObjectKey = objectKey
            };

            System.Text.Json.JsonSerializerOptions options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
            byte[] body = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(message, options);
            _channel.BasicPublish(exchange: string.Empty, routingKey: "estados_processed", basicProperties: null, body: body);

            _logger.LogInformation("Confirmação publicada. CorrelationId: {CorrelationId}", correlationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao publicar confirmação. CorrelationId: {CorrelationId}", correlationId);
            throw;
        }

        await Task.CompletedTask;
    }
}




