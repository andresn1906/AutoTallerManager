using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Application.Interfaces.IServices;
using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Infrastructure.Services
{
    public class OrdenServicioService : IOrdenServicioService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrdenServicioService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OrdenServicio> CreateOrdenServicioAsync(OrdenServicio orden)
        {
            var addedOrden = await _unitOfWork.Repository<OrdenServicio>().AddAsync(orden);
            await _unitOfWork.CommitAsync();
            return addedOrden;
        }

        public async Task<OrdenServicio?> GetOrdenServicioByIdAsync(int id)
        {
            return await _unitOfWork.Repository<OrdenServicio>().GetByIdAsync(id);
        }

        public async Task<IEnumerable<OrdenServicio>> GetAllOrdenesServicioAsync()
        {
            return await _unitOfWork.Repository<OrdenServicio>().GetAllAsync();
        }

        public async Task UpdateOrdenServicioAsync(OrdenServicio orden)
        {
            await _unitOfWork.Repository<OrdenServicio>().UpdateAsync(orden);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateEstadoOrdenAsync(int id, string estado)
        {
            var orden = await _unitOfWork.Repository<OrdenServicio>().GetByIdAsync(id);
            if (orden != null)
            {
                orden.Estado = estado;
                await _unitOfWork.Repository<OrdenServicio>().UpdateAsync(orden);
                await _unitOfWork.CommitAsync();
            }
        }
    }
}