namespace AutoTallerManager.Application.DTOs
{
    public class CreateOrdenServicioDto
    {
        public string TipoServicio { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime? FechaEstimadaEntrega { get; set; }
        public int VehiculoId { get; set; }
        public int MecanicoId { get; set; }
        public List<CreateDetalleOrdenDto> Detalles { get; set; } = new();
    }
}