using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ProducerService.Infrastructure.Services;

using Microsoft.Extensions.Logging;
using ProducerService.Domain.Interfaces;

public class RabbitMQMessageConsumer : IMessageConsumer
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQMessageConsumer> _logger;

    public RabbitMQMessageConsumer(IConnection connection, IModel channel, ILogger<RabbitMQMessageConsumer> logger)
    {
        _connection = connection;
        _channel = channel;
        _logger = logger;
    }

    public async Task ConsumeConfirmationAsync(Action<string> onMessageReceived)
    {
        EventingBasicConsumer consumer = new EventingBasicConsumer(_channel);
        consumer.Received += (model, ea) =>
        {
            byte[] body = ea.Body.ToArray();
            string message = System.Text.Encoding.UTF8.GetString(body);
            onMessageReceived(message);
            _channel.BasicAck(ea.DeliveryTag, false);
        };

        _channel.BasicConsume(queue: "estados_processed", autoAck: false, consumer: consumer);
        await Task.CompletedTask;
    }
}






