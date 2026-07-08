using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class PagosService
{
    private readonly DbConnectionFactory db;

    public PagosService(DbConnectionFactory db)
    {
        this.db = db;
    }

    public object? ConsultarPago(string placa)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT I.HoraIngreso, I.HoraConfirmacion, E.Nombre
            FROM Vehiculos V
            JOIN Empresas E ON V.EmpresaId = E.Id
            JOIN Ingresos I ON I.VehiculoId = V.Id
            WHERE V.Placa = $placa
              AND I.Cerrado = 0
            ORDER BY I.Id DESC
            LIMIT 1;
        ";

        cmd.Parameters.AddWithValue("$placa", placa);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        DateTime ingreso = DateTime.Parse(r.GetString(0));
        DateTime? confirm = r.IsDBNull(1) ? null : DateTime.Parse(r.GetString(1));
        DateTime ahora = DateTime.Now;

        return new
        {
            empresa = r.GetString(2),
            placa,
            horaIngreso = ingreso,
            horaConfirmacion = confirm,
            tiempo1 = (confirm ?? ahora) - ingreso,
            tiempo2 = ahora - (confirm ?? ingreso)
        };
    }

    public object RegistrarPago(PagoRegistrarDto dto)
        => RegistrarPago(dto.Placa, dto.AlcoholApto, dto.Operario, dto.AlcoholCodigo);

    public object RegistrarPago(string placa, int alcoholApto, string operario, string? alcoholCodigo)
    {
        using var connection = db.CreateConnection();
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT
                V.Id,
                V.Estado,
                IFNULL(V.EsVip,0),
                I.Id,
                I.HoraIngreso,
                I.HoraConfirmacion
            FROM Vehiculos V
            JOIN Ingresos I ON I.VehiculoId = V.Id
            WHERE V.Placa = $placa
              AND I.Cerrado = 0
            ORDER BY I.Id DESC
            LIMIT 1;
        ";
        cmd.Parameters.AddWithValue("$placa", placa);

        using var r = cmd.ExecuteReader();
        if (!r.Read())
            return new { ok = false, mensaje = "No hay ingreso activo." };

        int vehiculoId = r.GetInt32(0);
        int estado = r.GetInt32(1);
        bool esVip = r.GetInt32(2) == 1;
        DateTime hIngreso = DateTime.Parse(r.GetString(4));
        DateTime? hConfirm = r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5));

        r.Close();

        if (esVip)
            return new { ok = false, mensaje = "VIP no requiere pago." };

        if (estado != 2)
            return new { ok = false, mensaje = "Vehículo no está en Zona 2." };

        if (alcoholApto == 0)
            return new { ok = false, mensaje = "Alcoholimetría NO apta." };

        DateTime ahora = DateTime.Now;
        string codigoAlcohol = (alcoholCodigo ?? "").Trim();
        string origenAlcohol = string.IsNullOrWhiteSpace(codigoAlcohol) ? "MANUAL" : "CODIGO";

        RegistrarMultaZona2SiAplica(connection, vehiculoId, hConfirm, ahora);

        TimeSpan t1 = (hConfirm ?? ahora) - hIngreso;
        TimeSpan t2 = ahora - (hConfirm ?? hIngreso);

        int t1Min = (int)Math.Ceiling(t1.TotalMinutes);
        int t2Min = (int)Math.Ceiling(t2.TotalMinutes);
        int valor = CalcularValorPago(connection, t1Min, t2Min);

        int? turnoId = ObtenerTurnoActivo(connection, operario);
        if (turnoId == null)
            return new { ok = false, mensaje = "No hay turno activo." };

        var pago = connection.CreateCommand();
        pago.CommandText = @"
            INSERT INTO Pagos
            (VehiculoId, HoraPago, Tiempo1Min, Tiempo2Min, AlcoholApto, AlcoholCodigo, AlcoholOrigen, AlcoholFechaRegistro, Valor, Operario, TurnoId)
            VALUES ($v, $h, $t1, $t2, 1, $alcoholCodigo, $alcoholOrigen, $alcoholFecha, $val, $op, $turno);
        ";

        pago.Parameters.AddWithValue("$v", vehiculoId);
        pago.Parameters.AddWithValue("$h", ahora.ToString("yyyy-MM-dd HH:mm:ss"));
        pago.Parameters.AddWithValue("$t1", t1Min);
        pago.Parameters.AddWithValue("$t2", t2Min);
        pago.Parameters.AddWithValue("$alcoholCodigo", string.IsNullOrWhiteSpace(codigoAlcohol) ? DBNull.Value : codigoAlcohol);
        pago.Parameters.AddWithValue("$alcoholOrigen", origenAlcohol);
        pago.Parameters.AddWithValue("$alcoholFecha", ahora.ToString("yyyy-MM-dd HH:mm:ss"));
        pago.Parameters.AddWithValue("$val", valor);
        pago.Parameters.AddWithValue("$op", operario);
        pago.Parameters.AddWithValue("$turno", turnoId.Value);
        pago.ExecuteNonQuery();

        var upd = connection.CreateCommand();
        upd.CommandText = "UPDATE Vehiculos SET Estado = 3 WHERE Id = $id";
        upd.Parameters.AddWithValue("$id", vehiculoId);
        upd.ExecuteNonQuery();

        return new
        {
            ok = true,
            mensaje = "Pago registrado (Multa Zona 2 evaluada)",
            valor
        };
    }

    public string? GenerarComprobante(string placa)
    {
        using var connection = db.CreateConnection();
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT
                ES.Nombre,
                ES.Nit,
                ES.Direccion,
                ES.Telefono,
                V.Placa,
                P.HoraPago,
                P.Valor,
                ES.MensajeTicket
            FROM Pagos P
            JOIN Vehiculos V ON V.Id = P.VehiculoId
            JOIN EmpresaSistema ES ON ES.Id = 1
            WHERE V.Placa = $placa
            ORDER BY P.Id DESC
            LIMIT 1;
        ";

        cmd.Parameters.AddWithValue("$placa", placa);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        DateTime horaPago = DateTime.Parse(reader.GetString(5));
        string direccion = reader.IsDBNull(2) ? "" : reader.GetString(2);
        string telefono = reader.IsDBNull(3) ? "" : reader.GetString(3);
        string mensaje = reader.IsDBNull(7) ? "" : reader.GetString(7);

        return $@"{reader.GetString(0)}
        NIT: {reader.GetString(1)}
        {direccion}
        Tel: {telefono}
        -------------------------
        Placa: {reader.GetString(4)}
        -------------------------
        Fecha pago: {horaPago:dd/MM/yyyy}
        Hora pago: {horaPago:HH:mm}
        -------------------------
        VALOR PAGADO: ${reader.GetInt32(6):N0}
        -------------------------
        {mensaje}";
    }

    public PagoPreviewDto? GenerarPreview(PagoPreviewRequestDto dto)
        => GenerarPreview(dto.Placa, dto.ConductorId);

    public PagoPreviewDto? GenerarPreview(string placa, int conductorId)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                V.Estado,
                IFNULL(V.EsVip,0),
                I.HoraIngreso,
                I.HoraConfirmacion,
                E.Nombre
            FROM Vehiculos V
            JOIN Empresas E ON E.Id = V.EmpresaId
            JOIN Ingresos I ON I.VehiculoId = V.Id
            WHERE V.Placa = $placa
              AND I.Cerrado = 0
            ORDER BY I.Id DESC
            LIMIT 1;
        ";
        cmd.Parameters.AddWithValue("$placa", placa);

        using var r = cmd.ExecuteReader();
        if (!r.Read())
            throw new Exception("No hay ingreso activo");

        int estado = r.GetInt32(0);
        bool vip = r.GetInt32(1) == 1;
        DateTime ingreso = DateTime.Parse(r.GetString(2));
        DateTime? confirm = r.IsDBNull(3) ? null : DateTime.Parse(r.GetString(3));
        string empresaVehiculo = r.GetString(4);

        if (vip || estado != 2)
            return null;

        var emp = con.CreateCommand();
        emp.CommandText = @"SELECT Nombre,Nit,Direccion,Telefono FROM EmpresaSistema WHERE Id=1;";
        using var re = emp.ExecuteReader();
        re.Read();

        string empresa = re.GetString(0);
        string nit = re.GetString(1);
        string direccion = re.GetString(2);
        string telefono = re.GetString(3);

        var cond = con.CreateCommand();
        cond.CommandText = "SELECT Nombre FROM Conductores WHERE Id=$id";
        cond.Parameters.AddWithValue("$id", conductorId);

        string conductor = cond.ExecuteScalar()?.ToString() ?? "N/D";

        DateTime ahora = DateTime.Now;
        int t1 = (int)Math.Ceiling(((confirm ?? ahora) - ingreso).TotalMinutes);
        int t2 = (int)Math.Ceiling((ahora - (confirm ?? ingreso)).TotalMinutes);

        var cfg = con.CreateCommand();
        cfg.CommandText = @"SELECT ModoTarifa,ValorFijo,ValorMinutoT1,ValorMinutoT2 FROM SistemaConfig WHERE Id=1;";
        using var rc = cfg.ExecuteReader();
        rc.Read();

        int modo = rc.GetInt32(0);
        int fijo = rc.GetInt32(1);
        int v1 = rc.GetInt32(2);
        int v2 = rc.GetInt32(3);

        int valor = modo switch
        {
            0 => fijo,
            1 => (t1 * v1) + (t2 * v2),
            2 => fijo + (t1 * v1) + (t2 * v2),
            _ => 0
        };

        string modoTxt = modo == 0 ? "Fija" : modo == 1 ? "Tiempo" : "Mixta";

        return new PagoPreviewDto
        {
            Empresa = empresa,
            Nit = nit,
            Direccion = direccion,
            Telefono = telefono,
            Placa = placa,
            EmpresaVehiculo = empresaVehiculo,
            Conductor = conductor,
            HoraIngreso = ingreso,
            HoraConfirmacion = confirm,
            Tiempo1Min = t1,
            Tiempo2Min = t2,
            ModoTarifa = modoTxt,
            Valor = valor
        };
    }

    public List<MultaDto> ListarMultas(DateTime desde, DateTime hasta)
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                M.HoraRegistro,
                V.Placa,
                E.Nombre,
                M.Zona,
                M.MinutosExcedidos,
                M.Valor
            FROM Multas M
            JOIN Vehiculos V ON V.Id = M.VehiculoId
            JOIN Empresas E ON E.Id = V.EmpresaId
            WHERE date(M.HoraRegistro) BETWEEN date($d1) AND date($d2)
            ORDER BY M.HoraRegistro DESC;
        ";

        cmd.Parameters.AddWithValue("$d1", desde.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("$d2", hasta.ToString("yyyy-MM-dd"));

        using var r = cmd.ExecuteReader();
        var lista = new List<MultaDto>();

        while (r.Read())
        {
            lista.Add(new MultaDto(
                DateTime.Parse(r.GetString(0)),
                r.GetString(1),
                r.GetString(2),
                r.GetInt32(3),
                r.GetInt32(4),
                r.GetInt32(5)
            ));
        }

        return lista;
    }

    private static int? ObtenerTurnoActivo(Microsoft.Data.Sqlite.SqliteConnection connection, string operario)
    {
        var turnoCmd = connection.CreateCommand();
        turnoCmd.CommandText = @"
            SELECT Id FROM TurnosOperario
            WHERE Operario = $op AND Activo = 1
            ORDER BY Id DESC LIMIT 1;
        ";
        turnoCmd.Parameters.AddWithValue("$op", operario);

        var turnoIdObj = turnoCmd.ExecuteScalar();
        return turnoIdObj == null ? null : Convert.ToInt32(turnoIdObj);
    }

    private static int CalcularValorPago(Microsoft.Data.Sqlite.SqliteConnection connection, int t1Min, int t2Min)
    {
        var cfg = connection.CreateCommand();
        cfg.CommandText = @"
            SELECT ModoTarifa, ValorFijo, ValorMinutoT1, ValorMinutoT2, MinutosGracia
            FROM SistemaConfig WHERE Id = 1;
        ";

        using var rc = cfg.ExecuteReader();
        rc.Read();

        int modo = rc.GetInt32(0);
        int fijo = rc.GetInt32(1);
        int v1 = rc.GetInt32(2);
        int gracia = rc.GetInt32(4);

        int cobrables = Math.Max(0, (t1Min + t2Min) - gracia);

        return modo switch
        {
            0 => fijo,
            1 => cobrables * v1,
            2 => fijo + cobrables * v1,
            _ => 0
        };
    }

    private static void RegistrarMultaZona2SiAplica(
        Microsoft.Data.Sqlite.SqliteConnection connection,
        int vehiculoId,
        DateTime? hConfirm,
        DateTime ahora)
    {
        if (hConfirm == null)
            return;

        var multaCfg = connection.CreateCommand();
        multaCfg.CommandText = @"
            SELECT
                MultasActivas,
                MultaZona2_Habilitada,
                MultaZona2_TiempoMax,
                MultaZona2_Valor
            FROM SistemaConfig
            WHERE Id = 1;
        ";

        using var rm = multaCfg.ExecuteReader();
        rm.Read();

        bool multasActivas = rm.GetInt32(0) == 1;
        bool zona2Activa = rm.GetInt32(1) == 1;
        int maxZona2 = rm.GetInt32(2);
        int valorZona2 = rm.GetInt32(3);
        rm.Close();

        int minutosZona2 = (int)Math.Ceiling((ahora - hConfirm.Value).TotalMinutes);

        if (!multasActivas || !zona2Activa || minutosZona2 <= maxZona2)
            return;

        int excedidos = minutosZona2 - maxZona2;

        var multa = connection.CreateCommand();
        multa.CommandText = @"
            INSERT INTO Multas
            (VehiculoId, Zona, MinutosExcedidos, Valor, HoraRegistro)
            VALUES ($v, 2, $min, $val, $hora);
        ";

        multa.Parameters.AddWithValue("$v", vehiculoId);
        multa.Parameters.AddWithValue("$min", excedidos);
        multa.Parameters.AddWithValue("$val", valorZona2);
        multa.Parameters.AddWithValue("$hora", ahora.ToString("yyyy-MM-dd HH:mm:ss"));
        multa.ExecuteNonQuery();
    }
}
