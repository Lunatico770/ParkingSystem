namespace Parking.Server.Models;

public class AuditoriaEventoDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Usuario { get; set; } = "";
    public string Accion { get; set; } = "";
    public string Placa { get; set; } = "";
    public string Motivo { get; set; } = "";
    public string Observacion { get; set; } = "";
}
