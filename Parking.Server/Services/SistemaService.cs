using Parking.Server.Data;
using Parking.Server.Models;

namespace Parking.Server.Services;

public sealed class SistemaService
{
    private readonly DbConnectionFactory db;
    private readonly AuditoriaService auditoria;

    public SistemaService(DbConnectionFactory db, AuditoriaService auditoria)
    {
        this.db = db;
        this.auditoria = auditoria;
    }

    public SistemaConfigDto? ObtenerConfig()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT
                ModoTarifa,
                ValorMinutoT1,
                ValorMinutoT2,
                ValorFijo,
                MultasActivas,
                ControllerIP,
                ControllerPort,
                ControllerSN,
                TorniqueteControllerIP,
                TorniqueteControllerPort,
                TorniqueteControllerSN,
                IFNULL(MultaZona1_Habilitada, 0),
                IFNULL(MultaZona1_TiempoMax, 10),
                IFNULL(MultaZona1_Valor, 5000),
                IFNULL(MultaZona2_Habilitada, 0),
                IFNULL(MultaZona2_TiempoMax, 30),
                IFNULL(MultaZona2_Valor, 10000),
                IFNULL(MultaZona3_Habilitada, 0),
                IFNULL(MultaZona3_TiempoMax, 10),
                IFNULL(MultaZona3_Valor, 5000)
            FROM SistemaConfig WHERE Id = 1";

        using var r = cmd.ExecuteReader();
        if (!r.Read())
            return null;

