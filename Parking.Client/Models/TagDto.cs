namespace Parking.Client.Models;

public class TagDto
{
    public int id { get; set; }

    public string placa { get; set; } = "";

    public string codigoWiegand { get; set; } = "";

    public string tipo { get; set; } = "";

    public bool activo { get; set; }
}
