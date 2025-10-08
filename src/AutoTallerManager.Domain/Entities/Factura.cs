using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities
{
    public class Factura : BaseEntity
    {
        public string NumeroFactura { get; set; } = string.Empty;
        public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
        public decimal Subtotal { get; set; }
        public decimal Impuestos { get; set; }
        public decimal Total { get; set; }
        public int OrdenServicioId { get; set; }
        
        public virtual OrdenServicio OrdenServicio { get; set; } = null!;
    }
}