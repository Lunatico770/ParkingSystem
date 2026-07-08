namespace Parking.Server.Models;

public record TagDto(
    int Id,
    string Placa,
    string CodigoWiegand,
    string Tipo,
    bool Activo
);