        return new SistemaConfigDto
        {
            ModoTarifa = r.GetInt32(0),
            ValorMinutoT1 = r.GetInt32(1),
            ValorMinutoT2 = r.GetInt32(2),
            ValorFijo = r.GetInt32(3),
            MultasActivas = r.GetInt32(4) == 1,
            ControllerIP = r.GetString(5),
            ControllerPort = r.GetInt32(6),
            ControllerSN = r.GetInt64(7),
            TorniqueteControllerIP = r.GetString(8),
            TorniqueteControllerPort = r.GetInt32(9),
            TorniqueteControllerSN = r.GetInt64(10),
            MultaZona1_Habilitada = r.GetInt32(11) == 1,
            MultaZona1_TiempoMax = r.GetInt32(12),
            MultaZona1_Valor = r.GetInt32(13),
            MultaZona2_Habilitada = r.GetInt32(14) == 1,
            MultaZona2_TiempoMax = r.GetInt32(15),
            MultaZona2_Valor = r.GetInt32(16),
            MultaZona3_Habilitada = r.GetInt32(17) == 1,
            MultaZona3_TiempoMax = r.GetInt32(18),
            MultaZona3_Valor = r.GetInt32(19)
        };
    }

    public (bool ok, string mensaje, int filasActualizadas) GuardarConfig(SistemaConfigDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ControllerIP))
            return (false, "IP inválida", 0);

        if (dto.ControllerPort <= 0)
            return (false, "Puerto inválido", 0);

        if (dto.ControllerSN <= 0)
            return (false, "Serial inválido", 0);

        using var con = db.CreateConnection();
        con.Open();

        var anterior = ObtenerConfig();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            UPDATE SistemaConfig SET
                ModoTarifa = $modo,
                ValorMinutoT1 = $v1,
                ValorMinutoT2 = $v2,
                ValorFijo = $fijo,
                MultasActivas = $multas,
                ControllerIP = $ip,
                ControllerPort = $port,
                ControllerSN = $sn,
                TorniqueteControllerIP = $tip,
                TorniqueteControllerPort = $tport,
                TorniqueteControllerSN = $tsn,
                MultaZona1_Habilitada = $z1h,
                MultaZona1_TiempoMax = $z1t,
                MultaZona1_Valor = $z1v,
                MultaZona2_Habilitada = $z2h,
                MultaZona2_TiempoMax = $z2t,
                MultaZona2_Valor = $z2v,
                MultaZona3_Habilitada = $z3h,
                MultaZona3_TiempoMax = $z3t,
                MultaZona3_Valor = $z3v
            WHERE Id = 1;
        ";

        cmd.Parameters.AddWithValue("$modo", dto.ModoTarifa);
        cmd.Parameters.AddWithValue("$v1", dto.ValorMinutoT1);
        cmd.Parameters.AddWithValue("$v2", dto.ValorMinutoT2);
        cmd.Parameters.AddWithValue("$fijo", dto.ValorFijo);
        cmd.Parameters.AddWithValue("$multas", dto.MultasActivas ? 1 : 0);
        cmd.Parameters.AddWithValue("$ip", dto.ControllerIP);
        cmd.Parameters.AddWithValue("$port", dto.ControllerPort);
        cmd.Parameters.AddWithValue("$sn", dto.ControllerSN);
        cmd.Parameters.AddWithValue("$tip", dto.TorniqueteControllerIP);
        cmd.Parameters.AddWithValue("$tport", dto.TorniqueteControllerPort);
        cmd.Parameters.AddWithValue("$tsn", dto.TorniqueteControllerSN);
        cmd.Parameters.AddWithValue("$z1h", dto.MultaZona1_Habilitada ? 1 : 0);
        cmd.Parameters.AddWithValue("$z1t", dto.MultaZona1_TiempoMax);
        cmd.Parameters.AddWithValue("$z1v", dto.MultaZona1_Valor);
        cmd.Parameters.AddWithValue("$z2h", dto.MultaZona2_Habilitada ? 1 : 0);
        cmd.Parameters.AddWithValue("$z2t", dto.MultaZona2_TiempoMax);
        cmd.Parameters.AddWithValue("$z2v", dto.MultaZona2_Valor);
        cmd.Parameters.AddWithValue("$z3h", dto.MultaZona3_Habilitada ? 1 : 0);
        cmd.Parameters.AddWithValue("$z3t", dto.MultaZona3_TiempoMax);
        cmd.Parameters.AddWithValue("$z3v", dto.MultaZona3_Valor);

        int filas = cmd.ExecuteNonQuery();

        if (anterior != null)
        {
            if (CambioTarifas(anterior, dto))
            {
                auditoria.Registrar(
                    "ADMIN",
                    "CAMBIAR_TARIFAS",
                    null,
                    "Cambio de tarifas",
                    $"Modo: {anterior.ModoTarifa}->{dto.ModoTarifa}. Fijo: {anterior.ValorFijo}->{dto.ValorFijo}. T1: {anterior.ValorMinutoT1}->{dto.ValorMinutoT1}. T2: {anterior.ValorMinutoT2}->{dto.ValorMinutoT2}");
            }

            if (CambioMultas(anterior, dto))
            {
                auditoria.Registrar(
                    "ADMIN",
                    "CAMBIAR_CONFIG_MULTAS",
                    null,
                    "Cambio de configuración de multas",
                    $"Activas: {anterior.MultasActivas}->{dto.MultasActivas}. Z1: {anterior.MultaZona1_Habilitada}/{anterior.MultaZona1_TiempoMax}/{anterior.MultaZona1_Valor}->{dto.MultaZona1_Habilitada}/{dto.MultaZona1_TiempoMax}/{dto.MultaZona1_Valor}. Z2: {anterior.MultaZona2_Habilitada}/{anterior.MultaZona2_TiempoMax}/{anterior.MultaZona2_Valor}->{dto.MultaZona2_Habilitada}/{dto.MultaZona2_TiempoMax}/{dto.MultaZona2_Valor}. Z3: {anterior.MultaZona3_Habilitada}/{anterior.MultaZona3_TiempoMax}/{anterior.MultaZona3_Valor}->{dto.MultaZona3_Habilitada}/{dto.MultaZona3_TiempoMax}/{dto.MultaZona3_Valor}");
            }
        }
        return (true, "Configuración guardada correctamente", filas);
    }

    private static bool CambioTarifas(SistemaConfigDto anterior, SistemaConfigDto nuevo)
    {
        return anterior.ModoTarifa != nuevo.ModoTarifa
            || anterior.ValorFijo != nuevo.ValorFijo
            || anterior.ValorMinutoT1 != nuevo.ValorMinutoT1
            || anterior.ValorMinutoT2 != nuevo.ValorMinutoT2;
    }

    private static bool CambioMultas(SistemaConfigDto anterior, SistemaConfigDto nuevo)
    {
        return anterior.MultasActivas != nuevo.MultasActivas
            || anterior.MultaZona1_Habilitada != nuevo.MultaZona1_Habilitada
            || anterior.MultaZona1_TiempoMax != nuevo.MultaZona1_TiempoMax
            || anterior.MultaZona1_Valor != nuevo.MultaZona1_Valor
            || anterior.MultaZona2_Habilitada != nuevo.MultaZona2_Habilitada
            || anterior.MultaZona2_TiempoMax != nuevo.MultaZona2_TiempoMax
            || anterior.MultaZona2_Valor != nuevo.MultaZona2_Valor
            || anterior.MultaZona3_Habilitada != nuevo.MultaZona3_Habilitada
            || anterior.MultaZona3_TiempoMax != nuevo.MultaZona3_TiempoMax
            || anterior.MultaZona3_Valor != nuevo.MultaZona3_Valor;
    }

    public EmpresaSistemaDto? ObtenerEmpresa()
    {
        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT Nombre, Nit, Direccion, Telefono, MensajeTicket
            FROM EmpresaSistema
            WHERE Id = 1;
        ";

        using var r = cmd.ExecuteReader();
        if (!r.Read())
            return null;

        return new EmpresaSistemaDto
        {
            Nombre = r.GetString(0),
            Nit = r.GetString(1),
            Direccion = r.GetString(2),
            Telefono = r.GetString(3),
            MensajeTicket = r.GetString(4)
        };
    }

    public string? GuardarEmpresa(EmpresaSistemaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return "Nombre inválido";

        using var con = db.CreateConnection();
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            UPDATE EmpresaSistema
            SET
                Nombre = $nombre,
                Nit = $nit,
                Direccion = $dir,
                Telefono = $tel,
                MensajeTicket = $msg
            WHERE Id = 1;
        ";

        cmd.Parameters.AddWithValue("$nombre", dto.Nombre);
        cmd.Parameters.AddWithValue("$nit", dto.Nit);
        cmd.Parameters.AddWithValue("$dir", dto.Direccion);
        cmd.Parameters.AddWithValue("$tel", dto.Telefono);
        cmd.Parameters.AddWithValue("$msg", dto.MensajeTicket);
        cmd.ExecuteNonQuery();

        return null;
    }
}
