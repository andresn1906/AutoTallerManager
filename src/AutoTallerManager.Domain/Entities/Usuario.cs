using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities
{
    public class Usuario : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public virtual ICollection<OrdenServicio> OrdenesAsignadas { get; set; } = new List<OrdenServicio>();
    }
}