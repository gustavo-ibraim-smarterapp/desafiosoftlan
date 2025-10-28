namespace ProducerService.Domain.Interfaces;

public interface IMessageConsumer
{
    Task ConsumeConfirmationAsync(Action<string> onMessageReceived);
}






