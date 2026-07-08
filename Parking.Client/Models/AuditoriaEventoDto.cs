namespace Parking.Client.Models;

public class AuditoriaEventoDto
{
    public int id { get; set; }
    public DateTime fecha { get; set; }
    public string usuario { get; set; } = "";
    public string accion { get; set; } = "";
    public string placa { get; set; } = "";
    public string motivo { get; set; } = "";
    public string observacion { get; set; } = "";
}
