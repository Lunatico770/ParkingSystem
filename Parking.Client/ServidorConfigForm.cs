using Parking.Client.Models;
using Parking.Client.Services;

namespace Parking.Client;

public partial class ServidorConfigForm : Form
{
    public ServidorConfigForm()
    {
        InitializeComponent();

        var cfg = ConfigService.Load();
        txtServerIP.Text = cfg.ServerIP;
        numServerPort.Value = Math.Clamp(cfg.ServerPort, (int)numServerPort.Minimum, (int)numServerPort.Maximum);
        lblConfigPath.Text = ConfigService.ConfigPath;
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        var ip = txtServerIP.Text.Trim();
        if (string.IsNullOrWhiteSpace(ip))
        {
            MessageBox.Show("Ingrese la IP o nombre del servidor.", "Validacion",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ConfigService.Save(new ServidorConfig
        {
            ServerIP = ip,
            ServerPort = (int)numServerPort.Value
        });

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
