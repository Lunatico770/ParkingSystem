namespace Parking.Client.Models;

public class ConductorDto
{
    public int id { get; set; }

    public string documento { get; set; } = "";

    public string nombre { get; set; } = "";

    public string placa { get; set; } = "";

    public bool activo { get; set; }

    public bool relevante { get; set; }   // nuevo campo
}