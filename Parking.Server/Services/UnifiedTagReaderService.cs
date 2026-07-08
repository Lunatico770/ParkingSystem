using Microsoft.Data.Sqlite;
using Parking.Server.Data;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Parking.Server.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using WG3000_COMM.Core;

public class UnifiedTagReaderService : BackgroundService
{
    private readonly ParkingEngine _engine;
    private readonly TagsService _tags;
    private readonly TorniquetesService _torniquetes;
    private readonly ILogger<UnifiedTagReaderService> _logger;

    // Controladoras físicas
    private wgMjController? _controller;
    private wgMjController? _turnstileController;
    private wgWatchingService? _watching;

    // Estado del servicio
    private bool _isRunning = false;
    private string _controllerIP = "";
    private int _controllerPort;
    private long _controllerSN;
    private string _turnstileControllerIP = "";
    private int _turnstileControllerPort;
    private long _turnstileControllerSN;


    // Modo asignación
    private readonly ConcurrentDictionary<string, AssignmentSession> _assignmentSessions = new();

    // Configuración de lectores
    private readonly Dictionary<string, int> _readerMapping = new()
    {
        { "ingreso", 1 },
        { "confirmacion", 2 },
        { "salida", 3 }
    };

    // Para estadísticas
    private int _totalReads = 0;
    private int _turnstileReads = 0;
    private DateTime _serviceStartTime;

    public UnifiedTagReaderService(
        ParkingEngine engine,
        TagsService tags,
        TorniquetesService torniquetes,
        ILogger<UnifiedTagReaderService> logger)
    {
        _engine = engine;
        _tags = tags;
        _torniquetes = torniquetes;
        _logger = logger;
    }

