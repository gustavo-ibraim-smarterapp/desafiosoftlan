using Microsoft.Extensions.Logging;
using System.Text.Json;
using Web.API.Domain.Interfaces;

namespace Web.API.Infrastructure.Services;

public class HttpClientService : IHttpClient
{
    private readonly System.Net.Http.IHttpClientFactory _httpClientFactory;
    private readonly ILogger<HttpClientService> _logger;
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public HttpClientService(System.Net.Http.IHttpClientFactory httpClientFactory, ILogger<HttpClientService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<T> GetAsync<T>(string uri)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("IBGE");
            
            _logger.LogInformation("Fazendo requisição para: {Uri}", uri);
            
            var response = await httpClient.GetAsync(uri);
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            
            _logger.LogDebug("Resposta recebida, tamanho: {Size} bytes", content.Length);
            
            var result = JsonSerializer.Deserialize<T>(content, JsonOptions);

            if (result == null)
            {
                throw new InvalidOperationException($"Falha ao deserializar resposta de {uri}. O conteúdo deserializado é null.");
            }
            
            _logger.LogInformation("Desserialização concluída com sucesso");
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao fazer requisição para: {Uri}", uri);
            throw;
        }
    }
}
