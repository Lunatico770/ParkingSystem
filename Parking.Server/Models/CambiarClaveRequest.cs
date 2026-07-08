namespace Parking.Server.Models;

public record CambiarClaveRequest(
string Usuario,
string ClaveActual,
string ClaveNueva
);
