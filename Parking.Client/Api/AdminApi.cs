using Parking.Client.Models;
using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace Parking.Client.Api;

public class AdminApi
{
    private readonly HttpClient http;

    public AdminApi(HttpClient client)
    {
        http = client;
    }

    // =====================================
    // HELPERS GENERALES (CENTRALIZADOS)
    // =====================================

    private async Task<T?> Get<T>(string url)
    {
        try
        {
            var resp = await http.GetAsync(url);

            if (!resp.IsSuccessStatusCode)
                return default;

            return await resp.Content.ReadFromJsonAsync<T>();
        }
        catch
        {
            return default;
        }
    }

    private async Task<string?> Post(string url, object? body)
    {
        try
        {
            var resp = await http.PostAsJsonAsync(url, body);

            if (!resp.IsSuccessStatusCode)
                return await resp.Content.ReadAsStringAsync();

            return null;
        }
        catch (Exception ex)
        {
            return "Error de conexión: " + ex.Message;
        }
    }
    public async Task<List<VehiculoTagDto>?> ExportarVehiculosTags()
    {
        var res = await http.GetAsync("/admin/exportar/vehiculos-tags");

        if (!res.IsSuccessStatusCode)
            return null;

        var json = await res.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<VehiculoTagDto>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
    private async Task<string?> Put(string url, object? body)
    {
        try
        {
            var resp = await http.PutAsJsonAsync(url, body);

            string contenido = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                return
                    $"HTTP {(int)resp.StatusCode} ({resp.ReasonPhrase})\n\n" +
                    $"Respuesta del servidor:\n{contenido}";
            }

            // Incluso si viene vacío, no es error
            return null;
        }
        catch (Exception ex)
        {
            return "❌ Error de conexión: " + ex.Message;
        }
    }




    // =====================================
    // EMPRESAS
    // =====================================

    public Task<List<EmpresaDto>?> GetEmpresas()
        => Get<List<EmpresaDto>>("/admin/empresas");

    public Task<string?> CrearEmpresa(string nombre)
        => Post("/admin/empresas", new EmpresaCrearDto { nombre = nombre });

    public Task<string?> CambiarEstadoEmpresa(int id, bool activar)
    => Put($"/admin/empresas/{id}/estado",
        new EstadoDto { Activo = activar });

    public Task<string?> EditarEmpresa(int id, string nombre)
        => Put($"/admin/empresas/{id}", new EmpresaEditarDto { nombre = nombre });

    public Task<List<EmpresaDto>?> GetEmpresasActivas()
    => Get<List<EmpresaDto>>("/admin/empresas/activas");


    // =====================================
    // EMPRESA SISTEMA
    // =====================================

    public Task<EmpresaSistemaDto?> GetEmpresaSistema()
        => Get<EmpresaSistemaDto>("/admin/sistema/empresa");

    public Task<string?> GuardarEmpresaSistema(EmpresaSistemaDto dto)
        => Post("/admin/sistema/empresa", dto);

    // =====================================
    // VEHÍCULOS
    // =====================================

    public Task<List<VehiculoDto>?> GetVehiculos()
        => Get<List<VehiculoDto>>("/admin/vehiculos");

    public Task<string?> CrearVehiculo(VehiculoCrearDto dto)
        => Post("/admin/vehiculos", dto);

    public Task<string?> CambiarEstadoVehiculo(int id, bool activar)
    => Put($"/admin/vehiculos/{id}/estado",
        new EstadoDto { Activo = activar });


    public Task<string?> EditarVehiculo(int id, VehiculoEditarDto dto)
        => Put($"/admin/vehiculos/{id}", dto);

    public Task<List<VehiculoDto>?> BuscarVehiculos(string? placa, int? empresaId, int? activo)
    {
        var url = "/admin/vehiculos/buscar?";

        if (!string.IsNullOrWhiteSpace(placa))
            url += $"placa={Uri.EscapeDataString(placa)}&";

        if (empresaId.HasValue)
            url += $"empresaId={empresaId.Value}&";

        if (activo.HasValue)
            url += $"activo={activo.Value}&";

        return Get<List<VehiculoDto>>(url);
    }

