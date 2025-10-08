using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities;

public class DetalleOrden : BaseEntity
{
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    
    public int OrdenServicioId { get; set; }
    public int RepuestoId { get; set; }
    
    public virtual OrdenServicio OrdenServicio { get; set; } = null!;
    public virtual Repuesto Repuesto { get; set; } = null!;
}