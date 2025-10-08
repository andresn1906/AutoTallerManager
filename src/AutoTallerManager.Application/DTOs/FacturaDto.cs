namespace AutoTallerManager.Application.DTOs
{
    public class FacturaDto
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public DateTime FechaEmision { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Impuestos { get; set; }
        public decimal Total { get; set; }
        public int OrdenServicioId { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}