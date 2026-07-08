namespace Parking.Server.Services;

using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Parking.Server.Models;

public class ParkingEngine
{
    private readonly string _dbPath;

    private Dictionary<int, DateTime> ingresoEnEspera = new();
    private Dictionary<int, DateTime> confirmacionEnEspera = new();
    private Dictionary<int, DateTime> salidaEnEspera = new();
    private readonly Dictionary<string, DateTime> ultimaAuditoriaOperativa = new();


    private string? ultimoCodigoWiegand;
    private DateTime? horaUltimaLectura;

    private int? vehiculoEnAsignacion;
    private string? lectorAsignacionPermitido;
    private bool modoAsignacionActivo;
    private DateTime? inicioAsignacion;

    public ParkingEngine(string dbPath)
    {
        _dbPath = dbPath;
    }

    private SqliteConnection OpenDb()
    {
        return new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(_dbPath));
    }

    public string? ObtenerPlacaPorTag(string codigo)
    {
        using var connection = OpenDb();
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT V.Placa
            FROM Tags T
            JOIN Vehiculos V ON V.Id = T.VehiculoId
            WHERE T.CodigoWiegand = $codigo
              AND T.Activo = 1
              AND V.Activo = 1;
        ";

        cmd.Parameters.AddWithValue("$codigo", codigo);

        return cmd.ExecuteScalar() as string;
    }

    public LecturaResultado ProcesarLecturaInterna(string codigo, string origen)
    {
        try
        {
            // Buscar placa por tag
            var placa = ObtenerPlacaPorTag(codigo);

            if (placa == null)
            {
                return new LecturaResultado
                {
                    Ok = false,
                    Accion = "denegar",
                    Mensaje = "TAG no registrado",
                    TagCode = codigo,
                    ReaderName = origen
                };
            }

            _logger?.LogInformation($"Vehículo encontrado: {placa} para tag {codigo}");

            // Usamos los métodos INTERNOS (no los que devuelven IResult)
            return origen switch
            {
                "ingreso" => EjecutarLector1Interno(placa),
                "confirmacion" => EjecutarLector2Interno(placa),
                "salida" => EjecutarLector3Interno(placa),
                _ => new LecturaResultado
                {
                    Ok = false,
                    Accion = "denegar",
                    Mensaje = "Origen inválido",
                    TagCode = codigo,
                    ReaderName = origen
                }
            };
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"Error procesando lectura interna: {codigo} en {origen}");

            return new LecturaResultado
            {
                Ok = false,
                Accion = "error",
                Mensaje = $"Error interno: {ex.Message}",
                TagCode = codigo,
                ReaderName = origen
            };
        }
    }
    private IResult ConvertirResultado(LecturaResultado resultado)
    {
        if (resultado.Ok && resultado.Accion == "abrir")
        {
            return Results.Ok(new
            {
                ok = true,
                accion = "abrir",
                mensaje = resultado.Mensaje,
                placa = resultado.Placa
            });
        }
        else
        {
            return Results.Ok(new
            {
                ok = false,
                accion = resultado.Accion,
                mensaje = resultado.Mensaje,
                placa = resultado.Placa
            });
        }
    }
    
    private LecturaResultado EjecutarLector1Interno(string placa)
    {
        using var connection = OpenDb();
        connection.Open();

        var buscar = connection.CreateCommand();
        buscar.CommandText = @"
        SELECT Id, Estado, Activo, EsVip
        FROM Vehiculos
        WHERE Placa = $p;
    ";
        buscar.Parameters.AddWithValue("$p", placa);

        using var r = buscar.ExecuteReader();

        if (!r.Read())
            return new LecturaResultado
            {
                Ok = false,
                Accion = "denegar",
                Mensaje = "Vehículo no existe",
                Placa = placa
            };

        int vehiculoId = r.GetInt32(0);
        int estado = r.GetInt32(1);
        bool activo = r.GetInt32(2) == 1;
        bool esVip = r.GetInt32(3) == 1;

        r.Close();

        if (!activo)
            return new LecturaResultado
            {
                Ok = false,
                Accion = "denegar",
                Mensaje = "Vehículo deshabilitado",
                Placa = placa
            };

        // ✅ VIP → SOLO ABRIR, NO REGISTRAR NADA
        if (esVip)
            return new LecturaResultado
            {
                Ok = true,
                Accion = "abrir",
                Mensaje = "VIP autorizado (sin registro)",
                Placa = placa,
                VehiculoId = vehiculoId
            };

        // Normal solo entra si está FUERA
        if (estado != 0)
            return new LecturaResultado
            {
                Ok = false,
                Accion = "denegar",
                Mensaje = "Vehículo no puede ingresar",
                Placa = placa,
                VehiculoId = vehiculoId
            };

        // Registrar ingreso real Zona 1
        var ins = connection.CreateCommand();
        ins.CommandText = @"
        INSERT INTO Ingresos (VehiculoId, HoraIngreso, Cerrado)
        VALUES ($id, $hora, 0);
    ";
        ins.Parameters.AddWithValue("$id", vehiculoId);
        ins.Parameters.AddWithValue("$hora",
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        ins.ExecuteNonQuery();

        // Estado → ENTRANDO (Zona 1)
        var upd = connection.CreateCommand();
        upd.CommandText = "UPDATE Vehiculos SET Estado = 1 WHERE Id = $id";
        upd.Parameters.AddWithValue("$id", vehiculoId);
        upd.ExecuteNonQuery();

        return new LecturaResultado
        {
            Ok = true,
            Accion = "abrir",
            Mensaje = "Ingreso registrado (Zona 1)",
            Placa = placa,
            VehiculoId = vehiculoId
        };
    }
    public IResult EjecutarLector1(string placa)
    {
        var resultado = EjecutarLector1Interno(placa);
        return ConvertirResultado(resultado);
    }


    // Método auxiliar para convertir LecturaResultado a IResult


    // Método interno para EjecutarLector2
    private LecturaResultado EjecutarLector2Interno(string placa)
    {
        using var connection = OpenDb();
        connection.Open();

        var buscar = connection.CreateCommand();
        buscar.CommandText = @"
        SELECT Id, Estado, Activo, EsVip
        FROM Vehiculos
        WHERE Placa = $p;
    ";
        buscar.Parameters.AddWithValue("$p", placa);

        using var r = buscar.ExecuteReader();
        if (!r.Read())
            return new LecturaResultado
            {
                Ok = false,
                Accion = "denegar",
                Mensaje = $"Vehículo {placa} no existe",
                Placa = placa
            };

        int id = r.GetInt32(0);
        int estado = r.GetInt32(1);
        bool activo = r.GetInt32(2) == 1;
        bool esVip = r.GetInt32(3) == 1;
        r.Close();

        if (!activo)
            return new LecturaResultado
            {
                Ok = false,
                Accion = "denegar",
                Mensaje = "Vehículo deshabilitado",
                Placa = placa
            };

        // VIP → SOLO ABRIR
        if (esVip)
            return new LecturaResultado
            {
                Ok = true,
                Accion = "abrir",
                Mensaje = "VIP autorizado (sin registro)",
                Placa = placa
            };

        // Debe estar en Zona 1
        if (estado != 1)
        {
            Auditar(
                "SISTEMA",
                "VEHICULO_CONFIRMACION_ESTADO_INVALIDO",
                placa,
                "Vehículo intentando confirmar sin estado correcto",
                $"Estado actual: {estado}. Estado requerido: 1.");

            return new LecturaResultado
            {
                Ok = false,
                Accion = "denegar",
                Mensaje = "Vehículo no está en Zona 1",
                Placa = placa
            };
        }

        DateTime ahora = DateTime.Now;

        // =====================================================
        // ✅ 1. OBTENER HORA INGRESO ACTIVA
        // =====================================================
        var cmdIngreso = connection.CreateCommand();
        cmdIngreso.CommandText = @"
        SELECT HoraIngreso
        FROM Ingresos
        WHERE VehiculoId = $id AND Cerrado = 0
        ORDER BY Id DESC
        LIMIT 1;
    ";
        cmdIngreso.Parameters.AddWithValue("$id", id);

        var horaIngresoStr = cmdIngreso.ExecuteScalar()?.ToString();

        if (horaIngresoStr != null)
        {
            DateTime horaIngreso = DateTime.Parse(horaIngresoStr);

            int minutosZona1 = (int)Math.Ceiling((ahora - horaIngreso).TotalMinutes);

            // =====================================================
            // ✅ 2. LEER CONFIG MULTA ZONA 1
            // =====================================================
            var cfg = connection.CreateCommand();
            cfg.CommandText = @"
            SELECT MultasActivas,
                   MultaZona1_Habilitada,
                   MultaZona1_TiempoMax,
                   MultaZona1_Valor
            FROM SistemaConfig
            WHERE Id = 1;
        ";

            using var rcfg = cfg.ExecuteReader();
            rcfg.Read();

            bool multasActivas = rcfg.GetInt32(0) == 1;
            bool zona1Activa = rcfg.GetInt32(1) == 1;
            int maxZona1 = rcfg.GetInt32(2);
            int valorZona1 = rcfg.GetInt32(3);

            rcfg.Close();

            // =====================================================
            // ✅ 3. GENERAR MULTA SI EXCEDE
            // =====================================================
            if (multasActivas && zona1Activa && minutosZona1 > maxZona1)
            {
                int excedidos = minutosZona1 - maxZona1;

                var multa = connection.CreateCommand();
                multa.CommandText = @"
                INSERT INTO Multas
                (VehiculoId, Zona, MinutosExcedidos, Valor, HoraRegistro)
                VALUES ($v, 1, $min, $val, $h);
            ";

                multa.Parameters.AddWithValue("$v", id);
                multa.Parameters.AddWithValue("$min", excedidos);
                multa.Parameters.AddWithValue("$val", valorZona1);
                multa.Parameters.AddWithValue("$h", ahora.ToString("yyyy-MM-dd HH:mm:ss"));

                multa.ExecuteNonQuery();
            }
        }

        // =====================================================
        // ✅ 4. REGISTRAR CONFIRMACIÓN (HoraConfirmacion)
        // =====================================================
        var updIngreso = connection.CreateCommand();
        updIngreso.CommandText = @"
        UPDATE Ingresos
        SET HoraConfirmacion = $hora
        WHERE Id = (
            SELECT Id FROM Ingresos
            WHERE VehiculoId = $id AND Cerrado = 0
            ORDER BY Id DESC
            LIMIT 1
        );
    ";
        updIngreso.Parameters.AddWithValue("$hora", ahora.ToString("yyyy-MM-dd HH:mm:ss"));
        updIngreso.Parameters.AddWithValue("$id", id);
        updIngreso.ExecuteNonQuery();

        // =====================================================
        // ✅ 5. ESTADO → ZONA 2
        // =====================================================
        var updEstado = connection.CreateCommand();
        updEstado.CommandText = "UPDATE Vehiculos SET Estado = 2 WHERE Id = $id";
        updEstado.Parameters.AddWithValue("$id", id);
        updEstado.ExecuteNonQuery();

        return new LecturaResultado
        {
            Ok = true,
            Accion = "abrir",
            Mensaje = "Paso a Zona 2 registrado (Multa Zona 1 evaluada)",
            Placa = placa,
            VehiculoId = id
        };
    }


    // Método original EjecutarLector2 (para HTTP) que ahora usa el interno
    public IResult EjecutarLector2(string placa)
{
    var resultado = EjecutarLector2Interno(placa);
    return ConvertirResultado(resultado);
}

// Método interno para EjecutarLector3
private LecturaResultado EjecutarLector3Interno(string placa)
{
    using var connection = OpenDb();
    connection.Open();

    var buscar = connection.CreateCommand();
    buscar.CommandText = @"
        SELECT Id, Estado, Activo, EsVip
        FROM Vehiculos
        WHERE Placa = $p;
    ";
    buscar.Parameters.AddWithValue("$p", placa);

    using var r = buscar.ExecuteReader();
    if (!r.Read())
        return new LecturaResultado
        {
            Ok = false,
            Accion = "denegar",
            Mensaje = $"Vehículo {placa} no existe",
            Placa = placa
        };

    int id = r.GetInt32(0);
    int estado = r.GetInt32(1);
    bool activo = r.GetInt32(2) == 1;
    bool esVip = r.GetInt32(3) == 1;
    r.Close();

    if (!activo)
        return new LecturaResultado
        {
            Ok = false,
            Accion = "denegar",
            Mensaje = "Vehículo deshabilitado",
            Placa = placa
        };

    // ✅ VIP → SOLO ABRIR (sin DB)
    if (esVip)
        return new LecturaResultado
        {
            Ok = true,
            Accion = "abrir",
            Mensaje = "Salida VIP directa (sin registro)",
            Placa = placa
        };

    // Solo PAGADOS
    if (estado != 3)
    {
        Auditar(
            "SISTEMA",
            "VEHICULO_SALIDA_PAGO_INVALIDO",
            placa,
            "Vehículo con pago inválido intentando salir",
            $"Estado actual: {estado}. Estado requerido para salida: 3.");

        return new LecturaResultado
        {
            Ok = false,
            Accion = "denegar",
            Mensaje = "Vehículo no tiene pago válido",
            Placa = placa
        };
    }

        // =====================================================
        // ✅ MULTA ZONA 3 (Pago → Salida)
        // =====================================================

        var ahora = DateTime.Now;

        // Buscar último pago
        var cmdPago = connection.CreateCommand();
        cmdPago.CommandText = @"
    SELECT HoraPago
    FROM Pagos
    WHERE VehiculoId = $id
    ORDER BY Id DESC
    LIMIT 1;
";
        cmdPago.Parameters.AddWithValue("$id", id);

        var horaPagoStr = cmdPago.ExecuteScalar()?.ToString();

        if (horaPagoStr != null)
        {
            DateTime horaPago = DateTime.Parse(horaPagoStr);

            int minutosZona3 =
                (int)Math.Ceiling((ahora - horaPago).TotalMinutes);

            // Config multa zona 3
            var cfg = connection.CreateCommand();
            cfg.CommandText = @"
        SELECT MultasActivas,
               MultaZona3_Habilitada,
               MultaZona3_TiempoMax,
               MultaZona3_Valor
        FROM SistemaConfig
        WHERE Id = 1;
    ";

            using var rcfg = cfg.ExecuteReader();
            rcfg.Read();

            bool multasActivas = rcfg.GetInt32(0) == 1;
            bool habilitada = rcfg.GetInt32(1) == 1;
            int max = rcfg.GetInt32(2);
            int valor = rcfg.GetInt32(3);

            if (multasActivas && habilitada && minutosZona3 > max)
            {
                int excedidos = minutosZona3 - max;

                var multa = connection.CreateCommand();
                multa.CommandText = @"
            INSERT INTO Multas
            (VehiculoId, Zona, MinutosExcedidos, Valor, HoraRegistro)
            VALUES ($v, 3, $min, $val, $h);
        ";

                multa.Parameters.AddWithValue("$v", id);
                multa.Parameters.AddWithValue("$min", excedidos);
                multa.Parameters.AddWithValue("$val", valor);
                multa.Parameters.AddWithValue("$h",
                    ahora.ToString("yyyy-MM-dd HH:mm:ss"));

                multa.ExecuteNonQuery();
            }
        }


        // Cerrar ingreso activo
        var cerrarIngreso = connection.CreateCommand();
    cerrarIngreso.CommandText = @"
        UPDATE Ingresos
        SET Cerrado = 1
        WHERE VehiculoId = $id
          AND Cerrado = 0;
    ";
    cerrarIngreso.Parameters.AddWithValue("$id", id);
    cerrarIngreso.ExecuteNonQuery();

    // Estado → FUERA
    var updEstado = connection.CreateCommand();
    updEstado.CommandText = "UPDATE Vehiculos SET Estado = 0 WHERE Id = $id";
    updEstado.Parameters.AddWithValue("$id", id);
    updEstado.ExecuteNonQuery();

    return new LecturaResultado
    {
        Ok = true,
        Accion = "abrir",
        Mensaje = "Salida registrada correctamente",
        Placa = placa,
        VehiculoId = id
    };
}

// Método original EjecutarLector3 (para HTTP) que ahora usa el interno
public IResult EjecutarLector3(string placa)
{
    var resultado = EjecutarLector3Interno(placa);
    return ConvertirResultado(resultado);
}
    public IResult ProcesarLectura(string codigo, string origen)
    {
        ultimoCodigoWiegand = codigo;
        horaUltimaLectura = DateTime.Now;

        Console.WriteLine($"📥 TAG recibido: {codigo} ({origen})");

        // ⏱ Expiración asignación
        if (modoAsignacionActivo && inicioAsignacion != null)
        {
            if ((DateTime.Now - inicioAsignacion.Value).TotalSeconds > 30)
            {
                modoAsignacionActivo = false;
                vehiculoEnAsignacion = null;
                lectorAsignacionPermitido = null;
                inicioAsignacion = null;

                return Results.Ok(new { ok = false, mensaje = "Asignación expirada" });
            }
        }

        // 🔐 Modo asignación
        if (modoAsignacionActivo)
            return AsignarTag(codigo, origen);

        // 🟢 Modo normal
        var placa = ObtenerPlacaPorTag(codigo);

        if (placa == null)
            return Results.Ok(new { ok = false, accion = "denegar", mensaje = "TAG no registrado" });

        return origen switch
        {
            "ingreso" => EjecutarLector1(placa),
            "confirmacion" => EjecutarLector2(placa),
            "salida" => EjecutarLector3(placa),
            _ => Results.BadRequest(new { ok = false, mensaje = "Origen inválido" })
        };
    }
    private IResult AsignarTag(string codigo, string origen)
    {
        if (origen != lectorAsignacionPermitido)
            return Results.Ok(new { ok = false, mensaje = "Lector no permitido" });

        using var con = OpenDb();
        con.Open();

        // Desactivar anterior
        var desactivar = con.CreateCommand();
        desactivar.CommandText = "UPDATE Tags SET Activo=0 WHERE VehiculoId=$id;";
        desactivar.Parameters.AddWithValue("$id", vehiculoEnAsignacion);
        desactivar.ExecuteNonQuery();

        // Insertar nuevo
        var ins = con.CreateCommand();
        ins.CommandText = @"
        INSERT INTO Tags (VehiculoId, CodigoWiegand, Tipo, Activo, FechaAsignacion)
        VALUES ($vehiculoId, $codigo, $tipo, 1, $fecha)
        ON CONFLICT(CodigoWiegand)
        DO UPDATE SET VehiculoId=excluded.VehiculoId,
                      Tipo=excluded.Tipo,
                      Activo=1,
                      FechaAsignacion=excluded.FechaAsignacion;
    ";

        ins.Parameters.AddWithValue("$vehiculoId", vehiculoEnAsignacion);
        ins.Parameters.AddWithValue("$codigo", codigo);
        ins.Parameters.AddWithValue("$tipo", origen);
        ins.Parameters.AddWithValue("$fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        ins.ExecuteNonQuery();

        modoAsignacionActivo = false;

        return Results.Ok(new { ok = true, accion = "abrir", mensaje = "TAG asignado" });
    }
    public IResult ObtenerUltimaLectura()
    {
        if (ultimoCodigoWiegand == null)
            return Results.NotFound("No hay lecturas");

        return Results.Ok(new
        {
            codigo = ultimoCodigoWiegand,
            hora = horaUltimaLectura
        });
    }
    public IResult IniciarAsignacionTag(int vehiculoId, string lector)
    {
        vehiculoEnAsignacion = vehiculoId;
        lectorAsignacionPermitido = lector;
        modoAsignacionActivo = true;
        inicioAsignacion = DateTime.Now;

        Console.WriteLine($"🔐 Modo asignación iniciado: Vehículo={vehiculoId}, lector={lector}");

        return Results.Ok(new
        {
            ok = true,
            mensaje = $"Modo asignación activo. Vehículo {vehiculoId}, lector permitido: {lector}"
        });
    }
    


    private ILogger? _logger;

    public void SetLogger(ILogger logger)
    {
        _logger = logger;
    }

    private void Auditar(string usuario, string accion, string? placa, string motivo, string observacion)
    {
        try
        {
            string clave = $"{accion}|{placa}|{observacion}";
            lock (ultimaAuditoriaOperativa)
            {
                if (ultimaAuditoriaOperativa.TryGetValue(clave, out var ultima) &&
                    (DateTime.Now - ultima).TotalSeconds < 30)
                {
                    return;
                }

                ultimaAuditoriaOperativa[clave] = DateTime.Now;
            }

            using var connection = OpenDb();
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO AuditoriaEventos
                    (Fecha, Usuario, Accion, Placa, Motivo, Observacion)
                VALUES
                    ($fecha, $usuario, $accion, $placa, $motivo, $observacion);
            ";
            cmd.Parameters.AddWithValue("$fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("$usuario", usuario);
            cmd.Parameters.AddWithValue("$accion", accion);
            cmd.Parameters.AddWithValue("$placa", string.IsNullOrWhiteSpace(placa) ? DBNull.Value : placa);
            cmd.Parameters.AddWithValue("$motivo", motivo);
            cmd.Parameters.AddWithValue("$observacion", observacion);
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, $"No se pudo registrar auditoría: {accion}");
        }
    }
}


