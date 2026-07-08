namespace Parking.Client.Models;

public class MultaDto
{
    public DateTime fecha { get; set; }
    public string placa { get; set; } = "";
    public string empresa { get; set; } = "";
    public int zona { get; set; }
    public int minutos { get; set; }
    public int valor { get; set; }
}
