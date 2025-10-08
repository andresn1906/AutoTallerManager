using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities
{
    public class OrdenServicio : BaseEntity
    {
        public string TipoServicio { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;
        public DateTime? FechaEstimadaEntrega { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public int VehiculoId { get; set; }
        public int MecanicoId { get; set; }
        
        public virtual Vehiculo Vehiculo { get; set; } = null!;
        public virtual Usuario Mecanico { get; set; } = null!;
        public virtual ICollection<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
        public virtual Factura? Factura { get; set; }

        // Propiedad para calcular el total
        public decimal Total => Detalles?.Sum(d => d.Cantidad * d.PrecioUnitario) ?? 0;
    }
}