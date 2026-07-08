using Parking.Client.Api;
using System.Net.Http;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class EditarConductorForm : Form
    {
        private readonly int _conductorId;
        private readonly AdminApi _api;

        public EditarConductorForm(AdminApi api, int conductorId, string documento, string nombre, string placaActual)
        {
            InitializeComponent();

            _api = api;
            _conductorId = conductorId;
            txtDocumento.Text = documento;
            txtNombre.Text = nombre;

            CargarVehiculos(placaActual);
        }

        private async void CargarVehiculos(string? placaActual)
        {
            try
            {
                var vehiculos = await _api.GetVehiculosCombo();
                if (vehiculos == null || vehiculos.Count == 0)
                    return;

                cmbVehiculo.DisplayMember = "placa";
                cmbVehiculo.ValueMember = "id";
                cmbVehiculo.DataSource = vehiculos;

                if (!string.IsNullOrWhiteSpace(placaActual))
                {
                    var seleccionado = vehiculos
                        .FirstOrDefault(v => v.placa == placaActual);

                    if (seleccionado != null)
                        cmbVehiculo.SelectedValue = seleccionado.id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando vehículos: " + ex.Message);
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumento.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                cmbVehiculo.SelectedItem == null)
            {
                MessageBox.Show("Complete todos los campos", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener la placa seleccionada (no el ID)
            var vehiculoSeleccionado = cmbVehiculo.SelectedItem as dynamic;
            string placa = vehiculoSeleccionado.placa;

            var (success, message) = await _api.EditarConductorCompleto(
                _conductorId,
                txtDocumento.Text.Trim(),
                txtNombre.Text.Trim(),
                placa
            );

            if (success)
            {
                MessageBox.Show(message, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show($"Error: {message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
