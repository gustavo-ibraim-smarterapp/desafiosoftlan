namespace ProducerService.Domain.Entities;

public class ConfirmationMessage
{
    public string CorrelationId { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}






