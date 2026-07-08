namespace Parking.Client
{
    partial class OperarioForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Button btnBuscar;

        private System.Windows.Forms.Label lblConductor;
        private System.Windows.Forms.ComboBox cmbConductor;

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.CheckBox chkAlcoholApto;
        private System.Windows.Forms.Label lblAlcoholCodigo;
        private System.Windows.Forms.TextBox txtAlcoholCodigo;
        private System.Windows.Forms.Button btnRegistrarPago;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.Load += new System.EventHandler(this.OperarioForm_Load);
            components = new System.ComponentModel.Container();
            btnSistema = new Button();
            lblPlaca = new Label();
            txtPlaca = new TextBox();
            btnBuscar = new Button();
            lblConductor = new Label();
            cmbConductor = new ComboBox();
            lblInfo = new Label();
            chkAlcoholApto = new CheckBox();
            lblAlcoholCodigo = new Label();
            txtAlcoholCodigo = new TextBox();
            btnRegistrarPago = new Button();
            lblVip = new Label();
            cmsSistema = new ContextMenuStrip(components);
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripMenuItem3 = new ToolStripMenuItem();
            cmsSistema.SuspendLayout();
            SuspendLayout();
            // 
            // btnSistema
            // 
            btnSistema.Location = new Point(412, 23);
            btnSistema.Name = "btnSistema";
            btnSistema.Size = new Size(118, 23);
            btnSistema.TabIndex = 8;
            btnSistema.Text = "Sistema";
            btnSistema.UseVisualStyleBackColor = true;
            btnSistema.Click += btnSistema_Click;
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Location = new Point(30, 25);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(38, 15);
            lblPlaca.TabIndex = 0;
            lblPlaca.Text = "Placa:";
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(80, 22);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(150, 23);
            txtPlaca.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(250, 21);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(100, 25);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblConductor
            // 
            lblConductor.AutoSize = true;
            lblConductor.Location = new Point(30, 60);
            lblConductor.Name = "lblConductor";
            lblConductor.Size = new Size(67, 15);
            lblConductor.TabIndex = 3;
            lblConductor.Text = "Conductor:";
            // 
            // cmbConductor
            // 
            cmbConductor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConductor.Location = new Point(110, 57);
            cmbConductor.Name = "cmbConductor";
            cmbConductor.Size = new Size(240, 23);
            cmbConductor.TabIndex = 4;
            // 
            // lblInfo
            // 
            lblInfo.BorderStyle = BorderStyle.FixedSingle;
            lblInfo.Location = new Point(30, 95);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(500, 190);
            lblInfo.TabIndex = 5;
            // 
            // chkAlcoholApto
            // 
            chkAlcoholApto.AutoSize = true;
            chkAlcoholApto.Location = new Point(30, 300);
            chkAlcoholApto.Name = "chkAlcoholApto";
            chkAlcoholApto.Size = new Size(136, 19);
            chkAlcoholApto.TabIndex = 6;
            chkAlcoholApto.Text = "Alcoholimetría APTA";
            // 
            // lblAlcoholCodigo
            // 
            lblAlcoholCodigo.AutoSize = true;
            lblAlcoholCodigo.Location = new Point(30, 329);
            lblAlcoholCodigo.Name = "lblAlcoholCodigo";
            lblAlcoholCodigo.Size = new Size(137, 15);
            lblAlcoholCodigo.TabIndex = 10;
            lblAlcoholCodigo.Text = "Código alcoholimetría:";
            // 
            // txtAlcoholCodigo
            // 
            txtAlcoholCodigo.Location = new Point(175, 326);
            txtAlcoholCodigo.Name = "txtAlcoholCodigo";
            txtAlcoholCodigo.PlaceholderText = "Escanear con lector USB";
            txtAlcoholCodigo.Size = new Size(355, 23);
            txtAlcoholCodigo.TabIndex = 7;
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Location = new Point(30, 370);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(200, 35);
            btnRegistrarPago.TabIndex = 8;
            btnRegistrarPago.Text = "Registrar Pago";
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // lblVip
            // 
            lblVip.AutoSize = true;
            lblVip.ForeColor = Color.Green;
            lblVip.Location = new Point(270, 380);
            lblVip.Name = "lblVip";
            lblVip.Size = new Size(0, 15);
            lblVip.TabIndex = 9;
            lblVip.Visible = false;
            // 
            // cmsSistema
            // 
            cmsSistema.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItem2, toolStripSeparator1, toolStripMenuItem3 });
            cmsSistema.Name = "cmsSistema";
            cmsSistema.Size = new Size(164, 76);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.AccessibleName = "mnuCierreCaja";
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(163, 22);
            toolStripMenuItem1.Text = "Cierre de caja";
            toolStripMenuItem1.Click += mnuCierreCaja_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.AccessibleName = "mnuAperturaManual";
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(163, 22);
            toolStripMenuItem2.Text = "Apertura manual";
            toolStripMenuItem2.Click += mnuAperturaManual_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(160, 6);
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.AccessibleName = "mnuCerrarSesion";
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(163, 22);
            toolStripMenuItem3.Text = "Cerrar sesión";
            toolStripMenuItem3.Click += mnuCerrarSesion_Click;
            // 
            // OperarioForm
            // 
            ClientSize = new Size(580, 425);
            Controls.Add(lblVip);
            Controls.Add(btnSistema);
            Controls.Add(lblPlaca);
            Controls.Add(txtPlaca);
            Controls.Add(btnBuscar);
            Controls.Add(lblConductor);
            Controls.Add(cmbConductor);
            Controls.Add(lblInfo);
            Controls.Add(chkAlcoholApto);
            Controls.Add(lblAlcoholCodigo);
            Controls.Add(txtAlcoholCodigo);
            Controls.Add(btnRegistrarPago);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "OperarioForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Operario – Pago de Parqueadero";
            cmsSistema.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSistema;
        private Label lblVip;
        private ContextMenuStrip cmsSistema;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem toolStripMenuItem3;
    }
}
