using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Domain.Common;
using AutoTallerManager.Domain.Enums;

namespace AutoTallerManager.Domain.Entities;

public class OrdenServicio : BaseEntity
{
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaEstimadaEntrega { get; set; }
    public string TipoServicio { get; set; } = string.Empty;
    public string DescripcionProblema { get; set; } = string.Empty;
    public string? TrabajoRealizado { get; set; }
    public decimal CostoManoObra { get; set; }
    public EstadoOrden Estado { get; set; } = EstadoOrden.Pendiente;
    
    public int VehiculoId { get; set; }
    public int UsuarioMecanicoId { get; set; }
    
    public virtual Vehiculo Vehiculo { get; set; } = null!;
    public virtual Usuario Mecanico { get; set; } = null!;
    public virtual ICollection<DetalleOrden> DetallesOrden { get; set; } = new List<DetalleOrden>();
    public virtual Factura? Factura { get; set; }

    public bool PuedeSerCancelada()
    {
        return Estado == EstadoOrden.Pendiente || Estado == EstadoOrden.EnProceso;
    }
    
    public bool TieneOrdenActivaSimultanea()
    {
        return false; 
    }
    
    public decimal CalcularTotal()
    {
        return CostoManoObra + (DetallesOrden?.Sum(d => d.Cantidad * d.PrecioUnitario) ?? 0);
    }
    
    public DateTime CalcularFechaEstimada()
    {
        return TipoServicio.ToLower() switch
        {
            "mantenimiento preventivo" => FechaIngreso.AddDays(1),
            "reparación" => FechaIngreso.AddDays(3),
            "diagnóstico" => FechaIngreso.AddDays(1),
            _ => FechaIngreso.AddDays(2)
        };
    }
}