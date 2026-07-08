using Parking.Client.Api;
using Parking.Client.Models;
using Parking.Client.Services;
using System.Net.Http.Json;
using System.Text;


using System.Text.Json;

namespace Parking.Client
{
    public partial class AdminForm : Form
    {
        private readonly System.Windows.Forms.Timer timerVehiculosPresentes = new();
        private readonly AdminApi api;
        private readonly HttpClient http;
        private bool cargandoSistema = false;
        private bool cargandoVehiculosPresentes = false;
        private bool contabilidadCargada = false;
        private bool multasCargadas = false;
        private bool cajasCargadas = false;
        private bool auditoriaCargada = false;
        private bool torniquetesCargados = false;
        private string vehiculosPresentesSnapshot = "";
        private TabPage tabTorniquetes = null!;
        private DataGridView dgvTorniqueteConteos = null!;
        private DataGridView dgvEmpresaQrs = null!;
        private DateTimePicker dtTorniqueteDesde = null!;
        private DateTimePicker dtTorniqueteHasta = null!;
        private Button btnCargarTorniquetes = null!;
        private Button btnExportarTorniquetes = null!;
        private Button btnGenerarQrEmpresa = null!;
        private TextBox txtTorniqueteControllerIP = null!;
        private TextBox txtTorniqueteControllerPort = null!;
        private TextBox txtTorniqueteControllerSN = null!;
        private ComboBox cmbTorniqueteAsignacion = null!;
        private Button btnGuardarControladoraTorniquete = null!;
        private TabPage tabMaestros = null!;
        private TabPage tabFinanzas = null!;
        private TabControl tabMaestrosInterno = null!;
        private TabControl tabFinanzasInterno = null!;
        private CheckBox chkExportarContabilidad = null!;
        private CheckBox chkExportarMultas = null!;
        private CheckBox chkExportarCajas = null!;
        private Button btnCargarFinanzasSeleccionadas = null!;
        private Button btnExportarFinanzasSeleccionadas = null!;
        private TextBox txtFiltroEmpresa = null!;
        private ComboBox cmbFiltroEmpresaEstado = null!;
        private Button btnFiltrarEmpresas = null!;

        public AdminForm()
        {
            InitializeComponent();
            ConfigurarTabsCombinados();
            ConfigurarLayoutFinanzas();
            InicializarTabTorniquetes();
            InicializarTabProteccionDatos();

            var cfg = ConfigService.Load();

            string url = $"http://{cfg.ServerIP}:{cfg.ServerPort}";

            http = new HttpClient
            {
                BaseAddress = new Uri(url)
            };

            api = new AdminApi(http);
            tabAdmin.SelectedIndexChanged += tabAdmin_SelectedIndexChanged;
            InicializarFiltroAuditoriaAcciones();
            InicializarConfiguracionImpresora();


            if (!Session.Logeado || Session.Rol != "ADMIN")
            {
                MessageBox.Show("Acceso denegado");
                Close();
                return;
            }

            // Asociar eventos de los nuevos controles de multas (si no están en el diseñador)
            if (chkMultasGlobal != null)
                chkMultasGlobal.CheckedChanged += chkMultasGlobal_CheckedChanged;
        }

        // =========================
        // FORM LOAD
        // =========================



        private async void AdminForm_Load(object? sender, EventArgs e)
        {
            InicializarModoTarifa();

            if (cmbModoTarifa.Items.Count > 0)
                cmbModoTarifa.SelectedIndex = 0;

            await CargarEmpresas();
            await CargarEmpresasVehiculos();
            await CargarVehiculos();
            await CargarTags();
            await CargarUsuarios();
            await CargarConductores();
            await CargarConfigSistema();
            await CargarEmpresaSistema();
            await CargarVehiculosTags();

            CargarLectoresTags();
            CargarServidor();




            timerVehiculosPresentes.Interval = 15000;
            timerVehiculosPresentes.Tick += timerVehiculosPresentes_Tick;

            if (tabAdmin.SelectedTab == VehiculosPresentes)
            {
                timerVehiculosPresentes.Start();
                await CargarVehiculosPresentes();
            }
            else
            {
                timerVehiculosPresentes.Stop();
            }

            if (tabAdmin.SelectedTab == tabFinanzas)
                await CargarFinanzasActiva();

            if (tabAdmin.SelectedTab == tabAuditoria && !auditoriaCargada)
                await CargarAuditoria(showEmptyMessage: false);

            if (tabAdmin.SelectedTab == tabTorniquetes && !torniquetesCargados)
                await CargarTorniquetes(showEmptyMessage: false);
        }

