using Web.API.Domain.Entities;

namespace Web.API.Application.Interfaces;

public interface ISyncService
{
    Task<List<Estado>> GetEstadosAsync();
}
