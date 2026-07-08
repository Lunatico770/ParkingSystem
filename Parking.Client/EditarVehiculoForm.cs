using System.Net.Http;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class EditarVehiculoForm : Form
    {
        private readonly string vehiculoId;
        private readonly HttpClient http = new HttpClient();

        public EditarVehiculoForm(string id, string placa)
        {
            InitializeComponent();
            vehiculoId = id;
            txtPlaca.Text = placa;
            Load += EditarVehiculoForm_Load;
        }

        private async void EditarVehiculoForm_Load(object? sender, EventArgs e)
        {
            var data = await http.GetStringAsync("/admin/empresas");

            foreach (var l in data.Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(l)) continue;
                var p = l.Split('|');
                cmbEmpresa.Items.Add(new { Id = p[0], Nombre = p[1] });
            }

            cmbEmpresa.DisplayMember = "Nombre";
            cmbEmpresa.ValueMember = "Id";
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbEmpresa.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtPlaca.Text))
                return;

            var empresaId = cmbEmpresa.SelectedItem
                .GetType()
                .GetProperty("Id")!
                .GetValue(cmbEmpresa.SelectedItem)!
                .ToString();

            await http.PostAsync(
                $"/admin/vehiculos/editar/{vehiculoId}/{txtPlaca.Text}/{empresaId}",
                null);

            Close();
        }
    }
}
