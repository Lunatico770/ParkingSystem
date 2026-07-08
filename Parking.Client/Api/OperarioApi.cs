using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Parking.Client.Models;

namespace Parking.Client.Api
{
    public class OperarioApi
    {
        private readonly HttpClient _http;

        public OperarioApi(HttpClient client)
        {
            _http = client;
        }

        private async Task<T?> Get<T>(string url)
        {
            var resp = await _http.GetAsync(url);

            if (!resp.IsSuccessStatusCode)
            {
                var error = await resp.Content.ReadAsStringAsync();
                throw new Exception($"Error {resp.StatusCode}: {error}");
            }

            return await resp.Content.ReadFromJsonAsync<T>();
        }

        // Turno
        public async Task<bool> IniciarTurno(string operario)
        {
            try
            {
                var response = await _http.PostAsync($"/operario/turno/iniciar/{operario}", null);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        // Consultas
        public async Task<ConsultaPagoResult?> ConsultarPago(string placa)
        {
            try
            {
                var response = await _http.GetAsync($"/admin/pagos/consulta/{placa}");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<ConsultaPagoResult>();
            }
            catch { return null; }
        }

        public async Task<PagoPreviewDto?> GetPreviewPago(string placa, int conductorId)
        {
            try
            {
                var request = new { placa, conductorId };
                var response = await _http.PostAsJsonAsync("/admin/pagos/preview", request);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("No se puede pagar:\n" + error);
                    return null;
                }

                return await response.Content.ReadFromJsonAsync<PagoPreviewDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado:\n" + ex.Message);
                return null;
            }
        }



        public async Task<(bool ok, string? mensaje, int valor)> RegistrarPago(string placa, int alcoholApto, string operario, string? alcoholCodigo)
        {
            try
            {
                var request = new { placa, alcoholApto, operario, alcoholCodigo };
                var response = await _http.PostAsJsonAsync("/admin/pagos", request);
                var json = await response.Content.ReadFromJsonAsync<JsonElement>();

                if (response.IsSuccessStatusCode)
                {
                    bool ok = json.GetProperty("ok").GetBoolean();
                    string? mensaje = json.TryGetProperty("mensaje", out var m) ? m.GetString() : null;
                    int valor = json.TryGetProperty("valor", out var v) ? v.GetInt32() : 0;
                    return (ok, mensaje, valor);
                }
                else
                {
                    string? error = json.TryGetProperty("mensaje", out var m) ? m.GetString() : "Error desconocido";
                    return (false, error, 0);
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error de conexión: {ex.Message}", 0);
            }
        }

        public async Task<(bool ok, string mensaje)> RegularizarIngreso(RegularizarIngresoDto dto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/operario/regularizar-ingreso", dto);
                var body = await response.Content.ReadAsStringAsync();
                string mensaje = body;

                if (!string.IsNullOrWhiteSpace(body))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(body);
                        if (doc.RootElement.TryGetProperty("mensaje", out var m))
                            mensaje = m.GetString() ?? body;
                    }
                    catch
                    {
                        mensaje = body;
                    }
                }

                return (response.IsSuccessStatusCode, mensaje);
            }
            catch (Exception ex)
            {
                return (false, $"Error de conexión: {ex.Message}");
            }
        }

        public async Task<string?> GetComprobante(string placa)
        {
            try
            {
                var response = await _http.GetAsync($"/admin/pagos/comprobante/{placa}");
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsStringAsync();
            }
            catch { }
            return null;
        }

        public async Task<List<ConductorItem>?> GetConductoresPorPlaca(string placa)
        {
            return await Get<List<ConductorItem>>($"/conductores/{placa}");
        }
    }
}
