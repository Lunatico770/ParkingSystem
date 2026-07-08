namespace Parking.Client
{
    partial class EditarConductorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGuardar = new Button();
            txtNombre = new TextBox();
            cmbVehiculo = new ComboBox();
            txtDocumento = new TextBox();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(121, 153);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(23, 25);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(289, 23);
            txtNombre.TabIndex = 1;
            txtNombre.Text = "Nombre";
            // 
            // cmbVehiculo
            // 
            cmbVehiculo.FormattingEnabled = true;
            cmbVehiculo.Location = new Point(23, 111);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Size = new Size(289, 23);
            cmbVehiculo.TabIndex = 2;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(23, 65);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(289, 23);
            txtDocumento.TabIndex = 3;
            txtDocumento.Text = "Documento";
            // 
            // EditarConductorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(337, 195);
            Controls.Add(txtDocumento);
            Controls.Add(cmbVehiculo);
            Controls.Add(txtNombre);
            Controls.Add(btnGuardar);
            Name = "EditarConductorForm";
            Text = "EditarConductorForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private TextBox txtNombre;
        private ComboBox cmbVehiculo;
        private TextBox txtDocumento;
    }
}