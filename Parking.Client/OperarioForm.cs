using Parking.Client.Api;
using Parking.Client.Models;
using Parking.Client.Services;
using System;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class OperarioForm : Form
    {
        private readonly HttpClient http;
        private readonly OperarioApi api;

        private string? placaActual;

        public OperarioForm()
        {
            InitializeComponent();

            var cfg = ConfigService.Load();

            http = new HttpClient
            {
                BaseAddress = new Uri($"http://{cfg.ServerIP}:{cfg.ServerPort}")
            };

            api = new OperarioApi(http);

            this.Load += OperarioForm_Load;

            if (!Session.Logeado || Session.Rol != "OPERARIO")
            {
                MessageBox.Show("Sesión no válida");
                Close();
                return;
            }

            btnRegistrarPago.Enabled = false;
            chkAlcoholApto.Checked = false;
        }

        // =====================================================
        // ✅ ABRIR TURNO AL INICIAR
        // =====================================================
        private async void OperarioForm_Load(object? sender, EventArgs e)
        {
            try
            {
                var response = await http.PostAsync(
                    $"/operario/turno/iniciar/{Session.Usuario}",
                    null
                );

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error al abrir turno: {error}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir el turno.\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // 🔍 BUSCAR PLACA
        // =====================================================
        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            string placa = txtPlaca.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(placa))
            {
                MessageBox.Show("Ingrese una placa", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Consultar ingreso activo
                var info = await api.ConsultarPago(placa);

                if (info == null)
                {
                    var regularizar = MessageBox.Show(
                        "No hay ingreso activo para esta placa.\n\n¿Desea regularizar el ingreso para permitir el pago?",
                        "Ingreso no encontrado",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (regularizar != DialogResult.Yes)
                    {
                        LimpiarFormulario();
                        return;
                    }

                    using var frm = new RegularizarIngresoForm(placa);
                    if (frm.ShowDialog(this) != DialogResult.OK)
                    {
                        LimpiarFormulario();
                        return;
                    }

                    var (ok, mensaje) = await api.RegularizarIngreso(new RegularizarIngresoDto
                    {
                        Placa = placa,
                        Usuario = Session.Usuario ?? "",
                        Motivo = frm.Motivo,
                        Observacion = frm.Observacion
                    });

                    if (!ok)
                    {
                        MessageBox.Show(mensaje, "No se pudo regularizar",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        LimpiarFormulario();
                        return;
                    }

                    MessageBox.Show(mensaje, "Regularizacion",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    info = await api.ConsultarPago(placa);
                    if (info == null)
                    {
                        MessageBox.Show("El ingreso fue regularizado, pero no se pudo consultar el pago.",
                            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        LimpiarFormulario();
                        return;
                    }
                }

                lblInfo.Text =
                    $"Vehículo: {placa}\nIngreso: {info.HoraIngreso:HH:mm:ss}";

                placaActual = placa;

                // Cargar conductores
                await CargarConductores(placa);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                LimpiarFormulario();
            }
        }

        // =====================================================
        // 💳 REGISTRAR PAGO
        // =====================================================
        private async void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            // ✅ VALIDAR PRIMERO
            if (placaActual == null)
            {
                MessageBox.Show("Primero consulte una placa.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbConductor.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un conductor.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!chkAlcoholApto.Checked)
            {
                MessageBox.Show(
                    "Alcoholimetría NO apta.\nNo se permite registrar el pago.",
                    "Bloqueado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // ✅ OBTENER CONDUCTOR SOLO DESPUÉS DE VALIDAR
            if (cmbConductor.SelectedItem is not ConductorItem conductorItem)
            {
                MessageBox.Show("Error interno: conductor inválido.");
                return;
            }

            try
            {
                // ==========================================
                // 1. PREVIEW DEL PAGO
                // ==========================================
                var preview = await api.GetPreviewPago(placaActual, conductorItem.Id);

                if (preview == null)
                {
                    MessageBox.Show(
                        "Este vehículo no está listo para pago.\nDebe estar en Zona 2.",
                        "Pago no permitido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // ==========================================
                // 2. CONFIRMAR PAGO
                // ==========================================
                var frm = new ConfirmarPagoForm();
                frm.CargarDatos(
                    preview.Empresa,
                    preview.Nit,
                    preview.Direccion,
                    preview.Telefono,
                    preview.Placa,
                    preview.EmpresaVehiculo,
                    preview.Conductor,
                    preview.TipoVehiculo,
                    preview.HoraIngreso,
                    preview.HoraConfirmacion,
                    preview.Tiempo1Min,
                    preview.Tiempo2Min,
                    preview.ModoTarifa,
                    preview.Valor
                );

                if (frm.ShowDialog(this) != DialogResult.OK || !frm.Confirmado)
                    return;

                // ==========================================
                // 3. REGISTRAR PAGO EN SERVIDOR
                // ==========================================
                if (string.IsNullOrEmpty(Session.Usuario))
                {
                    MessageBox.Show("Usuario inválido o sesión expirada.");
                    return;
                }
                if (string.IsNullOrEmpty(placaActual))
                {
                    MessageBox.Show("No hay placa seleccionada.");
                    return;
                }

                string alcoholCodigo = txtAlcoholCodigo.Text.Trim();
                var (ok, mensaje, valor) =
                    await api.RegistrarPago(placaActual, 1, Session.Usuario, alcoholCodigo);

                if (!ok)
                {
                    MessageBox.Show(mensaje, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(
                    $"Pago registrado correctamente.\nValor: ${valor:N0}",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // ==========================================
                // 4. IMPRIMIR TICKET
                // ==========================================
                try
                {
                    var textoTicket = await api.GetComprobante(placaActual);

                    if (!string.IsNullOrWhiteSpace(textoTicket))
                    {
                        var printConfig = ConfigService.Load();
                        if (printConfig.AutoPrintTicket)
                        {
                            var printer = new TicketPrinter(textoTicket);
                            printer.Imprimir(printConfig.PrinterName, printConfig.TicketWidthMm);
                        }
                    }
                }
                catch
                {
                    MessageBox.Show(
                        "El pago se registró, pero no se pudo imprimir el ticket.",
                        "Impresión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error inesperado:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // 👤 CARGAR CONDUCTORES
        // =====================================================
        private async Task CargarConductores(string placa)
        {
            cmbConductor.Items.Clear();

            cmbConductor.DisplayMember = "Nombre";
            cmbConductor.ValueMember = "Id";

            var conductores = await api.GetConductoresPorPlaca(placa);

            if (conductores == null || conductores.Count == 0)
            {
                MessageBox.Show(
                    "El vehículo no tiene conductores asignados.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                btnRegistrarPago.Enabled = false;
                return;
            }

            foreach (var c in conductores)
                cmbConductor.Items.Add(c);

            cmbConductor.SelectedIndex = 0;
            txtAlcoholCodigo.Clear();
            txtAlcoholCodigo.Focus();
            btnRegistrarPago.Enabled = true;
        }

        // =====================================================
        // 🧹 LIMPIAR FORMULARIO
        // =====================================================
        private void LimpiarFormulario()
        {
            txtPlaca.Clear();
            lblInfo.Text = "";
            chkAlcoholApto.Checked = false;
            txtAlcoholCodigo.Clear();
            btnRegistrarPago.Enabled = false;
            placaActual = null;
            cmbConductor.Items.Clear();
        }

        // =====================================================
        // 🔧 MENÚ SISTEMA
        // =====================================================
        private void btnSistema_Click(object sender, EventArgs e)
        {
            cmsSistema.Show(btnSistema, new Point(0, btnSistema.Height));
        }

        private void mnuCierreCaja_Click(object sender, EventArgs e)
        {
            var frm = new CierreCajaForm();
            frm.ShowDialog(this);
        }

        private void mnuAperturaManual_Click(object sender, EventArgs e)
        {
            using var frm = new AperturaManualForm();
            frm.ShowDialog(this);
        }

        private void mnuCerrarSesion_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show(
                "¿Desea cerrar la sesión?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (r != DialogResult.Yes)
                return;

            Session.Cerrar();

            Hide();
            new LoginForm().Show();
            Close();
        }
    }
}
