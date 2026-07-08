namespace Parking.Server.Services;

public class TagAssignmentService
{
    public bool Activo { get; private set; }
    public int? VehiculoId { get; private set; }
    public string? LectorPermitido { get; private set; }
    public DateTime? Inicio { get; private set; }

    public void Iniciar(int vehiculoId, string lector)
    {
        Activo = true;
        VehiculoId = vehiculoId;
        LectorPermitido = lector;
        Inicio = DateTime.Now;
    }

    public void Cancelar()
    {
        Activo = false;
        VehiculoId = null;
        LectorPermitido = null;
        Inicio = null;
    }
}
