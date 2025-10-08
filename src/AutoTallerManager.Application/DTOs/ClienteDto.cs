namespace AutoTallerManager.Application.DTOs;

public class ClienteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int TotalVehiculos { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class CreateClienteDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class UpdateClienteDto
{
    public string? Nombre { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
}