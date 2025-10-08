using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Domain.Common;
using AutoTallerManager.Domain.Enums;

namespace AutoTallerManager.Domain.Entities;

public class Usuario : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
    
    // Navigation properties
    public virtual ICollection<OrdenServicio> OrdenesAsignadas { get; set; } = new List<OrdenServicio>();
}