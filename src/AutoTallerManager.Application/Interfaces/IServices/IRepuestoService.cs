using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Application.Interfaces.IServices
{
    public interface IRepuestoService
    {
        Task<Repuesto> CreateRepuestoAsync(Repuesto repuesto);
        Task<Repuesto?> GetRepuestoByIdAsync(int id);
        Task<IEnumerable<Repuesto>> GetAllRepuestosAsync();
        Task UpdateRepuestoAsync(Repuesto repuesto);
        Task UpdateStockRepuestoAsync(int id, int cantidad);
        Task DeleteRepuestoAsync(int id);
    }
}