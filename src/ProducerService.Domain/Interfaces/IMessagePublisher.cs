namespace ProducerService.Domain.Interfaces;

public interface IMessagePublisher
{
    Task PublishAsync(string queue, string correlationId, object message);
}


