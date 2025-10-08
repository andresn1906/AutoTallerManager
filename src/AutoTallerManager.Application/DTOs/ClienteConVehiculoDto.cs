namespace AutoTallerManager.Application.DTOs
{
    public class ClienteConVehiculoDto
    {
        public CreateClienteDto Cliente { get; set; } = new();
        public List<CreateVehiculoDto> Vehiculos { get; set; } = new();
    }
}