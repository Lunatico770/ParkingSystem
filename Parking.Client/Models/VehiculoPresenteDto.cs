namespace Parking.Client.Models;

public class VehiculoPresenteDto
{
    public string placa { get; set; } = "";

    public string empresa { get; set; } = "";

    public int estado { get; set; }

    public string tipo { get; set; } = "";

    public DateTime horaIngreso { get; set; }

    public DateTime? horaConfirmacion { get; set; }
}
