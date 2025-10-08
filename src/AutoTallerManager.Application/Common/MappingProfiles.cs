using AutoMapper;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Common
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // Mapeo de OrdenServicio a OrdenServicioDto
            CreateMap<OrdenServicio, OrdenServicioDto>()
                .ForMember(dest => dest.VehiculoInfo, opt => opt.MapFrom(src => 
                    $"{src.Vehiculo.Marca} {src.Vehiculo.Modelo} ({src.Vehiculo.Ano})"))
                .ForMember(dest => dest.MecanicoNombre, opt => opt.MapFrom(src => src.Mecanico.Nombre))
                .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.Total));

            // Mapeo de Cliente a ClienteDto
            CreateMap<Cliente, ClienteDto>()
                .ForMember(dest => dest.TotalVehiculos, opt => opt.MapFrom(src => src.Vehiculos.Count));

            // Mapeo de Vehiculo a VehiculoDto
            CreateMap<Vehiculo, VehiculoDto>()
                .ForMember(dest => dest.ClienteNombre, opt => opt.MapFrom(src => src.Cliente.Nombre));

            // Mapeo de Repuesto a RepuestoDto
            CreateMap<Repuesto, RepuestoDto>();

            // Mapeo de DetalleOrden a DetalleOrdenDto
            CreateMap<DetalleOrden, DetalleOrdenDto>()
                .ForMember(dest => dest.RepuestoDescripcion, opt => opt.MapFrom(src => src.Repuesto.Descripcion));

            // Mapeo de Factura a FacturaDto
            CreateMap<Factura, FacturaDto>();

            // Mapeo de Usuario a UsuarioDto
            CreateMap<Usuario, UsuarioDto>();
        }
    }
}