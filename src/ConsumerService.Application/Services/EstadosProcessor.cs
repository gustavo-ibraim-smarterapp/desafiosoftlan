using ConsumerService.Application.Interfaces;
using ConsumerService.Domain.Entities;
using ConsumerService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConsumerService.Application.Services;

public class EstadosProcessor : IEstadosProcessor
{
    private readonly IStorageService _storageService;
    private readonly IConfirmationPublisher _confirmationPublisher;
    private readonly ILogger<EstadosProcessor> _logger;

    public EstadosProcessor(IStorageService storageService, IConfirmationPublisher confirmationPublisher, ILogger<EstadosProcessor> logger)
    {
        _storageService = storageService;
        _confirmationPublisher = confirmationPublisher;
        _logger = logger;
    }

    public async Task<bool> ProcessEstadosAsync(EstadosMessage message)
    {
        _logger.LogInformation("Processando estados. CorrelationId: {CorrelationId}, Total de Estados: {Count}", 
            message.CorrelationId, message.Estados?.Count ?? 0);

        if (message.Estados == null || message.Estados.Count == 0)
        {
            _logger.LogWarning("Mensagem recebida está vazia. Estados: null ou vazio");
            return false;
        }

        string objectKey = $"estados_{message.CorrelationId}_{DateTime.UtcNow:yyyyMMddHHmmss}.json";
        
        System.Text.Json.JsonSerializerOptions options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };
        
        string content = System.Text.Json.JsonSerializer.Serialize(message.Estados, options);

        try
        {
            byte[] contentHash = System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(content));
            string hashString = BitConverter.ToString(contentHash).Replace("-", "").ToLower();
            
            string uniqueObjectKey = $"estados_{hashString}.json";
            
            if (await _storageService.ObjectExistsAsync(uniqueObjectKey))
            {
                _logger.LogInformation("Arquivo duplicado detectado e ignorado. Hash: {Hash}", hashString);
                await _confirmationPublisher.PublishConfirmationAsync(message.CorrelationId, "estados", uniqueObjectKey);
                _logger.LogInformation("Confirmação de arquivo duplicado enviada. CorrelationId: {CorrelationId}", message.CorrelationId);
                return false;
            }

            await _storageService.SaveAsync(content, uniqueObjectKey);
            _logger.LogInformation("Estados salvos no MinIO: {ObjectKey}", uniqueObjectKey);

            await _confirmationPublisher.PublishConfirmationAsync(message.CorrelationId, "estados", uniqueObjectKey);
            _logger.LogInformation("Processamento concluído. CorrelationId: {CorrelationId}", message.CorrelationId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar estados. CorrelationId: {CorrelationId}", message.CorrelationId);
            throw;
        }
    }
}

