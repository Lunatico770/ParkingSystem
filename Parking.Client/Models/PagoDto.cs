namespace Parking.Client.Models;

public class PagoDto
{
    public DateTime fecha { get; set; }
    public string placa { get; set; } = "";
    public string empresa { get; set; } = "";
    public string operario { get; set; } = "";
    public int tiempo1 { get; set; }
    public int tiempo2 { get; set; }
    public int valor { get; set; }
    public string tipoTarifa { get; set; } = "";
    public string alcoholCodigo { get; set; } = "";
    public string alcoholOrigen { get; set; } = "";
}

