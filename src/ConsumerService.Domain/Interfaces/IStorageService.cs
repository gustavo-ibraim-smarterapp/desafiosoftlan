namespace ConsumerService.Domain.Interfaces;

public interface IStorageService
{
    Task SaveAsync(string content, string objectKey);
    Task<bool> ObjectExistsAsync(string objectKey);
}

public interface IConfirmationPublisher
{
    Task PublishConfirmationAsync(string correlationId, string bucket, string objectKey);
}






