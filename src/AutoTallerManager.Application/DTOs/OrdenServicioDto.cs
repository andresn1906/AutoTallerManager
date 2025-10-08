namespace AutoTallerManager.Application.DTOs
{
    public class OrdenServicioDto
    {
        public int Id { get; set; }
        public string TipoServicio { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaEstimadaEntrega { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int VehiculoId { get; set; }
        public string VehiculoInfo { get; set; } = string.Empty;
        public int MecanicoId { get; set; }
        public string MecanicoNombre { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}