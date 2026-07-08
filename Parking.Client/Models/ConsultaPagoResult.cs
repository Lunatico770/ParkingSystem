namespace Parking.Client.Models
{
    public class ConsultaPagoResult
    {
        public string Placa { get; set; } = "";
        public DateTime HoraIngreso { get; set; }
        public DateTime? HoraConfirmacion { get; set; }
        public string Empresa { get; set; } = "";
        public int Estado { get; set; }
        // Agrega otras propiedades que necesites mostrar
    }
}