using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Application.Interfaces.IServices;
using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Infrastructure.Services
{
    public class RepuestoService : IRepuestoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RepuestoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Repuesto> CreateRepuestoAsync(Repuesto repuesto)
        {
            var addedRepuesto = await _unitOfWork.Repository<Repuesto>().AddAsync(repuesto);
            await _unitOfWork.CommitAsync();
            return addedRepuesto;
        }

        public async Task<Repuesto?> GetRepuestoByIdAsync(int id)
        {
            return await _unitOfWork.Repository<Repuesto>().GetByIdAsync(id);
        }

        public async Task<IEnumerable<Repuesto>> GetAllRepuestosAsync()
        {
            return await _unitOfWork.Repository<Repuesto>().GetAllAsync();
        }

        public async Task UpdateRepuestoAsync(Repuesto repuesto)
        {
            await _unitOfWork.Repository<Repuesto>().UpdateAsync(repuesto);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateStockRepuestoAsync(int id, int cantidad)
        {
            var repuesto = await _unitOfWork.Repository<Repuesto>().GetByIdAsync(id);
            if (repuesto != null)
            {
                repuesto.Stock = cantidad;
                await _unitOfWork.Repository<Repuesto>().UpdateAsync(repuesto);
                await _unitOfWork.CommitAsync();
            }
        }

        public async Task DeleteRepuestoAsync(int id)
        {
            var repuesto = await _unitOfWork.Repository<Repuesto>().GetByIdAsync(id);
            if (repuesto != null)
            {
                await _unitOfWork.Repository<Repuesto>().DeleteAsync(repuesto);
                await _unitOfWork.CommitAsync();
            }
        }
    }
}