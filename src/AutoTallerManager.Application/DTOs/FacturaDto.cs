using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AutoTallerManager.Application.DTOs;

public class FacturaDto
{
    public int Id { get; set; }
    public DateTime FechaEmision { get; set; }
    public decimal SubtotalRepuestos { get; set; }
    public decimal CostoManoObra { get; set; }
    public decimal Impuestos { get; set; }
    public decimal Total { get; set; }
    public int OrdenServicioId { get; set; }
    
    // Info adicional
    public string? ClienteNombre { get; set; }
    public string? VehiculoInfo { get; set; }
}