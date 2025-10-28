namespace ProducerService.Application.Interfaces;

public interface IProducerService
{
    Task PublishEstadosAsync(CancellationToken cancellationToken);
}

