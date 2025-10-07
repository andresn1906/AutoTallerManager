namespace AutoTallerManager.Domain.Enums;

public enum EstadoOrden
{
    Pendiente = 1,
    EnProceso = 2,
    EsperandoRepuestos = 3,
    Completada = 4,
    Facturada = 5,
    Cancelada = 6
}