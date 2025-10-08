namespace AutoTallerManager.Application.DTOs
{
    public class UpdateVehiculoDto
    {
        public int Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Ano { get; set; }
        public string VIN { get; set; } = string.Empty;
        public int Kilometraje { get; set; }
    }
}