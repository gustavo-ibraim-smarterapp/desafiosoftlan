namespace ProducerService.Domain.Entities;

public class EstadoMessage
{
    public string CorrelationId { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public List<Estado> Estados { get; set; } = new();
}


