namespace Web.API.Domain.Entities;

public class Estado
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Sigla { get; set; } = string.Empty;
}

public class CorrelationId
{
    public string Value { get; }
    public CorrelationId(string value) => Value = value;
    public static CorrelationId New() => new(Guid.NewGuid().ToString());
    public static implicit operator string(CorrelationId id) => id.Value;
    public static implicit operator CorrelationId(string value) => new(value);
}