        // =====================================================
        // ===================== EMPRESAS ======================
        // =====================================================
        private void ConfigurarTabsCombinados()
        {
            tabFinanzasInterno.SelectedIndexChanged += async (_, _) => await CargarFinanzasActiva();
            btnCargarFinanzasSeleccionadas.Click += async (_, _) => await CargarFinanzasSeleccionadas();
            btnExportarFinanzasSeleccionadas.Click += async (_, _) => await ExportarFinanzasSeleccionadas();
            btnFiltrarEmpresas.Click += async (_, _) => await CargarEmpresas();

            tabAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tabFinanzas.Layout += (_, _) => ConfigurarLayoutFinanzas();
            Contabilidad.Layout += (_, _) => ConfigurarLayoutFinanzas();

            if (cmbFiltroEmpresaEstado.SelectedIndex < 0)
                cmbFiltroEmpresaEstado.SelectedIndex = 0;

            txtFiltroEmpresa.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await CargarEmpresas();
                }
            };
        }

        private void ConfigurarLayoutFinanzas()
        {
            if (tabFinanzasInterno == null || Contabilidad == null)
                return;

            int anchoFinanzas = Math.Max(0, tabFinanzas.ClientSize.Width);
            int altoFinanzas = Math.Max(0, tabFinanzas.ClientSize.Height);
            int barraSeleccionY = Math.Max(0, altoFinanzas - 38);

            tabFinanzasInterno.Location = new Point(3, 3);
            tabFinanzasInterno.Size = new Size(
                Math.Max(200, anchoFinanzas - 6),
                Math.Max(180, altoFinanzas - 51));

            chkExportarContabilidad.Location = new Point(17, barraSeleccionY + 4);
            chkExportarMultas.Location = new Point(133, barraSeleccionY + 4);
            chkExportarCajas.Location = new Point(213, barraSeleccionY + 4);
            btnExportarFinanzasSeleccionadas.Location = new Point(
                Math.Max(280, anchoFinanzas - btnExportarFinanzasSeleccionadas.Width - 87),
                barraSeleccionY);
            btnCargarFinanzasSeleccionadas.Location = new Point(
                Math.Max(150, btnExportarFinanzasSeleccionadas.Left - btnCargarFinanzasSeleccionadas.Width - 10),
                barraSeleccionY);

            int anchoPagina = Math.Max(0, Contabilidad.ClientSize.Width);
            int altoPagina = Math.Max(0, Contabilidad.ClientSize.Height);
            int controlesY = Math.Max(120, altoPagina - 45);
            int grillaAlto = Math.Max(100, controlesY - 50);

            dgvContabilidad.Location = new Point(0, 0);
            dgvContabilidad.Size = new Size(anchoPagina, grillaAlto);

            dtDesde.Location = new Point(60, controlesY);
            dtHasta.Location = new Point(242, controlesY);
            label18.Location = new Point(16, controlesY + 4);
            label19.Location = new Point(202, controlesY + 4);
            btnBuscar.Location = new Point(398, controlesY);
            btnExportarExcel.Location = new Point(503, controlesY);
            lblTotal.Location = new Point(650, controlesY + 4);

            int filtroX = Math.Max(650, anchoPagina - txtFiltroAlcoholCodigo.Width - 33);
            lblFiltroAlcoholCodigo.Location = new Point(filtroX, Math.Max(0, controlesY - 18));
            txtFiltroAlcoholCodigo.Location = new Point(filtroX, controlesY);
        }

        private void InicializarTabProteccionDatos()
        {
            if (tabSistemaInterno.TabPages.Cast<TabPage>().Any(t => t.Name == "tabSistemaProteccionDatos"))
                return;

            var tab = new TabPage
            {
                Name = "tabSistemaProteccionDatos",
                Text = "Protección de datos",
                Padding = new Padding(16),
                UseVisualStyleBackColor = true
            };

            var titulo = new Label
            {
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold),
                Location = new Point(20, 20),
                Text = "Protocolo de protección de datos personales"
            };

            var texto = new TextBox
            {
                Location = new Point(20, 55),
                Size = new Size(960, 430),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text =
                    "Responsable: el administrador del parqueadero y la empresa operadora.\r\n\r\n" +
                    "Finalidad: registrar ingresos, pagos, conductores, vehículos, turnos, auditorías y eventos necesarios para la operación del parqueadero.\r\n\r\n" +
                    "Datos tratados: placas, empresas, nombres y documentos de conductores, usuarios del sistema, pagos, multas, cierres de caja y eventos de auditoría.\r\n\r\n" +
                    "Reglas técnicas implementadas:\r\n" +
                    "- Acceso por usuario y rol.\r\n" +
                    "- Documentos de conductores enmascarados en vistas administrativas.\r\n" +
                    "- Confirmación antes de exportar información.\r\n" +
                    "- Auditoría de búsquedas y exportaciones de datos personales.\r\n" +
                    "- Exportaciones con trazabilidad de usuario, fecha, módulo y rango cuando aplique.\r\n\r\n" +
                    "Buenas prácticas operativas:\r\n" +
                    "- No compartir archivos CSV por canales no autorizados.\r\n" +
                    "- Proteger el archivo parking.db y sus copias de seguridad.\r\n" +
                    "- Conservar la información solo durante el tiempo necesario por operación, contabilidad o soporte legal.\r\n" +
                    "- Atender solicitudes de consulta, actualización, corrección o supresión cuando legalmente corresponda."
            };

            var nota = new Label
            {
                Location = new Point(20, 500),
                Size = new Size(960, 40),
                Text = "Referencia: Ley 1581 de 2012 y Decreto 1377 de 2013. Esta pantalla es una guía operativa; la política formal debe ser validada por el responsable del tratamiento."
            };

            tab.Controls.Add(titulo);
            tab.Controls.Add(texto);
            tab.Controls.Add(nota);
            tabSistemaInterno.Controls.Add(tab);
        }

        private static string MascararDocumento(string? documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return "";

            string doc = documento.Trim();
            if (doc.Length <= 4)
                return new string('*', doc.Length);

            int visiblesInicio = Math.Min(3, doc.Length / 2);
            int visiblesFin = Math.Min(3, doc.Length - visiblesInicio);
            int ocultos = Math.Max(3, doc.Length - visiblesInicio - visiblesFin);
            return doc[..visiblesInicio] + new string('*', ocultos) + doc[^visiblesFin..];
        }

        private static bool ConfirmarExportacionDatos(string contenido)
        {
            var respuesta = MessageBox.Show(
                $"Esta exportación generará un archivo local con {contenido}.\n\n" +
                "Guarde y comparta el archivo únicamente por canales autorizados.\n\n" +
                "¿Desea continuar?",
                "Confirmar exportación de datos",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            return respuesta == DialogResult.Yes;
        }

        private Task RegistrarEventoProteccionDatos(string accion, string motivo, string observacion)
            => api.RegistrarAuditoria(
                Session.Usuario ?? "ADMIN",
                accion,
                null,
                motivo,
                observacion);

        private async Task CargarEmpresas()
        {
            dgvEmpresas.Rows.Clear();
            try
            {
                var empresas = await api.GetEmpresas();
                if (empresas == null) return;

                string filtro = txtFiltroEmpresa?.Text.Trim() ?? "";
                string estado = cmbFiltroEmpresaEstado?.SelectedItem?.ToString() ?? "Todas";

                foreach (var e in empresas)
                {
                    if (!string.IsNullOrWhiteSpace(filtro) &&
                        !e.nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (estado == "Activas" && !e.activo)
                        continue;

                    if (estado == "Inactivas" && e.activo)
                        continue;

                    dgvEmpresas.Rows.Add(e.id, e.nombre, e.activo ? "ACTIVA" : "INACTIVA");
                }
                dgvEmpresas.Columns["Id"]?.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando empresas: " + ex.Message);
            }
        }
        private void CargarLectoresTags()
        {
            cmbLectorTag.Items.Clear();

            cmbLectorTag.Items.Add("ingreso");
            cmbLectorTag.Items.Add("confirmacion");
            cmbLectorTag.Items.Add("salida");

            cmbLectorTag.SelectedIndex = 0;
        }

        private async void btnCrearEmpresa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmpresa.Text))
                return;

            try
            {
                var error = await api.CrearEmpresa(txtEmpresa.Text.Trim());
                if (error != null)
                {
                    MessageBox.Show(error);
                    return;
                }

                txtEmpresa.Clear();
                await CargarEmpresas();
                await CargarEmpresasVehiculos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creando empresa: " + ex.Message);
            }
        }

        private async Task CambiarEstadoEmpresa(bool activar)
        {
            if (dgvEmpresas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una empresa");
                return;
            }

            int id = Convert.ToInt32(dgvEmpresas.SelectedRows[0].Cells[0].Value);

            await api.CambiarEstadoEmpresa(id, activar);

            await CargarEmpresas();
            await CargarEmpresasVehiculos();
        }


        private async void btnActivarEmpresa_Click(object sender, EventArgs e) => await CambiarEstadoEmpresa(true);
        private async void btnDesactivarEmpresa_Click(object sender, EventArgs e) => await CambiarEstadoEmpresa(false);

        private async Task CargarEmpresaSistema()
        {
            try
            {
                var empresa = await api.GetEmpresaSistema();
                if (empresa == null) return;

                txtEmpresaNombre.Text = empresa.Nombre;
                txtEmpresaNit.Text = empresa.Nit;
                txtEmpresaDireccion.Text = empresa.Direccion;
                txtEmpresaTelefono.Text = empresa.Telefono;
                txtMensajeTicket.Text = empresa.MensajeTicket;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando empresa:\n" + ex.Message);
            }
        }

        private async void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabAdmin.SelectedTab == Sistema)
            {
                await CargarEmpresa();
            }
        }

        private async Task CargarEmpresa()
        {
            var emp = await api.GetEmpresa();

            if (emp == null)
            {
                MessageBox.Show("No se pudo cargar la empresa.");
                return;
            }

            txtEmpresaNombre.Text = emp.Nombre;
            txtEmpresaNit.Text = emp.Nit;
            txtEmpresaDireccion.Text = emp.Direccion;
            txtEmpresaTelefono.Text = emp.Telefono;
            txtMensajeTicket.Text = emp.MensajeTicket;
        }


        private async void btnGuardarEmpresa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmpresaNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            var dto = new EmpresaSistemaDto
            {
                Nombre = txtEmpresaNombre.Text.Trim(),
                Nit = txtEmpresaNit.Text.Trim(),
                Direccion = txtEmpresaDireccion.Text.Trim(),
                Telefono = txtEmpresaTelefono.Text.Trim(),
                MensajeTicket = txtMensajeTicket.Text.Trim()
            };

            var error = await api.GuardarEmpresaSistema(dto);
            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            MessageBox.Show("Datos guardados correctamente");
        }

        private async void btnImportarConductores_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                Title = "Seleccionar archivo de importación"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var lineas = File.ReadAllLines(ofd.FileName, Encoding.UTF8);

                if (lineas.Length <= 1)
                {
                    MessageBox.Show("El archivo no contiene datos.");
                    return;
                }

                int exitos = 0;
                int errores = 0;

                // cargar empresas una sola vez
                var empresas = await api.GetEmpresas() ?? new List<EmpresaDto>();

                // evitar duplicados
                HashSet<string> vehiculosCreados = new();

                foreach (var linea in lineas.Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(linea))
                        continue;

                    var partes = linea.Split(';');

                    if (partes.Length < 5)
                    {
                        errores++;
                        continue;
                    }

                    string nombre = partes[0].Trim();
                    string documento = partes[1].Trim();
                    string placa = partes[2].Trim().ToUpper();
                    string empresaNombre = partes[3].Trim();
                    bool esVip = partes[4].Trim().ToLower() == "true";

                    bool ok = await ImportarRegistro(
                        nombre,
                        documento,
                        placa,
                        empresaNombre,
                        esVip,
                        empresas,
                        vehiculosCreados
                    );

                    if (ok) exitos++;
                    else errores++;
                }

                await CargarConductores();
                await CargarVehiculos();
                await CargarEmpresasVehiculos();

                MessageBox.Show(
                    $"Importación finalizada.\n\nCorrectos: {exitos}\nErrores: {errores}",
                    "Resultado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al importar:\n" + ex.Message);
            }
        }
        private async Task<bool> ImportarRegistro(
            string nombre,
            string documento,
            string placa,
            string empresaNombre,
            bool esVip,
            List<EmpresaDto> empresas,
            HashSet<string> vehiculosCreados)
        {
            try
            {
                placa = placa?.Trim().Replace(" ", "").ToUpper() ?? "";
                empresaNombre = empresaNombre?.Trim() ?? "";

                // 1️⃣ buscar empresa (case insensitive)
                var empresa = empresas.FirstOrDefault(e =>
                    e.nombre.Trim().ToLower() == empresaNombre.ToLower());

                if (empresa == null)
                {
                    var errorEmpresa = await api.CrearEmpresa(empresaNombre);
                    if (errorEmpresa != null)
                        return false;

                    empresas = await api.GetEmpresas() ?? empresas;

                    empresa = empresas.FirstOrDefault(e =>
                        e.nombre.Trim().ToLower() == empresaNombre.ToLower());

                    if (empresa == null)
                        return false;
                }

                int empresaId = empresa.id;

                // 2️⃣ crear vehículo si hay placa
                if (!string.IsNullOrWhiteSpace(placa))
                {
                    if (!vehiculosCreados.Contains(placa))
                    {
                        var vehiculoDto = new VehiculoCrearDto
                        {
                            empresaId = empresaId,
                            placa = placa,
                            esVip = esVip
                        };

                        await api.CrearVehiculo(vehiculoDto);
                        vehiculosCreados.Add(placa);
                    }
                }

                // 3️⃣ crear conductor normal
                if (!string.IsNullOrWhiteSpace(nombre) &&
                    !string.IsNullOrWhiteSpace(documento) &&
                    !string.IsNullOrWhiteSpace(placa))
                {
                    var (success, _, _) =
                        await api.CrearConductorConPlaca(placa, documento, nombre);

                    return success;
                }

                // 4️⃣ conductor relevante
                if (!string.IsNullOrWhiteSpace(nombre) &&
                    !string.IsNullOrWhiteSpace(documento) &&
                    string.IsNullOrWhiteSpace(placa))
                {
                    var dto = new ConductorCrearDto
                    {
                        documento = documento,
                        nombre = nombre,
                        placa = "",
                        relevante = true
                    };

                    var res = await http.PostAsJsonAsync("/admin/conductores/crear", dto);

                    return res.IsSuccessStatusCode;
                }

                // 5️⃣ solo vehículo (sin conductor)
                if (!string.IsNullOrWhiteSpace(placa))
                    return true;

                return false;
            }
            catch
            {
                return false;
            }
        }
        private async void btnExportarConductoresVehiculos_Click(object sender, EventArgs e)
        {
            var lista = await api.ExportarConductoresVehiculos();
            if (lista == null || lista.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            if (!ConfirmarExportacionDatos("conductores, documentos, placas y empresas"))
                return;

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"ConductoresVehiculos_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            var sb = new StringBuilder();
            sb.AppendLine("Nombre;Documento;Placa;Empresa;esVip");

            foreach (var x in lista)
            {
                sb.AppendLine(
                    $"{x.nombre};{x.documento};{x.placa};{x.empresa};{x.esVip.ToString().ToLower()}"
                );
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            await RegistrarEventoProteccionDatos(
                "EXPORTAR_DATOS_PERSONALES",
                "Exportación de conductores y vehículos",
                $"Registros exportados: {lista.Count}");

            MessageBox.Show("Exportación completada.");
        }




        // =====================================================
        // ===================== VEHÍCULOS =====================
        // =====================================================
        private async Task CargarVehiculos()
        {
            dgvVehiculos.Rows.Clear();
            try
            {
                var lista = await api.GetVehiculos();
                if (lista == null) return;

                foreach (var v in lista)
                {
                    dgvVehiculos.Rows.Add(
                        v.id,
                        v.placa,
                        v.empresa,
                        v.vip ? "VIP" : "Normal",
                        v.activo ? "ACTIVO" : "INACTIVO"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando vehículos: " + ex.Message);
            }
        }

        private async void btnCrearVehiculo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaca.Text))
                return;

            if (cmbEmpresaVehiculo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una empresa");
                return;
            }

            var dto = new VehiculoCrearDto
            {
                empresaId = Convert.ToInt32(cmbEmpresaVehiculo.SelectedValue),
                placa = txtPlaca.Text.Trim().ToUpper(),
                esVip = chkEsVip.Checked
            };

            var error = await api.CrearVehiculo(dto);
            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            txtPlaca.Clear();
            chkEsVip.Checked = false;
            await CargarVehiculos();
            await CargarVehiculosTags();
        }

        private async Task CambiarEstadoVehiculo(bool activar)
        {
            if (dgvVehiculos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un vehículo");
                return;
            }

            int id = Convert.ToInt32(dgvVehiculos.SelectedRows[0].Cells[0].Value);

            await api.CambiarEstadoVehiculo(id, activar);

            await CargarVehiculos();
        }


        private async void btnActivarVehiculo_Click(object sender, EventArgs e) => await CambiarEstadoVehiculo(true);
        private async void btnDesactivarVehiculo_Click(object sender, EventArgs e) => await CambiarEstadoVehiculo(false);

        private async void btnEditarVehiculo_Click(object sender, EventArgs e)
        {
            if (dgvVehiculos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un vehículo");
                return;
            }

            int id = Convert.ToInt32(dgvVehiculos.SelectedRows[0].Cells["VehiculoId"].Value);
            var dto = new VehiculoEditarDto
            {
                empresaId = Convert.ToInt32(cmbEmpresaVehiculo.SelectedValue),
                esVip = chkEsVip.Checked
            };

            var error = await api.EditarVehiculo(id, dto);
            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            MessageBox.Show("Vehículo actualizado correctamente");
            await CargarVehiculos();
        }

        private async Task CargarEmpresasVehiculos()
        {
            try
            {
                var empresas = await api.GetEmpresasActivas();
                if (empresas == null) return;

                cmbEmpresaVehiculo.DataSource = empresas;
                cmbEmpresaVehiculo.DisplayMember = "nombre";
                cmbEmpresaVehiculo.ValueMember = "id";

                var empresasFiltro = new List<EmpresaDto>
                {
                    new EmpresaDto { id = 0, nombre = "Todas" }
                };
                empresasFiltro.AddRange(empresas);

                cmbEmpresaFiltro.DataSource = empresasFiltro;
                cmbEmpresaFiltro.DisplayMember = "nombre";
                cmbEmpresaFiltro.ValueMember = "id";

                if (cmbEstadoVehiculo.SelectedIndex < 0)
                    cmbEstadoVehiculo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando empresas: " + ex.Message);
            }
        }

        private void dgvVehiculos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVehiculos.SelectedRows.Count == 0) return;

            var row = dgvVehiculos.SelectedRows[0];
            txtPlaca.Text = row.Cells["VehiculoPlaca"].Value?.ToString() ?? "";
            cmbEmpresaVehiculo.Text = row.Cells["EmpresaNombre"].Value?.ToString() ?? "";
            chkEsVip.Checked = row.Cells["Tipo"].Value?.ToString() == "VIP";
        }

        private async Task CargarVehiculosTag()
        {
            try
            {
                var lista = await api.GetVehiculosCombo();
                if (lista == null) return;

                cmbVehiculoTag.DataSource = null;
                cmbVehiculoTag.DisplayMember = "placa";
                cmbVehiculoTag.ValueMember = "id";
                cmbVehiculoTag.DataSource = lista;

                if (lista.Count > 0)
                    cmbVehiculoTag.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando vehículos para tags: " + ex.Message);
            }
        }

        private async Task BuscarVehiculos()
        {
            dgvVehiculos.Rows.Clear();
            try
            {
                string placa = txtBuscarVehiculo.Text.Trim();
                int empresaFiltroId = cmbEmpresaFiltro.SelectedValue != null
                    ? Convert.ToInt32(cmbEmpresaFiltro.SelectedValue)
                    : 0;
                int? empresaId = empresaFiltroId > 0 ? empresaFiltroId : null;
                int? activo = null;

                if (cmbEstadoVehiculo.SelectedItem?.ToString() == "ACTIVOS")
                    activo = 1;
                else if (cmbEstadoVehiculo.SelectedItem?.ToString() == "INACTIVOS")
                    activo = 0;

                var lista = await api.BuscarVehiculos(placa, empresaId, activo);
                if (lista == null) return;

                foreach (var v in lista)
                {
                    dgvVehiculos.Rows.Add(
                        v.id,
                        v.placa,
                        v.empresa,
                        v.vip ? "VIP" : "Normal",
                        v.activo ? "ACTIVO" : "INACTIVO"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error buscando vehículos: " + ex.Message);
            }
        }

        private async void btnBuscarVehiculo_Click(object sender, EventArgs e) => await BuscarVehiculos();

        // =====================================================
        // ===================== CONDUCTORES ===================
        // =====================================================
        private async Task CargarConductores()
        {
            dgvConductores.Rows.Clear();
            try
            {
                var lista = await api.GetConductores();
                if (lista == null) return;

                foreach (var c in lista)
                {
                    var index = dgvConductores.Rows.Add(
                        c.id,
                        MascararDocumento(c.documento),
                        c.nombre,
                        c.placa ?? "—",
                        c.relevante ? "SI" : "NO",
                        c.activo ? "ACTIVO" : "INACTIVO"
                    );
                    dgvConductores.Rows[index].Tag = c.documento;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando conductores: " + ex.Message);
            }
        }

        private async void btnCrearConductor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumento.Text) ||
                string.IsNullOrWhiteSpace(txtNombreConductor.Text))
            {
                MessageBox.Show("Documento y nombre son obligatorios");
                return;
            }

            if (!chkRelevante.Checked && string.IsNullOrWhiteSpace(txtPlacaConductor.Text))
            {
                MessageBox.Show("Debe indicar una placa");
                return;
            }

            var dto = new ConductorCrearDto
            {
                documento = txtDocumento.Text.Trim(),
                nombre = txtNombreConductor.Text.Trim(),
                placa = chkRelevante.Checked ? "" : txtPlacaConductor.Text.Trim().ToUpper(),
                relevante = chkRelevante.Checked
            };

            var response = await http.PostAsJsonAsync("/admin/conductores/crear", dto);

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("Error creando conductor");
                return;
            }

            MessageBox.Show("Conductor creado correctamente");

            txtDocumento.Clear();
            txtNombreConductor.Clear();
            txtPlacaConductor.Clear();
            chkRelevante.Checked = false;

            await CargarConductores();
        }
        private void chkRelevante_CheckedChanged(object sender, EventArgs e)
        {
            txtPlacaConductor.Enabled = !chkRelevante.Checked;

            if (chkRelevante.Checked)
                txtPlacaConductor.Text = "";
        }

        private async Task CambiarEstadoConductor(bool activar)
        {
            if (dgvConductores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un conductor");
                return;
            }

            int id = Convert.ToInt32(dgvConductores.SelectedRows[0].Cells["ConductorId"].Value);
            await api.CambiarEstadoConductor(id, activar);
            await CargarConductores();
        }

        private async void btnActivarConductor_Click(object sender, EventArgs e) => await CambiarEstadoConductor(true);
        private async void btnDesactivarConductor_Click(object sender, EventArgs e) => await CambiarEstadoConductor(false);

        private async void btnAsignarConductor_Click(object sender, EventArgs e)
        {
            if (dgvConductores.SelectedRows.Count == 0 || dgvVehiculos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione vehículo y conductor");
                return;
            }

            int conductorId = Convert.ToInt32(dgvConductores.SelectedRows[0].Cells["ConductorId"].Value);
            int vehiculoId = Convert.ToInt32(dgvVehiculos.SelectedRows[0].Cells["VehiculoId"].Value);

            await api.AsignarConductorAVehiculo(vehiculoId, conductorId, true);
            MessageBox.Show("Conductor asignado");
            await CargarConductores();
        }

        private void dgvConductores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvConductores.SelectedRows.Count == 0) return;

            var row = dgvConductores.SelectedRows[0];
            txtDocumento.Text = row.Tag?.ToString() ?? row.Cells["Documento"].Value?.ToString() ?? "";
            txtNombreConductor.Text = row.Cells["ConductorNombre"].Value?.ToString() ?? "";
            txtPlacaConductor.Text = row.Cells["Placa"].Value?.ToString() ?? "";
        }

        private async Task BuscarConductores()
        {
            dgvConductores.Rows.Clear();
            try
            {
                string texto = txtBuscarConductor.Text.Trim();
                var lista = await api.BuscarConductores(texto);
                if (lista == null) return;

                foreach (var c in lista)
                {
                    var index = dgvConductores.Rows.Add(
                        c.id,
                        MascararDocumento(c.documento),
                        c.nombre,
                        c.placa ?? "—",
                        c.relevante ? "SI" : "NO",
                        c.activo ? "ACTIVO" : "INACTIVO"
                    );
                    dgvConductores.Rows[index].Tag = c.documento;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error buscando conductores: " + ex.Message);
            }
        }

        private async void btnEliminarConductor_Click(object sender, EventArgs e)
        {
            if (dgvConductores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un conductor");
                return;
            }

            int id = Convert.ToInt32(dgvConductores.SelectedRows[0].Cells[0].Value);

            var r = MessageBox.Show("¿Eliminar conductor?", "Confirmar",
                MessageBoxButtons.YesNo);

            if (r != DialogResult.Yes) return;

            var error = await api.EliminarConductor(id);

            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            await CargarConductores();
        }


        private async void btnBuscarConductor_Click(object sender, EventArgs e)
        {
            await BuscarConductores();
            await RegistrarEventoProteccionDatos(
                "CONSULTAR_DATOS_PERSONALES",
                "Búsqueda de conductores",
                string.IsNullOrWhiteSpace(txtBuscarConductor.Text)
                    ? "Consulta general"
                    : "Filtro aplicado");
        }

        // =====================================================
        // ===================== TAGS ==========================
        // =====================================================
        private async Task CargarTags()
        {
            dgvTags.Rows.Clear();
            try
            {
                var lista = await api.GetTags();
                if (lista == null) return;

                foreach (var t in lista)
                {
                    dgvTags.Rows.Add(t.id, t.placa, t.codigoWiegand);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando tags: " + ex.Message);
            }
        }

        private async Task CargarVehiculosTags()
        {
            try
            {
                var lista = await api.GetVehiculosCombo();
                if (lista == null || lista.Count == 0)
                    return;

                cmbVehiculoTag.DataSource = null;

                cmbVehiculoTag.DisplayMember = "placa";
                cmbVehiculoTag.ValueMember = "id";
                cmbVehiculoTag.DataSource = lista;

                cmbVehiculoTag.DropDownStyle = ComboBoxStyle.DropDown;
                cmbVehiculoTag.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbVehiculoTag.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando vehículos: " + ex.Message);
            }
        }



        private async void btnReasignarTag_Click(object sender, EventArgs e)
        {
            if (cmbVehiculoTag.SelectedValue == null || cmbLectorTag.SelectedItem == null)
            {
                MessageBox.Show("Seleccione vehículo y lector");
                return;
            }

            int vehiculoId = (int)cmbVehiculoTag.SelectedValue;
            string lector = cmbLectorTag.SelectedItem.ToString()!.ToLower();

            var result = await api.IniciarAsignacionTag(vehiculoId, lector);

            if (!result.success)
            {
                MessageBox.Show("Error: " + result.message);
                return;
            }

            MessageBox.Show("Pase el TAG por el lector en los próximos 30 segundos");

            // ✅ Esperar y recargar varias veces
            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(3000);
                await CargarTags();
            }

            MessageBox.Show("Lista actualizada.");
        }
        private async void btnExportarTags_Click(object sender, EventArgs e)
        {
            await ExportarVehiculosTags();
        }
        private async Task ExportarVehiculosTags()
        {
            try
            {
                var lista = await api.ExportarVehiculosTags();

                if (lista == null || lista.Count == 0)
                {
                    MessageBox.Show("No hay datos para exportar.");
                    return;
                }

                if (!ConfirmarExportacionDatos("placas, empresas y códigos de tags"))
                    return;

                using var sfd = new SaveFileDialog
                {
                    Filter = "Archivo CSV (*.csv)|*.csv",
                    FileName = $"VehiculosTags_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                var sb = new StringBuilder();

                // encabezado
                sb.AppendLine("Placa;Empresa;Tag");

                foreach (var x in lista)
                {
                    sb.AppendLine($"{x.placa};{x.empresa};{x.tag}");
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                await RegistrarEventoProteccionDatos(
                    "EXPORTAR_TAGS",
                    "Exportación de vehículos y tags",
                    $"Registros exportados: {lista.Count}");

                MessageBox.Show("Exportación completada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exportando:\n" + ex.Message);
            }
        }


        // =====================================================
        // ===================== USUARIOS ======================
        // =====================================================
        private async Task CargarUsuarios()
        {
            dgvUsuarios.Rows.Clear();
            try
            {
                var lista = await api.GetUsuarios();
                if (lista == null) return;

                foreach (var u in lista)
                {
                    dgvUsuarios.Rows.Add(u.id, u.usuario, u.rol, u.activo ? "ACTIVO" : "INACTIVO");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando usuarios: " + ex.Message);
            }
        }

        private async void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuarioNuevo.Text) ||
                string.IsNullOrWhiteSpace(txtPasswordNuevo.Text) ||
                cmbRolUsuario.SelectedItem == null)
                return;

            var dto = new UsuarioCrearDto
            {
                usuario = txtUsuarioNuevo.Text.Trim(),
                password = txtPasswordNuevo.Text.Trim(),
                rol = cmbRolUsuario.SelectedItem.ToString()!
            };

            var error = await api.CrearUsuario(dto);
            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            txtUsuarioNuevo.Clear();
            txtPasswordNuevo.Clear();
            await CargarUsuarios();
        }

        private async Task CambiarEstadoUsuario(bool activar)
        {
            if (dgvUsuarios.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["UsuarioId"].Value);
            await api.CambiarEstadoUsuario(id, activar);
            await CargarUsuarios();
        }

        private async void btnActivarUsuario_Click(object sender, EventArgs e) => await CambiarEstadoUsuario(true);
        private async void btnDesactivarUsuario_Click(object sender, EventArgs e) => await CambiarEstadoUsuario(false);

        private async void btnCambiarRol_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count == 0 || cmbRolUsuario.SelectedItem == null)
                return;

            int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["UsuarioId"].Value);
            string rol = cmbRolUsuario.SelectedItem.ToString()!;

            await api.CambiarRolUsuario(id, rol);
            await CargarUsuarios();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show("¿Desea cerrar la sesión?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r != DialogResult.Yes) return;

            timerVehiculosPresentes.Stop();
            Session.Cerrar();
            Hide();
            new LoginForm().Show();
            Close();
        }

        // ===============================
        // CONFIG SISTEMA - TARIFAS Y MULTAS
        // ===============================
        private void CargarServidor()
        {
            var cfg = ConfigService.Load();

            txtServerIP.Text = cfg.ServerIP;
            txtServerPort.Text = cfg.ServerPort.ToString();
        }
        private void btnGuardarServidor_Click(object sender, EventArgs e)
        {
            var cfg = ConfigService.Load();
            cfg.ServerIP = txtServerIP.Text.Trim();
            cfg.ServerPort = int.Parse(txtServerPort.Text.Trim());

            ConfigService.Save(cfg);

            MessageBox.Show("Servidor guardado. Reinicia el programa.");
        }

        private void InicializarConfiguracionImpresora()
        {
            cmbImpresoras.Items.Clear();
            cmbImpresoras.Items.Add("Predeterminada de Windows");

            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
                cmbImpresoras.Items.Add(printer);

            var cfg = ConfigService.Load();
            chkImpresionAutomatica.Checked = cfg.AutoPrintTicket;
            cmbAnchoTicket.SelectedItem = cfg.TicketWidthMm >= 80 ? "80 mm" : "58 mm";

            if (!string.IsNullOrWhiteSpace(cfg.PrinterName) && cmbImpresoras.Items.Contains(cfg.PrinterName))
                cmbImpresoras.SelectedItem = cfg.PrinterName;
            else
                cmbImpresoras.SelectedIndex = 0;

            btnGuardarImpresora.Click += (_, _) => GuardarConfiguracionImpresora();
            btnProbarImpresora.Click += (_, _) => ProbarImpresora();
        }

        private void GuardarConfiguracionImpresora()
        {
            var cfg = ConfigService.Load();
            cfg.PrinterName = cmbImpresoras.SelectedIndex <= 0
                ? ""
                : cmbImpresoras.SelectedItem?.ToString() ?? "";
            cfg.AutoPrintTicket = chkImpresionAutomatica.Checked;
            cfg.TicketWidthMm = cmbAnchoTicket.SelectedItem?.ToString() == "80 mm" ? 80 : 58;

            ConfigService.Save(cfg);
            MessageBox.Show("Configuración de impresora guardada.");
        }

        private void ProbarImpresora()
        {
            try
            {
                string nombre = cmbImpresoras.SelectedIndex <= 0
                    ? ""
                    : cmbImpresoras.SelectedItem?.ToString() ?? "";
                int ancho = cmbAnchoTicket.SelectedItem?.ToString() == "80 mm" ? 80 : 58;

                var printer = new TicketPrinter(
                    "PRUEBA DE IMPRESION\n" +
                    "Parking System\n" +
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n" +
                    "------------------------\n" +
                    "Configuracion correcta");

                printer.Imprimir(nombre, ancho);
                MessageBox.Show("Prueba enviada a la impresora.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo imprimir la prueba:\n" + ex.Message, "Impresora",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void InicializarModoTarifa()
        {
            cargandoSistema = true;
            cmbModoTarifa.Items.Clear();
            cmbModoTarifa.Items.Add("Tarifa fija");        // 0
            cmbModoTarifa.Items.Add("Tarifa por tiempo"); // 1
            cmbModoTarifa.Items.Add("Tarifa variable");   // 2
            cmbModoTarifa.SelectedIndex = 0;
            cargandoSistema = false;
            AplicarModoTarifaUI();
        }

        private void cmbModoTarifa_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cargandoSistema) return;
            AplicarModoTarifaUI();
        }

        private void AplicarModoTarifaUI()
        {
            if (cmbModoTarifa.SelectedIndex < 0) return;
            int modo = cmbModoTarifa.SelectedIndex;
            txtValorFijo.Enabled = (modo == 0 || modo == 2);
            txtValorMinT1.Enabled = (modo == 1 || modo == 2);
            txtValorMinT2.Enabled = (modo == 1 || modo == 2);
        }

        private async Task CargarConfigSistema()
        {
            try
            {
                var config = await api.GetConfigSistema();
                if (config == null)
                {
                    MessageBox.Show("No se pudo cargar la configuración del sistema");
                    return;
                }

                // Tarifas
                cmbModoTarifa.SelectedIndex = config.ModoTarifa;
                txtValorMinT1.Text = config.ValorMinutoT1.ToString();
                txtValorMinT2.Text = config.ValorMinutoT2.ToString();
                txtValorFijo.Text = config.ValorFijo.ToString();

                // ===============================
                // ✅ CARGAR CONFIGURACIÓN DE RED
                // ===============================
                txtControllerIP.Text = config.ControllerIP;
                txtControllerPort.Text = config.ControllerPort.ToString();
                txtControllerSN.Text = config.ControllerSN.ToString();
                txtTorniqueteControllerIP.Text = config.TorniqueteControllerIP;
                txtTorniqueteControllerPort.Text = config.TorniqueteControllerPort.ToString();
                txtTorniqueteControllerSN.Text = config.TorniqueteControllerSN.ToString();


                // Multas - Global
                if (chkMultasGlobal != null)
                    chkMultasGlobal.Checked = config.MultasActivas;
                else if (chkMultas != null)
                    chkMultas.Checked = config.MultasActivas;

                // Zona 1
                if (chkMultaZona1 != null) chkMultaZona1.Checked = config.MultaZona1_Habilitada;
                if (txtMultaZona1_Tiempo != null) txtMultaZona1_Tiempo.Text = config.MultaZona1_TiempoMax.ToString();
                if (txtMultaZona1_Valor != null) txtMultaZona1_Valor.Text = config.MultaZona1_Valor.ToString();

                // Zona 2
                if (chkMultaZona2 != null) chkMultaZona2.Checked = config.MultaZona2_Habilitada;
                if (txtMultaZona2_Tiempo != null) txtMultaZona2_Tiempo.Text = config.MultaZona2_TiempoMax.ToString();
                if (txtMultaZona2_Valor != null) txtMultaZona2_Valor.Text = config.MultaZona2_Valor.ToString();

                // Zona 3
                if (chkMultaZona3 != null) chkMultaZona3.Checked = config.MultaZona3_Habilitada;
                if (txtMultaZona3_Tiempo != null) txtMultaZona3_Tiempo.Text = config.MultaZona3_TiempoMax.ToString();
                if (txtMultaZona3_Valor != null) txtMultaZona3_Valor.Text = config.MultaZona3_Valor.ToString();

                // Aplicar habilitación de controles según estado global
                chkMultasGlobal_CheckedChanged(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando configuración:\n{ex.Message}");
            }
        }

        private void chkMultasGlobal_CheckedChanged(object? sender, EventArgs e)
        {
            bool enabled = chkMultasGlobal?.Checked ?? false;
            if (chkMultaZona1 != null) chkMultaZona1.Enabled = enabled;
            if (txtMultaZona1_Tiempo != null) txtMultaZona1_Tiempo.Enabled = enabled;
            if (txtMultaZona1_Valor != null) txtMultaZona1_Valor.Enabled = enabled;
            if (chkMultaZona2 != null) chkMultaZona2.Enabled = enabled;
            if (txtMultaZona2_Tiempo != null) txtMultaZona2_Tiempo.Enabled = enabled;
            if (txtMultaZona2_Valor != null) txtMultaZona2_Valor.Enabled = enabled;
            if (chkMultaZona3 != null) chkMultaZona3.Enabled = enabled;
            if (txtMultaZona3_Tiempo != null) txtMultaZona3_Tiempo.Enabled = enabled;
            if (txtMultaZona3_Valor != null) txtMultaZona3_Valor.Enabled = enabled;
        }

        private async void btnGuardarConfig_Click(object sender, EventArgs e)
        {
            try
            {
                // ================================
                // FUNCIÓN PARA LEER ENTEROS
                // ================================
                int LeerEntero(TextBox txt, string nombreCampo)
                {
                    string valor = txt.Text.Trim();

                    // permitir vacío si el campo está deshabilitado
                    if (!txt.Enabled)
                        return 0;

                    valor = valor.Replace(".", "").Replace(",", "");

                    if (!int.TryParse(valor, out int numero))
                    {
                        MessageBox.Show(
                            $"El campo {nombreCampo} debe ser un número válido.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        throw new Exception("Número inválido");
                    }

                    return numero;
                }

                // ================================
                // VALIDAR SEGÚN MODO TARIFA
                // ================================
                int modo = cmbModoTarifa.SelectedIndex;

                int fijo = 0;
                int v1 = 0;
                int v2 = 0;

                if (modo == 0) // Tarifa fija
                {
                    fijo = LeerEntero(txtValorFijo, "Valor Fijo");
                }
                else if (modo == 1) // Tarifa por tiempo
                {
                    v1 = LeerEntero(txtValorMinT1, "Valor Minuto T1");
                    v2 = LeerEntero(txtValorMinT2, "Valor Minuto T2");
                }
                else if (modo == 2) // Tarifa variable
                {
                    fijo = LeerEntero(txtValorFijo, "Valor Fijo");
                    v1 = LeerEntero(txtValorMinT1, "Valor Minuto T1");
                    v2 = LeerEntero(txtValorMinT2, "Valor Minuto T2");
                }

                // ================================
                // VALIDAR MULTAS
                // ================================
                int t1 = LeerEntero(txtMultaZona1_Tiempo, "Tiempo Zona 1");
                int z1 = LeerEntero(txtMultaZona1_Valor, "Valor Zona 1");

                int t2 = LeerEntero(txtMultaZona2_Tiempo, "Tiempo Zona 2");
                int z2 = LeerEntero(txtMultaZona2_Valor, "Valor Zona 2");

                int t3 = LeerEntero(txtMultaZona3_Tiempo, "Tiempo Zona 3");
                int z3 = LeerEntero(txtMultaZona3_Valor, "Valor Zona 3");

                // ================================
                // DTO FINAL
                // ================================
                var dto = new SistemaConfigDto
                {
                    ModoTarifa = modo,

                    ValorFijo = fijo,
                    ValorMinutoT1 = v1,
                    ValorMinutoT2 = v2,

                    MultasActivas = chkMultasGlobal.Checked,

                    MultaZona1_Habilitada = chkMultaZona1.Checked,
                    MultaZona1_TiempoMax = t1,
                    MultaZona1_Valor = z1,

                    MultaZona2_Habilitada = chkMultaZona2.Checked,
                    MultaZona2_TiempoMax = t2,
                    MultaZona2_Valor = z2,

                    MultaZona3_Habilitada = chkMultaZona3.Checked,
                    MultaZona3_TiempoMax = t3,
                    MultaZona3_Valor = z3
                };

                // ================================
                // GUARDAR
                // ================================
                var error = await api.GuardarConfigSistema(dto);

                if (error != null)
                {
                    MessageBox.Show("Error al guardar:\n" + error,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Configuración guardada correctamente.",
                    "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // refrescar datos
                await CargarConfigSistema();
            }
            catch
            {
                // mensaje ya mostrado
            }
        }
        private async void btnGuardarIP_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar IP
                if (string.IsNullOrWhiteSpace(txtControllerIP.Text))
                {
                    MessageBox.Show("Debe ingresar una IP válida.");
                    return;
                }

                // Validar puerto
                if (!int.TryParse(txtControllerPort.Text, out int port))
                {
                    MessageBox.Show("Puerto inválido.");
                    return;
                }

                // Validar serial
                if (!long.TryParse(txtControllerSN.Text, out long sn))
                {
                    MessageBox.Show("Serial inválido.");
                    return;
                }

                // Traer config actual
                var config = await api.GetConfigSistema();
                if (config == null)
                {
                    MessageBox.Show("No se pudo cargar la configuración actual.");
                    return;
                }

                // ✅ Solo actualizar red
                config.ControllerIP = txtControllerIP.Text.Trim();
                config.ControllerPort = port;
                config.ControllerSN = sn;

                // Guardar en servidor
                var error = await api.GuardarConfigSistema(config);

                if (error != null)
                {
                    MessageBox.Show("Error al guardar:\n" + error);
                    return;
                }

                MessageBox.Show("Configuración de red guardada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado:\n" + ex.Message);
            }
        }




        // ===============================
        // CAMBIO DE CLAVE (ADMIN)
        // ===============================
        private async void btnCambiarClave_Click(object sender, EventArgs e)
        {
            if (txtClaveNueva.Text != txtClaveNueva2.Text)
            {
                MessageBox.Show("Las claves nuevas no coinciden");
                return;
            }

            var dto = new CambiarClaveDto
            {
                usuario = Session.Usuario!,
                claveActual = txtClaveActual.Text.Trim(),
                claveNueva = txtClaveNueva.Text.Trim()
            };

            var error = await api.CambiarClave(dto);
            if (error != null)
            {
                MessageBox.Show(error, "Error");
                return;
            }

            MessageBox.Show("Clave cambiada correctamente");
            txtClaveActual.Clear();
            txtClaveNueva.Clear();
            txtClaveNueva2.Clear();
        }




        // ===============================
        // CONTABILIDAD
        // ===============================
        private async Task CargarContabilidad()
        {
            string desde = dtDesde.Value.ToString("yyyy-MM-dd");
            string hasta = dtHasta.Value.ToString("yyyy-MM-dd");

            var lista = await api.GetPagos(desde, hasta);
            if (lista == null) return;

            string filtroAlcohol = txtFiltroAlcoholCodigo.Text.Trim();
            int total = 0;
            dgvContabilidad.SuspendLayout();
            try
            {
                dgvContabilidad.Rows.Clear();
                foreach (var p in lista)
                {
                    if (!string.IsNullOrWhiteSpace(filtroAlcohol) &&
                        !p.alcoholCodigo.Contains(filtroAlcohol, StringComparison.OrdinalIgnoreCase))
                        continue;

                    dgvContabilidad.Rows.Add(
                        p.fecha.ToString("dd/MM/yyyy HH:mm"),
                        p.placa,
                        p.empresa,
                        p.operario,
                        p.tiempo1,
                        p.tiempo2,
                        $"${p.valor}",
                        p.tipoTarifa,
                        p.alcoholCodigo,
                        p.alcoholOrigen
                    );
                    total += p.valor;
                }
            }
            finally
            {
                dgvContabilidad.ResumeLayout();
            }

            lblTotal.Text = $"Total: ${total}";
            contabilidadCargada = true;
        }

        private async void btnBuscar_Click(object sender, EventArgs e) => await CargarContabilidad();

        private async void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dgvContabilidad.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar");
                return;
            }

            if (!ConfirmarExportacionDatos("pagos, placas, empresas, operarios y códigos de alcoholimetría"))
                return;

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"Contabilidad_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                foreach (DataGridViewColumn col in dgvContabilidad.Columns)
                    sb.Append(col.HeaderText + ";");
                sb.AppendLine();

                foreach (DataGridViewRow row in dgvContabilidad.Rows)
                {
                    if (row.IsNewRow) continue;
                    foreach (DataGridViewCell cell in row.Cells)
                        sb.Append(cell.Value?.ToString()?.Replace(";", " ") + ";");
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                await RegistrarEventoProteccionDatos(
                    "EXPORTAR_CONTABILIDAD",
                    "Exportación de contabilidad",
                    $"Filas exportadas: {dgvContabilidad.Rows.Count}; rango: {dtDesde.Value:yyyy-MM-dd} a {dtHasta.Value:yyyy-MM-dd}");
                MessageBox.Show("Archivo exportado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exportando archivo:\n" + ex.Message);
            }
        }
        // ===============================
        // CARGAR MULTAS
        // ===============================

        private async Task CargarMultas()
        {
            string desde = dtMultaDesde.Value.ToString("yyyy-MM-dd");
            string hasta = dtMultaHasta.Value.ToString("yyyy-MM-dd");

            var lista = await api.GetMultas(desde, hasta);
            if (lista == null) return;

            int total = 0;

            dgvMultas.SuspendLayout();
            try
            {
                dgvMultas.Rows.Clear();
                foreach (var m in lista)
                {
                    dgvMultas.Rows.Add(
                        m.fecha.ToString("dd/MM/yyyy HH:mm"),
                        m.placa,
                        m.empresa,
                        m.zona,
                        m.minutos,
                        $"${m.valor}"
                    );

                    total += m.valor;
                }
            }
            finally
            {
                dgvMultas.ResumeLayout();
            }

            lblTotalMultas.Text = $"Total multas: ${total}";
            multasCargadas = true;
        }

        private async void btnCargarMultas_Click(object sender, EventArgs e)
        {
            await CargarMultas();
        }
        private async void btnExportarExcelMultas_Click(object sender, EventArgs e)
        {
            if (!ConfirmarExportacionDatos("multas, placas, empresas y valores"))
                return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo CSV (*.csv)|*.csv";
            sfd.FileName = "multas.csv";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using (var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
            {
                // Encabezado con ;
                sw.WriteLine("Fecha;Placa;Empresa;Zona;Minutos;Valor");

                foreach (DataGridViewRow row in dgvMultas.Rows)
                {
                    if (row.IsNewRow) continue;

                    sw.WriteLine(
                        $"{row.Cells[0].Value};" +
                        $"{row.Cells[1].Value};" +
                        $"{row.Cells[2].Value};" +
                        $"{row.Cells[3].Value};" +
                        $"{row.Cells[4].Value};" +
                        $"{row.Cells[5].Value}"
                    );
                }
            }

            MessageBox.Show("Multas exportadas correctamente.");
            await RegistrarEventoProteccionDatos(
                "EXPORTAR_MULTAS",
                "Exportación de multas",
                $"Filas exportadas: {dgvMultas.Rows.Count}; rango: {dtMultaDesde.Value:yyyy-MM-dd} a {dtMultaHasta.Value:yyyy-MM-dd}");
        }



        // ===============================
        // VEHÍCULOS PRESENTES
        // ===============================
        private async Task CargarVehiculosPresentes()
        {
            if (cargandoVehiculosPresentes || tabAdmin.SelectedTab != VehiculosPresentes)
                return;

            cargandoVehiculosPresentes = true;

            try
            {
                var lista = await api.GetVehiculosPresentes();
                if (lista == null) return;

                string currentMinute = DateTime.Now.ToString("yyyyMMddHHmm");
                string snapshot = currentMinute + "|" + string.Join("|", lista.Select(v =>
                    $"{v.placa};{v.estado};{v.horaIngreso:O};{v.horaConfirmacion:O}"));

                if (snapshot == vehiculosPresentesSnapshot)
                    return;

                vehiculosPresentesSnapshot = snapshot;

                dgvVehiculosPresentes.SuspendLayout();
                dgvVehiculosPresentes.Rows.Clear();

                foreach (var v in lista)
                {
                    DateTime fin = v.horaConfirmacion ?? DateTime.Now;
                    TimeSpan tiempoDentro = fin - v.horaIngreso;
                    string tiempoTxt = $"{Math.Max(0, (int)Math.Ceiling(tiempoDentro.TotalMinutes))} min";

                    dgvVehiculosPresentes.Rows.Add(
                        v.placa,
                        v.empresa,
                        v.estado,
                        v.tipo,
                        v.horaIngreso.ToString("HH:mm:ss"),
                        v.horaConfirmacion?.ToString("HH:mm:ss") ?? "-",
                        tiempoTxt
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando vehículos presentes: " + ex.Message);
            }
            finally
            {
                dgvVehiculosPresentes.ResumeLayout();
                cargandoVehiculosPresentes = false;
            }
        }

        private async void timerVehiculosPresentes_Tick(object? sender, EventArgs e)
        {
            if (tabAdmin.SelectedTab == VehiculosPresentes)
                await CargarVehiculosPresentes();
        }

        private async void tabAdmin_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabAdmin.SelectedTab == VehiculosPresentes)
            {
                timerVehiculosPresentes.Start();
                await CargarVehiculosPresentes();
            }
            else
            {
                timerVehiculosPresentes.Stop();
            }

            if (tabAdmin.SelectedTab == tabFinanzas)
                await CargarFinanzasActiva();

            if (tabAdmin.SelectedTab == tabAuditoria && !auditoriaCargada)
                await CargarAuditoria(showEmptyMessage: false);

            if (tabAdmin.SelectedTab == tabTorniquetes && !torniquetesCargados)
                await CargarTorniquetes(showEmptyMessage: false);
        }

        private async void btnRefrescar_Click(object sender, EventArgs e) => await CargarVehiculosPresentes();

        private async Task CargarFinanzasActiva()
        {
            if (tabFinanzasInterno.SelectedTab == Contabilidad && !contabilidadCargada)
                await CargarContabilidad();

            if (tabFinanzasInterno.SelectedTab == tabPage1 && !multasCargadas)
                await CargarMultas();

            if (tabFinanzasInterno.SelectedTab == tabPage2 && !cajasCargadas)
                await CargarCajas(showEmptyMessage: false);
        }

        private async Task CargarFinanzasSeleccionadas()
        {
            if (chkExportarContabilidad.Checked)
                await CargarContabilidad();

            if (chkExportarMultas.Checked)
                await CargarMultas();

            if (chkExportarCajas.Checked)
                await CargarCajas(showEmptyMessage: false);

            if (!chkExportarContabilidad.Checked && !chkExportarMultas.Checked && !chkExportarCajas.Checked)
                MessageBox.Show("Seleccione al menos un grupo de datos.");
        }

        private async Task ExportarFinanzasSeleccionadas()
        {
            if (!chkExportarContabilidad.Checked && !chkExportarMultas.Checked && !chkExportarCajas.Checked)
            {
                MessageBox.Show("Seleccione al menos un grupo para exportar.");
                return;
            }

            await CargarFinanzasSeleccionadas();

            var grupos = new List<string>();
            if (chkExportarContabilidad.Checked) grupos.Add("contabilidad");
            if (chkExportarMultas.Checked) grupos.Add("multas");
            if (chkExportarCajas.Checked) grupos.Add("cajas");

            if (!ConfirmarExportacionDatos(string.Join(", ", grupos)))
                return;

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"Finanzas_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);

            if (chkExportarContabilidad.Checked)
                EscribirSeccionCsv(sw, "CONTABILIDAD", dgvContabilidad);

            if (chkExportarMultas.Checked)
                EscribirSeccionCsv(sw, "MULTAS", dgvMultas);

            if (chkExportarCajas.Checked)
                EscribirSeccionCsv(sw, "CAJAS", dgvCajas);

            MessageBox.Show("Exportación de finanzas generada correctamente.");
            await RegistrarEventoProteccionDatos(
                "EXPORTAR_FINANZAS",
                "Exportación combinada de finanzas",
                $"Grupos: {string.Join(", ", grupos)}");
        }

        private static void EscribirSeccionCsv(StreamWriter sw, string titulo, DataGridView grid)
        {
            sw.WriteLine(titulo);

            var columnas = grid.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            sw.WriteLine(string.Join(";", columnas.Select(c => Csv(c.HeaderText))));

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                sw.WriteLine(string.Join(";", columnas.Select(c => Csv(row.Cells[c.Index].Value?.ToString() ?? ""))));
            }

            sw.WriteLine();
        }

        private static string Csv(string value)
        {
            value = value.Replace("\"", "\"\"");
            return value.Contains(';') || value.Contains('"') || value.Contains('\n')
                ? $"\"{value}\""
                : value;
        }

        private async void btnLimpiarPresentes_Click(object sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
                "Esta acción cerrará todas las entradas abiertas de vehículos presentes y pondrá los vehículos como fuera del parqueadero.\n\nDebe usarse solo para limpieza de puesta en marcha.\n\n¿Desea continuar?",
                "Confirmar limpieza",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes)
                return;

            string motivo = "Limpieza inicial de puesta en marcha";
            string usuario = Session.Usuario ?? "";

            btnLimpiarPresentes.Enabled = false;
            timerVehiculosPresentes.Stop();

            try
            {
                var (ok, mensaje, _) = await api.LimpiarVehiculosPresentes(usuario, motivo);

                MessageBox.Show(
                    mensaje,
                    ok ? "Limpieza completada" : "No se pudo limpiar",
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                vehiculosPresentesSnapshot = "";
                await CargarVehiculosPresentes();
            }
            finally
            {
                btnLimpiarPresentes.Enabled = true;

                if (tabAdmin.SelectedTab == VehiculosPresentes)
                    timerVehiculosPresentes.Start();
            }
        }

        // ===============================
        // CAJAS
        // ===============================
        private async Task CargarCajas(bool showEmptyMessage = true)
        {
            string desde = dtCajaDesde.Value.ToString("yyyy-MM-dd");
            string hasta = dtCajaHasta.Value.ToString("yyyy-MM-dd");

            var lista = await api.GetCajas(desde, hasta);

            if (lista == null || lista.Count == 0)
            {
                dgvCajas.Rows.Clear();
                if (showEmptyMessage)
                    MessageBox.Show("No hay turnos en ese rango.");
                return;
            }

            dgvCajas.SuspendLayout();
            try
            {
                dgvCajas.Rows.Clear();
                foreach (var c in lista)
                {
                    dgvCajas.Rows.Add(
                        c.turnoId,
                        c.operario,
                        c.inicio.ToString("dd/MM/yyyy HH:mm:ss"),
                        c.fin?.ToString("dd/MM/yyyy HH:mm:ss") ?? "-",
                        c.pagos,
                        $"${c.total:N0}",
                        c.estado
                    );
                }
            }
            finally
            {
                dgvCajas.ResumeLayout();
            }

            cajasCargadas = true;
        }

        private async void btnCargarCajas_Click(object sender, EventArgs e)
        {
            await CargarCajas();
        }

        private async void btnExportarExcelCajas_Click(object sender, EventArgs e)
        {
            if (!ConfirmarExportacionDatos("cierres de caja, operarios, pagos y totales"))
                return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo CSV (*.csv)|*.csv";
            sfd.FileName = "cajas.csv";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);

            sw.WriteLine("TurnoID;Operario;Inicio;Fin;Pagos;Total;Estado");

            foreach (DataGridViewRow row in dgvCajas.Rows)
            {
                if (row.IsNewRow) continue;

                sw.WriteLine(
                    $"{row.Cells[0].Value};" +
                    $"{row.Cells[1].Value};" +
                    $"{row.Cells[2].Value};" +
                    $"{row.Cells[3].Value};" +
                    $"{row.Cells[4].Value};" +
                    $"{row.Cells[5].Value};" +
                    $"{row.Cells[6].Value}"
                );
            }

            MessageBox.Show("Cajas exportadas correctamente.");
            await RegistrarEventoProteccionDatos(
                "EXPORTAR_CAJAS",
                "Exportación de cajas",
                $"Filas exportadas: {dgvCajas.Rows.Count}; rango: {dtCajaDesde.Value:yyyy-MM-dd} a {dtCajaHasta.Value:yyyy-MM-dd}");
        }

        private async Task CargarAuditoria(bool showEmptyMessage = true)
        {
            string desde = dtAuditoriaDesde.Value.ToString("yyyy-MM-dd");
            string hasta = dtAuditoriaHasta.Value.ToString("yyyy-MM-dd");
            string usuario = txtAuditoriaUsuario.Text.Trim();
            string accion = ObtenerAccionAuditoriaSeleccionada();

            var lista = await api.GetAuditoria(desde, hasta, usuario, accion);

            dgvAuditoria.Rows.Clear();

            if (lista == null || lista.Count == 0)
            {
                if (showEmptyMessage)
                    MessageBox.Show("No hay eventos de auditoría en ese rango.");
                auditoriaCargada = true;
                return;
            }

            dgvAuditoria.SuspendLayout();
            try
            {
                foreach (var a in lista)
                {
                    dgvAuditoria.Rows.Add(
                        a.id,
                        a.fecha.ToString("dd/MM/yyyy HH:mm:ss"),
                        a.usuario,
                        a.accion,
                        a.placa,
                        a.motivo,
                        a.observacion
                    );
                }
            }
            finally
            {
                dgvAuditoria.ResumeLayout();
            }

            auditoriaCargada = true;
        }

        private async void btnCargarAuditoria_Click(object sender, EventArgs e)
        {
            await CargarAuditoria();
        }

        private void InicializarFiltroAuditoriaAcciones()
        {
            cmbAuditoriaAccion.Items.Clear();
            cmbAuditoriaAccion.Items.Add("Todas");
            cmbAuditoriaAccion.Items.Add("APERTURA_MANUAL");
            cmbAuditoriaAccion.Items.Add("APERTURA_MANUAL_FALLIDA");
            cmbAuditoriaAccion.Items.Add("VEHICULO_SALIDA_PAGO_INVALIDO");
            cmbAuditoriaAccion.Items.Add("VEHICULO_CONFIRMACION_ESTADO_INVALIDO");
            cmbAuditoriaAccion.Items.Add("ASIGNAR_TAG_VEHICULO");
            cmbAuditoriaAccion.Items.Add("REASIGNAR_TAG");
            cmbAuditoriaAccion.Items.Add("ASIGNAR_QR_EMPRESA");
            cmbAuditoriaAccion.Items.Add("CAMBIAR_VIP_VEHICULO");
            cmbAuditoriaAccion.Items.Add("CAMBIAR_RELEVANCIA_CONDUCTOR");
            cmbAuditoriaAccion.Items.Add("CAMBIAR_TARIFAS");
            cmbAuditoriaAccion.Items.Add("CAMBIAR_CONFIG_MULTAS");
            cmbAuditoriaAccion.Items.Add("CAMBIAR_ROL_USUARIO");
            cmbAuditoriaAccion.Items.Add("ACTIVAR_USUARIO");
            cmbAuditoriaAccion.Items.Add("DESACTIVAR_USUARIO");
            cmbAuditoriaAccion.Items.Add("CAMBIAR_CLAVE");
            cmbAuditoriaAccion.Items.Add("LIMPIAR_VEHICULOS_PRESENTES");
            cmbAuditoriaAccion.Items.Add("REGULARIZAR_INGRESO");
            cmbAuditoriaAccion.Items.Add("CERRAR_TURNO");
            cmbAuditoriaAccion.Items.Add("CONSULTAR_DATOS_PERSONALES");
            cmbAuditoriaAccion.Items.Add("EXPORTAR_DATOS_PERSONALES");
            cmbAuditoriaAccion.Items.Add("EXPORTAR_TAGS");
            cmbAuditoriaAccion.Items.Add("EXPORTAR_CONTABILIDAD");
            cmbAuditoriaAccion.Items.Add("EXPORTAR_MULTAS");
            cmbAuditoriaAccion.Items.Add("EXPORTAR_CAJAS");
            cmbAuditoriaAccion.Items.Add("EXPORTAR_FINANZAS");
            cmbAuditoriaAccion.Items.Add("EXPORTAR_AUDITORIA");
            cmbAuditoriaAccion.Items.Add("EXPORTAR_TORNIQUETES");
            cmbAuditoriaAccion.SelectedIndex = 0;
        }

        private string ObtenerAccionAuditoriaSeleccionada()
        {
            string accion = cmbAuditoriaAccion.SelectedItem?.ToString() ?? "";
            return accion == "Todas" ? "" : accion;
        }

        private async void btnExportarAuditoria_Click(object sender, EventArgs e)
        {
            if (dgvAuditoria.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            if (!ConfirmarExportacionDatos("auditorías del sistema"))
                return;

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"Auditoria_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);
            sw.WriteLine("Id;Fecha;Usuario;Accion;Placa;Motivo;Observacion");

            foreach (DataGridViewRow row in dgvAuditoria.Rows)
            {
                if (row.IsNewRow) continue;

                sw.WriteLine(
                    $"{row.Cells[0].Value};" +
                    $"{row.Cells[1].Value};" +
                    $"{row.Cells[2].Value};" +
                    $"{row.Cells[3].Value};" +
                    $"{row.Cells[4].Value};" +
                    $"{row.Cells[5].Value?.ToString()?.Replace(";", " ")};" +
                    $"{row.Cells[6].Value?.ToString()?.Replace(";", " ")}"
                );
            }

            MessageBox.Show("Auditoría exportada correctamente.");
            await RegistrarEventoProteccionDatos(
                "EXPORTAR_AUDITORIA",
                "Exportación de auditoría",
                $"Filas exportadas: {dgvAuditoria.Rows.Count}; rango: {dtAuditoriaDesde.Value:yyyy-MM-dd} a {dtAuditoriaHasta.Value:yyyy-MM-dd}");
        }

        private void InicializarTabTorniquetes()
        {
            if (tabTorniquetes.Controls.Count > 0)
            {
                btnCargarTorniquetes.Click += async (_, _) => await CargarTorniquetes();
                btnExportarTorniquetes.Click += btnExportarTorniquetes_Click;
                btnGenerarQrEmpresa.Click += async (_, _) => await IniciarAsignacionQrEmpresaSeleccionada();
                btnGuardarControladoraTorniquete.Click += async (_, _) => await GuardarControladoraTorniquete();

                if (cmbTorniqueteAsignacion.SelectedIndex < 0)
                    cmbTorniqueteAsignacion.SelectedIndex = 0;

                return;
            }

            tabTorniquetes = new TabPage
            {
                Name = "tabTorniquetes",
                Text = "Torniquetes",
                Padding = new Padding(3),
                UseVisualStyleBackColor = true
            };

            dgvTorniqueteConteos = new DataGridView
            {
                Name = "dgvTorniqueteConteos",
                Location = new Point(0, 0),
                Size = new Size(520, 455),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            };
            dgvTorniqueteConteos.Columns.Add("Fecha", "Fecha");
            dgvTorniqueteConteos.Columns.Add("Empresa", "Empresa");
            dgvTorniqueteConteos.Columns.Add("Torniquete1", "Torniquete 1");
            dgvTorniqueteConteos.Columns.Add("Torniquete2", "Torniquete 2");
            dgvTorniqueteConteos.Columns.Add("Total", "Total");

            dgvEmpresaQrs = new DataGridView
            {
                Name = "dgvEmpresaQrs",
                Location = new Point(530, 0),
                Size = new Size(517, 455),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            };
            dgvEmpresaQrs.Columns.Add("EmpresaId", "Id");
            dgvEmpresaQrs.Columns[0].Visible = false;
            dgvEmpresaQrs.Columns.Add("Empresa", "Empresa");
            dgvEmpresaQrs.Columns.Add("CodigoQr", "Código Wiegand QR");
            dgvEmpresaQrs.Columns.Add("Activo", "Activo");
            dgvEmpresaQrs.Columns.Add("FechaCreacion", "Fecha creación");

            var lblDesde = new Label { Text = "Desde", Location = new Point(16, 509), AutoSize = true };
            dtTorniqueteDesde = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(60, 505),
                Size = new Size(130, 23)
            };

            var lblHasta = new Label { Text = "Hasta", Location = new Point(202, 509), AutoSize = true };
            dtTorniqueteHasta = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(242, 505),
                Size = new Size(140, 23)
            };

            btnCargarTorniquetes = new Button
            {
                Text = "Cargar",
                Location = new Point(398, 505),
                Size = new Size(91, 23)
            };
            btnCargarTorniquetes.Click += async (_, _) => await CargarTorniquetes();

            btnExportarTorniquetes = new Button
            {
                Text = "Exportar CSV",
                Location = new Point(503, 505),
                Size = new Size(122, 23)
            };
            btnExportarTorniquetes.Click += btnExportarTorniquetes_Click;

            btnGenerarQrEmpresa = new Button
            {
                Text = "Asignar QR con lector",
                Location = new Point(640, 505),
                Size = new Size(145, 23)
            };
            btnGenerarQrEmpresa.Click += async (_, _) => await IniciarAsignacionQrEmpresaSeleccionada();

            cmbTorniqueteAsignacion = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(795, 505),
                Size = new Size(125, 23)
            };
            cmbTorniqueteAsignacion.Items.Add("Torniquete 1");
            cmbTorniqueteAsignacion.Items.Add("Torniquete 2");
            cmbTorniqueteAsignacion.SelectedIndex = 0;

            var lblCtrlTitulo = new Label
            {
                Text = "Controladora torniquetes",
                Location = new Point(16, 548),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            var lblCtrlIp = new Label { Text = "IP", Location = new Point(190, 550), AutoSize = true };
            txtTorniqueteControllerIP = new TextBox { Location = new Point(215, 546), Size = new Size(120, 23) };
            var lblCtrlPort = new Label { Text = "Puerto", Location = new Point(350, 550), AutoSize = true };
            txtTorniqueteControllerPort = new TextBox { Location = new Point(398, 546), Size = new Size(70, 23) };
            var lblCtrlSn = new Label { Text = "Serial", Location = new Point(485, 550), AutoSize = true };
            txtTorniqueteControllerSN = new TextBox { Location = new Point(528, 546), Size = new Size(120, 23) };
            btnGuardarControladoraTorniquete = new Button
            {
                Text = "Guardar controladora",
                Location = new Point(665, 546),
                Size = new Size(150, 23)
            };
            btnGuardarControladoraTorniquete.Click += async (_, _) => await GuardarControladoraTorniquete();

            tabTorniquetes.Controls.Add(dgvTorniqueteConteos);
            tabTorniquetes.Controls.Add(dgvEmpresaQrs);
            tabTorniquetes.Controls.Add(lblDesde);
            tabTorniquetes.Controls.Add(dtTorniqueteDesde);
            tabTorniquetes.Controls.Add(lblHasta);
            tabTorniquetes.Controls.Add(dtTorniqueteHasta);
            tabTorniquetes.Controls.Add(btnCargarTorniquetes);
            tabTorniquetes.Controls.Add(btnExportarTorniquetes);
            tabTorniquetes.Controls.Add(btnGenerarQrEmpresa);
            tabTorniquetes.Controls.Add(cmbTorniqueteAsignacion);
            tabTorniquetes.Controls.Add(lblCtrlTitulo);
            tabTorniquetes.Controls.Add(lblCtrlIp);
            tabTorniquetes.Controls.Add(txtTorniqueteControllerIP);
            tabTorniquetes.Controls.Add(lblCtrlPort);
            tabTorniquetes.Controls.Add(txtTorniqueteControllerPort);
            tabTorniquetes.Controls.Add(lblCtrlSn);
            tabTorniquetes.Controls.Add(txtTorniqueteControllerSN);
            tabTorniquetes.Controls.Add(btnGuardarControladoraTorniquete);

            tabAdmin.Multiline = true;
            int torniquetesIndex = Math.Min(7, tabAdmin.TabPages.Count);
            tabAdmin.TabPages.Insert(torniquetesIndex, tabTorniquetes);
        }

        private async Task CargarTorniquetes(bool showEmptyMessage = true)
        {
            string desde = dtTorniqueteDesde.Value.ToString("yyyy-MM-dd");
            string hasta = dtTorniqueteHasta.Value.ToString("yyyy-MM-dd");

            var conteos = await api.GetConteosTorniquetes(desde, hasta);
            var qrs = await api.GetEmpresaQrs();
            var config = await api.GetConfigSistema();

            if (config != null)
            {
                txtTorniqueteControllerIP.Text = config.TorniqueteControllerIP;
                txtTorniqueteControllerPort.Text = config.TorniqueteControllerPort.ToString();
                txtTorniqueteControllerSN.Text = config.TorniqueteControllerSN.ToString();
            }

            dgvTorniqueteConteos.Rows.Clear();
            dgvEmpresaQrs.Rows.Clear();

            if (conteos != null)
            {
                foreach (var c in conteos)
                {
                    string fecha = DateTime.TryParse(c.fecha, out var f)
                        ? f.ToString("dd/MM/yyyy")
                        : c.fecha;

                    dgvTorniqueteConteos.Rows.Add(fecha, c.empresa, c.torniquete1, c.torniquete2, c.total);
                }
            }

            if (qrs != null)
            {
                foreach (var q in qrs)
                {
                    dgvEmpresaQrs.Rows.Add(
                        q.empresaId,
                        q.empresa,
                        q.codigoQr,
                        q.activo ? "Sí" : "No",
                        q.fechaCreacion?.ToString("dd/MM/yyyy HH:mm:ss") ?? "-"
                    );
                }
            }

            if (showEmptyMessage && (conteos == null || conteos.Count == 0))
                MessageBox.Show("No hay ingresos por torniquete en ese rango.");

            torniquetesCargados = true;
        }

        private async Task IniciarAsignacionQrEmpresaSeleccionada()
        {
            if (dgvEmpresaQrs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una empresa.");
                return;
            }

            int empresaId = Convert.ToInt32(dgvEmpresaQrs.SelectedRows[0].Cells[0].Value);
            string empresa = dgvEmpresaQrs.SelectedRows[0].Cells[1].Value?.ToString() ?? "";
            int torniquete = cmbTorniqueteAsignacion.SelectedIndex + 1;

            var confirmar = MessageBox.Show(
                $"¿Iniciar asignación de QR para {empresa} usando el lector del torniquete {torniquete}?\n\nDespués de confirmar, pase el QR por el lector.",
                "Asignar QR con lector",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            var (ok, mensaje) = await api.IniciarAsignacionQrEmpresa(empresaId, torniquete, Session.Usuario ?? "ADMIN");
            MessageBox.Show(
                mensaje,
                ok ? "Asignación iniciada" : "Error",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private async Task GuardarControladoraTorniquete()
        {
            if (string.IsNullOrWhiteSpace(txtTorniqueteControllerIP.Text))
            {
                MessageBox.Show("Ingrese la IP de la controladora de torniquetes.");
                return;
            }

            if (!int.TryParse(txtTorniqueteControllerPort.Text, out int port) || port <= 0)
            {
                MessageBox.Show("Puerto inválido.");
                return;
            }

            if (!long.TryParse(txtTorniqueteControllerSN.Text, out long sn) || sn <= 0)
            {
                MessageBox.Show("Serial inválido.");
                return;
            }

            var config = await api.GetConfigSistema();
            if (config == null)
            {
                MessageBox.Show("No se pudo cargar la configuración actual.");
                return;
            }

            config.TorniqueteControllerIP = txtTorniqueteControllerIP.Text.Trim();
            config.TorniqueteControllerPort = port;
            config.TorniqueteControllerSN = sn;

            var error = await api.GuardarConfigSistema(config);
            if (error != null)
            {
                MessageBox.Show("Error al guardar:\n" + error);
                return;
            }

            MessageBox.Show("Controladora de torniquetes guardada.");
        }

        private async void btnExportarTorniquetes_Click(object? sender, EventArgs e)
        {
            if (!ConfirmarExportacionDatos("conteo de tickets por empresa y fecha"))
                return;

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"Torniquetes_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);
            sw.WriteLine("Fecha;Empresa;Torniquete1;Torniquete2;Total");

            foreach (DataGridViewRow row in dgvTorniqueteConteos.Rows)
            {
                if (row.IsNewRow) continue;
                sw.WriteLine($"{row.Cells[0].Value};{row.Cells[1].Value};{row.Cells[2].Value};{row.Cells[3].Value};{row.Cells[4].Value}");
            }

            MessageBox.Show("Conteo de torniquetes exportado correctamente.");
            await RegistrarEventoProteccionDatos(
                "EXPORTAR_TORNIQUETES",
                "Exportación de conteos de torniquetes",
                $"Filas exportadas: {dgvTorniqueteConteos.Rows.Count}; rango: {dtTorniqueteDesde.Value:yyyy-MM-dd} a {dtTorniqueteHasta.Value:yyyy-MM-dd}");
        }
        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerVehiculosPresentes.Stop();
            timerVehiculosPresentes.Dispose();
            Application.Exit();
        }
       


        // ===============================
        // EVENTOS PENDIENTES (evitar excepciones)
        // ===============================
        private async void btnEditarEmpresa_Click(object sender, EventArgs e)
        {
            if (dgvEmpresas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una empresa");
                return;
            }

            string nombre = txtEmpresa.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese el nuevo nombre de la empresa");
                return;
            }

            int id = Convert.ToInt32(dgvEmpresas.SelectedRows[0].Cells[0].Value);
            var error = await api.EditarEmpresa(id, nombre);
            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            txtEmpresa.Clear();
            await CargarEmpresas();
            await CargarEmpresasVehiculos();
        }

        private void label15_Click(object sender, EventArgs e) { }

        private void dgvMultas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
