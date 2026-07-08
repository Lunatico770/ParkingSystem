using Parking.Client.Services;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class CierreCajaForm : Form
    {
        private readonly HttpClient http;

        public CierreCajaForm()
        {
            InitializeComponent();

            var cfg = ConfigService.Load();

            http = new HttpClient
            {
                BaseAddress = new Uri($"http://{cfg.ServerIP}:{cfg.ServerPort}")
            };

            InicializarFormulario();
        }

        // =========================
        // Inicializar datos
        // =========================
        private async void InicializarFormulario()
        {
            try
            {
                lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
                dgvResumen.Rows.Clear();

                // Resumen del turno activo
                var data = await http.GetStringAsync(
                    $"/operario/caja/resumen/{Session.Usuario}"
                );


                foreach (var line in data.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    var p = line.Split('|');
                    dgvResumen.Rows.Add(
                        DateTime.Parse(p[0]).ToString("HH:mm"),
                        p[1],
                        p[2],
                        $"${p[3]}"
                    );
                }

                // Total del turno activo
                var total = await http.GetStringAsync(
                    $"/operario/caja/total/{Session.Usuario}"
                );
                lblTotal.Text = $"Total del turno: ${total}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error cargando información de caja:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================
        // Cancelar
        // =========================
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // =========================
        // Confirmar cierre
        // =========================
        private async void btnConfirmar_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show(
                "¿Confirmar cierre de turno?\n\n" +
                "Una vez confirmado, el turno se cerrará.",
                "Confirmar cierre de turno",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (r != DialogResult.Yes)
                return;

            try
            {
                var resp = await http.PostAsync(
                    $"/operario/turno/cerrar/{Session.Usuario}",
                    null
                );

                var texto = await resp.Content.ReadAsStringAsync();

                MessageBox.Show(
                    texto,
                    "Cierre de turno",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cerrar caja:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}
