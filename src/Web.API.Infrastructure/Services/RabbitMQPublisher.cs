using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using Web.API.Domain.Entities;
using Web.API.Domain.Interfaces;

namespace Web.API.Infrastructure.Services;

public class RabbitMQPublisher : IMessagePublisher
{
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQPublisher> _logger;

    public RabbitMQPublisher(IModel channel, ILogger<RabbitMQPublisher> logger)
    {
        _channel = channel;
        _logger = logger;
    }

    public async Task PublishAsync(string queue, object message, CorrelationId correlationId)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        
        var json = JsonSerializer.Serialize(message, options);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.CorrelationId = correlationId.Value;

        _channel.BasicPublish("", queue, properties, body);
        _logger.LogInformation("Mensagem publicada na fila {Queue} com CorrelationId {CorrelationId}", queue, correlationId);
        
        await Task.CompletedTask;
    }
}
