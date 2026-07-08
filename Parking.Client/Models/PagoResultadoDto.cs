namespace Parking.Client.Models;

public class PagoResultadoDto
{
    public bool Ok { get; set; }

    public string Mensaje { get; set; } = "";

    public int Valor { get; set; }
}
