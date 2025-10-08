using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AutoTallerManager.Application.DTOs;

public class RepuestoDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int CantidadStock { get; set; }
    public int StockMinimo { get; set; }
    public bool StockBajo => CantidadStock <= StockMinimo;
}

public class CreateRepuestoDto
{
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int CantidadStock { get; set; }
    public int StockMinimo { get; set; } = 5;
}

public class UpdateRepuestoDto
{
    public string? Descripcion { get; set; }
    public decimal? PrecioUnitario { get; set; }
    public int? CantidadStock { get; set; }
    public int? StockMinimo { get; set; }
}