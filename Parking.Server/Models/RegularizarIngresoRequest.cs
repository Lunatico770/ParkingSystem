namespace Parking.Server.Models;

public class RegularizarIngresoRequest
{
    public string Placa { get; set; } = "";
    public string Usuario { get; set; } = "";
    public string Motivo { get; set; } = "";
    public string Observacion { get; set; } = "";
}
