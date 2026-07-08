namespace Parking.Server.Models;

// Clase para resultados de lectura
public class LecturaResultado
{
    public bool Ok { get; set; }
    public string Accion { get; set; } = string.Empty; // "abrir", "denegar", "error"
    public string Mensaje { get; set; } = string.Empty;
    public string? Placa { get; set; }
    public string? TagCode { get; set; }
    public string? ReaderName { get; set; }
    public int? VehiculoId { get; set; }
    public DateTime? Timestamp { get; set; } = DateTime.Now;
}
