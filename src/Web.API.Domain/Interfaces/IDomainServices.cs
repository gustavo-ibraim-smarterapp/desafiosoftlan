using Web.API.Domain.Entities;

namespace Web.API.Domain.Interfaces;

public interface IMessagePublisher
{
    Task PublishAsync(string queue, object message, CorrelationId correlationId);
}

public interface IHttpClient
{
    Task<T> GetAsync<T>(string uri);
}
