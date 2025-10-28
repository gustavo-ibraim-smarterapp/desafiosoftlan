using ProducerService.Domain.Interfaces;

namespace ProducerService.Application.Interfaces;

public interface IConfirmationService
{
    Task StartConsumingAsync();
}






