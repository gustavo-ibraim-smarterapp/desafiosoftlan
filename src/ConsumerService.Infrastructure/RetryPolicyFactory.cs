using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace ConsumerService.Infrastructure;

public static class RetryPolicyFactory
{
    public static AsyncRetryPolicy CreateRetryPolicy(Microsoft.Extensions.Logging.ILogger logger, string operationName, int maxRetries = 3)
    {
        return Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: maxRetries,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    logger.LogWarning("Tentativa {RetryCount}/{MaxRetries} da operação '{OperationName}' falhou. Aguardando {Delay}s antes de tentar novamente. Erro: {Message}",
                        retryCount, maxRetries, operationName, timeSpan.TotalSeconds, exception.Message);
                });
    }

    public static AsyncRetryPolicy<T> CreateRetryPolicy<T>(Microsoft.Extensions.Logging.ILogger logger, string operationName, int maxRetries = 3)
    {
        return Policy<T>
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: maxRetries,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (result, timeSpan, retryCount, context) =>
                {
                    logger.LogWarning("Tentativa {RetryCount}/{MaxRetries} da operação '{OperationName}' falhou. Aguardando {Delay}s antes de tentar novamente.",
                        retryCount, maxRetries, operationName, timeSpan.TotalSeconds);
                });
    }
}



