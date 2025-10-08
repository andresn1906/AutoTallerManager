using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AutoTallerManager.Application.DTOs;

public class DetalleOrdenDto
{
    public int Id { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal => Cantidad * PrecioUnitario;
    
    public int OrdenServicioId { get; set; }
    public int RepuestoId { get; set; }
    public string? RepuestoDescripcion { get; set; }
    public string? RepuestoCodigo { get; set; }
}

public class CreateDetalleOrdenDto
{
    public int Cantidad { get; set; }
    public int RepuestoId { get; set; }
}