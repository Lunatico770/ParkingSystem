
namespace Parking.Client
{
    partial class AdminForm
    {
       
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelTop = new Panel();
            btnCerrarSesion = new Button();
            lblTitulo = new Label();
            cmsSistema = new ContextMenuStrip(components);
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripMenuItem3 = new ToolStripMenuItem();
            VehiculosPresentes = new TabPage();
            btnLimpiarPresentes = new Button();
            btnRefrescar = new Button();
            dgvVehiculosPresentes = new DataGridView();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            Column11 = new DataGridViewTextBoxColumn();
            Column12 = new DataGridViewTextBoxColumn();
            Column13 = new DataGridViewTextBoxColumn();
            Column14 = new DataGridViewTextBoxColumn();
            Contabilidad = new TabPage();
            lblTotal = new Label();
            dgvContabilidad = new DataGridView();
            Fecha = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            colAlcoholCodigo = new DataGridViewTextBoxColumn();
            colAlcoholOrigen = new DataGridViewTextBoxColumn();
            btnExportarExcel = new Button();
            btnBuscar = new Button();
            lblFiltroAlcoholCodigo = new Label();
            txtFiltroAlcoholCodigo = new TextBox();
            label19 = new Label();
            label18 = new Label();
            dtHasta = new DateTimePicker();
            dtDesde = new DateTimePicker();
            Sistema = new TabPage();
            tabSistemaInterno = new TabControl();
            tabSistemaTarifas = new TabPage();
            groupBoxMultas = new GroupBox();
            chkMultasGlobal = new CheckBox();
            lblZona1 = new Label();
            chkMultaZona1 = new CheckBox();
            lblTiempoMaxZona1 = new Label();
            txtMultaZona1_Tiempo = new TextBox();
            lblValorMultaZona1 = new Label();
            txtMultaZona1_Valor = new TextBox();
            lblZona2 = new Label();
            chkMultaZona2 = new CheckBox();
            lblTiempoMaxZona2 = new Label();
            txtMultaZona2_Tiempo = new TextBox();
            lblValorMultaZona2 = new Label();
            txtMultaZona2_Valor = new TextBox();
            lblZona3 = new Label();
            chkMultaZona3 = new CheckBox();
            lblTiempoMaxZona3 = new Label();
            txtMultaZona3_Tiempo = new TextBox();
            lblValorMultaZona3 = new Label();
            txtMultaZona3_Valor = new TextBox();
            groupBox4 = new GroupBox();
            label11 = new Label();
            txtValorMinT1 = new TextBox();
            txtValorMinT2 = new TextBox();
            label13 = new Label();
            txtValorFijo = new TextBox();
            label12 = new Label();
            label14 = new Label();
            cmbModoTarifa = new ComboBox();
            button2 = new Button();
            tabSistemaImpresion = new TabPage();
            groupBox6 = new GroupBox();
            label28 = new Label();
            label27 = new Label();
            label26 = new Label();
            label25 = new Label();
            label16 = new Label();
            btnGuardarEmpresa = new Button();
            txtMensajeTicket = new TextBox();
            txtEmpresaTelefono = new TextBox();
            txtEmpresaDireccion = new TextBox();
            txtEmpresaNit = new TextBox();
            txtEmpresaNombre = new TextBox();
            tabSistemaRed = new TabPage();
            dg1 = new GroupBox();
            lblRedServidorTitulo = new Label();
            lblRedTorniqueteSerial = new Label();
            lblRedTorniquetePuerto = new Label();
            lblRedTorniqueteIP = new Label();
            lblRedTorniquetesTitulo = new Label();
            lblRedBarrerasTitulo = new Label();
            btnGuardarControladoraTorniquete = new Button();
            txtTorniqueteControllerSN = new TextBox();
            txtTorniqueteControllerPort = new TextBox();
            txtTorniqueteControllerIP = new TextBox();
            label31 = new Label();
            label21 = new Label();
            btnGuardarServidor = new Button();
            txtServerPort = new TextBox();
            txtServerIP = new TextBox();
            btnGuardarIP = new Button();
            label20 = new Label();
            label17 = new Label();
            txtControllerSN = new TextBox();
            txtControllerPort = new TextBox();
            txtControllerIP = new TextBox();
            label15 = new Label();
            tabSistemaImpresora = new TabPage();
            grpImpresora = new GroupBox();
            lblImpresoraNombre = new Label();
            lblAnchoTicket = new Label();
            cmbImpresoras = new ComboBox();
            cmbAnchoTicket = new ComboBox();
            chkImpresionAutomatica = new CheckBox();
            btnGuardarImpresora = new Button();
            btnProbarImpresora = new Button();
            tabUsuarios = new TabPage();
            groupBox8 = new GroupBox();
            txtClaveActual = new TextBox();
            label22 = new Label();
            btnCambiarClave = new Button();
            label24 = new Label();
            txtClaveNueva = new TextBox();
            label23 = new Label();
            txtClaveNueva2 = new TextBox();
            groupBox7 = new GroupBox();
            btnActivarUsuario = new Button();
            btnDesactivarUsuario = new Button();
            groupBox3 = new GroupBox();
            label10 = new Label();
            label9 = new Label();
            label1 = new Label();
            cmbRolUsuario = new ComboBox();
            btnCrearUsuario = new Button();
            txtPasswordNuevo = new TextBox();
            txtUsuarioNuevo = new TextBox();
            dgvUsuarios = new DataGridView();
            UsuarioId = new DataGridViewTextBoxColumn();
            UsuarioNombre = new DataGridViewTextBoxColumn();
            RolUsuario = new DataGridViewTextBoxColumn();
            EstadoUsuario = new DataGridViewTextBoxColumn();
            tabTags = new TabPage();
            groupBox2 = new GroupBox();
            btnExportarTags = new Button();
            label8 = new Label();
            label7 = new Label();
            btnReasignarTag = new Button();
            cmbLectorTag = new ComboBox();
            cmbVehiculoTag = new ComboBox();
            dgvTags = new DataGridView();
            TagId = new DataGridViewTextBoxColumn();
            VehiculoTag = new DataGridViewTextBoxColumn();
            CodigoWiegand = new DataGridViewTextBoxColumn();
            tabConductores = new TabPage();
            grpNuevoConductor = new GroupBox();
            chkRelevante = new CheckBox();
            btnExportarConductoresVehiculos = new Button();
            btnImportarConductores = new Button();
            btnEliminarConductor = new Button();
            label6 = new Label();
            label5 = new Label();
            btnCrearConductor = new Button();
            label4 = new Label();
            btnEditarConductor = new Button();
            txtDocumento = new TextBox();
            txtPlacaConductor = new TextBox();
            txtNombreConductor = new TextBox();
            grpBuscarConductor = new GroupBox();
            lblBuscarConductor = new Label();
            txtBuscarConductor = new TextBox();
            btnBuscarConductor = new Button();
            dgvConductores = new DataGridView();
            ConductorId = new DataGridViewTextBoxColumn();
            Documento = new DataGridViewTextBoxColumn();
            ConductorNombre = new DataGridViewTextBoxColumn();
            Placa = new DataGridViewTextBoxColumn();
            Column28 = new DataGridViewTextBoxColumn();
            tabVehiculos = new TabPage();
            groupBox10 = new GroupBox();
            btnActivarVehiculo = new Button();
            btnDesactivarVehiculo = new Button();
            grpNuevoVehiculo = new GroupBox();
            chkEsVip = new CheckBox();
            label3 = new Label();
            label2 = new Label();
            btnEditarVehiculo = new Button();
            btnCrearVehiculo = new Button();
            cmbEmpresaVehiculo = new ComboBox();
            txtPlaca = new TextBox();
            grpBuscarVehiculo = new GroupBox();
            lblBuscarPlaca = new Label();
            txtBuscarVehiculo = new TextBox();
            lblEmpresaFiltro = new Label();
            cmbEmpresaFiltro = new ComboBox();
            lblEstadoVehiculo = new Label();
            cmbEstadoVehiculo = new ComboBox();
            btnBuscarVehiculo = new Button();
            dgvVehiculos = new DataGridView();
            VehiculoId = new DataGridViewTextBoxColumn();
            VehiculoPlaca = new DataGridViewTextBoxColumn();
            EmpresaNombre = new DataGridViewTextBoxColumn();
            EsVipVehiculo = new DataGridViewTextBoxColumn();
            EstadoVehiculo = new DataGridViewTextBoxColumn();
            tabEmpresas = new TabPage();
            groupBox9 = new GroupBox();
            btnDesactivarEmpresa = new Button();
            btnActivarEmpresa = new Button();
            panel1 = new Panel();
            groupBox1 = new GroupBox();
            btnFiltrarEmpresas = new Button();
            cmbFiltroEmpresaEstado = new ComboBox();
            txtFiltroEmpresa = new TextBox();
            btnEditarEmpresa = new Button();
            btnCrearEmpresa = new Button();
            txtEmpresa = new TextBox();
            dgvEmpresas = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            tabAdmin = new TabControl();
            tabMaestros = new TabPage();
            tabMaestrosInterno = new TabControl();
            tabFinanzas = new TabPage();
            tabFinanzasInterno = new TabControl();
            tabPage1 = new TabPage();
            lblTotalMultas = new Label();
            btnExportarExcelMultas = new Button();
            btnCargarMultas = new Button();
            label29 = new Label();
            label30 = new Label();
            dtMultaHasta = new DateTimePicker();
            dtMultaDesde = new DateTimePicker();
            dgvMultas = new DataGridView();
            Column15 = new DataGridViewTextBoxColumn();
            Column16 = new DataGridViewTextBoxColumn();
            Column20 = new DataGridViewTextBoxColumn();
            Column17 = new DataGridViewTextBoxColumn();
            Column18 = new DataGridViewTextBoxColumn();
            Column19 = new DataGridViewTextBoxColumn();
            tabPage2 = new TabPage();
            btnExportarExcelCajas = new Button();
            label33 = new Label();
            label34 = new Label();
            dtCajaHasta = new DateTimePicker();
            dtCajaDesde = new DateTimePicker();
            btnCargarCajas = new Button();
            dgvCajas = new DataGridView();
            Column21 = new DataGridViewTextBoxColumn();
            Column22 = new DataGridViewTextBoxColumn();
            Column23 = new DataGridViewTextBoxColumn();
            Column24 = new DataGridViewTextBoxColumn();
            Column25 = new DataGridViewTextBoxColumn();
            Column26 = new DataGridViewTextBoxColumn();
            Column27 = new DataGridViewTextBoxColumn();
            chkExportarContabilidad = new CheckBox();
            chkExportarMultas = new CheckBox();
            chkExportarCajas = new CheckBox();
            btnCargarFinanzasSeleccionadas = new Button();
            btnExportarFinanzasSeleccionadas = new Button();
            tabTorniquetes = new TabPage();
            dgvTorniqueteConteos = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dgvEmpresaQrs = new DataGridView();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dtTorniqueteDesde = new DateTimePicker();
            dtTorniqueteHasta = new DateTimePicker();
            btnCargarTorniquetes = new Button();
            btnExportarTorniquetes = new Button();
            btnGenerarQrEmpresa = new Button();
            cmbTorniqueteAsignacion = new ComboBox();
            tabAuditoria = new TabPage();
            btnExportarAuditoria = new Button();
            btnCargarAuditoria = new Button();
            cmbAuditoriaAccion = new ComboBox();
            txtAuditoriaUsuario = new TextBox();
            lblAuditoriaAccion = new Label();
            lblAuditoriaUsuario = new Label();
            lblAuditoriaHasta = new Label();
            lblAuditoriaDesde = new Label();
            dtAuditoriaHasta = new DateTimePicker();
            dtAuditoriaDesde = new DateTimePicker();
            dgvAuditoria = new DataGridView();
            AuditoriaId = new DataGridViewTextBoxColumn();
            AuditoriaFecha = new DataGridViewTextBoxColumn();
            AuditoriaUsuario = new DataGridViewTextBoxColumn();
            AuditoriaAccion = new DataGridViewTextBoxColumn();
            AuditoriaPlaca = new DataGridViewTextBoxColumn();
            AuditoriaMotivo = new DataGridViewTextBoxColumn();
            AuditoriaObservacion = new DataGridViewTextBoxColumn();
            chkMultas = new CheckBox();
            panelTop.SuspendLayout();
            cmsSistema.SuspendLayout();
            VehiculosPresentes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculosPresentes).BeginInit();
            Contabilidad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContabilidad).BeginInit();
            Sistema.SuspendLayout();
            tabSistemaInterno.SuspendLayout();
            tabSistemaTarifas.SuspendLayout();
            groupBoxMultas.SuspendLayout();
            groupBox4.SuspendLayout();
            tabSistemaImpresion.SuspendLayout();
            groupBox6.SuspendLayout();
            tabSistemaRed.SuspendLayout();
            dg1.SuspendLayout();
            tabSistemaImpresora.SuspendLayout();
            grpImpresora.SuspendLayout();
            tabUsuarios.SuspendLayout();
            groupBox8.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            tabTags.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTags).BeginInit();
            tabConductores.SuspendLayout();
            grpNuevoConductor.SuspendLayout();
            grpBuscarConductor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConductores).BeginInit();
            tabVehiculos.SuspendLayout();
            groupBox10.SuspendLayout();
            grpNuevoVehiculo.SuspendLayout();
            grpBuscarVehiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            tabEmpresas.SuspendLayout();
            groupBox9.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresas).BeginInit();
            tabAdmin.SuspendLayout();
            tabMaestros.SuspendLayout();
            tabMaestrosInterno.SuspendLayout();
            tabFinanzas.SuspendLayout();
            tabFinanzasInterno.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMultas).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCajas).BeginInit();
            tabTorniquetes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTorniqueteConteos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresaQrs).BeginInit();
            tabAuditoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAuditoria).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = SystemColors.ControlLight;
            panelTop.Controls.Add(btnCerrarSesion);
            panelTop.Controls.Add(lblTitulo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1058, 47);
            panelTop.TabIndex = 0;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(883, 7);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(162, 29);
            btnCerrarSesion.TabIndex = 1;
            btnCerrarSesion.Text = "Cerrar Sesion";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitulo.Location = new Point(10, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(185, 19);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Administrador del sistema";
            // 
            // cmsSistema
            // 
            cmsSistema.AccessibleName = "cmsSistema";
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
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.AccessibleName = "mnuAperturaManual";
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(163, 22);
            toolStripMenuItem2.Text = "Apertura manual";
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
            // 
            // VehiculosPresentes
            // 
            VehiculosPresentes.Controls.Add(btnLimpiarPresentes);
            VehiculosPresentes.Controls.Add(btnRefrescar);
            VehiculosPresentes.Controls.Add(dgvVehiculosPresentes);
            VehiculosPresentes.Location = new Point(4, 24);
            VehiculosPresentes.Name = "VehiculosPresentes";
            VehiculosPresentes.Padding = new Padding(3);
            VehiculosPresentes.Size = new Size(1047, 629);
            VehiculosPresentes.TabIndex = 7;
            VehiculosPresentes.Text = "Vehículos presentes";
            VehiculosPresentes.UseVisualStyleBackColor = true;
            // 
            // btnLimpiarPresentes
            // 
            btnLimpiarPresentes.Location = new Point(543, 455);
            btnLimpiarPresentes.Name = "btnLimpiarPresentes";
            btnLimpiarPresentes.Size = new Size(142, 23);
            btnLimpiarPresentes.TabIndex = 2;
            btnLimpiarPresentes.Text = "Limpiar entradas";
            btnLimpiarPresentes.UseVisualStyleBackColor = true;
            btnLimpiarPresentes.Click += btnLimpiarPresentes_Click;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Location = new Point(462, 455);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(75, 23);
            btnRefrescar.TabIndex = 1;
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // dgvVehiculosPresentes
            // 
            dgvVehiculosPresentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculosPresentes.Columns.AddRange(new DataGridViewColumn[] { Column8, Column9, Column10, Column11, Column12, Column13, Column14 });
            dgvVehiculosPresentes.Location = new Point(0, 0);
            dgvVehiculosPresentes.Name = "dgvVehiculosPresentes";
            dgvVehiculosPresentes.Size = new Size(1047, 449);
            dgvVehiculosPresentes.TabIndex = 0;
            // 
            // Column8
            // 
            Column8.HeaderText = "Placa";
            Column8.Name = "Column8";
            // 
            // Column9
            // 
            Column9.HeaderText = "Empresa";
            Column9.Name = "Column9";
            // 
            // Column10
            // 
            Column10.HeaderText = "Estado";
            Column10.Name = "Column10";
            // 
            // Column11
            // 
            Column11.HeaderText = "Tipo";
            Column11.Name = "Column11";
            // 
            // Column12
            // 
            Column12.HeaderText = "Hora ingreso";
            Column12.Name = "Column12";
            // 
            // Column13
            // 
            Column13.HeaderText = "Hora confirmación";
            Column13.Name = "Column13";
            // 
            // Column14
            // 
            Column14.HeaderText = "Tiempo dentro";
            Column14.Name = "Column14";
            // 
            // Contabilidad
            // 
            Contabilidad.Controls.Add(lblTotal);
            Contabilidad.Controls.Add(dgvContabilidad);
            Contabilidad.Controls.Add(btnExportarExcel);
            Contabilidad.Controls.Add(btnBuscar);
            Contabilidad.Controls.Add(lblFiltroAlcoholCodigo);
            Contabilidad.Controls.Add(txtFiltroAlcoholCodigo);
            Contabilidad.Controls.Add(label19);
            Contabilidad.Controls.Add(label18);
            Contabilidad.Controls.Add(dtHasta);
            Contabilidad.Controls.Add(dtDesde);
            Contabilidad.Location = new Point(4, 24);
            Contabilidad.Name = "Contabilidad";
            Contabilidad.Padding = new Padding(3);
            Contabilidad.Size = new Size(1033, 550);
            Contabilidad.TabIndex = 6;
            Contabilidad.Text = "Contabilidad";
            Contabilidad.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(650, 509);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(51, 15);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total: $0";
            // 
            // dgvContabilidad
            // 
            dgvContabilidad.AllowUserToAddRows = false;
            dgvContabilidad.AllowUserToDeleteRows = false;
            dgvContabilidad.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContabilidad.Columns.AddRange(new DataGridViewColumn[] { Fecha, Column1, Column2, Column3, Column4, Column5, Column6, Column7, colAlcoholCodigo, colAlcoholOrigen });
            dgvContabilidad.Location = new Point(0, 0);
            dgvContabilidad.Name = "dgvContabilidad";
            dgvContabilidad.ReadOnly = true;
            dgvContabilidad.RowHeadersVisible = false;
            dgvContabilidad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContabilidad.Size = new Size(1047, 455);
            dgvContabilidad.TabIndex = 6;
            // 
            // Fecha
            // 
            Fecha.HeaderText = "Fecha";
            Fecha.Name = "Fecha";
            Fecha.ReadOnly = true;
            // 
            // Column1
            // 
            Column1.HeaderText = "Placa";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Empresa";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Operario";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Tiempo1";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.HeaderText = "Tiempo2";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.HeaderText = "Valor";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.HeaderText = "Tipo";
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // colAlcoholCodigo
            // 
            colAlcoholCodigo.HeaderText = "Cod. alcohol";
            colAlcoholCodigo.Name = "colAlcoholCodigo";
            colAlcoholCodigo.ReadOnly = true;
            // 
            // colAlcoholOrigen
            // 
            colAlcoholOrigen.HeaderText = "Origen alcohol";
            colAlcoholOrigen.Name = "colAlcoholOrigen";
            colAlcoholOrigen.ReadOnly = true;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Location = new Point(503, 505);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(122, 23);
            btnExportarExcel.TabIndex = 5;
            btnExportarExcel.Text = "Exportar CSV";
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(398, 505);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(91, 23);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Cargar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblFiltroAlcoholCodigo
            // 
            lblFiltroAlcoholCodigo.AutoSize = true;
            lblFiltroAlcoholCodigo.Location = new Point(818, 487);
            lblFiltroAlcoholCodigo.Name = "lblFiltroAlcoholCodigo";
            lblFiltroAlcoholCodigo.Size = new Size(88, 15);
            lblFiltroAlcoholCodigo.TabIndex = 8;
            lblFiltroAlcoholCodigo.Text = "Código alcohol";
            // 
            // txtFiltroAlcoholCodigo
            // 
            txtFiltroAlcoholCodigo.Location = new Point(748, 505);
            txtFiltroAlcoholCodigo.Name = "txtFiltroAlcoholCodigo";
            txtFiltroAlcoholCodigo.Size = new Size(252, 23);
            txtFiltroAlcoholCodigo.TabIndex = 9;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(202, 509);
            label19.Name = "label19";
            label19.Size = new Size(37, 15);
            label19.TabIndex = 3;
            label19.Text = "Hasta";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(16, 509);
            label18.Name = "label18";
            label18.Size = new Size(39, 15);
            label18.TabIndex = 2;
            label18.Text = "Desde";
            // 
            // dtHasta
            // 
            dtHasta.Format = DateTimePickerFormat.Short;
            dtHasta.Location = new Point(242, 505);
            dtHasta.Name = "dtHasta";
            dtHasta.Size = new Size(140, 23);
            dtHasta.TabIndex = 1;
            // 
            // dtDesde
            // 
            dtDesde.Format = DateTimePickerFormat.Short;
            dtDesde.Location = new Point(60, 505);
            dtDesde.Name = "dtDesde";
            dtDesde.Size = new Size(130, 23);
            dtDesde.TabIndex = 0;
            // 
            // Sistema
            // 
            Sistema.Controls.Add(tabSistemaInterno);
            Sistema.Location = new Point(4, 24);
            Sistema.Name = "Sistema";
            Sistema.Padding = new Padding(3);
            Sistema.Size = new Size(1047, 629);
            Sistema.TabIndex = 5;
            Sistema.Text = "Sistema";
            Sistema.UseVisualStyleBackColor = true;
            // 
            // tabSistemaInterno
            // 
            tabSistemaInterno.Controls.Add(tabSistemaTarifas);
            tabSistemaInterno.Controls.Add(tabSistemaImpresion);
            tabSistemaInterno.Controls.Add(tabSistemaRed);
            tabSistemaInterno.Controls.Add(tabSistemaImpresora);
            tabSistemaInterno.Dock = DockStyle.Fill;
            tabSistemaInterno.Location = new Point(3, 3);
            tabSistemaInterno.Multiline = true;
            tabSistemaInterno.Name = "tabSistemaInterno";
            tabSistemaInterno.SelectedIndex = 0;
            tabSistemaInterno.Size = new Size(1041, 623);
            tabSistemaInterno.TabIndex = 26;
            // 
            // tabSistemaTarifas
            // 
            tabSistemaTarifas.Controls.Add(groupBoxMultas);
            tabSistemaTarifas.Controls.Add(groupBox4);
            tabSistemaTarifas.Controls.Add(button2);
            tabSistemaTarifas.Location = new Point(4, 24);
            tabSistemaTarifas.Name = "tabSistemaTarifas";
            tabSistemaTarifas.Padding = new Padding(3);
            tabSistemaTarifas.Size = new Size(1033, 595);
            tabSistemaTarifas.TabIndex = 0;
            tabSistemaTarifas.Text = "Tarifas y multas";
            tabSistemaTarifas.UseVisualStyleBackColor = true;
            // 
            // groupBoxMultas
            // 
            groupBoxMultas.Controls.Add(chkMultasGlobal);
            groupBoxMultas.Controls.Add(lblZona1);
            groupBoxMultas.Controls.Add(chkMultaZona1);
            groupBoxMultas.Controls.Add(lblTiempoMaxZona1);
            groupBoxMultas.Controls.Add(txtMultaZona1_Tiempo);
            groupBoxMultas.Controls.Add(lblValorMultaZona1);
            groupBoxMultas.Controls.Add(txtMultaZona1_Valor);
            groupBoxMultas.Controls.Add(lblZona2);
            groupBoxMultas.Controls.Add(chkMultaZona2);
            groupBoxMultas.Controls.Add(lblTiempoMaxZona2);
            groupBoxMultas.Controls.Add(txtMultaZona2_Tiempo);
            groupBoxMultas.Controls.Add(lblValorMultaZona2);
            groupBoxMultas.Controls.Add(txtMultaZona2_Valor);
            groupBoxMultas.Controls.Add(lblZona3);
            groupBoxMultas.Controls.Add(chkMultaZona3);
            groupBoxMultas.Controls.Add(lblTiempoMaxZona3);
            groupBoxMultas.Controls.Add(txtMultaZona3_Tiempo);
            groupBoxMultas.Controls.Add(lblValorMultaZona3);
            groupBoxMultas.Controls.Add(txtMultaZona3_Valor);
            groupBoxMultas.Location = new Point(136, 48);
            groupBoxMultas.Name = "groupBoxMultas";
            groupBoxMultas.Size = new Size(316, 429);
            groupBoxMultas.TabIndex = 23;
            groupBoxMultas.TabStop = false;
            groupBoxMultas.Text = "Multas por zona";
            // 
            // chkMultasGlobal
            // 
            chkMultasGlobal.Location = new Point(20, 30);
            chkMultasGlobal.Name = "chkMultasGlobal";
            chkMultasGlobal.Size = new Size(180, 20);
            chkMultasGlobal.TabIndex = 0;
            chkMultasGlobal.Text = "Habilitar sistema de multas";
            chkMultasGlobal.UseVisualStyleBackColor = true;
            // 
            // lblZona1
            // 
            lblZona1.Location = new Point(20, 70);
            lblZona1.Name = "lblZona1";
            lblZona1.Size = new Size(250, 20);
            lblZona1.TabIndex = 1;
            lblZona1.Text = "Zona 1 (ingreso → confirmación)";
            // 
            // chkMultaZona1
            // 
            chkMultaZona1.Location = new Point(20, 95);
            chkMultaZona1.Name = "chkMultaZona1";
            chkMultaZona1.Size = new Size(120, 20);
            chkMultaZona1.TabIndex = 2;
            chkMultaZona1.Text = "Habilitar multa";
            chkMultaZona1.UseVisualStyleBackColor = true;
            // 
            // lblTiempoMaxZona1
            // 
            lblTiempoMaxZona1.Location = new Point(20, 120);
            lblTiempoMaxZona1.Name = "lblTiempoMaxZona1";
            lblTiempoMaxZona1.Size = new Size(120, 20);
            lblTiempoMaxZona1.TabIndex = 3;
            lblTiempoMaxZona1.Text = "Tiempo máx. (min):";
            // 
            // txtMultaZona1_Tiempo
            // 
            txtMultaZona1_Tiempo.Location = new Point(150, 117);
            txtMultaZona1_Tiempo.Name = "txtMultaZona1_Tiempo";
            txtMultaZona1_Tiempo.Size = new Size(80, 23);
            txtMultaZona1_Tiempo.TabIndex = 4;
            txtMultaZona1_Tiempo.Text = "10";
            // 
            // lblValorMultaZona1
            // 
            lblValorMultaZona1.Location = new Point(20, 150);
            lblValorMultaZona1.Name = "lblValorMultaZona1";
            lblValorMultaZona1.Size = new Size(80, 20);
            lblValorMultaZona1.TabIndex = 5;
            lblValorMultaZona1.Text = "Valor multa:";
            // 
            // txtMultaZona1_Valor
            // 
            txtMultaZona1_Valor.Location = new Point(150, 147);
            txtMultaZona1_Valor.Name = "txtMultaZona1_Valor";
            txtMultaZona1_Valor.Size = new Size(80, 23);
            txtMultaZona1_Valor.TabIndex = 6;
            txtMultaZona1_Valor.Text = "5000";
            // 
            // lblZona2
            // 
            lblZona2.Location = new Point(20, 190);
            lblZona2.Name = "lblZona2";
            lblZona2.Size = new Size(250, 20);
            lblZona2.TabIndex = 7;
            lblZona2.Text = "Zona 2 (confirmación → pago)";
            // 
            // chkMultaZona2
            // 
            chkMultaZona2.Location = new Point(20, 215);
            chkMultaZona2.Name = "chkMultaZona2";
            chkMultaZona2.Size = new Size(120, 20);
            chkMultaZona2.TabIndex = 8;
            chkMultaZona2.Text = "Habilitar multa";
            chkMultaZona2.UseVisualStyleBackColor = true;
            // 
            // lblTiempoMaxZona2
            // 
            lblTiempoMaxZona2.Location = new Point(20, 240);
            lblTiempoMaxZona2.Name = "lblTiempoMaxZona2";
            lblTiempoMaxZona2.Size = new Size(120, 20);
            lblTiempoMaxZona2.TabIndex = 9;
            lblTiempoMaxZona2.Text = "Tiempo máx. (min):";
            // 
            // txtMultaZona2_Tiempo
            // 
            txtMultaZona2_Tiempo.Location = new Point(150, 237);
            txtMultaZona2_Tiempo.Name = "txtMultaZona2_Tiempo";
            txtMultaZona2_Tiempo.Size = new Size(80, 23);
            txtMultaZona2_Tiempo.TabIndex = 10;
            txtMultaZona2_Tiempo.Text = "30";
            // 
            // lblValorMultaZona2
            // 
            lblValorMultaZona2.Location = new Point(20, 270);
            lblValorMultaZona2.Name = "lblValorMultaZona2";
            lblValorMultaZona2.Size = new Size(80, 20);
            lblValorMultaZona2.TabIndex = 11;
            lblValorMultaZona2.Text = "Valor multa:";
            // 
            // txtMultaZona2_Valor
            // 
            txtMultaZona2_Valor.Location = new Point(150, 267);
            txtMultaZona2_Valor.Name = "txtMultaZona2_Valor";
            txtMultaZona2_Valor.Size = new Size(80, 23);
            txtMultaZona2_Valor.TabIndex = 12;
            txtMultaZona2_Valor.Text = "10000";
            // 
            // lblZona3
            // 
            lblZona3.Location = new Point(20, 310);
            lblZona3.Name = "lblZona3";
            lblZona3.Size = new Size(250, 20);
            lblZona3.TabIndex = 13;
            lblZona3.Text = "Zona 3 (pago → salida)";
            // 
            // chkMultaZona3
            // 
            chkMultaZona3.Location = new Point(20, 335);
            chkMultaZona3.Name = "chkMultaZona3";
            chkMultaZona3.Size = new Size(120, 20);
            chkMultaZona3.TabIndex = 14;
            chkMultaZona3.Text = "Habilitar multa";
            chkMultaZona3.UseVisualStyleBackColor = true;
            // 
            // lblTiempoMaxZona3
            // 
            lblTiempoMaxZona3.Location = new Point(20, 360);
            lblTiempoMaxZona3.Name = "lblTiempoMaxZona3";
            lblTiempoMaxZona3.Size = new Size(120, 20);
            lblTiempoMaxZona3.TabIndex = 15;
            lblTiempoMaxZona3.Text = "Tiempo máx. (min):";
            // 
            // txtMultaZona3_Tiempo
            // 
            txtMultaZona3_Tiempo.Location = new Point(150, 357);
            txtMultaZona3_Tiempo.Name = "txtMultaZona3_Tiempo";
            txtMultaZona3_Tiempo.Size = new Size(80, 23);
            txtMultaZona3_Tiempo.TabIndex = 16;
            txtMultaZona3_Tiempo.Text = "10";
            // 
            // lblValorMultaZona3
            // 
            lblValorMultaZona3.Location = new Point(20, 390);
            lblValorMultaZona3.Name = "lblValorMultaZona3";
            lblValorMultaZona3.Size = new Size(80, 20);
            lblValorMultaZona3.TabIndex = 17;
            lblValorMultaZona3.Text = "Valor multa:";
            // 
            // txtMultaZona3_Valor
            // 
            txtMultaZona3_Valor.Location = new Point(150, 387);
            txtMultaZona3_Valor.Name = "txtMultaZona3_Valor";
            txtMultaZona3_Valor.Size = new Size(80, 23);
            txtMultaZona3_Valor.TabIndex = 18;
            txtMultaZona3_Valor.Text = "5000";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(txtValorMinT1);
            groupBox4.Controls.Add(txtValorMinT2);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(txtValorFijo);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(cmbModoTarifa);
            groupBox4.Location = new Point(533, 48);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(316, 153);
            groupBox4.TabIndex = 18;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tarifas";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 30);
            label11.Name = "label11";
            label11.Size = new Size(53, 15);
            label11.TabIndex = 10;
            label11.Text = "Valor fijo";
            // 
            // txtValorMinT1
            // 
            txtValorMinT1.Location = new Point(126, 56);
            txtValorMinT1.Name = "txtValorMinT1";
            txtValorMinT1.Size = new Size(100, 23);
            txtValorMinT1.TabIndex = 8;
            // 
            // txtValorMinT2
            // 
            txtValorMinT2.Location = new Point(126, 85);
            txtValorMinT2.Name = "txtValorMinT2";
            txtValorMinT2.Size = new Size(100, 23);
            txtValorMinT2.TabIndex = 9;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(6, 88);
            label13.Name = "label13";
            label13.Size = new Size(88, 15);
            label13.TabIndex = 12;
            label13.Text = "Valor minuto t2";
            // 
            // txtValorFijo
            // 
            txtValorFijo.Location = new Point(126, 27);
            txtValorFijo.Name = "txtValorFijo";
            txtValorFijo.Size = new Size(100, 23);
            txtValorFijo.TabIndex = 7;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 59);
            label12.Name = "label12";
            label12.Size = new Size(88, 15);
            label12.TabIndex = 11;
            label12.Text = "Valor minuto t1";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 120);
            label14.Name = "label14";
            label14.Size = new Size(77, 15);
            label14.TabIndex = 14;
            label14.Text = "Tipo de tarifa";
            // 
            // cmbModoTarifa
            // 
            cmbModoTarifa.FormattingEnabled = true;
            cmbModoTarifa.Location = new Point(126, 117);
            cmbModoTarifa.Name = "cmbModoTarifa";
            cmbModoTarifa.Size = new Size(145, 23);
            cmbModoTarifa.TabIndex = 13;
            cmbModoTarifa.SelectionChangeCommitted += cmbModoTarifa_SelectionChangeCommitted;
            // 
            // button2
            // 
            button2.Location = new Point(458, 527);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 4;
            button2.Text = "Guardar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnGuardarConfig_Click;
            // 
            // tabSistemaImpresion
            // 
            tabSistemaImpresion.Controls.Add(groupBox6);
            tabSistemaImpresion.Location = new Point(4, 24);
            tabSistemaImpresion.Name = "tabSistemaImpresion";
            tabSistemaImpresion.Padding = new Padding(3);
            tabSistemaImpresion.Size = new Size(1033, 595);
            tabSistemaImpresion.TabIndex = 1;
            tabSistemaImpresion.Text = "Datos de impresión";
            tabSistemaImpresion.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(label28);
            groupBox6.Controls.Add(label27);
            groupBox6.Controls.Add(label26);
            groupBox6.Controls.Add(label25);
            groupBox6.Controls.Add(label16);
            groupBox6.Controls.Add(btnGuardarEmpresa);
            groupBox6.Controls.Add(txtMensajeTicket);
            groupBox6.Controls.Add(txtEmpresaTelefono);
            groupBox6.Controls.Add(txtEmpresaDireccion);
            groupBox6.Controls.Add(txtEmpresaNit);
            groupBox6.Controls.Add(txtEmpresaNombre);
            groupBox6.Location = new Point(346, 12);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(311, 565);
            groupBox6.TabIndex = 22;
            groupBox6.TabStop = false;
            groupBox6.Text = "Datos de la empresa";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(114, 400);
            label28.Name = "label28";
            label28.Size = new Size(83, 15);
            label28.TabIndex = 10;
            label28.Text = "Mensaje ticket";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(126, 310);
            label27.Name = "label27";
            label27.Size = new Size(53, 15);
            label27.TabIndex = 9;
            label27.Text = "Telefono";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(122, 208);
            label26.Name = "label26";
            label26.Size = new Size(57, 15);
            label26.TabIndex = 8;
            label26.Text = "Direccion";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(139, 121);
            label25.Name = "label25";
            label25.Size = new Size(26, 15);
            label25.TabIndex = 7;
            label25.Text = "Nit ";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(87, 31);
            label16.Name = "label16";
            label16.Size = new Size(127, 15);
            label16.TabIndex = 6;
            label16.Text = "Nombre de la empresa";
            // 
            // btnGuardarEmpresa
            // 
            btnGuardarEmpresa.Location = new Point(122, 526);
            btnGuardarEmpresa.Name = "btnGuardarEmpresa";
            btnGuardarEmpresa.Size = new Size(75, 23);
            btnGuardarEmpresa.TabIndex = 5;
            btnGuardarEmpresa.Text = "Guardar";
            btnGuardarEmpresa.UseVisualStyleBackColor = true;
            btnGuardarEmpresa.Click += btnGuardarEmpresa_Click;
            // 
            // txtMensajeTicket
            // 
            txtMensajeTicket.Location = new Point(19, 410);
            txtMensajeTicket.Multiline = true;
            txtMensajeTicket.Name = "txtMensajeTicket";
            txtMensajeTicket.Size = new Size(263, 100);
            txtMensajeTicket.TabIndex = 4;
            // 
            // txtEmpresaTelefono
            // 
            txtEmpresaTelefono.Location = new Point(19, 341);
            txtEmpresaTelefono.Name = "txtEmpresaTelefono";
            txtEmpresaTelefono.Size = new Size(263, 23);
            txtEmpresaTelefono.TabIndex = 3;
            // 
            // txtEmpresaDireccion
            // 
            txtEmpresaDireccion.Location = new Point(19, 246);
            txtEmpresaDireccion.Name = "txtEmpresaDireccion";
            txtEmpresaDireccion.Size = new Size(263, 23);
            txtEmpresaDireccion.TabIndex = 2;
            // 
            // txtEmpresaNit
            // 
            txtEmpresaNit.Location = new Point(19, 148);
            txtEmpresaNit.Name = "txtEmpresaNit";
            txtEmpresaNit.Size = new Size(263, 23);
            txtEmpresaNit.TabIndex = 1;
            // 
            // txtEmpresaNombre
            // 
            txtEmpresaNombre.Location = new Point(19, 60);
            txtEmpresaNombre.Name = "txtEmpresaNombre";
            txtEmpresaNombre.Size = new Size(263, 23);
            txtEmpresaNombre.TabIndex = 0;
            // 
            // tabSistemaRed
            // 
            tabSistemaRed.Controls.Add(dg1);
            tabSistemaRed.Location = new Point(4, 24);
            tabSistemaRed.Name = "tabSistemaRed";
            tabSistemaRed.Padding = new Padding(3);
            tabSistemaRed.Size = new Size(1033, 595);
            tabSistemaRed.TabIndex = 2;
            tabSistemaRed.Text = "Red y controladoras";
            tabSistemaRed.UseVisualStyleBackColor = true;
            // 
            // dg1
            // 
            dg1.Controls.Add(lblRedServidorTitulo);
            dg1.Controls.Add(lblRedTorniqueteSerial);
            dg1.Controls.Add(lblRedTorniquetePuerto);
            dg1.Controls.Add(lblRedTorniqueteIP);
            dg1.Controls.Add(lblRedTorniquetesTitulo);
            dg1.Controls.Add(lblRedBarrerasTitulo);
            dg1.Controls.Add(btnGuardarControladoraTorniquete);
            dg1.Controls.Add(txtTorniqueteControllerSN);
            dg1.Controls.Add(txtTorniqueteControllerPort);
            dg1.Controls.Add(txtTorniqueteControllerIP);
            dg1.Controls.Add(label31);
            dg1.Controls.Add(label21);
            dg1.Controls.Add(btnGuardarServidor);
            dg1.Controls.Add(txtServerPort);
            dg1.Controls.Add(txtServerIP);
            dg1.Controls.Add(btnGuardarIP);
            dg1.Controls.Add(label20);
            dg1.Controls.Add(label17);
            dg1.Controls.Add(txtControllerSN);
            dg1.Controls.Add(txtControllerPort);
            dg1.Controls.Add(txtControllerIP);
            dg1.Controls.Add(label15);
            dg1.Location = new Point(26, 18);
            dg1.Name = "dg1";
            dg1.Size = new Size(980, 545);
            dg1.TabIndex = 25;
            dg1.TabStop = false;
            dg1.Text = "Configuración de red y controladoras";
            // 
            // lblRedServidorTitulo
            // 
            lblRedServidorTitulo.AutoSize = true;
            lblRedServidorTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRedServidorTitulo.Location = new Point(690, 31);
            lblRedServidorTitulo.Name = "lblRedServidorTitulo";
            lblRedServidorTitulo.Size = new Size(96, 15);
            lblRedServidorTitulo.TabIndex = 17;
            lblRedServidorTitulo.Text = "Servidor cliente";
            // 
            // lblRedTorniqueteSerial
            // 
            lblRedTorniqueteSerial.AutoSize = true;
            lblRedTorniqueteSerial.Location = new Point(360, 206);
            lblRedTorniqueteSerial.Name = "lblRedTorniqueteSerial";
            lblRedTorniqueteSerial.Size = new Size(35, 15);
            lblRedTorniqueteSerial.TabIndex = 16;
            lblRedTorniqueteSerial.Text = "Serial";
            // 
            // lblRedTorniquetePuerto
            // 
            lblRedTorniquetePuerto.AutoSize = true;
            lblRedTorniquetePuerto.Location = new Point(360, 126);
            lblRedTorniquetePuerto.Name = "lblRedTorniquetePuerto";
            lblRedTorniquetePuerto.Size = new Size(42, 15);
            lblRedTorniquetePuerto.TabIndex = 15;
            lblRedTorniquetePuerto.Text = "Puerto";
            // 
            // lblRedTorniqueteIP
            // 
            lblRedTorniqueteIP.AutoSize = true;
            lblRedTorniqueteIP.Location = new Point(360, 66);
            lblRedTorniqueteIP.Name = "lblRedTorniqueteIP";
            lblRedTorniqueteIP.Size = new Size(88, 15);
            lblRedTorniqueteIP.TabIndex = 14;
            lblRedTorniqueteIP.Text = "IP controladora";
            // 
            // lblRedTorniquetesTitulo
            // 
            lblRedTorniquetesTitulo.AutoSize = true;
            lblRedTorniquetesTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRedTorniquetesTitulo.Location = new Point(360, 31);
            lblRedTorniquetesTitulo.Name = "lblRedTorniquetesTitulo";
            lblRedTorniquetesTitulo.Size = new Size(147, 15);
            lblRedTorniquetesTitulo.TabIndex = 13;
            lblRedTorniquetesTitulo.Text = "Controladora torniquetes";
            // 
            // lblRedBarrerasTitulo
            // 
            lblRedBarrerasTitulo.AutoSize = true;
            lblRedBarrerasTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRedBarrerasTitulo.Location = new Point(30, 31);
            lblRedBarrerasTitulo.Name = "lblRedBarrerasTitulo";
            lblRedBarrerasTitulo.Size = new Size(128, 15);
            lblRedBarrerasTitulo.TabIndex = 12;
            lblRedBarrerasTitulo.Text = "Controladora barreras";
            // 
            // btnGuardarControladoraTorniquete
            // 
            btnGuardarControladoraTorniquete.Location = new Point(360, 292);
            btnGuardarControladoraTorniquete.Name = "btnGuardarControladoraTorniquete";
            btnGuardarControladoraTorniquete.Size = new Size(150, 23);
            btnGuardarControladoraTorniquete.TabIndex = 11;
            btnGuardarControladoraTorniquete.Text = "Guardar controladora";
            btnGuardarControladoraTorniquete.UseVisualStyleBackColor = true;
            // 
            // txtTorniqueteControllerSN
            // 
            txtTorniqueteControllerSN.Location = new Point(360, 229);
            txtTorniqueteControllerSN.Name = "txtTorniqueteControllerSN";
            txtTorniqueteControllerSN.PlaceholderText = "Serial";
            txtTorniqueteControllerSN.Size = new Size(150, 23);
            txtTorniqueteControllerSN.TabIndex = 10;
            // 
            // txtTorniqueteControllerPort
            // 
            txtTorniqueteControllerPort.Location = new Point(360, 149);
            txtTorniqueteControllerPort.Name = "txtTorniqueteControllerPort";
            txtTorniqueteControllerPort.PlaceholderText = "Puerto";
            txtTorniqueteControllerPort.Size = new Size(150, 23);
            txtTorniqueteControllerPort.TabIndex = 9;
            // 
            // txtTorniqueteControllerIP
            // 
            txtTorniqueteControllerIP.Location = new Point(360, 89);
            txtTorniqueteControllerIP.Name = "txtTorniqueteControllerIP";
            txtTorniqueteControllerIP.PlaceholderText = "IP controladora";
            txtTorniqueteControllerIP.Size = new Size(150, 23);
            txtTorniqueteControllerIP.TabIndex = 8;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new Point(690, 126);
            label31.Name = "label31";
            label31.Size = new Size(42, 15);
            label31.TabIndex = 11;
            label31.Text = "Puerto";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(690, 66);
            label21.Name = "label21";
            label21.Size = new Size(62, 15);
            label21.TabIndex = 10;
            label21.Text = "IP servidor";
            // 
            // btnGuardarServidor
            // 
            btnGuardarServidor.Location = new Point(690, 208);
            btnGuardarServidor.Name = "btnGuardarServidor";
            btnGuardarServidor.Size = new Size(150, 23);
            btnGuardarServidor.TabIndex = 9;
            btnGuardarServidor.Text = "Guardar";
            btnGuardarServidor.UseVisualStyleBackColor = true;
            btnGuardarServidor.Click += btnGuardarServidor_Click;
            // 
            // txtServerPort
            // 
            txtServerPort.Location = new Point(690, 149);
            txtServerPort.Name = "txtServerPort";
            txtServerPort.Size = new Size(150, 23);
            txtServerPort.TabIndex = 8;
            // 
            // txtServerIP
            // 
            txtServerIP.Location = new Point(690, 89);
            txtServerIP.Name = "txtServerIP";
            txtServerIP.Size = new Size(150, 23);
            txtServerIP.TabIndex = 7;
            // 
            // btnGuardarIP
            // 
            btnGuardarIP.Location = new Point(30, 292);
            btnGuardarIP.Name = "btnGuardarIP";
            btnGuardarIP.Size = new Size(150, 23);
            btnGuardarIP.TabIndex = 6;
            btnGuardarIP.Text = "Guardar";
            btnGuardarIP.UseVisualStyleBackColor = true;
            btnGuardarIP.Click += btnGuardarIP_Click;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(30, 206);
            label20.Name = "label20";
            label20.Size = new Size(35, 15);
            label20.TabIndex = 5;
            label20.Text = "Serial";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(30, 126);
            label17.Name = "label17";
            label17.Size = new Size(42, 15);
            label17.TabIndex = 4;
            label17.Text = "Puerto";
            // 
            // txtControllerSN
            // 
            txtControllerSN.Location = new Point(30, 229);
            txtControllerSN.Name = "txtControllerSN";
            txtControllerSN.Size = new Size(150, 23);
            txtControllerSN.TabIndex = 3;
            // 
            // txtControllerPort
            // 
            txtControllerPort.Location = new Point(30, 149);
            txtControllerPort.Name = "txtControllerPort";
            txtControllerPort.Size = new Size(150, 23);
            txtControllerPort.TabIndex = 2;
            // 
            // txtControllerIP
            // 
            txtControllerIP.Location = new Point(30, 89);
            txtControllerIP.Name = "txtControllerIP";
            txtControllerIP.Size = new Size(150, 23);
            txtControllerIP.TabIndex = 1;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(30, 66);
            label15.Name = "label15";
            label15.Size = new Size(88, 15);
            label15.TabIndex = 0;
            label15.Text = "IP controladora";
            // 
            // tabSistemaImpresora
            // 
            tabSistemaImpresora.Controls.Add(grpImpresora);
            tabSistemaImpresora.Location = new Point(4, 24);
            tabSistemaImpresora.Name = "tabSistemaImpresora";
            tabSistemaImpresora.Padding = new Padding(3);
            tabSistemaImpresora.Size = new Size(1033, 595);
            tabSistemaImpresora.TabIndex = 3;
            tabSistemaImpresora.Text = "Impresora";
            tabSistemaImpresora.UseVisualStyleBackColor = true;
            // 
            // grpImpresora
            // 
            grpImpresora.Controls.Add(lblImpresoraNombre);
            grpImpresora.Controls.Add(lblAnchoTicket);
            grpImpresora.Controls.Add(cmbImpresoras);
            grpImpresora.Controls.Add(cmbAnchoTicket);
            grpImpresora.Controls.Add(chkImpresionAutomatica);
            grpImpresora.Controls.Add(btnGuardarImpresora);
            grpImpresora.Controls.Add(btnProbarImpresora);
            grpImpresora.Location = new Point(290, 80);
            grpImpresora.Name = "grpImpresora";
            grpImpresora.Size = new Size(450, 300);
            grpImpresora.TabIndex = 0;
            grpImpresora.TabStop = false;
            grpImpresora.Text = "Configuración local de impresora";
            // 
            // lblImpresoraNombre
            // 
            lblImpresoraNombre.AutoSize = true;
            lblImpresoraNombre.Location = new Point(34, 44);
            lblImpresoraNombre.Name = "lblImpresoraNombre";
            lblImpresoraNombre.Size = new Size(60, 15);
            lblImpresoraNombre.TabIndex = 0;
            lblImpresoraNombre.Text = "Impresora";
            // 
            // lblAnchoTicket
            // 
            lblAnchoTicket.AutoSize = true;
            lblAnchoTicket.Location = new Point(34, 114);
            lblAnchoTicket.Name = "lblAnchoTicket";
            lblAnchoTicket.Size = new Size(74, 15);
            lblAnchoTicket.TabIndex = 1;
            lblAnchoTicket.Text = "Ancho ticket";
            // 
            // cmbImpresoras
            // 
            cmbImpresoras.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbImpresoras.FormattingEnabled = true;
            cmbImpresoras.Location = new Point(34, 66);
            cmbImpresoras.Name = "cmbImpresoras";
            cmbImpresoras.Size = new Size(370, 23);
            cmbImpresoras.TabIndex = 2;
            // 
            // cmbAnchoTicket
            // 
            cmbAnchoTicket.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnchoTicket.FormattingEnabled = true;
            cmbAnchoTicket.Items.AddRange(new object[] { "58 mm", "80 mm" });
            cmbAnchoTicket.Location = new Point(34, 136);
            cmbAnchoTicket.Name = "cmbAnchoTicket";
            cmbAnchoTicket.Size = new Size(140, 23);
            cmbAnchoTicket.TabIndex = 3;
            // 
            // chkImpresionAutomatica
            // 
            chkImpresionAutomatica.AutoSize = true;
            chkImpresionAutomatica.Location = new Point(34, 185);
            chkImpresionAutomatica.Name = "chkImpresionAutomatica";
            chkImpresionAutomatica.Size = new Size(214, 19);
            chkImpresionAutomatica.TabIndex = 4;
            chkImpresionAutomatica.Text = "Imprimir automáticamente al pagar";
            chkImpresionAutomatica.UseVisualStyleBackColor = true;
            // 
            // btnGuardarImpresora
            // 
            btnGuardarImpresora.Location = new Point(34, 236);
            btnGuardarImpresora.Name = "btnGuardarImpresora";
            btnGuardarImpresora.Size = new Size(150, 27);
            btnGuardarImpresora.TabIndex = 5;
            btnGuardarImpresora.Text = "Guardar";
            btnGuardarImpresora.UseVisualStyleBackColor = true;
            // 
            // btnProbarImpresora
            // 
            btnProbarImpresora.Location = new Point(200, 236);
            btnProbarImpresora.Name = "btnProbarImpresora";
            btnProbarImpresora.Size = new Size(150, 27);
            btnProbarImpresora.TabIndex = 6;
            btnProbarImpresora.Text = "Probar impresión";
            btnProbarImpresora.UseVisualStyleBackColor = true;
            // 
            // tabUsuarios
            // 
            tabUsuarios.Controls.Add(groupBox8);
            tabUsuarios.Controls.Add(groupBox7);
            tabUsuarios.Controls.Add(groupBox3);
            tabUsuarios.Controls.Add(dgvUsuarios);
            tabUsuarios.Location = new Point(4, 24);
            tabUsuarios.Name = "tabUsuarios";
            tabUsuarios.Padding = new Padding(3);
            tabUsuarios.Size = new Size(1047, 629);
            tabUsuarios.TabIndex = 4;
            tabUsuarios.Text = "Usuarios";
            tabUsuarios.UseVisualStyleBackColor = true;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(txtClaveActual);
            groupBox8.Controls.Add(label22);
            groupBox8.Controls.Add(btnCambiarClave);
            groupBox8.Controls.Add(label24);
            groupBox8.Controls.Add(txtClaveNueva);
            groupBox8.Controls.Add(label23);
            groupBox8.Controls.Add(txtClaveNueva2);
            groupBox8.Location = new Point(0, 418);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(1044, 94);
            groupBox8.TabIndex = 11;
            groupBox8.TabStop = false;
            groupBox8.Text = "Control administrador";
            // 
            // txtClaveActual
            // 
            txtClaveActual.Location = new Point(93, 48);
            txtClaveActual.Name = "txtClaveActual";
            txtClaveActual.PasswordChar = '*';
            txtClaveActual.Size = new Size(153, 23);
            txtClaveActual.TabIndex = 3;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(118, 30);
            label22.Name = "label22";
            label22.Size = new Size(102, 15);
            label22.TabIndex = 7;
            label22.Text = "Contraseña actual";
            // 
            // btnCambiarClave
            // 
            btnCambiarClave.Location = new Point(611, 47);
            btnCambiarClave.Name = "btnCambiarClave";
            btnCambiarClave.Size = new Size(153, 23);
            btnCambiarClave.TabIndex = 6;
            btnCambiarClave.Text = "Guardar";
            btnCambiarClave.UseVisualStyleBackColor = true;
            btnCambiarClave.Click += btnCambiarClave_Click;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(443, 30);
            label24.Name = "label24";
            label24.Size = new Size(151, 15);
            label24.TabIndex = 9;
            label24.Text = "confirme nueva contraseña";
            // 
            // txtClaveNueva
            // 
            txtClaveNueva.Location = new Point(265, 48);
            txtClaveNueva.Name = "txtClaveNueva";
            txtClaveNueva.Size = new Size(153, 23);
            txtClaveNueva.TabIndex = 4;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(291, 30);
            label23.Name = "label23";
            label23.Size = new Size(100, 15);
            label23.TabIndex = 8;
            label23.Text = "nueva contraseña";
            // 
            // txtClaveNueva2
            // 
            txtClaveNueva2.Location = new Point(441, 48);
            txtClaveNueva2.Name = "txtClaveNueva2";
            txtClaveNueva2.Size = new Size(153, 23);
            txtClaveNueva2.TabIndex = 5;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(btnActivarUsuario);
            groupBox7.Controls.Add(btnDesactivarUsuario);
            groupBox7.Location = new Point(0, 333);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(1044, 79);
            groupBox7.TabIndex = 10;
            groupBox7.TabStop = false;
            groupBox7.Text = "Control usuario";
            // 
            // btnActivarUsuario
            // 
            btnActivarUsuario.Location = new Point(93, 32);
            btnActivarUsuario.Name = "btnActivarUsuario";
            btnActivarUsuario.Size = new Size(153, 23);
            btnActivarUsuario.TabIndex = 1;
            btnActivarUsuario.Text = "Activar Usuario";
            btnActivarUsuario.UseVisualStyleBackColor = true;
            btnActivarUsuario.Click += btnActivarUsuario_Click;
            // 
            // btnDesactivarUsuario
            // 
            btnDesactivarUsuario.Location = new Point(265, 32);
            btnDesactivarUsuario.Name = "btnDesactivarUsuario";
            btnDesactivarUsuario.Size = new Size(153, 23);
            btnDesactivarUsuario.TabIndex = 2;
            btnDesactivarUsuario.Text = "Desactivar Usuario";
            btnDesactivarUsuario.UseVisualStyleBackColor = true;
            btnDesactivarUsuario.Click += btnDesactivarUsuario_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(cmbRolUsuario);
            groupBox3.Controls.Add(btnCrearUsuario);
            groupBox3.Controls.Add(txtPasswordNuevo);
            groupBox3.Controls.Add(txtUsuarioNuevo);
            groupBox3.Dock = DockStyle.Top;
            groupBox3.Location = new Point(3, 252);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1041, 81);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Nuevo usuario";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(474, 19);
            label10.Name = "label10";
            label10.Size = new Size(24, 15);
            label10.TabIndex = 8;
            label10.Text = "Rol";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(327, 19);
            label9.Name = "label9";
            label9.Size = new Size(67, 15);
            label9.TabIndex = 7;
            label9.Text = "Contraseña";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 19);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 6;
            label1.Text = "Usuario";
            // 
            // cmbRolUsuario
            // 
            cmbRolUsuario.FormattingEnabled = true;
            cmbRolUsuario.Items.AddRange(new object[] { "ADMIN", "OPERARIO" });
            cmbRolUsuario.Location = new Point(474, 35);
            cmbRolUsuario.Name = "cmbRolUsuario";
            cmbRolUsuario.Size = new Size(153, 23);
            cmbRolUsuario.TabIndex = 4;
            // 
            // btnCrearUsuario
            // 
            btnCrearUsuario.Location = new Point(651, 31);
            btnCrearUsuario.Name = "btnCrearUsuario";
            btnCrearUsuario.Size = new Size(153, 28);
            btnCrearUsuario.TabIndex = 3;
            btnCrearUsuario.Text = "Crear Usuario";
            btnCrearUsuario.UseVisualStyleBackColor = true;
            btnCrearUsuario.Click += btnCrearUsuario_Click;
            // 
            // txtPasswordNuevo
            // 
            txtPasswordNuevo.Location = new Point(318, 35);
            txtPasswordNuevo.Name = "txtPasswordNuevo";
            txtPasswordNuevo.PasswordChar = '*';
            txtPasswordNuevo.Size = new Size(129, 23);
            txtPasswordNuevo.TabIndex = 1;
            // 
            // txtUsuarioNuevo
            // 
            txtUsuarioNuevo.Location = new Point(15, 36);
            txtUsuarioNuevo.Name = "txtUsuarioNuevo";
            txtUsuarioNuevo.Size = new Size(289, 23);
            txtUsuarioNuevo.TabIndex = 0;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { UsuarioId, UsuarioNombre, RolUsuario, EstadoUsuario });
            dgvUsuarios.Dock = DockStyle.Top;
            dgvUsuarios.Location = new Point(3, 3);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(1041, 249);
            dgvUsuarios.TabIndex = 0;
            // 
            // UsuarioId
            // 
            UsuarioId.HeaderText = "ID";
            UsuarioId.Name = "UsuarioId";
            UsuarioId.ReadOnly = true;
            UsuarioId.Visible = false;
            // 
            // UsuarioNombre
            // 
            UsuarioNombre.HeaderText = "Usuario";
            UsuarioNombre.Name = "UsuarioNombre";
            UsuarioNombre.ReadOnly = true;
            // 
            // RolUsuario
            // 
            RolUsuario.HeaderText = "Rol";
            RolUsuario.Name = "RolUsuario";
            RolUsuario.ReadOnly = true;
            // 
            // EstadoUsuario
            // 
            EstadoUsuario.HeaderText = "Estado";
            EstadoUsuario.Name = "EstadoUsuario";
            EstadoUsuario.ReadOnly = true;
            // 
            // tabTags
            // 
            tabTags.Controls.Add(groupBox2);
            tabTags.Controls.Add(dgvTags);
            tabTags.Location = new Point(4, 24);
            tabTags.Name = "tabTags";
            tabTags.Padding = new Padding(3);
            tabTags.Size = new Size(1047, 629);
            tabTags.TabIndex = 3;
            tabTags.Text = "Tags";
            tabTags.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnExportarTags);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(btnReasignarTag);
            groupBox2.Controls.Add(cmbLectorTag);
            groupBox2.Controls.Add(cmbVehiculoTag);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Location = new Point(3, 293);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1041, 127);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Reasignar TAG";
            // 
            // btnExportarTags
            // 
            btnExportarTags.Location = new Point(760, 67);
            btnExportarTags.Name = "btnExportarTags";
            btnExportarTags.Size = new Size(109, 23);
            btnExportarTags.TabIndex = 5;
            btnExportarTags.Text = "Exportar CSV";
            btnExportarTags.UseVisualStyleBackColor = true;
            btnExportarTags.Click += btnExportarTags_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 39);
            label8.Name = "label8";
            label8.Size = new Size(76, 15);
            label8.TabIndex = 4;
            label8.Text = "Ingrese Placa";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(330, 35);
            label7.Name = "label7";
            label7.Size = new Size(96, 15);
            label7.TabIndex = 3;
            label7.Text = "Seleccione lector";
            // 
            // btnReasignarTag
            // 
            btnReasignarTag.Location = new Point(614, 68);
            btnReasignarTag.Name = "btnReasignarTag";
            btnReasignarTag.Size = new Size(109, 23);
            btnReasignarTag.TabIndex = 2;
            btnReasignarTag.Text = "Reasignar TAG";
            btnReasignarTag.UseVisualStyleBackColor = true;
            btnReasignarTag.Click += btnReasignarTag_Click;
            // 
            // cmbLectorTag
            // 
            cmbLectorTag.FormattingEnabled = true;
            cmbLectorTag.Items.AddRange(new object[] { "ingreso", "confirmacion", "salida" });
            cmbLectorTag.Location = new Point(330, 68);
            cmbLectorTag.Name = "cmbLectorTag";
            cmbLectorTag.Size = new Size(278, 23);
            cmbLectorTag.TabIndex = 1;
            // 
            // cmbVehiculoTag
            // 
            cmbVehiculoTag.FormattingEnabled = true;
            cmbVehiculoTag.Location = new Point(20, 68);
            cmbVehiculoTag.Name = "cmbVehiculoTag";
            cmbVehiculoTag.Size = new Size(304, 23);
            cmbVehiculoTag.TabIndex = 0;
            // 
            // dgvTags
            // 
            dgvTags.AllowUserToAddRows = false;
            dgvTags.AllowUserToDeleteRows = false;
            dgvTags.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTags.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTags.Columns.AddRange(new DataGridViewColumn[] { TagId, VehiculoTag, CodigoWiegand });
            dgvTags.Dock = DockStyle.Top;
            dgvTags.Location = new Point(3, 3);
            dgvTags.MultiSelect = false;
            dgvTags.Name = "dgvTags";
            dgvTags.ReadOnly = true;
            dgvTags.RowHeadersVisible = false;
            dgvTags.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTags.Size = new Size(1041, 290);
            dgvTags.TabIndex = 0;
            // 
            // TagId
            // 
            TagId.HeaderText = "ID";
            TagId.Name = "TagId";
            TagId.ReadOnly = true;
            TagId.Visible = false;
            // 
            // VehiculoTag
            // 
            VehiculoTag.HeaderText = "Placa";
            VehiculoTag.Name = "VehiculoTag";
            VehiculoTag.ReadOnly = true;
            // 
            // CodigoWiegand
            // 
            CodigoWiegand.HeaderText = "Código";
            CodigoWiegand.Name = "CodigoWiegand";
            CodigoWiegand.ReadOnly = true;
            // 
            // tabConductores
            // 
            tabConductores.Controls.Add(grpNuevoConductor);
            tabConductores.Controls.Add(grpBuscarConductor);
            tabConductores.Controls.Add(dgvConductores);
            tabConductores.Location = new Point(4, 24);
            tabConductores.Name = "tabConductores";
            tabConductores.Padding = new Padding(3);
            tabConductores.Size = new Size(1033, 595);
            tabConductores.TabIndex = 2;
            tabConductores.Text = "Conductores";
            tabConductores.UseVisualStyleBackColor = true;
            // 
            // grpNuevoConductor
            // 
            grpNuevoConductor.Controls.Add(chkRelevante);
            grpNuevoConductor.Controls.Add(btnExportarConductoresVehiculos);
            grpNuevoConductor.Controls.Add(btnImportarConductores);
            grpNuevoConductor.Controls.Add(btnEliminarConductor);
            grpNuevoConductor.Controls.Add(label6);
            grpNuevoConductor.Controls.Add(label5);
            grpNuevoConductor.Controls.Add(btnCrearConductor);
            grpNuevoConductor.Controls.Add(label4);
            grpNuevoConductor.Controls.Add(btnEditarConductor);
            grpNuevoConductor.Controls.Add(txtDocumento);
            grpNuevoConductor.Controls.Add(txtPlacaConductor);
            grpNuevoConductor.Controls.Add(txtNombreConductor);
            grpNuevoConductor.Dock = DockStyle.Top;
            grpNuevoConductor.Location = new Point(3, 337);
            grpNuevoConductor.Name = "grpNuevoConductor";
            grpNuevoConductor.Size = new Size(1027, 168);
            grpNuevoConductor.TabIndex = 1;
            grpNuevoConductor.TabStop = false;
            grpNuevoConductor.Text = "Nuevo Conductor";
            // 
            // chkRelevante
            // 
            chkRelevante.AutoSize = true;
            chkRelevante.Location = new Point(636, 72);
            chkRelevante.Name = "chkRelevante";
            chkRelevante.Size = new Size(77, 19);
            chkRelevante.TabIndex = 13;
            chkRelevante.Text = "Relevante";
            chkRelevante.UseVisualStyleBackColor = true;
            // 
            // btnExportarConductoresVehiculos
            // 
            btnExportarConductoresVehiculos.Location = new Point(929, 69);
            btnExportarConductoresVehiculos.Name = "btnExportarConductoresVehiculos";
            btnExportarConductoresVehiculos.Size = new Size(106, 23);
            btnExportarConductoresVehiculos.TabIndex = 12;
            btnExportarConductoresVehiculos.Text = "Exportar";
            btnExportarConductoresVehiculos.UseVisualStyleBackColor = true;
            btnExportarConductoresVehiculos.Click += btnExportarConductoresVehiculos_Click;
            // 
            // btnImportarConductores
            // 
            btnImportarConductores.Location = new Point(813, 69);
            btnImportarConductores.Name = "btnImportarConductores";
            btnImportarConductores.Size = new Size(110, 23);
            btnImportarConductores.TabIndex = 11;
            btnImportarConductores.Text = "Importar";
            btnImportarConductores.UseVisualStyleBackColor = true;
            btnImportarConductores.Click += btnImportarConductores_Click;
            // 
            // btnEliminarConductor
            // 
            btnEliminarConductor.Location = new Point(454, 119);
            btnEliminarConductor.Name = "btnEliminarConductor";
            btnEliminarConductor.Size = new Size(143, 23);
            btnEliminarConductor.TabIndex = 10;
            btnEliminarConductor.Text = "Eliminar";
            btnEliminarConductor.UseVisualStyleBackColor = true;
            btnEliminarConductor.Click += btnEliminarConductor_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(488, 44);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 9;
            label6.Text = "Vehiculo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(343, 44);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 8;
            label5.Text = "Documento";
            // 
            // btnCrearConductor
            // 
            btnCrearConductor.Location = new Point(6, 119);
            btnCrearConductor.Name = "btnCrearConductor";
            btnCrearConductor.Size = new Size(211, 23);
            btnCrearConductor.TabIndex = 2;
            btnCrearConductor.Text = "Crear";
            btnCrearConductor.UseVisualStyleBackColor = true;
            btnCrearConductor.Click += btnCrearConductor_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 44);
            label4.Name = "label4";
            label4.Size = new Size(105, 15);
            label4.TabIndex = 7;
            label4.Text = "Nombre completo";
            // 
            // btnEditarConductor
            // 
            btnEditarConductor.Location = new Point(223, 119);
            btnEditarConductor.Name = "btnEditarConductor";
            btnEditarConductor.Size = new Size(211, 23);
            btnEditarConductor.TabIndex = 3;
            btnEditarConductor.Text = "Editar";
            btnEditarConductor.UseVisualStyleBackColor = true;
            btnEditarConductor.Click += btnEditarConductor_Click;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(343, 70);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(139, 23);
            txtDocumento.TabIndex = 6;
            // 
            // txtPlacaConductor
            // 
            txtPlacaConductor.Location = new Point(488, 70);
            txtPlacaConductor.Name = "txtPlacaConductor";
            txtPlacaConductor.Size = new Size(109, 23);
            txtPlacaConductor.TabIndex = 5;
            // 
            // txtNombreConductor
            // 
            txtNombreConductor.Location = new Point(5, 70);
            txtNombreConductor.Name = "txtNombreConductor";
            txtNombreConductor.Size = new Size(332, 23);
            txtNombreConductor.TabIndex = 0;
            // 
            // grpBuscarConductor
            // 
            grpBuscarConductor.Controls.Add(lblBuscarConductor);
            grpBuscarConductor.Controls.Add(txtBuscarConductor);
            grpBuscarConductor.Controls.Add(btnBuscarConductor);
            grpBuscarConductor.Dock = DockStyle.Top;
            grpBuscarConductor.Location = new Point(3, 283);
            grpBuscarConductor.Name = "grpBuscarConductor";
            grpBuscarConductor.Size = new Size(1027, 54);
            grpBuscarConductor.TabIndex = 2;
            grpBuscarConductor.TabStop = false;
            grpBuscarConductor.Text = "Buscar conductores";
            // 
            // lblBuscarConductor
            // 
            lblBuscarConductor.Location = new Point(11, 25);
            lblBuscarConductor.Name = "lblBuscarConductor";
            lblBuscarConductor.Size = new Size(100, 23);
            lblBuscarConductor.TabIndex = 0;
            lblBuscarConductor.Text = "Nombre / Documento / Placa";
            // 
            // txtBuscarConductor
            // 
            txtBuscarConductor.Location = new Point(117, 22);
            txtBuscarConductor.Name = "txtBuscarConductor";
            txtBuscarConductor.Size = new Size(383, 23);
            txtBuscarConductor.TabIndex = 1;
            // 
            // btnBuscarConductor
            // 
            btnBuscarConductor.Location = new Point(510, 21);
            btnBuscarConductor.Name = "btnBuscarConductor";
            btnBuscarConductor.Size = new Size(80, 23);
            btnBuscarConductor.TabIndex = 2;
            btnBuscarConductor.Text = "Buscar";
            btnBuscarConductor.Click += btnBuscarConductor_Click;
            // 
            // dgvConductores
            // 
            dgvConductores.AllowUserToAddRows = false;
            dgvConductores.AllowUserToDeleteRows = false;
            dgvConductores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConductores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConductores.Columns.AddRange(new DataGridViewColumn[] { ConductorId, Documento, ConductorNombre, Placa, Column28 });
            dgvConductores.Dock = DockStyle.Top;
            dgvConductores.Location = new Point(3, 3);
            dgvConductores.MultiSelect = false;
            dgvConductores.Name = "dgvConductores";
            dgvConductores.ReadOnly = true;
            dgvConductores.RowHeadersVisible = false;
            dgvConductores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConductores.Size = new Size(1027, 280);
            dgvConductores.TabIndex = 0;
            // 
            // ConductorId
            // 
            ConductorId.HeaderText = "";
            ConductorId.Name = "ConductorId";
            ConductorId.ReadOnly = true;
            ConductorId.Visible = false;
            // 
            // Documento
            // 
            Documento.HeaderText = "Documento";
            Documento.Name = "Documento";
            Documento.ReadOnly = true;
            // 
            // ConductorNombre
            // 
            ConductorNombre.HeaderText = "Conductor";
            ConductorNombre.Name = "ConductorNombre";
            ConductorNombre.ReadOnly = true;
            // 
            // Placa
            // 
            Placa.HeaderText = "Vehiculo";
            Placa.Name = "Placa";
            Placa.ReadOnly = true;
            // 
            // Column28
            // 
            Column28.HeaderText = "Relevante";
            Column28.Name = "Column28";
            Column28.ReadOnly = true;
            // 
            // tabVehiculos
            // 
            tabVehiculos.Controls.Add(groupBox10);
            tabVehiculos.Controls.Add(grpNuevoVehiculo);
            tabVehiculos.Controls.Add(grpBuscarVehiculo);
            tabVehiculos.Controls.Add(dgvVehiculos);
            tabVehiculos.Location = new Point(4, 24);
            tabVehiculos.Name = "tabVehiculos";
            tabVehiculos.Padding = new Padding(3);
            tabVehiculos.Size = new Size(1033, 595);
            tabVehiculos.TabIndex = 1;
            tabVehiculos.Text = "Vehículos";
            tabVehiculos.UseVisualStyleBackColor = true;
            // 
            // groupBox10
            // 
            groupBox10.Controls.Add(btnActivarVehiculo);
            groupBox10.Controls.Add(btnDesactivarVehiculo);
            groupBox10.Location = new Point(4, 386);
            groupBox10.Name = "groupBox10";
            groupBox10.Size = new Size(1040, 88);
            groupBox10.TabIndex = 3;
            groupBox10.TabStop = false;
            groupBox10.Text = "Control Vehiculos";
            // 
            // btnActivarVehiculo
            // 
            btnActivarVehiculo.Location = new Point(14, 40);
            btnActivarVehiculo.Name = "btnActivarVehiculo";
            btnActivarVehiculo.Size = new Size(245, 23);
            btnActivarVehiculo.TabIndex = 0;
            btnActivarVehiculo.Text = "Activar";
            btnActivarVehiculo.UseVisualStyleBackColor = true;
            btnActivarVehiculo.Click += btnActivarVehiculo_Click;
            // 
            // btnDesactivarVehiculo
            // 
            btnDesactivarVehiculo.Location = new Point(296, 40);
            btnDesactivarVehiculo.Name = "btnDesactivarVehiculo";
            btnDesactivarVehiculo.Size = new Size(245, 23);
            btnDesactivarVehiculo.TabIndex = 1;
            btnDesactivarVehiculo.Text = "Desactivar";
            btnDesactivarVehiculo.UseVisualStyleBackColor = true;
            btnDesactivarVehiculo.Click += btnDesactivarVehiculo_Click;
            // 
            // grpNuevoVehiculo
            // 
            grpNuevoVehiculo.Controls.Add(chkEsVip);
            grpNuevoVehiculo.Controls.Add(label3);
            grpNuevoVehiculo.Controls.Add(label2);
            grpNuevoVehiculo.Controls.Add(btnEditarVehiculo);
            grpNuevoVehiculo.Controls.Add(btnCrearVehiculo);
            grpNuevoVehiculo.Controls.Add(cmbEmpresaVehiculo);
            grpNuevoVehiculo.Controls.Add(txtPlaca);
            grpNuevoVehiculo.Dock = DockStyle.Top;
            grpNuevoVehiculo.Location = new Point(3, 298);
            grpNuevoVehiculo.Name = "grpNuevoVehiculo";
            grpNuevoVehiculo.Size = new Size(1027, 87);
            grpNuevoVehiculo.TabIndex = 1;
            grpNuevoVehiculo.TabStop = false;
            grpNuevoVehiculo.Text = "Nuevo Vehículo";
            // 
            // chkEsVip
            // 
            chkEsVip.AutoSize = true;
            chkEsVip.Location = new Point(626, 41);
            chkEsVip.Name = "chkEsVip";
            chkEsVip.Size = new Size(141, 19);
            chkEsVip.TabIndex = 7;
            chkEsVip.Text = "Es VIP? (mensualidad)";
            chkEsVip.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(170, 19);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 6;
            label3.Text = "Empresa";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 19);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 5;
            label2.Text = "Placa";
            // 
            // btnEditarVehiculo
            // 
            btnEditarVehiculo.Location = new Point(948, 37);
            btnEditarVehiculo.Name = "btnEditarVehiculo";
            btnEditarVehiculo.Size = new Size(75, 23);
            btnEditarVehiculo.TabIndex = 4;
            btnEditarVehiculo.Text = "Editar";
            btnEditarVehiculo.UseVisualStyleBackColor = true;
            btnEditarVehiculo.Click += btnEditarVehiculo_Click;
            // 
            // btnCrearVehiculo
            // 
            btnCrearVehiculo.Location = new Point(846, 37);
            btnCrearVehiculo.Name = "btnCrearVehiculo";
            btnCrearVehiculo.Size = new Size(87, 23);
            btnCrearVehiculo.TabIndex = 2;
            btnCrearVehiculo.Text = "Crear";
            btnCrearVehiculo.UseVisualStyleBackColor = true;
            btnCrearVehiculo.Click += btnCrearVehiculo_Click;
            // 
            // cmbEmpresaVehiculo
            // 
            cmbEmpresaVehiculo.FormattingEnabled = true;
            cmbEmpresaVehiculo.Location = new Point(170, 37);
            cmbEmpresaVehiculo.Name = "cmbEmpresaVehiculo";
            cmbEmpresaVehiculo.Size = new Size(396, 23);
            cmbEmpresaVehiculo.TabIndex = 1;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(15, 37);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(138, 23);
            txtPlaca.TabIndex = 0;
            // 
            // grpBuscarVehiculo
            // 
            grpBuscarVehiculo.Controls.Add(lblBuscarPlaca);
            grpBuscarVehiculo.Controls.Add(txtBuscarVehiculo);
            grpBuscarVehiculo.Controls.Add(lblEmpresaFiltro);
            grpBuscarVehiculo.Controls.Add(cmbEmpresaFiltro);
            grpBuscarVehiculo.Controls.Add(lblEstadoVehiculo);
            grpBuscarVehiculo.Controls.Add(cmbEstadoVehiculo);
            grpBuscarVehiculo.Controls.Add(btnBuscarVehiculo);
            grpBuscarVehiculo.Dock = DockStyle.Top;
            grpBuscarVehiculo.Location = new Point(3, 218);
            grpBuscarVehiculo.Name = "grpBuscarVehiculo";
            grpBuscarVehiculo.Size = new Size(1027, 80);
            grpBuscarVehiculo.TabIndex = 2;
            grpBuscarVehiculo.TabStop = false;
            grpBuscarVehiculo.Text = "Buscar vehículos";
            // 
            // lblBuscarPlaca
            // 
            lblBuscarPlaca.Location = new Point(10, 30);
            lblBuscarPlaca.Name = "lblBuscarPlaca";
            lblBuscarPlaca.Size = new Size(40, 23);
            lblBuscarPlaca.TabIndex = 0;
            lblBuscarPlaca.Text = "Placa";
            // 
            // txtBuscarVehiculo
            // 
            txtBuscarVehiculo.Location = new Point(102, 27);
            txtBuscarVehiculo.Name = "txtBuscarVehiculo";
            txtBuscarVehiculo.Size = new Size(120, 23);
            txtBuscarVehiculo.TabIndex = 1;
            // 
            // lblEmpresaFiltro
            // 
            lblEmpresaFiltro.Location = new Point(243, 30);
            lblEmpresaFiltro.Name = "lblEmpresaFiltro";
            lblEmpresaFiltro.Size = new Size(55, 23);
            lblEmpresaFiltro.TabIndex = 2;
            lblEmpresaFiltro.Text = "Empresa";
            // 
            // cmbEmpresaFiltro
            // 
            cmbEmpresaFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpresaFiltro.FormattingEnabled = true;
            cmbEmpresaFiltro.Location = new Point(304, 27);
            cmbEmpresaFiltro.Name = "cmbEmpresaFiltro";
            cmbEmpresaFiltro.Size = new Size(220, 23);
            cmbEmpresaFiltro.TabIndex = 3;
            // 
            // lblEstadoVehiculo
            // 
            lblEstadoVehiculo.Location = new Point(542, 30);
            lblEstadoVehiculo.Name = "lblEstadoVehiculo";
            lblEstadoVehiculo.Size = new Size(45, 23);
            lblEstadoVehiculo.TabIndex = 4;
            lblEstadoVehiculo.Text = "Estado";
            // 
            // cmbEstadoVehiculo
            // 
            cmbEstadoVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstadoVehiculo.FormattingEnabled = true;
            cmbEstadoVehiculo.Items.AddRange(new object[] { "TODOS", "ACTIVOS", "INACTIVOS" });
            cmbEstadoVehiculo.Location = new Point(593, 27);
            cmbEstadoVehiculo.Name = "cmbEstadoVehiculo";
            cmbEstadoVehiculo.Size = new Size(120, 23);
            cmbEstadoVehiculo.TabIndex = 5;
            // 
            // btnBuscarVehiculo
            // 
            btnBuscarVehiculo.Location = new Point(735, 26);
            btnBuscarVehiculo.Name = "btnBuscarVehiculo";
            btnBuscarVehiculo.Size = new Size(80, 23);
            btnBuscarVehiculo.TabIndex = 6;
            btnBuscarVehiculo.Text = "Buscar";
            btnBuscarVehiculo.Click += btnBuscarVehiculo_Click;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.Columns.AddRange(new DataGridViewColumn[] { VehiculoId, VehiculoPlaca, EmpresaNombre, EsVipVehiculo, EstadoVehiculo });
            dgvVehiculos.Dock = DockStyle.Top;
            dgvVehiculos.Location = new Point(3, 3);
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.RowHeadersVisible = false;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.Size = new Size(1027, 215);
            dgvVehiculos.TabIndex = 0;
            // 
            // VehiculoId
            // 
            VehiculoId.HeaderText = "ID";
            VehiculoId.Name = "VehiculoId";
            VehiculoId.ReadOnly = true;
            VehiculoId.Visible = false;
            // 
            // VehiculoPlaca
            // 
            VehiculoPlaca.HeaderText = "Placa";
            VehiculoPlaca.Name = "VehiculoPlaca";
            VehiculoPlaca.ReadOnly = true;
            // 
            // EmpresaNombre
            // 
            EmpresaNombre.HeaderText = "Empresa";
            EmpresaNombre.Name = "EmpresaNombre";
            EmpresaNombre.ReadOnly = true;
            // 
            // EsVipVehiculo
            // 
            EsVipVehiculo.HeaderText = "Tipo";
            EsVipVehiculo.Name = "EsVipVehiculo";
            EsVipVehiculo.ReadOnly = true;
            // 
            // EstadoVehiculo
            // 
            EstadoVehiculo.HeaderText = "Estado";
            EstadoVehiculo.Name = "EstadoVehiculo";
            EstadoVehiculo.ReadOnly = true;
            // 
            // tabEmpresas
            // 
            tabEmpresas.Controls.Add(groupBox9);
            tabEmpresas.Controls.Add(panel1);
            tabEmpresas.Controls.Add(groupBox1);
            tabEmpresas.Controls.Add(dgvEmpresas);
            tabEmpresas.Location = new Point(4, 24);
            tabEmpresas.Name = "tabEmpresas";
            tabEmpresas.Padding = new Padding(3);
            tabEmpresas.Size = new Size(1033, 595);
            tabEmpresas.TabIndex = 0;
            tabEmpresas.Text = "Empresas";
            tabEmpresas.UseVisualStyleBackColor = true;
            // 
            // groupBox9
            // 
            groupBox9.Controls.Add(btnDesactivarEmpresa);
            groupBox9.Controls.Add(btnActivarEmpresa);
            groupBox9.Location = new Point(3, 366);
            groupBox9.Name = "groupBox9";
            groupBox9.Size = new Size(1047, 89);
            groupBox9.TabIndex = 3;
            groupBox9.TabStop = false;
            groupBox9.Text = "Control Empresas";
            // 
            // btnDesactivarEmpresa
            // 
            btnDesactivarEmpresa.Location = new Point(277, 42);
            btnDesactivarEmpresa.Name = "btnDesactivarEmpresa";
            btnDesactivarEmpresa.Size = new Size(245, 23);
            btnDesactivarEmpresa.TabIndex = 1;
            btnDesactivarEmpresa.Text = "Desactivar";
            btnDesactivarEmpresa.UseVisualStyleBackColor = true;
            btnDesactivarEmpresa.Click += btnDesactivarEmpresa_Click;
            // 
            // btnActivarEmpresa
            // 
            btnActivarEmpresa.Location = new Point(9, 42);
            btnActivarEmpresa.Name = "btnActivarEmpresa";
            btnActivarEmpresa.Size = new Size(245, 23);
            btnActivarEmpresa.TabIndex = 0;
            btnActivarEmpresa.Text = "Activar";
            btnActivarEmpresa.UseVisualStyleBackColor = true;
            btnActivarEmpresa.Click += btnActivarEmpresa_Click;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(3, 532);
            panel1.Name = "panel1";
            panel1.Size = new Size(1027, 60);
            panel1.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnFiltrarEmpresas);
            groupBox1.Controls.Add(cmbFiltroEmpresaEstado);
            groupBox1.Controls.Add(txtFiltroEmpresa);
            groupBox1.Controls.Add(btnEditarEmpresa);
            groupBox1.Controls.Add(btnCrearEmpresa);
            groupBox1.Controls.Add(txtEmpresa);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(3, 272);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1027, 88);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nueva Empresa";
            // 
            // btnFiltrarEmpresas
            // 
            btnFiltrarEmpresas.Location = new Point(979, 35);
            btnFiltrarEmpresas.Name = "btnFiltrarEmpresas";
            btnFiltrarEmpresas.Size = new Size(56, 23);
            btnFiltrarEmpresas.TabIndex = 5;
            btnFiltrarEmpresas.Text = "Buscar";
            btnFiltrarEmpresas.UseVisualStyleBackColor = true;
            // 
            // cmbFiltroEmpresaEstado
            // 
            cmbFiltroEmpresaEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroEmpresaEstado.FormattingEnabled = true;
            cmbFiltroEmpresaEstado.Items.AddRange(new object[] { "Todas", "Activas", "Inactivas" });
            cmbFiltroEmpresaEstado.Location = new Point(891, 35);
            cmbFiltroEmpresaEstado.Name = "cmbFiltroEmpresaEstado";
            cmbFiltroEmpresaEstado.Size = new Size(82, 23);
            cmbFiltroEmpresaEstado.TabIndex = 4;
            // 
            // txtFiltroEmpresa
            // 
            txtFiltroEmpresa.Location = new Point(748, 35);
            txtFiltroEmpresa.Name = "txtFiltroEmpresa";
            txtFiltroEmpresa.PlaceholderText = "Buscar empresa";
            txtFiltroEmpresa.Size = new Size(135, 23);
            txtFiltroEmpresa.TabIndex = 3;
            // 
            // btnEditarEmpresa
            // 
            btnEditarEmpresa.Location = new Point(596, 35);
            btnEditarEmpresa.Name = "btnEditarEmpresa";
            btnEditarEmpresa.Size = new Size(85, 23);
            btnEditarEmpresa.TabIndex = 2;
            btnEditarEmpresa.Text = "Editar";
            btnEditarEmpresa.UseVisualStyleBackColor = true;
            btnEditarEmpresa.Click += btnEditarEmpresa_Click;
            // 
            // btnCrearEmpresa
            // 
            btnCrearEmpresa.Location = new Point(490, 34);
            btnCrearEmpresa.Name = "btnCrearEmpresa";
            btnCrearEmpresa.Size = new Size(100, 23);
            btnCrearEmpresa.TabIndex = 1;
            btnCrearEmpresa.Text = "Crear";
            btnCrearEmpresa.UseVisualStyleBackColor = true;
            btnCrearEmpresa.Click += btnCrearEmpresa_Click;
            // 
            // txtEmpresa
            // 
            txtEmpresa.Location = new Point(6, 35);
            txtEmpresa.Name = "txtEmpresa";
            txtEmpresa.Size = new Size(478, 23);
            txtEmpresa.TabIndex = 0;
            // 
            // dgvEmpresas
            // 
            dgvEmpresas.AllowUserToAddRows = false;
            dgvEmpresas.AllowUserToDeleteRows = false;
            dgvEmpresas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpresas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpresas.Columns.AddRange(new DataGridViewColumn[] { Id, Nombre, Estado });
            dgvEmpresas.Dock = DockStyle.Top;
            dgvEmpresas.Location = new Point(3, 3);
            dgvEmpresas.MultiSelect = false;
            dgvEmpresas.Name = "dgvEmpresas";
            dgvEmpresas.ReadOnly = true;
            dgvEmpresas.RowHeadersVisible = false;
            dgvEmpresas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpresas.Size = new Size(1027, 269);
            dgvEmpresas.TabIndex = 0;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Visible = false;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // tabAdmin
            // 
            tabAdmin.Controls.Add(tabMaestros);
            tabAdmin.Controls.Add(tabTags);
            tabAdmin.Controls.Add(tabUsuarios);
            tabAdmin.Controls.Add(Sistema);
            tabAdmin.Controls.Add(tabFinanzas);
            tabAdmin.Controls.Add(tabTorniquetes);
            tabAdmin.Controls.Add(VehiculosPresentes);
            tabAdmin.Controls.Add(tabAuditoria);
            tabAdmin.ImeMode = ImeMode.NoControl;
            tabAdmin.Location = new Point(0, 47);
            tabAdmin.Multiline = true;
            tabAdmin.Name = "tabAdmin";
            tabAdmin.SelectedIndex = 0;
            tabAdmin.Size = new Size(1055, 657);
            tabAdmin.TabIndex = 0;
            // 
            // tabMaestros
            // 
            tabMaestros.Controls.Add(tabMaestrosInterno);
            tabMaestros.Location = new Point(4, 24);
            tabMaestros.Name = "tabMaestros";
            tabMaestros.Padding = new Padding(3);
            tabMaestros.Size = new Size(1047, 629);
            tabMaestros.TabIndex = 11;
            tabMaestros.Text = "Maestros";
            tabMaestros.UseVisualStyleBackColor = true;
            // 
            // tabMaestrosInterno
            // 
            tabMaestrosInterno.Controls.Add(tabEmpresas);
            tabMaestrosInterno.Controls.Add(tabVehiculos);
            tabMaestrosInterno.Controls.Add(tabConductores);
            tabMaestrosInterno.Dock = DockStyle.Fill;
            tabMaestrosInterno.Location = new Point(3, 3);
            tabMaestrosInterno.Multiline = true;
            tabMaestrosInterno.Name = "tabMaestrosInterno";
            tabMaestrosInterno.SelectedIndex = 0;
            tabMaestrosInterno.Size = new Size(1041, 623);
            tabMaestrosInterno.TabIndex = 0;
            // 
            // tabFinanzas
            // 
            tabFinanzas.Controls.Add(tabFinanzasInterno);
            tabFinanzas.Controls.Add(chkExportarContabilidad);
            tabFinanzas.Controls.Add(chkExportarMultas);
            tabFinanzas.Controls.Add(chkExportarCajas);
            tabFinanzas.Controls.Add(btnCargarFinanzasSeleccionadas);
            tabFinanzas.Controls.Add(btnExportarFinanzasSeleccionadas);
            tabFinanzas.Location = new Point(4, 24);
            tabFinanzas.Name = "tabFinanzas";
            tabFinanzas.Padding = new Padding(3);
            tabFinanzas.Size = new Size(1047, 629);
            tabFinanzas.TabIndex = 12;
            tabFinanzas.Text = "Finanzas";
            tabFinanzas.UseVisualStyleBackColor = true;
            // 
            // tabFinanzasInterno
            // 
            tabFinanzasInterno.Controls.Add(Contabilidad);
            tabFinanzasInterno.Controls.Add(tabPage1);
            tabFinanzasInterno.Controls.Add(tabPage2);
            tabFinanzasInterno.Location = new Point(3, 3);
            tabFinanzasInterno.Multiline = true;
            tabFinanzasInterno.Name = "tabFinanzasInterno";
            tabFinanzasInterno.SelectedIndex = 0;
            tabFinanzasInterno.Size = new Size(1041, 578);
            tabFinanzasInterno.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lblTotalMultas);
            tabPage1.Controls.Add(btnExportarExcelMultas);
            tabPage1.Controls.Add(btnCargarMultas);
            tabPage1.Controls.Add(label29);
            tabPage1.Controls.Add(label30);
            tabPage1.Controls.Add(dtMultaHasta);
            tabPage1.Controls.Add(dtMultaDesde);
            tabPage1.Controls.Add(dgvMultas);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1033, 550);
            tabPage1.TabIndex = 8;
            tabPage1.Text = "Multas";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblTotalMultas
            // 
            lblTotalMultas.AutoSize = true;
            lblTotalMultas.Location = new Point(650, 509);
            lblTotalMultas.Name = "lblTotalMultas";
            lblTotalMultas.Size = new Size(90, 15);
            lblTotalMultas.TabIndex = 14;
            lblTotalMultas.Text = "Total multas: $0";
            // 
            // btnExportarExcelMultas
            // 
            btnExportarExcelMultas.Location = new Point(503, 505);
            btnExportarExcelMultas.Name = "btnExportarExcelMultas";
            btnExportarExcelMultas.Size = new Size(122, 23);
            btnExportarExcelMultas.TabIndex = 13;
            btnExportarExcelMultas.Text = "Exportar CSV";
            btnExportarExcelMultas.UseVisualStyleBackColor = true;
            btnExportarExcelMultas.Click += btnExportarExcelMultas_Click;
            // 
            // btnCargarMultas
            // 
            btnCargarMultas.Location = new Point(398, 505);
            btnCargarMultas.Name = "btnCargarMultas";
            btnCargarMultas.Size = new Size(91, 23);
            btnCargarMultas.TabIndex = 12;
            btnCargarMultas.Text = "Cargar";
            btnCargarMultas.UseVisualStyleBackColor = true;
            btnCargarMultas.Click += btnCargarMultas_Click;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(202, 509);
            label29.Name = "label29";
            label29.Size = new Size(37, 15);
            label29.TabIndex = 11;
            label29.Text = "Hasta";
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new Point(16, 509);
            label30.Name = "label30";
            label30.Size = new Size(39, 15);
            label30.TabIndex = 10;
            label30.Text = "Desde";
            // 
            // dtMultaHasta
            // 
            dtMultaHasta.Format = DateTimePickerFormat.Short;
            dtMultaHasta.Location = new Point(242, 505);
            dtMultaHasta.Name = "dtMultaHasta";
            dtMultaHasta.Size = new Size(140, 23);
            dtMultaHasta.TabIndex = 9;
            // 
            // dtMultaDesde
            // 
            dtMultaDesde.Format = DateTimePickerFormat.Short;
            dtMultaDesde.Location = new Point(60, 505);
            dtMultaDesde.Name = "dtMultaDesde";
            dtMultaDesde.Size = new Size(130, 23);
            dtMultaDesde.TabIndex = 8;
            // 
            // dgvMultas
            // 
            dgvMultas.AllowUserToAddRows = false;
            dgvMultas.AllowUserToDeleteRows = false;
            dgvMultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMultas.Columns.AddRange(new DataGridViewColumn[] { Column15, Column16, Column20, Column17, Column18, Column19 });
            dgvMultas.Location = new Point(0, 0);
            dgvMultas.Name = "dgvMultas";
            dgvMultas.ReadOnly = true;
            dgvMultas.RowHeadersVisible = false;
            dgvMultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMultas.Size = new Size(1047, 455);
            dgvMultas.TabIndex = 0;
            dgvMultas.CellContentClick += dgvMultas_CellContentClick;
            // 
            // Column15
            // 
            Column15.HeaderText = "Fecha";
            Column15.Name = "Column15";
            Column15.ReadOnly = true;
            // 
            // Column16
            // 
            Column16.HeaderText = "Placa";
            Column16.Name = "Column16";
            Column16.ReadOnly = true;
            // 
            // Column20
            // 
            Column20.HeaderText = "Empresa";
            Column20.Name = "Column20";
            Column20.ReadOnly = true;
            // 
            // Column17
            // 
            Column17.HeaderText = "Zona";
            Column17.Name = "Column17";
            Column17.ReadOnly = true;
            // 
            // Column18
            // 
            Column18.HeaderText = "Minutos";
            Column18.Name = "Column18";
            Column18.ReadOnly = true;
            // 
            // Column19
            // 
            Column19.HeaderText = "Valor";
            Column19.Name = "Column19";
            Column19.ReadOnly = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnExportarExcelCajas);
            tabPage2.Controls.Add(label33);
            tabPage2.Controls.Add(label34);
            tabPage2.Controls.Add(dtCajaHasta);
            tabPage2.Controls.Add(dtCajaDesde);
            tabPage2.Controls.Add(btnCargarCajas);
            tabPage2.Controls.Add(dgvCajas);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1033, 550);
            tabPage2.TabIndex = 9;
            tabPage2.Text = "Cajas";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnExportarExcelCajas
            // 
            btnExportarExcelCajas.Location = new Point(503, 505);
            btnExportarExcelCajas.Name = "btnExportarExcelCajas";
            btnExportarExcelCajas.Size = new Size(122, 23);
            btnExportarExcelCajas.TabIndex = 13;
            btnExportarExcelCajas.Text = "Exportar CSV";
            btnExportarExcelCajas.UseVisualStyleBackColor = true;
            btnExportarExcelCajas.Click += btnExportarExcelCajas_Click;
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(202, 509);
            label33.Name = "label33";
            label33.Size = new Size(37, 15);
            label33.TabIndex = 11;
            label33.Text = "Hasta";
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(16, 511);
            label34.Name = "label34";
            label34.Size = new Size(39, 15);
            label34.TabIndex = 10;
            label34.Text = "Desde";
            // 
            // dtCajaHasta
            // 
            dtCajaHasta.Format = DateTimePickerFormat.Short;
            dtCajaHasta.Location = new Point(242, 505);
            dtCajaHasta.Name = "dtCajaHasta";
            dtCajaHasta.Size = new Size(140, 23);
            dtCajaHasta.TabIndex = 9;
            // 
            // dtCajaDesde
            // 
            dtCajaDesde.Format = DateTimePickerFormat.Short;
            dtCajaDesde.Location = new Point(60, 505);
            dtCajaDesde.Name = "dtCajaDesde";
            dtCajaDesde.Size = new Size(130, 23);
            dtCajaDesde.TabIndex = 8;
            // 
            // btnCargarCajas
            // 
            btnCargarCajas.Location = new Point(398, 505);
            btnCargarCajas.Name = "btnCargarCajas";
            btnCargarCajas.Size = new Size(91, 23);
            btnCargarCajas.TabIndex = 1;
            btnCargarCajas.Text = "Cargar";
            btnCargarCajas.UseVisualStyleBackColor = true;
            btnCargarCajas.Click += btnCargarCajas_Click;
            // 
            // dgvCajas
            // 
            dgvCajas.AllowUserToAddRows = false;
            dgvCajas.AllowUserToDeleteRows = false;
            dgvCajas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCajas.Columns.AddRange(new DataGridViewColumn[] { Column21, Column22, Column23, Column24, Column25, Column26, Column27 });
            dgvCajas.Location = new Point(0, 0);
            dgvCajas.Name = "dgvCajas";
            dgvCajas.ReadOnly = true;
            dgvCajas.RowHeadersVisible = false;
            dgvCajas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCajas.Size = new Size(1047, 455);
            dgvCajas.TabIndex = 0;
            // 
            // Column21
            // 
            Column21.HeaderText = "Id";
            Column21.Name = "Column21";
            Column21.ReadOnly = true;
            // 
            // Column22
            // 
            Column22.HeaderText = "Operario";
            Column22.Name = "Column22";
            Column22.ReadOnly = true;
            // 
            // Column23
            // 
            Column23.HeaderText = "Inicio";
            Column23.Name = "Column23";
            Column23.ReadOnly = true;
            // 
            // Column24
            // 
            Column24.HeaderText = "Fin";
            Column24.Name = "Column24";
            Column24.ReadOnly = true;
            // 
            // Column25
            // 
            Column25.HeaderText = "Pagos";
            Column25.Name = "Column25";
            Column25.ReadOnly = true;
            // 
            // Column26
            // 
            Column26.HeaderText = "Total";
            Column26.Name = "Column26";
            Column26.ReadOnly = true;
            // 
            // Column27
            // 
            Column27.HeaderText = "Estado";
            Column27.Name = "Column27";
            Column27.ReadOnly = true;
            // 
            // chkExportarContabilidad
            // 
            chkExportarContabilidad.AutoSize = true;
            chkExportarContabilidad.Checked = true;
            chkExportarContabilidad.CheckState = CheckState.Checked;
            chkExportarContabilidad.Location = new Point(17, 591);
            chkExportarContabilidad.Name = "chkExportarContabilidad";
            chkExportarContabilidad.Size = new Size(94, 19);
            chkExportarContabilidad.TabIndex = 1;
            chkExportarContabilidad.Text = "Contabilidad";
            chkExportarContabilidad.UseVisualStyleBackColor = true;
            // 
            // chkExportarMultas
            // 
            chkExportarMultas.AutoSize = true;
            chkExportarMultas.Location = new Point(133, 591);
            chkExportarMultas.Name = "chkExportarMultas";
            chkExportarMultas.Size = new Size(62, 19);
            chkExportarMultas.TabIndex = 2;
            chkExportarMultas.Text = "Multas";
            chkExportarMultas.UseVisualStyleBackColor = true;
            // 
            // chkExportarCajas
            // 
            chkExportarCajas.AutoSize = true;
            chkExportarCajas.Location = new Point(213, 591);
            chkExportarCajas.Name = "chkExportarCajas";
            chkExportarCajas.Size = new Size(54, 19);
            chkExportarCajas.TabIndex = 3;
            chkExportarCajas.Text = "Cajas";
            chkExportarCajas.UseVisualStyleBackColor = true;
            // 
            // btnCargarFinanzasSeleccionadas
            // 
            btnCargarFinanzasSeleccionadas.Location = new Point(690, 587);
            btnCargarFinanzasSeleccionadas.Name = "btnCargarFinanzasSeleccionadas";
            btnCargarFinanzasSeleccionadas.Size = new Size(125, 25);
            btnCargarFinanzasSeleccionadas.TabIndex = 4;
            btnCargarFinanzasSeleccionadas.Text = "Cargar selección";
            btnCargarFinanzasSeleccionadas.UseVisualStyleBackColor = true;
            // 
            // btnExportarFinanzasSeleccionadas
            // 
            btnExportarFinanzasSeleccionadas.Location = new Point(825, 587);
            btnExportarFinanzasSeleccionadas.Name = "btnExportarFinanzasSeleccionadas";
            btnExportarFinanzasSeleccionadas.Size = new Size(135, 25);
            btnExportarFinanzasSeleccionadas.TabIndex = 5;
            btnExportarFinanzasSeleccionadas.Text = "Exportar selección";
            btnExportarFinanzasSeleccionadas.UseVisualStyleBackColor = true;
            // 
            // tabTorniquetes
            // 
            tabTorniquetes.Controls.Add(dgvTorniqueteConteos);
            tabTorniquetes.Controls.Add(dgvEmpresaQrs);
            tabTorniquetes.Controls.Add(dtTorniqueteDesde);
            tabTorniquetes.Controls.Add(dtTorniqueteHasta);
            tabTorniquetes.Controls.Add(btnCargarTorniquetes);
            tabTorniquetes.Controls.Add(btnExportarTorniquetes);
            tabTorniquetes.Controls.Add(btnGenerarQrEmpresa);
            tabTorniquetes.Controls.Add(cmbTorniqueteAsignacion);
            tabTorniquetes.Location = new Point(4, 24);
            tabTorniquetes.Name = "tabTorniquetes";
            tabTorniquetes.Padding = new Padding(3);
            tabTorniquetes.Size = new Size(1047, 629);
            tabTorniquetes.TabIndex = 13;
            tabTorniquetes.Text = "Torniquetes";
            tabTorniquetes.UseVisualStyleBackColor = true;
            // 
            // dgvTorniqueteConteos
            // 
            dgvTorniqueteConteos.AllowUserToAddRows = false;
            dgvTorniqueteConteos.AllowUserToDeleteRows = false;
            dgvTorniqueteConteos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTorniqueteConteos.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dgvTorniqueteConteos.Location = new Point(0, 0);
            dgvTorniqueteConteos.Name = "dgvTorniqueteConteos";
            dgvTorniqueteConteos.ReadOnly = true;
            dgvTorniqueteConteos.RowHeadersVisible = false;
            dgvTorniqueteConteos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTorniqueteConteos.Size = new Size(520, 455);
            dgvTorniqueteConteos.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Fecha";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Empresa";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Torniquete 1";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Torniquete 2";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Total";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dgvEmpresaQrs
            // 
            dgvEmpresaQrs.AllowUserToAddRows = false;
            dgvEmpresaQrs.AllowUserToDeleteRows = false;
            dgvEmpresaQrs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpresaQrs.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10 });
            dgvEmpresaQrs.Location = new Point(530, 0);
            dgvEmpresaQrs.Name = "dgvEmpresaQrs";
            dgvEmpresaQrs.ReadOnly = true;
            dgvEmpresaQrs.RowHeadersVisible = false;
            dgvEmpresaQrs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpresaQrs.Size = new Size(517, 455);
            dgvEmpresaQrs.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Id";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Empresa";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Código Wiegand QR";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "Activo";
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.HeaderText = "Fecha creación";
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // dtTorniqueteDesde
            // 
            dtTorniqueteDesde.Format = DateTimePickerFormat.Short;
            dtTorniqueteDesde.Location = new Point(60, 505);
            dtTorniqueteDesde.Name = "dtTorniqueteDesde";
            dtTorniqueteDesde.Size = new Size(130, 23);
            dtTorniqueteDesde.TabIndex = 2;
            // 
            // dtTorniqueteHasta
            // 
            dtTorniqueteHasta.Format = DateTimePickerFormat.Short;
            dtTorniqueteHasta.Location = new Point(242, 505);
            dtTorniqueteHasta.Name = "dtTorniqueteHasta";
            dtTorniqueteHasta.Size = new Size(140, 23);
            dtTorniqueteHasta.TabIndex = 3;
            // 
            // btnCargarTorniquetes
            // 
            btnCargarTorniquetes.Location = new Point(398, 505);
            btnCargarTorniquetes.Name = "btnCargarTorniquetes";
            btnCargarTorniquetes.Size = new Size(91, 23);
            btnCargarTorniquetes.TabIndex = 4;
            btnCargarTorniquetes.Text = "Cargar";
            btnCargarTorniquetes.UseVisualStyleBackColor = true;
            // 
            // btnExportarTorniquetes
            // 
            btnExportarTorniquetes.Location = new Point(503, 505);
            btnExportarTorniquetes.Name = "btnExportarTorniquetes";
            btnExportarTorniquetes.Size = new Size(122, 23);
            btnExportarTorniquetes.TabIndex = 5;
            btnExportarTorniquetes.Text = "Exportar CSV";
            btnExportarTorniquetes.UseVisualStyleBackColor = true;
            // 
            // btnGenerarQrEmpresa
            // 
            btnGenerarQrEmpresa.Location = new Point(640, 505);
            btnGenerarQrEmpresa.Name = "btnGenerarQrEmpresa";
            btnGenerarQrEmpresa.Size = new Size(145, 23);
            btnGenerarQrEmpresa.TabIndex = 6;
            btnGenerarQrEmpresa.Text = "Asignar QR con lector";
            btnGenerarQrEmpresa.UseVisualStyleBackColor = true;
            // 
            // cmbTorniqueteAsignacion
            // 
            cmbTorniqueteAsignacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTorniqueteAsignacion.FormattingEnabled = true;
            cmbTorniqueteAsignacion.Items.AddRange(new object[] { "Torniquete 1", "Torniquete 2" });
            cmbTorniqueteAsignacion.Location = new Point(795, 505);
            cmbTorniqueteAsignacion.Name = "cmbTorniqueteAsignacion";
            cmbTorniqueteAsignacion.Size = new Size(125, 23);
            cmbTorniqueteAsignacion.TabIndex = 7;
            // 
            // tabAuditoria
            // 
            tabAuditoria.Controls.Add(btnExportarAuditoria);
            tabAuditoria.Controls.Add(btnCargarAuditoria);
            tabAuditoria.Controls.Add(cmbAuditoriaAccion);
            tabAuditoria.Controls.Add(txtAuditoriaUsuario);
            tabAuditoria.Controls.Add(lblAuditoriaAccion);
            tabAuditoria.Controls.Add(lblAuditoriaUsuario);
            tabAuditoria.Controls.Add(lblAuditoriaHasta);
            tabAuditoria.Controls.Add(lblAuditoriaDesde);
            tabAuditoria.Controls.Add(dtAuditoriaHasta);
            tabAuditoria.Controls.Add(dtAuditoriaDesde);
            tabAuditoria.Controls.Add(dgvAuditoria);
            tabAuditoria.Location = new Point(4, 24);
            tabAuditoria.Name = "tabAuditoria";
            tabAuditoria.Padding = new Padding(3);
            tabAuditoria.Size = new Size(1047, 629);
            tabAuditoria.TabIndex = 10;
            tabAuditoria.Text = "Auditoría";
            tabAuditoria.UseVisualStyleBackColor = true;
            // 
            // btnExportarAuditoria
            // 
            btnExportarAuditoria.Location = new Point(903, 505);
            btnExportarAuditoria.Name = "btnExportarAuditoria";
            btnExportarAuditoria.Size = new Size(122, 23);
            btnExportarAuditoria.TabIndex = 10;
            btnExportarAuditoria.Text = "Exportar CSV";
            btnExportarAuditoria.UseVisualStyleBackColor = true;
            btnExportarAuditoria.Click += btnExportarAuditoria_Click;
            // 
            // btnCargarAuditoria
            // 
            btnCargarAuditoria.Location = new Point(798, 505);
            btnCargarAuditoria.Name = "btnCargarAuditoria";
            btnCargarAuditoria.Size = new Size(91, 23);
            btnCargarAuditoria.TabIndex = 9;
            btnCargarAuditoria.Text = "Cargar";
            btnCargarAuditoria.UseVisualStyleBackColor = true;
            btnCargarAuditoria.Click += btnCargarAuditoria_Click;
            // 
            // cmbAuditoriaAccion
            // 
            cmbAuditoriaAccion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAuditoriaAccion.FormattingEnabled = true;
            cmbAuditoriaAccion.Location = new Point(642, 505);
            cmbAuditoriaAccion.Name = "cmbAuditoriaAccion";
            cmbAuditoriaAccion.Size = new Size(140, 23);
            cmbAuditoriaAccion.TabIndex = 8;
            // 
            // txtAuditoriaUsuario
            // 
            txtAuditoriaUsuario.Location = new Point(452, 505);
            txtAuditoriaUsuario.Name = "txtAuditoriaUsuario";
            txtAuditoriaUsuario.Size = new Size(140, 23);
            txtAuditoriaUsuario.TabIndex = 7;
            // 
            // lblAuditoriaAccion
            // 
            lblAuditoriaAccion.AutoSize = true;
            lblAuditoriaAccion.Location = new Point(598, 509);
            lblAuditoriaAccion.Name = "lblAuditoriaAccion";
            lblAuditoriaAccion.Size = new Size(44, 15);
            lblAuditoriaAccion.TabIndex = 6;
            lblAuditoriaAccion.Text = "Acción";
            // 
            // lblAuditoriaUsuario
            // 
            lblAuditoriaUsuario.AutoSize = true;
            lblAuditoriaUsuario.Location = new Point(398, 509);
            lblAuditoriaUsuario.Name = "lblAuditoriaUsuario";
            lblAuditoriaUsuario.Size = new Size(47, 15);
            lblAuditoriaUsuario.TabIndex = 5;
            lblAuditoriaUsuario.Text = "Usuario";
            // 
            // lblAuditoriaHasta
            // 
            lblAuditoriaHasta.AutoSize = true;
            lblAuditoriaHasta.Location = new Point(202, 509);
            lblAuditoriaHasta.Name = "lblAuditoriaHasta";
            lblAuditoriaHasta.Size = new Size(37, 15);
            lblAuditoriaHasta.TabIndex = 4;
            lblAuditoriaHasta.Text = "Hasta";
            // 
            // lblAuditoriaDesde
            // 
            lblAuditoriaDesde.AutoSize = true;
            lblAuditoriaDesde.Location = new Point(16, 509);
            lblAuditoriaDesde.Name = "lblAuditoriaDesde";
            lblAuditoriaDesde.Size = new Size(39, 15);
            lblAuditoriaDesde.TabIndex = 3;
            lblAuditoriaDesde.Text = "Desde";
            // 
            // dtAuditoriaHasta
            // 
            dtAuditoriaHasta.Format = DateTimePickerFormat.Short;
            dtAuditoriaHasta.Location = new Point(242, 505);
            dtAuditoriaHasta.Name = "dtAuditoriaHasta";
            dtAuditoriaHasta.Size = new Size(140, 23);
            dtAuditoriaHasta.TabIndex = 2;
            // 
            // dtAuditoriaDesde
            // 
            dtAuditoriaDesde.Format = DateTimePickerFormat.Short;
            dtAuditoriaDesde.Location = new Point(60, 505);
            dtAuditoriaDesde.Name = "dtAuditoriaDesde";
            dtAuditoriaDesde.Size = new Size(130, 23);
            dtAuditoriaDesde.TabIndex = 1;
            // 
            // dgvAuditoria
            // 
            dgvAuditoria.AllowUserToAddRows = false;
            dgvAuditoria.AllowUserToDeleteRows = false;
            dgvAuditoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuditoria.Columns.AddRange(new DataGridViewColumn[] { AuditoriaId, AuditoriaFecha, AuditoriaUsuario, AuditoriaAccion, AuditoriaPlaca, AuditoriaMotivo, AuditoriaObservacion });
            dgvAuditoria.Location = new Point(0, 0);
            dgvAuditoria.Name = "dgvAuditoria";
            dgvAuditoria.ReadOnly = true;
            dgvAuditoria.RowHeadersVisible = false;
            dgvAuditoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuditoria.Size = new Size(1047, 455);
            dgvAuditoria.TabIndex = 0;
            // 
            // AuditoriaId
            // 
            AuditoriaId.HeaderText = "Id";
            AuditoriaId.Name = "AuditoriaId";
            AuditoriaId.ReadOnly = true;
            AuditoriaId.Width = 60;
            // 
            // AuditoriaFecha
            // 
            AuditoriaFecha.HeaderText = "Fecha";
            AuditoriaFecha.Name = "AuditoriaFecha";
            AuditoriaFecha.ReadOnly = true;
            AuditoriaFecha.Width = 140;
            // 
            // AuditoriaUsuario
            // 
            AuditoriaUsuario.HeaderText = "Usuario";
            AuditoriaUsuario.Name = "AuditoriaUsuario";
            AuditoriaUsuario.ReadOnly = true;
            // 
            // AuditoriaAccion
            // 
            AuditoriaAccion.HeaderText = "Acción";
            AuditoriaAccion.Name = "AuditoriaAccion";
            AuditoriaAccion.ReadOnly = true;
            AuditoriaAccion.Width = 170;
            // 
            // AuditoriaPlaca
            // 
            AuditoriaPlaca.HeaderText = "Placa";
            AuditoriaPlaca.Name = "AuditoriaPlaca";
            AuditoriaPlaca.ReadOnly = true;
            AuditoriaPlaca.Width = 80;
            // 
            // AuditoriaMotivo
            // 
            AuditoriaMotivo.HeaderText = "Motivo";
            AuditoriaMotivo.Name = "AuditoriaMotivo";
            AuditoriaMotivo.ReadOnly = true;
            AuditoriaMotivo.Width = 200;
            // 
            // AuditoriaObservacion
            // 
            AuditoriaObservacion.HeaderText = "Observación";
            AuditoriaObservacion.Name = "AuditoriaObservacion";
            AuditoriaObservacion.ReadOnly = true;
            AuditoriaObservacion.Width = 280;
            // 
            // chkMultas
            // 
            chkMultas.Location = new Point(0, 0);
            chkMultas.Name = "chkMultas";
            chkMultas.Size = new Size(104, 24);
            chkMultas.TabIndex = 0;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1058, 716);
            Controls.Add(panelTop);
            Controls.Add(tabAdmin);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MaximizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrador del sistema";
            WindowState = FormWindowState.Maximized;
            Load += AdminForm_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            cmsSistema.ResumeLayout(false);
            VehiculosPresentes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVehiculosPresentes).EndInit();
            Contabilidad.ResumeLayout(false);
            Contabilidad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContabilidad).EndInit();
            Sistema.ResumeLayout(false);
            tabSistemaInterno.ResumeLayout(false);
            tabSistemaTarifas.ResumeLayout(false);
            groupBoxMultas.ResumeLayout(false);
            groupBoxMultas.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            tabSistemaImpresion.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            tabSistemaRed.ResumeLayout(false);
            dg1.ResumeLayout(false);
            dg1.PerformLayout();
            tabSistemaImpresora.ResumeLayout(false);
            grpImpresora.ResumeLayout(false);
            grpImpresora.PerformLayout();
            tabUsuarios.ResumeLayout(false);
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            tabTags.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTags).EndInit();
            tabConductores.ResumeLayout(false);
            grpNuevoConductor.ResumeLayout(false);
            grpNuevoConductor.PerformLayout();
            grpBuscarConductor.ResumeLayout(false);
            grpBuscarConductor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConductores).EndInit();
            tabVehiculos.ResumeLayout(false);
            groupBox10.ResumeLayout(false);
            grpNuevoVehiculo.ResumeLayout(false);
            grpNuevoVehiculo.PerformLayout();
            grpBuscarVehiculo.ResumeLayout(false);
            grpBuscarVehiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            tabEmpresas.ResumeLayout(false);
            groupBox9.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresas).EndInit();
            tabAdmin.ResumeLayout(false);
            tabMaestros.ResumeLayout(false);
            tabMaestrosInterno.ResumeLayout(false);
            tabFinanzas.ResumeLayout(false);
            tabFinanzas.PerformLayout();
            tabFinanzasInterno.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMultas).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCajas).EndInit();
            tabTorniquetes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTorniqueteConteos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresaQrs).EndInit();
            tabAuditoria.ResumeLayout(false);
            tabAuditoria.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAuditoria).EndInit();
            ResumeLayout(false);
        }



        private void btnEditarConductor_Click(object sender, EventArgs e)
        {
            if (dgvConductores.SelectedRows.Count == 0) return;

            var row = dgvConductores.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["ConductorId"].Value);
            string doc = row.Cells["Documento"].Value.ToString();
            string nombre = row.Cells["ConductorNombre"].Value.ToString();
            string placa = row.Cells["Placa"].Value?.ToString() ?? "";

            var editor = new EditarConductorForm(api, id, doc, nombre, placa);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                _ = CargarConductores(); // recargar
            }
        }

        

        #endregion
        // ==========================================
        // DECLARACIONES DE CONTROLES
        // ==========================================
        private Panel panelTop;
        private Label lblTitulo;
        private Label lblEmpresaFiltro;
        private ComboBox cmbEmpresaFiltro;
        private Label lblEstadoVehiculo;
        private ComboBox cmbEstadoVehiculo;
        private Button btnCerrarSesion;
        private ContextMenuStrip cmsSistema;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem toolStripMenuItem3;
        private TabPage VehiculosPresentes;
        private Button btnLimpiarPresentes;
        private Button btnRefrescar;
        private DataGridView dgvVehiculosPresentes;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column11;
        private DataGridViewTextBoxColumn Column12;
        private DataGridViewTextBoxColumn Column13;
        private DataGridViewTextBoxColumn Column14;
        private TabPage Contabilidad;
        private Label lblTotal;
        private DataGridView dgvContabilidad;
        private DataGridViewTextBoxColumn Fecha;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn colAlcoholCodigo;
        private DataGridViewTextBoxColumn colAlcoholOrigen;
        private Button btnExportarExcel;
        private Button btnBuscar;
        private Label lblFiltroAlcoholCodigo;
        private TextBox txtFiltroAlcoholCodigo;
        private Label label19;
        private Label label18;
        private DateTimePicker dtHasta;
        private DateTimePicker dtDesde;
        private TabPage Sistema;
        private GroupBox groupBox6;
        private Label label28;
        private Label label27;
        private Label label26;
        private Label label25;
        private Label label16;
        private Button btnGuardarEmpresa;
        private TextBox txtMensajeTicket;
        private TextBox txtEmpresaTelefono;
        private TextBox txtEmpresaDireccion;
        private TextBox txtEmpresaNit;
        private TextBox txtEmpresaNombre;
        private TabPage tabUsuarios;
        private Label label24;
        private Label label23;
        private Label label22;
        private Button btnCambiarClave;
        private TextBox txtClaveNueva2;
        private TextBox txtClaveNueva;
        private TextBox txtClaveActual;
        private GroupBox groupBox3;
        private Label label10;
        private Label label9;
        private Label label1;
        private ComboBox cmbRolUsuario;
        private Button btnCrearUsuario;
        private TextBox txtPasswordNuevo;
        private TextBox txtUsuarioNuevo;
        private DataGridView dgvUsuarios;
        private TabPage tabTags;
        private GroupBox groupBox2;
        private Label label8;
        private Label label7;
        private Button btnReasignarTag;
        private ComboBox cmbLectorTag;
        private ComboBox cmbVehiculoTag;
        private DataGridView dgvTags;
        private DataGridViewTextBoxColumn TagId;
        private DataGridViewTextBoxColumn VehiculoTag;
        private DataGridViewTextBoxColumn CodigoWiegand;
        private TabPage tabConductores;
        private GroupBox grpNuevoConductor;
        private Label label6;
        private Label label5;
        private Label label4;
        private Button btnEditarConductor;
        private TextBox txtDocumento;
        private TextBox txtPlacaConductor;
        private Button btnCrearConductor;
        private TextBox txtNombreConductor;
        private GroupBox grpBuscarConductor;
        private Label lblBuscarConductor;
        private TextBox txtBuscarConductor;
        private Button btnBuscarConductor;
        private DataGridView dgvConductores;
        private TabPage tabVehiculos;
        private GroupBox grpNuevoVehiculo;
        private CheckBox chkEsVip;
        private Label label3;
        private Label label2;
        private Button btnEditarVehiculo;
        private Button btnDesactivarVehiculo;
        private Button btnActivarVehiculo;
        private Button btnCrearVehiculo;
        private ComboBox cmbEmpresaVehiculo;
        private TextBox txtPlaca;
        private GroupBox grpBuscarVehiculo;
        private Label lblBuscarPlaca;
        private TextBox txtBuscarVehiculo;
        private Button btnBuscarVehiculo;
        private DataGridView dgvVehiculos;
        private DataGridViewTextBoxColumn VehiculoId;
        private DataGridViewTextBoxColumn VehiculoPlaca;
        private DataGridViewTextBoxColumn EmpresaNombre;
        private DataGridViewTextBoxColumn EsVipVehiculo;
        private DataGridViewTextBoxColumn EstadoVehiculo;
        private TabPage tabEmpresas;
        private Panel panel1;
        private Button btnDesactivarEmpresa;
        private Button btnActivarEmpresa;
        private GroupBox groupBox1;
        private Button btnEditarEmpresa;
        private Button btnCrearEmpresa;
        private TextBox txtEmpresa;
        private DataGridView dgvEmpresas;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Estado;
        private TabControl tabAdmin;
        private GroupBox groupBox7;
        private Button btnActivarUsuario;
        private Button btnDesactivarUsuario;
        private GroupBox groupBox8;
        private GroupBox groupBox10;
        private GroupBox groupBox9;
        private DataGridViewTextBoxColumn UsuarioId;
        private DataGridViewTextBoxColumn UsuarioNombre;
        private DataGridViewTextBoxColumn RolUsuario;
        private DataGridViewTextBoxColumn EstadoUsuario;

        // ✅ CHECKBOX DE MULTAS - CORREGIDO (CheckBox, no Control)
        private CheckBox chkMultas;
        private Button btnEliminarConductor;
        private GroupBox dg1;
        private Button btnGuardarIP;
        private Label label20;
        private Label label17;
        private TextBox txtControllerSN;
        private TextBox txtControllerPort;
        private TextBox txtControllerIP;
        private Label label15;
        private TabControl tabSistemaInterno;
        private TabPage tabSistemaTarifas;
        private TabPage tabSistemaImpresion;
        private TabPage tabSistemaRed;
        private TabPage tabSistemaImpresora;
        private GroupBox grpImpresora;
        private Label lblImpresoraNombre;
        private Label lblAnchoTicket;
        private ComboBox cmbImpresoras;
        private ComboBox cmbAnchoTicket;
        private CheckBox chkImpresionAutomatica;
        private Button btnGuardarImpresora;
        private Button btnProbarImpresora;
        private Label lblRedBarrerasTitulo;
        private Label lblRedTorniquetesTitulo;
        private Label lblRedTorniqueteIP;
        private Label lblRedTorniquetePuerto;
        private Label lblRedTorniqueteSerial;
        private Label lblRedServidorTitulo;
        private TabPage tabPage1;
        private DataGridView dgvMultas;
        private Label lblTotalMultas;
        private Button btnExportarExcelMultas;
        private Button btnCargarMultas;
        private Label label29;
        private Label label30;
        private DateTimePicker dtMultaHasta;
        private DateTimePicker dtMultaDesde;
        private DataGridViewTextBoxColumn Column15;
        private DataGridViewTextBoxColumn Column16;
        private DataGridViewTextBoxColumn Column20;
        private DataGridViewTextBoxColumn Column17;
        private DataGridViewTextBoxColumn Column18;
        private DataGridViewTextBoxColumn Column19;
        private TextBox txtServerIP;
        private Label label21;
        private Button btnGuardarServidor;
        private TextBox txtServerPort;
        private Label label31;
        private TabPage tabPage2;
        private DataGridView dgvCajas;
        private Button btnCargarCajas;
        private Button btnExportarExcelCajas;
        private Label label33;
        private Label label34;
        private DateTimePicker dtCajaHasta;
        private DateTimePicker dtCajaDesde;
        private DataGridViewTextBoxColumn Column21;
        private DataGridViewTextBoxColumn Column22;
        private DataGridViewTextBoxColumn Column23;
        private DataGridViewTextBoxColumn Column24;
        private DataGridViewTextBoxColumn Column25;
        private DataGridViewTextBoxColumn Column26;
        private DataGridViewTextBoxColumn Column27;
        private TabPage tabAuditoria;
        private DataGridView dgvAuditoria;
        private Button btnCargarAuditoria;
        private Button btnExportarAuditoria;
        private TextBox txtAuditoriaUsuario;
        private ComboBox cmbAuditoriaAccion;
        private Label lblAuditoriaDesde;
        private Label lblAuditoriaHasta;
        private Label lblAuditoriaUsuario;
        private Label lblAuditoriaAccion;
        private DateTimePicker dtAuditoriaDesde;
        private DateTimePicker dtAuditoriaHasta;
        private DataGridViewTextBoxColumn AuditoriaId;
        private DataGridViewTextBoxColumn AuditoriaFecha;
        private DataGridViewTextBoxColumn AuditoriaUsuario;
        private DataGridViewTextBoxColumn AuditoriaAccion;
        private DataGridViewTextBoxColumn AuditoriaPlaca;
        private DataGridViewTextBoxColumn AuditoriaMotivo;
        private DataGridViewTextBoxColumn AuditoriaObservacion;
        private Button btnImportarConductores;
        private Button btnExportarConductoresVehiculos;
        private CheckBox chkRelevante;
        private DataGridViewTextBoxColumn ConductorId;
        private DataGridViewTextBoxColumn Documento;
        private DataGridViewTextBoxColumn ConductorNombre;
        private DataGridViewTextBoxColumn Placa;
        private DataGridViewTextBoxColumn Column28;
        private Button btnExportarTags;
        private GroupBox groupBoxMultas;
        private CheckBox chkMultasGlobal;
        private Label lblZona1;
        private CheckBox chkMultaZona1;
        private Label lblTiempoMaxZona1;
        private TextBox txtMultaZona1_Tiempo;
        private Label lblValorMultaZona1;
        private TextBox txtMultaZona1_Valor;
        private Label lblZona2;
        private CheckBox chkMultaZona2;
        private Label lblTiempoMaxZona2;
        private TextBox txtMultaZona2_Tiempo;
        private Label lblValorMultaZona2;
        private TextBox txtMultaZona2_Valor;
        private Label lblZona3;
        private CheckBox chkMultaZona3;
        private Label lblTiempoMaxZona3;
        private TextBox txtMultaZona3_Tiempo;
        private Label lblValorMultaZona3;
        private TextBox txtMultaZona3_Valor;
        private GroupBox groupBox4;
        private Label label11;
        private TextBox txtValorMinT1;
        private TextBox txtValorMinT2;
        private Label label13;
        private TextBox txtValorFijo;
        private Label label12;
        private Label label14;
        private ComboBox cmbModoTarifa;
        private Button button2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
    }
}
