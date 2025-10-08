namespace AutoTallerManager.Application.DTOs
{
    public class DetalleOrdenDto
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int OrdenServicioId { get; set; }
        public int RepuestoId { get; set; }
        public string RepuestoDescripcion { get; set; } = string.Empty;
        public decimal Subtotal => Cantidad * PrecioUnitario;
        public DateTime FechaCreacion { get; set; }
    }
}