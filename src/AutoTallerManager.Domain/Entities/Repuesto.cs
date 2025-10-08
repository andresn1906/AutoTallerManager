using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities
{
    public class Repuesto : BaseEntity
    {
        public string Codigo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int Stock { get; set; }
        public decimal PrecioUnitario { get; set; }
        public virtual ICollection<DetalleOrden> DetallesOrden { get; set; } = new List<DetalleOrden>();
    }
}