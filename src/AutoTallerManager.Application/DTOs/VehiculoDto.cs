namespace AutoTallerManager.Application.DTOs;

public class VehiculoDto
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string VIN { get; set; } = string.Empty;
    public int Kilometraje { get; set; }
    public int ClienteId { get; set; }
    public string? ClienteNombre { get; set; }
}

public class CreateVehiculoDto
{
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string VIN { get; set; } = string.Empty;
    public int Kilometraje { get; set; }
    public int ClienteId { get; set; }
}