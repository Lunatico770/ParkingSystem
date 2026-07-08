namespace Parking.Server.Models;

public record TagAsignarDto(
    int VehiculoId,
    string CodigoWiegand,
    string Tipo
);
