using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Application.Common;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Cliente, ClienteDto>()
            .ForMember(d => d.TotalVehiculos, o => o.MapFrom(s => s.Vehiculos.Count));
        
        CreateMap<CreateClienteDto, Cliente>();
        CreateMap<UpdateClienteDto, Cliente>();

        CreateMap<Vehiculo, VehiculoDto>()
            .ForMember(d => d.ClienteNombre, o => o.MapFrom(s => s.Cliente.Nombre));
        
        CreateMap<CreateVehiculoDto, Vehiculo>();

        CreateMap<OrdenServicio, OrdenServicioDto>()
            .ForMember(d => d.Estado, o => o.MapFrom(s => s.Estado.ToString()))
            .ForMember(d => d.Total, o => o.MapFrom(s => s.CalcularTotal()))
            .ForMember(d => d.VehiculoInfo, o => o.MapFrom(s => 
                $"{s.Vehiculo.Marca} {s.Vehiculo.Modelo} ({s.Vehiculo.Ano})"))
            .ForMember(d => d.MecanicoNombre, o => o.MapFrom(s => s.Mecanico.Nombre))
            .ForMember(d => d.ClienteNombre, o => o.MapFrom(s => s.Vehiculo.Cliente.Nombre));
        
        CreateMap<CreateOrdenServicioDto, OrdenServicio>();
        CreateMap<UpdateOrdenServicioDto, OrdenServicio>();

        CreateMap<DetalleOrden, DetalleOrdenDto>()
            .ForMember(d => d.RepuestoDescripcion, o => o.MapFrom(s => s.Repuesto.Descripcion))
            .ForMember(d => d.RepuestoCodigo, o => o.MapFrom(s => s.Repuesto.Codigo));
        
        CreateMap<CreateDetalleOrdenDto, DetalleOrden>();

        CreateMap<Repuesto, RepuestoDto>();
        CreateMap<CreateRepuestoDto, Repuesto>();
        CreateMap<UpdateRepuestoDto, Repuesto>();

        CreateMap<Factura, FacturaDto>();

        CreateMap<Usuario, UsuarioDto>()
            .ForMember(d => d.Rol, o => o.MapFrom(s => s.Rol.ToString()));
        
        CreateMap<CreateUsuarioDto, Usuario>();
    }
}