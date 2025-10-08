namespace AutoTallerManager.Application.DTOs
{
    public class CreateDetalleOrdenDto
    {
        public int RepuestoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}