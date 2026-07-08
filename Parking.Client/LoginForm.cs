using Parking.Client.Services;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class LoginForm : Form
    {
        private HttpClient http;

        public LoginForm()
        {
            InitializeComponent();

            http = CreateHttpClient();
        }

        private static HttpClient CreateHttpClient()
        {
            var cfg = ConfigService.Load();

            return new HttpClient
            {
                BaseAddress = new Uri($"http://{cfg.ServerIP}:{cfg.ServerPort}"),
                Timeout = TimeSpan.FromSeconds(8)
            };
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var data = new
            {
                Usuario = txtUsuario.Text,
                Password = txtPassword.Text
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage res;
            try
            {
                res = await http.PostAsync("/auth/login", content);
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    $"No se pudo conectar con el servidor en {http.BaseAddress}.\n\n" +
                    "Verifique que Parking.Server esté iniciado y que la IP/puerto sean correctos.",
                    "Servidor no disponible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show(
                    $"El servidor en {http.BaseAddress} no respondió a tiempo.\n\n" +
                    "Verifique la red, el firewall o que Parking.Server esté ejecutándose.",
                    "Tiempo de espera agotado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!res.IsSuccessStatusCode)
            {
                var error = await res.Content.ReadAsStringAsync();
                MessageBox.Show($"Error: {error}");
                return;
            }

            var body = await res.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(body);

            bool ok = doc.RootElement.GetProperty("ok").GetBoolean();

            if (!ok)
            {
                MessageBox.Show(
                    doc.RootElement.GetProperty("mensaje").GetString() ?? "Error"
                );
                return;
            }

            string rol = doc.RootElement.GetProperty("rol").GetString() ?? "";
            Session.Iniciar(txtUsuario.Text, rol);

            // ===============================
            // 🔥 MANEJO CORRECTO DE FORMULARIOS
            // ===============================
            this.Hide();

            Form siguiente;

            if (rol == "ADMIN")
                siguiente = new AdminForm();
            else
                siguiente = new OperarioForm();

            // 🔑 cuando se cierre el siguiente formulario → cerrar toda la app
            siguiente.FormClosed += (s, args) => Application.Exit();

            siguiente.Show();
        }

        // ===============================
        // 🔥 ASEGURA CIERRE TOTAL SI CIERRAN LOGIN
        // ===============================
        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConfigServidor_Click(object sender, EventArgs e)
        {
            using var form = new ServidorConfigForm();
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            http.Dispose();
            http = CreateHttpClient();

            MessageBox.Show(
                $"Servidor configurado en {http.BaseAddress}",
                "Configuracion guardada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
