using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Application.Interfaces.IServices
{
    public interface IOrdenServicioService
    {
        Task<OrdenServicio> CreateOrdenServicioAsync(OrdenServicio orden);
        Task<OrdenServicio?> GetOrdenServicioByIdAsync(int id);
        Task<IEnumerable<OrdenServicio>> GetAllOrdenesServicioAsync();
        Task UpdateOrdenServicioAsync(OrdenServicio orden);
        Task UpdateEstadoOrdenAsync(int id, string estado);
    }
}