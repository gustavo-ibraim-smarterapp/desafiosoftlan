using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Web.API.Application.Interfaces;

namespace Web.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncController : ControllerBase
{
    private readonly ISyncService _syncService;
    private readonly ILogger<SyncController> _logger;

    public SyncController(ISyncService syncService, ILogger<SyncController> logger)
    {
        _syncService = syncService;
        _logger = logger;
    }

    [HttpGet("estados")]
    public async Task<IActionResult> GetEstados()
    {
        _logger.LogInformation("Buscando estados da API do IBGE");

        List<Domain.Entities.Estado> estados = await _syncService.GetEstadosAsync();
        if (estados == null)
        {
            return NotFound("Não foi possível buscar os estados");
        }
        
        return Ok(estados);
    }
}