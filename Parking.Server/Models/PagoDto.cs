namespace Parking.Server.Models;

public record PagoDto(
    int Id,
    string Placa,
    string Empresa,
    DateTime HoraPago,
    int Tiempo1Min,
    int Tiempo2Min,
    int Valor,
    string Operario,
    string TipoTarifa,
    string AlcoholCodigo,
    string AlcoholOrigen
);
