namespace ConsumerService.Domain.Entities;

public class EstadosMessage
{
    public string CorrelationId { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public List<Estado> Estados { get; set; } = new();
}

public class Estado
{
    public int Id { get; set; }
    public string? Sigla { get; set; }
    public string? Nome { get; set; }
}






