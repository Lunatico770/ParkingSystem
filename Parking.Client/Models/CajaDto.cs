
namespace Parking.Client.Models;

public class CajaDto
{
    public int turnoId { get; set; }
    public string operario { get; set; } = "";
    public DateTime inicio { get; set; }
    public DateTime? fin { get; set; }
    public int pagos { get; set; }
    public int total { get; set; }
    public string estado { get; set; } = "";
}


