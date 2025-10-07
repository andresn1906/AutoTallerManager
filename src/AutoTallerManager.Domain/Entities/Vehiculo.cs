using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities;

public class Vehiculo : BaseEntity
{
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string VIN { get; set; } = string.Empty;
    public int Kilometraje { get; set; }
    
    public int ClienteId { get; set; }
    
    public virtual Cliente Cliente { get; set; } = null!;
    public virtual ICollection<OrdenServicio> OrdenesServicio { get; set; } = new List<OrdenServicio>();
}