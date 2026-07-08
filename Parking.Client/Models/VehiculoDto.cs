namespace Parking.Client.Models;

public class VehiculoDto
{
    public int id { get; set; }
    public string placa { get; set; } = "";
    public string empresa { get; set; } = "";
    public bool vip { get; set; }

    public bool activo { get; set; }   // ✅ agregar
}
