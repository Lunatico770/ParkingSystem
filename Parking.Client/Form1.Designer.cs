namespace Parking.Client;

using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    private static object GetDebuggerDisplay()
    {
        return "Sistema de Parqueo - Operario";
    }

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
    components = new System.ComponentModel.Container();
    SuspendLayout();

    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(600, 400);
    Text = "Sistema de Parqueo - Operario";

    Label lblPlaca = new Label();
    lblPlaca.Text = "Placa:";
    lblPlaca.Location = new Point(20, 20);
    lblPlaca.Size = new Size(50, 20);

    TextBox txtPlaca = new TextBox();
    txtPlaca.Name = "txtPlaca";
    txtPlaca.Location = new Point(80, 18);
    txtPlaca.Size = new Size(150, 23);

    Label lblConductor = new Label();
    lblConductor.Text = "Conductor:";
    lblConductor.Location = new Point(20, 50);
    lblConductor.Size = new Size(80, 20);

    ComboBox cmbConductores = new ComboBox();
    cmbConductores.Name = "cmbConductores";
    cmbConductores.Location = new Point(100, 48);
    cmbConductores.Size = new Size(200, 23);

    Label lblAlcohol = new Label();
    lblAlcohol.Text = "Alcoholimetría:";
    lblAlcohol.Location = new Point(320, 50);
    lblAlcohol.Size = new Size(100, 20);

    ComboBox cmbAlcohol = new ComboBox();
    cmbAlcohol.Name = "cmbAlcohol";
    cmbAlcohol.Location = new Point(420, 48);
    cmbAlcohol.Size = new Size(120, 23);
    cmbAlcohol.Items.AddRange(new string[] { "APTO", "NO APTO" });
    cmbAlcohol.SelectedIndex = 0;

    Button btnConsultar = new Button();
    btnConsultar.Name = "btnConsultar";
    btnConsultar.Text = "Consultar";
    btnConsultar.Location = new Point(250, 15);
    btnConsultar.Size = new Size(100, 30);
    btnConsultar.Click += btnConsultar_Click;

    Button btnPago = new Button();
    btnPago.Name = "btnPago";
    btnPago.Text = "Registrar Pago";
    btnPago.Location = new Point(20, 80);
    btnPago.Size = new Size(150, 30);
    btnPago.Click += btnPago_Click;

    Button btnSalida = new Button();
    btnSalida.Name = "btnSalida";
    btnSalida.Text = "Imprimir comprobante";
    btnSalida.Location = new Point(200, 80);
    btnSalida.Size = new Size(180, 30);
    btnSalida.Click += btnSalida_Click;

    TextBox txtResultado = new TextBox();
    txtResultado.Name = "txtResultado";
    txtResultado.Multiline = true;
    txtResultado.Location = new Point(20, 130);
    txtResultado.Size = new Size(540, 220);
    txtResultado.ScrollBars = ScrollBars.Vertical;

    Button btnAdmin = new Button();
    btnAdmin.Name = "btnAdmin";
    btnAdmin.Text = "Administrador";
    btnAdmin.Location = new Point(420, 15);
    btnAdmin.Size = new Size(140, 30);
    btnAdmin.Click += btnAdmin_Click;

    Controls.Add(btnAdmin);
    Controls.Add(lblPlaca);
    Controls.Add(txtPlaca);
    Controls.Add(lblConductor);
    Controls.Add(cmbConductores);
    Controls.Add(lblAlcohol);
    Controls.Add(cmbAlcohol);
    Controls.Add(btnConsultar);
    Controls.Add(btnPago);
    Controls.Add(btnSalida);
    Controls.Add(txtResultado);

    ResumeLayout(false);
}
#endregion
}
