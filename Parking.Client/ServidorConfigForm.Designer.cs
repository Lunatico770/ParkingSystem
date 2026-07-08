namespace Parking.Client;

partial class ServidorConfigForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitulo;
    private Label lblIp;
    private TextBox txtServerIP;
    private Label lblPuerto;
    private NumericUpDown numServerPort;
    private Button btnGuardar;
    private Button btnCancelar;
    private Label lblRutaTitulo;
    private Label lblConfigPath;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lblIp = new Label();
        txtServerIP = new TextBox();
        lblPuerto = new Label();
        numServerPort = new NumericUpDown();
        btnGuardar = new Button();
        btnCancelar = new Button();
        lblRutaTitulo = new Label();
        lblConfigPath = new Label();
        ((System.ComponentModel.ISupportInitialize)numServerPort).BeginInit();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitulo.Location = new Point(18, 18);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(175, 20);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Conexion del servidor";
        // 
        // lblIp
        // 
        lblIp.AutoSize = true;
        lblIp.Location = new Point(20, 62);
        lblIp.Name = "lblIp";
        lblIp.Size = new Size(80, 15);
        lblIp.TabIndex = 1;
        lblIp.Text = "IP o nombre";
        // 
        // txtServerIP
        // 
        txtServerIP.Location = new Point(20, 81);
        txtServerIP.Name = "txtServerIP";
        txtServerIP.PlaceholderText = "localhost o 192.168.1.10";
        txtServerIP.Size = new Size(286, 23);
        txtServerIP.TabIndex = 2;
        // 
        // lblPuerto
        // 
        lblPuerto.AutoSize = true;
        lblPuerto.Location = new Point(20, 119);
        lblPuerto.Name = "lblPuerto";
        lblPuerto.Size = new Size(43, 15);
        lblPuerto.TabIndex = 3;
        lblPuerto.Text = "Puerto";
        // 
        // numServerPort
        // 
        numServerPort.Location = new Point(20, 138);
        numServerPort.Maximum = 65535;
        numServerPort.Minimum = 1;
        numServerPort.Name = "numServerPort";
        numServerPort.Size = new Size(120, 23);
        numServerPort.TabIndex = 4;
        numServerPort.Value = 5000;
        // 
        // btnGuardar
        // 
        btnGuardar.Location = new Point(150, 218);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(75, 28);
        btnGuardar.TabIndex = 7;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        // 
        // btnCancelar
        // 
        btnCancelar.Location = new Point(231, 218);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(75, 28);
        btnCancelar.TabIndex = 8;
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click += btnCancelar_Click;
        // 
        // lblRutaTitulo
        // 
        lblRutaTitulo.AutoSize = true;
        lblRutaTitulo.Location = new Point(20, 176);
        lblRutaTitulo.Name = "lblRutaTitulo";
        lblRutaTitulo.Size = new Size(120, 15);
        lblRutaTitulo.TabIndex = 5;
        lblRutaTitulo.Text = "Archivo local usado:";
        // 
        // lblConfigPath
        // 
        lblConfigPath.AutoEllipsis = true;
        lblConfigPath.ForeColor = SystemColors.GrayText;
        lblConfigPath.Location = new Point(20, 195);
        lblConfigPath.Name = "lblConfigPath";
        lblConfigPath.Size = new Size(286, 15);
        lblConfigPath.TabIndex = 6;
        // 
        // ServidorConfigForm
        // 
        AcceptButton = btnGuardar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancelar;
        ClientSize = new Size(329, 264);
        Controls.Add(lblConfigPath);
        Controls.Add(lblRutaTitulo);
        Controls.Add(btnCancelar);
        Controls.Add(btnGuardar);
        Controls.Add(numServerPort);
        Controls.Add(lblPuerto);
        Controls.Add(txtServerIP);
        Controls.Add(lblIp);
        Controls.Add(lblTitulo);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ServidorConfigForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Servidor";
        ((System.ComponentModel.ISupportInitialize)numServerPort).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
