namespace Parking.Client.Models;

public class ConductorCrearDto
{
    public string documento { get; set; } = "";

    public string nombre { get; set; } = "";

    public string placa { get; set; } = "";

    public bool relevante { get; set; }   // nuevo campo
}
