namespace Parking.Client.Models;

public class ServidorConfig
{
    public string ServerIP { get; set; } = "localhost";
    public int ServerPort { get; set; } = 5000;
    public string PrinterName { get; set; } = "";
    public bool AutoPrintTicket { get; set; } = true;
    public int TicketWidthMm { get; set; } = 58;
}
