using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoTallerManager.Domain.Common;

namespace AutoTallerManager.Domain.Entities;

public class Repuesto : BaseEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int CantidadStock { get; set; }
    public int StockMinimo { get; set; } = 5;
}