    // Clase para sesiones de asignación
    private class AssignmentSession
    {
        public int VehicleId { get; set; }
        public string AllowedReader { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public string Status { get; set; } = "Pending";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _serviceStartTime = DateTime.Now;
        _logger.LogWarning("Servicio de lectura de tags iniciado.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                InicializarLectores();

                while (!stoppingToken.IsCancellationRequested)
                {
                    CleanupExpiredSessions();
                    await Task.Delay(5000, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en servicio de lectura. Se reintentará en 10 segundos.");
                DetenerLectores();
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }

        DetenerLectores();
        _logger.LogWarning("Servicio de lectura de tags detenido.");
    }

    private void InicializarLectores()
    {
        DetenerLectores();
        LoadControllerConfig();

        if (_controllerSN > int.MaxValue)
            throw new Exception("ControllerSN vehicular demasiado grande para wgMjController");

        _controller = new wgMjController
        {
            ControllerSN = Convert.ToInt32(_controllerSN),
            IP = _controllerIP,
            PORT = _controllerPort
        };

        var controllers = new Dictionary<int, wgMjController>
        {
            { _controller.ControllerSN, _controller }
        };

        if (_turnstileControllerSN > 0)
        {
            if (_turnstileControllerSN > int.MaxValue)
                throw new Exception("ControllerSN de torniquetes demasiado grande para wgMjController");

            _turnstileController = new wgMjController
            {
                ControllerSN = Convert.ToInt32(_turnstileControllerSN),
                IP = _turnstileControllerIP,
                PORT = _turnstileControllerPort
            };

            controllers[_turnstileController.ControllerSN] = _turnstileController;
        }

        _watching = new wgWatchingService();
        _watching.EventHandler += HandleControllerEvent;
        _watching.WatchingController = controllers;
        _isRunning = true;

        _logger.LogWarning($"Controladora vehicular configurada: {_controllerIP}:{_controllerPort}");
        if (_turnstileController != null)
            _logger.LogWarning($"Controladora de torniquetes configurada: {_turnstileControllerIP}:{_turnstileControllerPort}");
    }

    private void DetenerLectores()
    {
        _isRunning = false;
        if (_watching != null)
            _watching.EventHandler -= HandleControllerEvent;

        _watching = null;
        _controller = null;
        _turnstileController = null;
    }

    private void LoadControllerConfig()
    {
        try
        {
            using var con = new SqliteConnection(SqliteConnectionHelper.BuildConnectionString(Path.Combine(AppContext.BaseDirectory, "Data", "parking.db")));

            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = @"
            SELECT ControllerIP,
                   ControllerPort,
                   ControllerSN,
                   TorniqueteControllerIP,
                   TorniqueteControllerPort,
                   TorniqueteControllerSN
            FROM SistemaConfig
            WHERE Id = 1;
        ";

            using var r = cmd.ExecuteReader();

            if (r.Read())
            {
                _controllerIP = r.GetString(0);
                _controllerPort = r.GetInt32(1);
                _controllerSN = r.GetInt64(2);
                _turnstileControllerIP = r.GetString(3);
                _turnstileControllerPort = r.GetInt32(4);
                _turnstileControllerSN = r.GetInt64(5);

                _logger.LogDebug(
                    $"Config cargada desde BD: vehicular {_controllerIP}:{_controllerPort} SN={_controllerSN}; torniquetes {_turnstileControllerIP}:{_turnstileControllerPort} SN={_turnstileControllerSN}"
                );
            }
            else
            {
                _controllerIP = "192.168.1.25";
                _controllerPort = 60000;
                _controllerSN = 423141843;
                _turnstileControllerIP = "192.168.1.26";
                _turnstileControllerPort = 60000;
                _turnstileControllerSN = 423141844;

                _logger.LogWarning(
                    "No existe configuración en SistemaConfig. Usando valores por defecto."
                );
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo cargar configuración de controladoras desde BD");
        }
    }



    private void HandleControllerEvent(string raw)
    {
        try
        {
            var record = new wgMjControllerSwipeRecord(raw);

            if (record.CardID <= 0)
            {
                _logger.LogDebug($"Lectura con CardID inválido: {record.CardID}");
                return;
            }

            string tagCode = record.CardID.ToString();
            int doorNumber = record.DoorNo;

            Interlocked.Increment(ref _totalReads);

            if (_turnstileController != null && record.ControllerSN == _turnstileController.ControllerSN)
            {
                ProcessTurnstileReading(tagCode, doorNumber);
                return;
            }

            if (_controller != null && record.ControllerSN != _controller.ControllerSN)
            {
                _logger.LogWarning($"Lectura recibida desde controladora no configurada: SN={record.ControllerSN}");
                return;
            }

            string readerName = GetReaderName(doorNumber);

            _logger.LogDebug($"Tag detectado: {tagCode} en {readerName} (Puerta {doorNumber})");

            // Determinar qué hacer con la lectura
            if (IsTagAssignmentSessionActiveForReader(readerName))
            {
                ProcessAssignmentReading(tagCode, readerName);
            }
            else
            {
                ProcessNormalReading(tagCode, readerName);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error procesando evento de controladora: {raw}");
        }
    }

    private void ProcessTurnstileReading(string codigoWiegand, int doorNumber)
    {
        try
        {
            int torniquete = GetTurnstileNumber(doorNumber);
            if (torniquete == 0)
            {
                _logger.LogWarning($"Puerta de torniquete no configurada: {doorNumber}");
                return;
            }

            Interlocked.Increment(ref _turnstileReads);

            var result = _torniquetes.ProcesarLecturaWiegand(codigoWiegand, torniquete);
            _logger.LogDebug($"Lectura torniquete {torniquete}: {codigoWiegand} - {result.mensaje}");

            if (result.ok && result.accion == "abrir")
                AbrirTorniquete(torniquete);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error procesando lectura de torniquete - Codigo: {codigoWiegand}");
        }
    }

    private void ProcessNormalReading(string tagCode, string readerName)
    {
        try
        {
            _logger.LogDebug($"🔍 Procesando lectura normal - Tag: {tagCode}, Lector: {readerName}");

            // Usar el método interno en lugar del que devuelve IResult
            var result = _engine.ProcesarLecturaInterna(tagCode, readerName);

            // Registrar resultado
            _logger.LogDebug($"Resultado lectura: Tag {tagCode} - {result.Mensaje}");

            // Si debe abrir la puerta, llamar al método de apertura
            if (result.Ok && result.Accion == "abrir")
            {
                _logger.LogDebug($"Abriendo puerta para {readerName} - {result.Placa}");
                AbrirPuerta(readerName);
            }
            else if (!result.Ok)
            {
                _logger.LogDebug($"Lectura denegada: {result.Mensaje}");
                // Opcional: Activar alarma o notificación
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error en procesamiento normal de lectura - Tag: {tagCode}");
        }
    }

    private void ProcessAssignmentReading(string tagCode, string readerName)
    {
        try
        {
            if (!_assignmentSessions.TryGetValue(readerName, out var session))
            {
                _logger.LogWarning($"⚠️ Sesión de asignación no encontrada para lector: {readerName}");
                return;
            }

            _logger.LogInformation($"🎯 Asignando tag {tagCode} al vehículo {session.VehicleId} en lector {readerName}");

            // Asignar el tag al vehículo
            var result = _tags.AsignarDirecto(tagCode, session.VehicleId, readerName);

            if (result.ok)
            {
                session.Status = "Completed";
                _logger.LogInformation($"✅ Tag {tagCode} asignado exitosamente al vehículo {session.VehicleId}");

                // Opcional: Abrir la puerta automáticamente después de asignar
                AbrirPuerta(readerName);
            }
            else
            {
                session.Status = "Failed";
                _logger.LogError($"❌ Error asignando tag: {result.mensaje}");
            }

            // Remover sesión después de procesar (exitosa o fallida)
            _assignmentSessions.TryRemove(readerName, out _);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error en asignación de tag: {tagCode}");
        }
    }

    private void CleanupExpiredSessions()
    {
        var now = DateTime.Now;
        var expired = new List<string>();

        foreach (var kvp in _assignmentSessions)
        {
            if ((now - kvp.Value.StartTime).TotalSeconds > 30) // 30 segundos de timeout
            {
                expired.Add(kvp.Key);
                _logger.LogWarning($"⌛ Sesión de asignación expirada para lector: {kvp.Key}");
            }
        }

        foreach (var key in expired)
        {
            _assignmentSessions.TryRemove(key, out _);
        }
    }

    private string GetReaderName(int doorNo)
    {
        foreach (var kvp in _readerMapping)
        {
            if (kvp.Value == doorNo)
                return kvp.Key;
        }

        return $"desconocido_{doorNo}";
    }

    private static int GetTurnstileNumber(int doorNo)
    {
        return doorNo switch
        {
            1 => 1,
            2 => 2,
            _ => 0
        };
    }

    // ========== API PÚBLICA ==========

    public bool AbrirPuerta(string readerName)
    {
        try
        {
            if (_controller == null)
            {
                _logger.LogError("❌ Controlador no inicializado");
                return false;
            }

            if (!_readerMapping.TryGetValue(readerName.ToLower(), out int door))
            {
                _logger.LogError($"❌ Lector '{readerName}' no válido");
                return false;
            }

            // Verificar conectividad primero
            if (string.IsNullOrWhiteSpace(_controllerIP) || !PingHost(_controllerIP))
            {
                _logger.LogError($"❌ No se puede alcanzar la IP {_controllerIP}");
                return false;
            }

            _logger.LogDebug($"Intentando apertura puerta {door} ({readerName})");

            int result = _controller.RemoteOpenDoorIP(door);

            bool success = result > 0;

            if (success)
            {
                _logger.LogDebug($"Apertura exitosa - {readerName}");
            }
            else
            {
                _logger.LogError($"❌ Apertura fallida - Código: {result}, {readerName}");
            }

            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"💥 Error en AbrirPuerta: {readerName}");
            return false;
        }
    }

    public bool AbrirTorniquete(int torniquete)
    {
        try
        {
            if (_turnstileController == null)
            {
                _logger.LogError("Controladora de torniquetes no inicializada");
                return false;
            }

            if (torniquete is < 1 or > 2)
            {
                _logger.LogError($"Torniquete no válido: {torniquete}");
                return false;
            }

            if (string.IsNullOrWhiteSpace(_turnstileControllerIP) || !PingHost(_turnstileControllerIP))
            {
                _logger.LogError($"No se puede alcanzar la IP {_turnstileControllerIP}");
                return false;
            }

            int result = _turnstileController.RemoteOpenDoorIP(torniquete);
            bool success = result > 0;

            if (!success)
                _logger.LogError($"Apertura de torniquete fallida - Código: {result}, torniquete {torniquete}");

            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error en AbrirTorniquete: {torniquete}");
            return false;
        }
    }

    public bool StartTagAssignment(int vehicleId, string readerName)
    {
        try
        {
            // Validar lector
            if (!_readerMapping.ContainsKey(readerName.ToLower()))
            {
                _logger.LogError($"❌ Lector no válido: {readerName}");
                return false;
            }

            readerName = readerName.ToLower();

            // Crear o actualizar sesión
            var session = new AssignmentSession
            {
                VehicleId = vehicleId,
                AllowedReader = readerName,
                StartTime = DateTime.Now,
                Status = "Waiting"
            };

            _assignmentSessions[readerName] = session;

            _logger.LogInformation($"🔐 Modo asignación iniciado - Vehículo: {vehicleId}, Lector: {readerName}");

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error iniciando asignación de tag");
            return false;
        }
    }

    public void CancelTagAssignment(string readerName)
    {
        try
        {
            if (_assignmentSessions.TryRemove(readerName.ToLower(), out var session))
            {
                _logger.LogInformation($"❌ Asignación cancelada para lector: {readerName}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error cancelando asignación");
        }
    }

    public bool IsTagAssignmentSessionActiveForReader(string readerName)
    {
        return _assignmentSessions.ContainsKey(readerName.ToLower());
    }

    public List<AssignmentStatus> GetAssignmentSessions()
    {
        var sessions = new List<AssignmentStatus>();

        foreach (var kvp in _assignmentSessions)
        {
            sessions.Add(new AssignmentStatus
            {
                Reader = kvp.Key,
                VehicleId = kvp.Value.VehicleId,
                StartTime = kvp.Value.StartTime,
                Status = kvp.Value.Status,
                ElapsedSeconds = (DateTime.Now - kvp.Value.StartTime).TotalSeconds
            });
        }

        return sessions;
    }

    public ServiceStatus GetServiceStatus()
    {
        return new ServiceStatus
        {
            IsRunning = _isRunning,
            ControllerIP = _controllerIP,
            TurnstileControllerIP = _turnstileControllerIP,
            TotalReads = _totalReads,
            TurnstileReads = _turnstileReads,
            ActiveAssignments = _assignmentSessions.Count,
            Uptime = DateTime.Now - _serviceStartTime
        };
    }

    private bool PingHost(string ipAddress)
    {
        try
        {
            using var ping = new Ping();
            var reply = ping.Send(ipAddress, 2000);
            return reply != null && reply.Status == IPStatus.Success;
        }
        catch
        {
            return false;
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogWarning("Deteniendo servicio de lectura de tags...");
        await base.StopAsync(cancellationToken);
    }
}

// Clases de estado para API
public class AssignmentStatus
{
    public string Reader { get; set; } = string.Empty;
    public int VehicleId { get; set; }
    public DateTime StartTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public double ElapsedSeconds { get; set; }
}

public class ServiceStatus
{
    public bool IsRunning { get; set; }
    public string ControllerIP { get; set; } = string.Empty;
    public string TurnstileControllerIP { get; set; } = string.Empty;
    public int TotalReads { get; set; }
    public int TurnstileReads { get; set; }
    public int ActiveAssignments { get; set; }
    public TimeSpan Uptime { get; set; }
}


