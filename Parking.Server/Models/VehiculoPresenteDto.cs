namespace Parking.Server.Models;

public record VehiculoPresenteDto(
    string Placa,
    string Empresa,
    int Estado,
    string Tipo,
    DateTime HoraIngreso,
    DateTime? HoraConfirmacion
);
