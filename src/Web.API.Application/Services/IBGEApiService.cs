using Microsoft.Extensions.Logging;
using Web.API.Domain.Entities;
using Web.API.Domain.Interfaces;

namespace Web.API.Application.Services;

public class IBGEApiService
{
    private readonly IHttpClient _httpClient;
    private readonly ILogger<IBGEApiService> _logger;

    public IBGEApiService(IHttpClient httpClient, ILogger<IBGEApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<Estado>> GetEstadosAsync()
    {
        _logger.LogInformation("Buscando estados da API do IBGE");
        
        try
        {
            var estados = await _httpClient.GetAsync<List<Estado>>("localidades/estados");
            
            _logger.LogInformation("Estados obtidos com sucesso: {Count} estados", estados.Count);
            
            return estados;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar estados da API do IBGE");
            throw;
        }
    }
}
