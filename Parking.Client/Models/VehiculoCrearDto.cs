namespace Parking.Client.Models;

public class VehiculoCrearDto
{
    public int empresaId { get; set; }

    public string placa { get; set; } = "";

    public bool esVip { get; set; }
}
