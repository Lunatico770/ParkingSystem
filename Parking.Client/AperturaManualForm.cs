using Parking.Client.Services;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class AperturaManualForm : Form
    {
        private readonly HttpClient http;

        public AperturaManualForm()
        {
            InitializeComponent();
            var cfg = ConfigService.Load();
            http = new HttpClient
            {
                BaseAddress = new Uri($"http://{cfg.ServerIP}:{cfg.ServerPort}")
            };
            
        }

        // =========================
        // MÉTODO CENTRAL
        // =========================
        private async Task AbrirAsync(string origen)
        {
            var r = MessageBox.Show(
                $"¿Confirmar apertura manual ({origen.ToUpper()})?",
                "Confirmar apertura",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (r != DialogResult.Yes)
                return;

            try
            {
                var resp = await http.PostAsync(
                     $"/operario/apertura/manual/{origen}/{Session.Usuario}",
                     null
                 );


                var texto = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        texto,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                MessageBox.Show(
                    "Barrera abierta correctamente",
                    "Apertura manual",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }

        // =========================
        // BOTONES
        // =========================
        private async void btnEntrada_Click(object sender, EventArgs e)
        {
            await AbrirAsync("ingreso");
        }

        private async void btnConfirmacion_Click(object sender, EventArgs e)
        {
            await AbrirAsync("confirmacion");
        }

        private async void btnSalida_Click(object sender, EventArgs e)
        {
            await AbrirAsync("salida");
        }
    }
}
