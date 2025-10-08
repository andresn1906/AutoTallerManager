using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace AutoTallerManager.Application.DTOs;

public class OrdenServicioDto
{
    public int Id { get; set; }
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaEstimadaEntrega { get; set; }
    public string TipoServicio { get; set; } = string.Empty;
    public string DescripcionProblema { get; set; } = string.Empty;
    public string? TrabajoRealizado { get; set; }
    public decimal CostoManoObra { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }

    public int VehiculoId { get; set; }
    public int UsuarioMecanicoId { get; set; }

    public string? VehiculoInfo { get; set; }
    public string? MecanicoNombre { get; set; }
    public string? ClienteNombre { get; set; }
    public ICollection<DetalleOrdenDto> DetallesOrden { get; set; } = new List<DetalleOrdenDto>();
}

public class CreateOrdenServicioDto
{
    public DateTime FechaIngreso { get; set; }
    public string TipoServicio { get; set; } = string.Empty;
    public string DescripcionProblema { get; set; } = string.Empty;
    public decimal CostoManoObra { get; set; }
    public int VehiculoId { get; set; }
    public int UsuarioMecanicoId { get; set; }
    public ICollection<CreateDetalleOrdenDto> DetallesOrden { get; set; } = new List<CreateDetalleOrdenDto>();
}

public class UpdateOrdenServicioDto
{
    public string? TrabajoRealizado { get; set; }
    public decimal? CostoManoObra { get; set; }
    public string? Estado { get; set; }
}