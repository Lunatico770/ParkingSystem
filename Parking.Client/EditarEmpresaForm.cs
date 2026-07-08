using System.Net.Http;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class EditarEmpresaForm : Form
    {
        private readonly string empresaId;
        private readonly HttpClient http = new HttpClient();

        public EditarEmpresaForm(string id, string nombre)
        {
            InitializeComponent();
            empresaId = id;
            txtNombre.Text = nombre;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) return;

            await http.PostAsync(
                $"/admin/empresas/editar/{empresaId}/{txtNombre.Text}",
                null);

            Close();
        }
    }
}
