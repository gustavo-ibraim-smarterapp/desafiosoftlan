using Microsoft.Extensions.Logging;
using Web.API.Application.Interfaces;
using Web.API.Domain.Entities;

namespace Web.API.Application.Services;

public class SyncService : ISyncService
{
    private readonly IBGEApiService _ibgeApiService;
    private readonly ILogger<SyncService> _logger;

    public SyncService(IBGEApiService ibgeApiService, ILogger<SyncService> logger)
    {
        _ibgeApiService = ibgeApiService;
        _logger = logger;
    }

    public async Task<List<Estado>> GetEstadosAsync()
    {
        _logger.LogInformation("Buscando estados da API do IBGE");
        
        var estados = await _ibgeApiService.GetEstadosAsync();
        
        _logger.LogInformation("Estados obtidos com sucesso: {Count} estados", estados.Count);
        
        return estados;
    }
}