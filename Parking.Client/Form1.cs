namespace Parking.Client;

using Parking.Client.Services;
using System.Drawing;
using System.Drawing.Printing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

public partial class Form1 : Form
{
    private readonly HttpClient http;
    private string _text = "";

    public Form1()
    {
        InitializeComponent();

        var cfg = ConfigService.Load();

        http = new HttpClient
        {
            BaseAddress = new Uri($"http://{cfg.ServerIP}:{cfg.ServerPort}")
        };
    }

    private async void btnConsultar_Click(object sender, EventArgs e)
    {
        var txtPlaca = Controls["txtPlaca"] as TextBox;
        if (txtPlaca == null)
        {
            MessageBox.Show("Control txtPlaca no encontrado.");
            return;
        }

        var placa = txtPlaca.Text;

        if (string.IsNullOrWhiteSpace(placa))
        {
            MessageBox.Show("Ingrese la placa");
            return;
        }

        try
        {
            var response = await http.GetStringAsync(
                $"/pago/consulta/{placa}");

            var txtResultado = Controls["txtResultado"] as TextBox;
            if (txtResultado != null)
                txtResultado.Text = response ?? "";

            // Cargar conductores
            var data = await http.GetStringAsync(
                $"/conductores/{placa}");

            var cmb = Controls["cmbConductores"] as ComboBox;
            if (cmb == null)
            {
                MessageBox.Show("Control cmbConductores no encontrado.");
                return;
            }

            cmb.Items.Clear();

            foreach (var line in (data ?? "").Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split('|');
                if (parts.Length < 2) continue; // evita IndexOutOfRange

                cmb.Items.Add(new
                {
                    Id = parts[0],
                    Nombre = parts[1]
                });
            }

            cmb.DisplayMember = "Nombre";
            cmb.ValueMember = "Id";

            if (cmb.Items.Count > 0)
                cmb.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al consultar: " + ex.Message);
        }
    }
    private void btnAdmin_Click(object sender, EventArgs e)
    {
        AdminForm admin = new AdminForm();
        admin.ShowDialog();
    }


    private async void btnPago_Click(object sender, EventArgs e)
    {
        var txtPlaca = Controls["txtPlaca"] as TextBox;
        if (txtPlaca == null)
        {
            MessageBox.Show("Control txtPlaca no encontrado.");
            return;
        }

        var placa = txtPlaca.Text;

        if (string.IsNullOrWhiteSpace(placa))
        {
            MessageBox.Show("Ingrese la placa");
            return;
        }

        var cmbAlcohol = Controls["cmbAlcohol"] as ComboBox;
        if (cmbAlcohol == null)
        {
            MessageBox.Show("Control cmbAlcohol no encontrado.");
            return;
        }

        if ((cmbAlcohol.SelectedItem?.ToString() ?? "") == "NO APTO")
        {
            MessageBox.Show("Alcoholimetría NO APTA. Pago bloqueado.");
            return;
        }

        try
        {
            var response = await http.GetStringAsync(
                $"/pago/registrar/{placa}/1");

            var txtResultado = Controls["txtResultado"] as TextBox;
            if (txtResultado != null)
                txtResultado.Text = response ?? "";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al registrar pago: " + ex.Message);
        }
    }


    private async void btnSalida_Click(object sender, EventArgs e)
    {
        var txtPlaca = Controls["txtPlaca"] as TextBox;

        if (txtPlaca == null)
        {
            MessageBox.Show("Control txtPlaca no encontrado.");
            return;
        }

        var placa = txtPlaca.Text;

        if (string.IsNullOrWhiteSpace(placa))
        {
            MessageBox.Show("Ingrese la placa");
            return;
        }

        try
        {
            var comprobante = await http.GetStringAsync(
                $"/pago/comprobante/{placa}");

            var txtResultado = Controls["txtResultado"] as TextBox;
            if (txtResultado != null)
                txtResultado.Text = comprobante ?? "";

            ImprimirTexto(comprobante ?? "");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al imprimir: " + ex.Message);
        }
    }
    private void ImprimirTexto(string texto)
    {
        PrintDocument pd = new PrintDocument();
        pd.PrintPage += (sender, e) =>
        {
            var g = e.Graphics;
            if (g == null)
                return;

            g.DrawString(
                _text,
                new System.Drawing.Font("Consolas", 9),
                Brushes.Black,
                new PointF(10, 10)
            );
        };

        PrintDialog dlg = new PrintDialog();
        dlg.Document = pd;

        if (dlg.ShowDialog() == DialogResult.OK)
        {
            pd.Print();
        }
    }

}
