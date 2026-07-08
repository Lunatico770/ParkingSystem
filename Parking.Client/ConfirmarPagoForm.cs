using System;
using System.Windows.Forms;

namespace Parking.Client
{
    public partial class ConfirmarPagoForm : Form
    {
        // Resultado de la confirmación
        public bool Confirmado { get; private set; } = false;

        public ConfirmarPagoForm()
        {
            InitializeComponent();

            // Valores por defecto (evita nulls visuales)
            LimpiarLabels();
        }

        // ============================
        // LIMPIAR (SEGURIDAD VISUAL)
        // ============================
        private void LimpiarLabels()
        {
            lblEmpresaValor.Text = "";
            lblNitValor.Text = "";
            lblDireccionValor.Text = "";
            lblTelefonoValor.Text = "";

            lblPlacaValor.Text = "";
            lblEmpresaVehiculoValor.Text = "";
            lblConductorValor.Text = "";
            lblTipoValor.Text = "";

            lblHoraIngresoValor.Text = "";
            lblHoraConfirmacionValor.Text = "";
            lblTiempo1Valor.Text = "";
            lblTiempo2Valor.Text = "";

            lblModoTarifaValor.Text = "";
            lblValorValor.Text = "";
        }

        // ============================
        // CARGAR DATOS EN PANTALLA
        // ============================
        public void CargarDatos(
            // Parqueadero
            string empresa,
            string nit,
            string direccion,
            string telefono,

            // Vehículo
            string placa,
            string empresaVehiculo,
            string conductor,
            string tipoVehiculo,

            // Tiempos
            DateTime horaIngreso,
            DateTime? horaConfirmacion,
            int tiempo1Min,
            int tiempo2Min,

            // Pago
            string modoTarifa,
            int valor
        )
        {
            lblEmpresaValor.Text = empresa;
            lblNitValor.Text = nit;
            lblDireccionValor.Text = direccion;
            lblTelefonoValor.Text = telefono;

            lblPlacaValor.Text = placa;
            lblEmpresaVehiculoValor.Text = empresaVehiculo;
            lblConductorValor.Text = conductor;
            lblTipoValor.Text = tipoVehiculo;

            lblHoraIngresoValor.Text = horaIngreso.ToString("HH:mm:ss");
            lblHoraConfirmacionValor.Text =
                horaConfirmacion?.ToString("HH:mm:ss") ?? "-";

            lblTiempo1Valor.Text = $"{tiempo1Min} min";
            lblTiempo2Valor.Text = $"{tiempo2Min} min";

            lblModoTarifaValor.Text = modoTarifa;
            lblValorValor.Text = $"${valor:N0}";

        }

        // ============================
        // CONFIRMAR
        // ============================
        private void BtnConfirmar_Click(object? sender, EventArgs e)
        {
            var r = MessageBox.Show(
                "¿Confirmar el pago y registrar la transacción?",
                "Confirmar pago",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (r != DialogResult.Yes)
                return;

            Confirmado = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        // ============================
        // CANCELAR
        // ============================
        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            Confirmado = false;
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
