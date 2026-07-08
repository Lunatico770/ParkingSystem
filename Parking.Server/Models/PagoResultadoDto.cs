namespace Parking.Server.Models;

public record PagoResultadoDto(
    bool Ok,
    string Mensaje,
    int Valor
);
