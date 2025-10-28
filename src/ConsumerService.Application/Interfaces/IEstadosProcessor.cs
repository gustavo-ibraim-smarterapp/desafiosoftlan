namespace ConsumerService.Application.Interfaces;

using ConsumerService.Domain.Entities;

public interface IEstadosProcessor
{
    Task<bool> ProcessEstadosAsync(EstadosMessage message);
}






