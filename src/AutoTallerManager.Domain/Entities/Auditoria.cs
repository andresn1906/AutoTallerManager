using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities
{
    public class Auditoria : BaseEntity
    {
        public string Entidad { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public string? DatosAnteriores { get; set; }
        public string? DatosNuevos { get; set; }
        public DateTime FechaAccion { get; set; } = DateTime.UtcNow;
    }
}