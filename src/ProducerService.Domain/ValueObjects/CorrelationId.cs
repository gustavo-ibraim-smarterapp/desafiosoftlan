namespace ProducerService.Domain.ValueObjects;

public static class CorrelationId
{
    public static string New() => Guid.NewGuid().ToString();
}