    public Task<List<VehiculoPresenteDto>?> GetVehiculosPresentes()
        => Get<List<VehiculoPresenteDto>>("/admin/vehiculos/presentes");

    public async Task<(bool ok, string mensaje, int cantidad)> LimpiarVehiculosPresentes(string usuario, string motivo)
    {
        try
        {
            var response = await http.PostAsJsonAsync("/admin/vehiculos/presentes/limpiar",
                new LimpiarVehiculosPresentesDto
                {
                    Usuario = usuario,
                    Motivo = motivo
                });

            var body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body))
                return (response.IsSuccessStatusCode, response.IsSuccessStatusCode ? "Limpieza ejecutada." : "Error en limpieza.", 0);

            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            bool ok = response.IsSuccessStatusCode &&
                      (!root.TryGetProperty("ok", out var okProp) || okProp.GetBoolean());
            string mensaje = root.TryGetProperty("mensaje", out var msgProp)
                ? msgProp.GetString() ?? body
                : body;
            int cantidad = root.TryGetProperty("cantidad", out var cantProp)
                ? cantProp.GetInt32()
                : 0;

            return (ok, mensaje, cantidad);
        }
        catch (Exception ex)
        {
            return (false, "Error de conexión: " + ex.Message, 0);
        }
    }

    public Task<List<VehiculoComboDto>?> GetVehiculosCombo()
    => Get<List<VehiculoComboDto>>("/admin/vehiculos/combo");


    // =====================================
    // CONDUCTORES
    // =====================================

    public Task<List<ConductorDto>?> GetConductores()
        => Get<List<ConductorDto>>("/admin/conductores");

    public Task<string?> CrearConductor(ConductorCrearDto dto)
        => Post("/admin/conductores", dto);

    public Task<string?> CambiarEstadoConductor(int id, bool activar)
    => Put($"/admin/conductores/{id}/estado",
        new EstadoDto { Activo = activar });


    public Task<string?> AsignarConductorAVehiculo(int vehiculoId, int conductorId, bool activar)
    => Put($"/admin/vehiculos/{vehiculoId}/conductores/{conductorId}/estado",
        new EstadoDto { Activo = activar });

    public Task<List<ExportDto>?> ExportarConductoresVehiculos()
    => Get<List<ExportDto>>("/admin/exportar/conductores-vehiculos");

    public Task<List<ConductorDto>?> BuscarConductores(string? texto)
    {
        var url = "/admin/conductores/buscar";

        if (!string.IsNullOrWhiteSpace(texto))
            url += $"?texto={Uri.EscapeDataString(texto)}";

        return Get<List<ConductorDto>>(url);
    }
    // =====================================
    // CONDUCTORES - NUEVOS MÉTODOS (JSON)
    // =====================================

    /// <summary>
    /// Crea un conductor y lo asigna a una placa (versión JSON)
    /// </summary>
    public async Task<(bool success, string message, int? conductorId)> CrearConductorConPlaca(string placa, string documento, string nombre)
    {
        try
        {
            var request = new { Placa = placa, Documento = documento, Nombre = nombre };
            var response = await http.PostAsJsonAsync("/admin/conductores/crear", request);
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            if (response.IsSuccessStatusCode)
            {
                bool ok = json.GetProperty("ok").GetBoolean();
                string msg = json.GetProperty("mensaje").GetString() ?? "";
                int? id = json.TryGetProperty("conductorId", out var idProp) ? idProp.GetInt32() : null;
                return (ok, msg, id);
            }
            else
            {
                string errorMsg = json.TryGetProperty("mensaje", out var m)
                    ? m.GetString() ?? "Error desconocido"
                    : "Error desconocido";
                return (false, errorMsg, null);
            }
        }
        catch (Exception ex)
        {
            return (false, $"Error de conexión: {ex.Message}", null);
        }
    }

    /// <summary>
    /// Edita un conductor completo y reasigna placa (versión JSON)
    /// </summary>
    public async Task<(bool success, string message)> EditarConductorCompleto(int conductorId, string documento, string nombre, string placa)
    {
        try
        {
            var request = new { Id = conductorId, Documento = documento, Nombre = nombre, Placa = placa };
            var response = await http.PostAsJsonAsync("/admin/conductores/editar/completo", request);
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            if (response.IsSuccessStatusCode)
            {
                bool ok = json.GetProperty("ok").GetBoolean();
                string msg = json.GetProperty("mensaje").GetString() ?? "";
                return (ok, msg);
            }
            else
            {
                string errorMsg = json.TryGetProperty("mensaje", out var m)
                    ? m.GetString() ?? "Error desconocido"
                    : "Error desconocido";
                return (false, errorMsg);
            }
        }
        catch (Exception ex)
        {
            return (false, $"Error de conexión: {ex.Message}");
        }
    }

    private async Task<string?> Delete(string url)
    {
        var resp = await http.DeleteAsync(url);

        if (!resp.IsSuccessStatusCode)
            return await resp.Content.ReadAsStringAsync();

        return null;
    }
    public Task<string?> EliminarConductor(int id)
    => Delete($"/admin/conductores/{id}");


    // =====================================
    // TAGS - ACTUALIZADO para usar el nuevo servicio unificado
    // =====================================

    public Task<List<TagDto>?> GetTags()
        => Get<List<TagDto>>("/admin/tags");

    // NUEVO: Iniciar asignación de tag usando el nuevo endpoint
    public async Task<(bool success, string message)> IniciarAsignacionTag(int vehiculoId, string lector)
    {
        try
        {
            var request = new { VehicleId = vehiculoId, Reader = lector };
            var response = await http.PostAsJsonAsync("/tags/asignar/iniciar", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AssignmentResponse>();
                return (true, result?.Message ?? "Asignación iniciada");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
        }
        catch (Exception ex)
        {
            return (false, $"Error de conexión: {ex.Message}");
        }
    }

    // NUEVO: Cancelar asignación de tag
    public async Task<bool> CancelarAsignacionTag(string lector)
    {
        try
        {
            var response = await http.PostAsync($"/tags/asignar/cancelar/{lector}", null);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // NUEVO: Obtener estado de asignaciones activas
    public async Task<List<AssignmentStatus>?> GetAsignacionesActivas()
    {
        try
        {
            var response = await http.GetAsync("/tags/asignar/estado");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ActiveAssignmentsResponse>();
                return result?.ActiveSessions;
            }
        }
        catch
        {
            // Ignorar errores
        }
        return null;
    }

    // NUEVO: Obtener estado del servicio de tags
    public async Task<ServiceStatus?> GetEstadoServicioTags()
    {
        try
        {
            return await Get<ServiceStatus>("/tags/servicio/estado");
        }
        catch
        {
            return null;
        }
    }

    // =====================================
    // USUARIOS
    // =====================================

    public Task<List<UsuarioDto>?> GetUsuarios()
        => Get<List<UsuarioDto>>("/admin/usuarios");

    public Task<string?> CrearUsuario(UsuarioCrearDto dto)
        => Post("/admin/usuarios", dto);

    public Task<string?> CambiarEstadoUsuario(int id, bool activar)
    => Put($"/admin/usuarios/{id}/estado",
        new EstadoDto { Activo = activar });


    public Task<string?> CambiarRolUsuario(int id, string rol)
        => Post($"/admin/usuarios/rol/{id}/{Uri.EscapeDataString(rol)}", null);



    // =====================================
    // SISTEMA CONFIG
    // =====================================

    public Task<SistemaConfigDto?> GetConfigSistema()
        => Get<SistemaConfigDto>("/admin/sistema/config");

    public Task<string?> GuardarConfigSistema(SistemaConfigDto dto)
        => Put("/admin/sistema/config", dto);

    public async Task<EmpresaSistemaDto?> GetEmpresa()
    {
        try
        {
            return await http.GetFromJsonAsync<EmpresaSistemaDto>(
                "/admin/sistema/empresa"
            );
        }
        catch
        {
            return null;
        }
    }


    // =====================================
    // CLAVES
    // =====================================

    public Task<string?> CambiarClave(CambiarClaveDto dto)
        => Post("/admin/usuario/cambiar-clave", dto);

    public Task<string?> CambiarClaveOperario(CambiarClaveDto dto)
        => Post("/operario/cambiar-clave", dto);

    // =====================================
    // CONTABILIDAD
    // =====================================

    public Task<List<PagoDto>?> GetPagos(string desde, string hasta)
        => Get<List<PagoDto>>(
            $"/admin/contabilidad/pagos/{desde}/{hasta}"
        );


    public async Task<List<CajaDto>?> GetCajas()
    {
        try
        {
            return await http.GetFromJsonAsync<List<CajaDto>>("/admin/cajas");
        }
        catch
        {
            return null;
        }
    }

    public Task<List<CajaDto>?> GetCajas(string desde, string hasta)
    => Get<List<CajaDto>>($"/admin/cajas/{desde}/{hasta}");

    public Task<List<AuditoriaEventoDto>?> GetAuditoria(string desde, string hasta, string? usuario, string? accion)
    {
        var url = $"/admin/auditoria?desde={Uri.EscapeDataString(desde)}&hasta={Uri.EscapeDataString(hasta)}";

        if (!string.IsNullOrWhiteSpace(usuario))
            url += $"&usuario={Uri.EscapeDataString(usuario)}";

        if (!string.IsNullOrWhiteSpace(accion))
            url += $"&accion={Uri.EscapeDataString(accion)}";

        return Get<List<AuditoriaEventoDto>>(url);
    }

    public Task<string?> RegistrarAuditoria(string usuario, string accion, string? placa, string motivo, string observacion)
        => Post("/admin/auditoria/evento", new
        {
            usuario,
            accion,
            placa,
            motivo,
            observacion
        });

    public Task<List<EmpresaQrDto>?> GetEmpresaQrs()
        => Get<List<EmpresaQrDto>>("/admin/torniquetes/qrs");

    public async Task<(bool ok, string mensaje)> IniciarAsignacionQrEmpresa(int empresaId, int torniquete, string usuario)
    {
        try
        {
            var response = await http.PostAsync(
                $"/admin/torniquetes/qrs/{empresaId}/asignar/iniciar?torniquete={torniquete}&usuario={Uri.EscapeDataString(usuario)}",
                null);
            var body = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(body))
                return (response.IsSuccessStatusCode, response.IsSuccessStatusCode ? "Modo asignación iniciado." : "Error iniciando asignación.");

            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            string mensaje = root.TryGetProperty("mensaje", out var msg) ? msg.GetString() ?? body : body;

            return (response.IsSuccessStatusCode, mensaje);
        }
        catch (Exception ex)
        {
            return (false, "Error de conexión: " + ex.Message);
        }
    }

    public Task<List<TorniqueteConteoDto>?> GetConteosTorniquetes(string desde, string hasta)
        => Get<List<TorniqueteConteoDto>>($"/admin/torniquetes/conteos/{desde}/{hasta}");


    // =====================================
    // MULTAS
    // =====================================

    public Task<List<MultaDto>?> GetMultas(string desde, string hasta)
    => Get<List<MultaDto>>($"/admin/multas/{desde}/{hasta}");


}

// =====================================
// CLASES NUEVAS para el servicio unificado
// =====================================

public class AssignmentResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class ActiveAssignmentsResponse
{
    public ServiceStatus? ServiceStatus { get; set; }
    public List<AssignmentStatus>? ActiveSessions { get; set; }
}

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
    public int TotalReads { get; set; }
    public int ActiveAssignments { get; set; }
    public TimeSpan Uptime { get; set; }
}
