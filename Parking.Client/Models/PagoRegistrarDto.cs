namespace Parking.Client.Models;

public class PagoRegistrarDto
{
    public string Placa { get; set; } = "";

    public int AlcoholApto { get; set; }

    public string Operario { get; set; } = "";

    public string? AlcoholCodigo { get; set; }
}
