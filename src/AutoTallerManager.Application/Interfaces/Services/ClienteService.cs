using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Application.Interfaces.IServices;
using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Infrastructure.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClienteService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Cliente> CreateClienteAsync(Cliente cliente)
        {
            var addedCliente = await _unitOfWork.Repository<Cliente>().AddAsync(cliente);
            await _unitOfWork.CommitAsync();
            return addedCliente;
        }

        public async Task<Cliente?> GetClienteByIdAsync(int id)
        {
            return await _unitOfWork.Repository<Cliente>().GetByIdAsync(id);
        }

        public async Task<IEnumerable<Cliente>> GetAllClientesAsync()
        {
            return await _unitOfWork.Repository<Cliente>().GetAllAsync();
        }

        public async Task UpdateClienteAsync(Cliente cliente)
        {
            await _unitOfWork.Repository<Cliente>().UpdateAsync(cliente);
            await _unitOfWork.CommitAsync();
        }

        public async Task DeleteClienteAsync(int id)
        {
            var cliente = await _unitOfWork.Repository<Cliente>().GetByIdAsync(id);
            if (cliente != null)
            {
                await _unitOfWork.Repository<Cliente>().DeleteAsync(cliente);
                await _unitOfWork.CommitAsync();
            }
        }
    }
}