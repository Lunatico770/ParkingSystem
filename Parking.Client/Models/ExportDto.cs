namespace Parking.Client.Models;

public class ExportDto
{
    public string nombre { get; set; } = "";
    public string documento { get; set; } = "";
    public string placa { get; set; } = "";
    public string empresa { get; set; } = "";
    public bool esVip { get; set; }
}