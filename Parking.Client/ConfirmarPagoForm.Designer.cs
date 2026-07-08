using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Parking.Client
{
    partial class ConfirmarPagoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpSistema = new GroupBox();
            lblEmpresaValor = new Label();
            lblNitValor = new Label();
            lblDireccionValor = new Label();
            lblTelefonoValor = new Label();
            grpVehiculo = new GroupBox();
            lblPlacaValor = new Label();
            lblEmpresaVehiculoValor = new Label();
            lblConductorValor = new Label();
            lblTipoValor = new Label();
            grpTiempos = new GroupBox();
            lblHoraIngresoValor = new Label();
            lblHoraConfirmacionValor = new Label();
            lblTiempo1Valor = new Label();
            lblTiempo2Valor = new Label();
            grpPago = new GroupBox();
            lblModoTarifaValor = new Label();
            lblValorValor = new Label();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            grpSistema.SuspendLayout();
            grpVehiculo.SuspendLayout();
            grpTiempos.SuspendLayout();
            grpPago.SuspendLayout();
            SuspendLayout();
            // 
            // grpSistema
            // 
            grpSistema.Controls.Add(lblEmpresaValor);
            grpSistema.Controls.Add(lblNitValor);
            grpSistema.Controls.Add(lblDireccionValor);
            grpSistema.Controls.Add(lblTelefonoValor);
            grpSistema.Location = new Point(12, 12);
            grpSistema.Name = "grpSistema";
            grpSistema.Size = new Size(260, 120);
            grpSistema.TabIndex = 0;
            grpSistema.TabStop = false;
            grpSistema.Text = "Datos del parqueadero";
            // 
            // lblEmpresaValor
            lblEmpresaValor.AutoSize = true;
            lblEmpresaValor.Location = new Point(10, 20);
            lblEmpresaValor.Name = "lblEmpresaValor";
            lblEmpresaValor.TabIndex = 0;

            // lblNitValor
            lblNitValor.AutoSize = true;
            lblNitValor.Location = new Point(10, 40);
            lblNitValor.Name = "lblNitValor";
            lblNitValor.TabIndex = 1;

            // lblDireccionValor
            lblDireccionValor.AutoSize = true;
            lblDireccionValor.Location = new Point(10, 60);
            lblDireccionValor.Name = "lblDireccionValor";
            lblDireccionValor.TabIndex = 2;

            // lblTelefonoValor
            lblTelefonoValor.AutoSize = true;
            lblTelefonoValor.Location = new Point(10, 80);
            lblTelefonoValor.Name = "lblTelefonoValor";
            lblTelefonoValor.TabIndex = 3;

            // 
            // grpVehiculo
            // 
            grpVehiculo.Controls.Add(lblPlacaValor);
            grpVehiculo.Controls.Add(lblEmpresaVehiculoValor);
            grpVehiculo.Controls.Add(lblConductorValor);
            grpVehiculo.Controls.Add(lblTipoValor);
            grpVehiculo.Location = new Point(12, 140);
            grpVehiculo.Name = "grpVehiculo";
            grpVehiculo.Size = new Size(260, 120);
            grpVehiculo.TabIndex = 1;
            grpVehiculo.TabStop = false;
            grpVehiculo.Text = "Datos del vehículo";
            // 
            // lblPlacaValor
            // 
            lblPlacaValor.Location = new Point(10, 20);
            lblPlacaValor.Name = "lblPlacaValor";
            lblPlacaValor.Size = new Size(100, 23);
            lblPlacaValor.TabIndex = 0;
            // 
            // lblEmpresaVehiculoValor
            // 
            lblEmpresaVehiculoValor.Location = new Point(10, 40);
            lblEmpresaVehiculoValor.Name = "lblEmpresaVehiculoValor";
            lblEmpresaVehiculoValor.Size = new Size(100, 23);
            lblEmpresaVehiculoValor.TabIndex = 1;
            // 
            // lblConductorValor
            // 
            lblConductorValor.Location = new Point(10, 60);
            lblConductorValor.Name = "lblConductorValor";
            lblConductorValor.Size = new Size(100, 23);
            lblConductorValor.TabIndex = 2;
            // 
            // lblTipoValor
            // 
            lblTipoValor.Location = new Point(10, 80);
            lblTipoValor.Name = "lblTipoValor";
            lblTipoValor.Size = new Size(100, 23);
            lblTipoValor.TabIndex = 3;
            // 
            // grpTiempos
            // 
            grpTiempos.Controls.Add(lblHoraIngresoValor);
            grpTiempos.Controls.Add(lblHoraConfirmacionValor);
            grpTiempos.Controls.Add(lblTiempo1Valor);
            grpTiempos.Controls.Add(lblTiempo2Valor);
            grpTiempos.Location = new Point(12, 270);
            grpTiempos.Name = "grpTiempos";
            grpTiempos.Size = new Size(260, 120);
            grpTiempos.TabIndex = 2;
            grpTiempos.TabStop = false;
            grpTiempos.Text = "Tiempos";
            // 
            // lblHoraIngresoValor
            // 
            lblHoraIngresoValor.Location = new Point(10, 20);
            lblHoraIngresoValor.Name = "lblHoraIngresoValor";
            lblHoraIngresoValor.Size = new Size(100, 23);
            lblHoraIngresoValor.TabIndex = 0;
            // 
            // lblHoraConfirmacionValor
            // 
            lblHoraConfirmacionValor.Location = new Point(10, 40);
            lblHoraConfirmacionValor.Name = "lblHoraConfirmacionValor";
            lblHoraConfirmacionValor.Size = new Size(100, 23);
            lblHoraConfirmacionValor.TabIndex = 1;
            // 
            // lblTiempo1Valor
            // 
            lblTiempo1Valor.Location = new Point(10, 60);
            lblTiempo1Valor.Name = "lblTiempo1Valor";
            lblTiempo1Valor.Size = new Size(100, 23);
            lblTiempo1Valor.TabIndex = 2;
            // 
            // lblTiempo2Valor
            // 
            lblTiempo2Valor.Location = new Point(10, 80);
            lblTiempo2Valor.Name = "lblTiempo2Valor";
            lblTiempo2Valor.Size = new Size(100, 23);
            lblTiempo2Valor.TabIndex = 3;
            // 
            // grpPago
            // 
            grpPago.Controls.Add(lblModoTarifaValor);
            grpPago.Controls.Add(lblValorValor);
            grpPago.Location = new Point(12, 400);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(260, 80);
            grpPago.TabIndex = 3;
            grpPago.TabStop = false;
            grpPago.Text = "Pago";
            // 
            // lblModoTarifaValor
            // 
            lblModoTarifaValor.Location = new Point(10, 20);
            lblModoTarifaValor.Name = "lblModoTarifaValor";
            lblModoTarifaValor.Size = new Size(100, 23);
            lblModoTarifaValor.TabIndex = 0;
            // 
            // lblValorValor
            // 
            lblValorValor.Location = new Point(10, 45);
            lblValorValor.Name = "lblValorValor";
            lblValorValor.Size = new Size(100, 23);
            lblValorValor.TabIndex = 1;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(12, 500);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(260, 30);
            btnConfirmar.TabIndex = 4;
            btnConfirmar.Text = "Confirmar pago";
            btnConfirmar.Click += BtnConfirmar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(12, 540);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(260, 30);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // ConfirmarPagoForm
            // 
            ClientSize = new Size(285, 590);
            Controls.Add(grpSistema);
            Controls.Add(grpVehiculo);
            Controls.Add(grpTiempos);
            Controls.Add(grpPago);
            Controls.Add(btnConfirmar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ConfirmarPagoForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Confirmar pago";
            grpSistema.ResumeLayout(false);
            grpVehiculo.ResumeLayout(false);
            grpTiempos.ResumeLayout(false);
            grpPago.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpSistema;
        private GroupBox grpVehiculo;
        private GroupBox grpTiempos;
        private GroupBox grpPago;

        private Label lblEmpresaValor;
        private Label lblNitValor;
        private Label lblDireccionValor;
        private Label lblTelefonoValor;

        private Label lblPlacaValor;
        private Label lblEmpresaVehiculoValor;
        private Label lblConductorValor;
        private Label lblTipoValor;

        private Label lblHoraIngresoValor;
        private Label lblHoraConfirmacionValor;
        private Label lblTiempo1Valor;
        private Label lblTiempo2Valor;

        private Label lblModoTarifaValor;
        private Label lblValorValor;

        private Button btnConfirmar;
        private Button btnCancelar;
    }
}
