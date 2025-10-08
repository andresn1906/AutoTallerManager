using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Application.Interfaces.IServices
{
    public interface IClienteService
    {
        Task<Cliente> CreateClienteAsync(Cliente cliente);
        Task<Cliente?> GetClienteByIdAsync(int id);
        Task<IEnumerable<Cliente>> GetAllClientesAsync();
        Task UpdateClienteAsync(Cliente cliente);
        Task DeleteClienteAsync(int id);
    }
}