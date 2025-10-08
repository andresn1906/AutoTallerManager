using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities;

public class Factura : BaseEntity
{
    public DateTime FechaEmision { get; set; }
    public decimal SubtotalRepuestos { get; set; }
    public decimal CostoManoObra { get; set; }
    public decimal Impuestos { get; set; }
    public decimal Total { get; set; }
    
    // Foreign key
    public int OrdenServicioId { get; set; }
    
    // Navigation properties
    public virtual OrdenServicio OrdenServicio { get; set; } = null!;
}