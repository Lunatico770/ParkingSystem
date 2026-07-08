using System;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class RegularizarIngresoForm : Form
    {
        public string Motivo => cmbMotivo.Text.Trim();
        public string Observacion => txtObservacion.Text.Trim();

        public RegularizarIngresoForm(string placa)
        {
            InitializeComponent();
            txtPlaca.Text = placa;
            cmbMotivo.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Motivo))
            {
                MessageBox.Show("Seleccione un motivo.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
