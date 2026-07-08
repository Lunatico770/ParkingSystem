namespace Parking.Client
{
    partial class EditarVehiculoForm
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
            cmbEmpresa = new ComboBox();
            btnGuardar = new Button();
            txtPlaca = new TextBox();
            SuspendLayout();
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(30, 57);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(206, 23);
            cmbEmpresa.TabIndex = 0;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(86, 86);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(30, 28);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(206, 23);
            txtPlaca.TabIndex = 2;
            // 
            // EditarVehiculoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(265, 182);
            Controls.Add(txtPlaca);
            Controls.Add(btnGuardar);
            Controls.Add(cmbEmpresa);
            Name = "EditarVehiculoForm";
            Text = "EditarVehiculoForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbEmpresa;
        private Button btnGuardar;
        private TextBox txtPlaca;
    }
}