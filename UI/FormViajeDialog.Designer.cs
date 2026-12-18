namespace UI
{
    partial class FormViajeDialog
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

        private void InitializeComponent()
        {
            this.lblRuta = new System.Windows.Forms.Label();
            this.cmbRuta = new System.Windows.Forms.ComboBox();
            this.lblBus = new System.Windows.Forms.Label();
            this.cmbBus = new System.Windows.Forms.ComboBox();
            this.lblConductor = new System.Windows.Forms.Label();
            this.cmbConductor = new System.Windows.Forms.ComboBox();
            this.lblSalida = new System.Windows.Forms.Label();
            this.dtpSalida = new System.Windows.Forms.DateTimePicker();
            this.lblLlegada = new System.Windows.Forms.Label();
            this.dtpLlegada = new System.Windows.Forms.DateTimePicker();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.chkPrecioEspecial = new System.Windows.Forms.CheckBox();
            this.nudPrecioEspecial = new System.Windows.Forms.NumericUpDown();
            this.lblDuracion = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecioEspecial)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRuta
            // 
            this.lblRuta.AutoSize = true;
            this.lblRuta.Location = new System.Drawing.Point(24, 24);
            this.lblRuta.Name = "lblRuta";
            this.lblRuta.Size = new System.Drawing.Size(33, 15);
            this.lblRuta.TabIndex = 0;
            this.lblRuta.Text = "Ruta";
            // 
            // cmbRuta
            // 
            this.cmbRuta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRuta.FormattingEnabled = true;
            this.cmbRuta.Location = new System.Drawing.Point(140, 21);
            this.cmbRuta.Name = "cmbRuta";
            this.cmbRuta.Size = new System.Drawing.Size(300, 23);
            this.cmbRuta.TabIndex = 1;
            this.cmbRuta.SelectedIndexChanged += new System.EventHandler(this.cmbRuta_SelectedIndexChanged);
            // 
            // lblBus
            // 
            this.lblBus.AutoSize = true;
            this.lblBus.Location = new System.Drawing.Point(24, 57);
            this.lblBus.Name = "lblBus";
            this.lblBus.Size = new System.Drawing.Size(28, 15);
            this.lblBus.TabIndex = 2;
            this.lblBus.Text = "Bus";
            // 
            // cmbBus
            // 
            this.cmbBus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBus.FormattingEnabled = true;
            this.cmbBus.Location = new System.Drawing.Point(140, 54);
            this.cmbBus.Name = "cmbBus";
            this.cmbBus.Size = new System.Drawing.Size(300, 23);
            this.cmbBus.TabIndex = 3;
            // 
            // lblConductor
            // 
            this.lblConductor.AutoSize = true;
            this.lblConductor.Location = new System.Drawing.Point(24, 90);
            this.lblConductor.Name = "lblConductor";
            this.lblConductor.Size = new System.Drawing.Size(65, 15);
            this.lblConductor.TabIndex = 4;
            this.lblConductor.Text = "Conductor";
            // 
            // cmbConductor
            // 
            this.cmbConductor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConductor.FormattingEnabled = true;
            this.cmbConductor.Location = new System.Drawing.Point(140, 87);
            this.cmbConductor.Name = "cmbConductor";
            this.cmbConductor.Size = new System.Drawing.Size(300, 23);
            this.cmbConductor.TabIndex = 5;
            // 
            // lblSalida
            // 
            this.lblSalida.AutoSize = true;
            this.lblSalida.Location = new System.Drawing.Point(24, 123);
            this.lblSalida.Name = "lblSalida";
            this.lblSalida.Size = new System.Drawing.Size(86, 15);
            this.lblSalida.TabIndex = 6;
            this.lblSalida.Text = "Salida (fecha/hora)";
            // 
            // dtpSalida
            // 
            this.dtpSalida.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSalida.Location = new System.Drawing.Point(140, 120);
            this.dtpSalida.Name = "dtpSalida";
            this.dtpSalida.Size = new System.Drawing.Size(300, 23);
            this.dtpSalida.TabIndex = 7;
            this.dtpSalida.ValueChanged += new System.EventHandler(this.dtpSalida_ValueChanged);
            // 
            // lblLlegada
            // 
            this.lblLlegada.AutoSize = true;
            this.lblLlegada.Location = new System.Drawing.Point(24, 156);
            this.lblLlegada.Name = "lblLlegada";
            this.lblLlegada.Size = new System.Drawing.Size(103, 15);
            this.lblLlegada.TabIndex = 8;
            this.lblLlegada.Text = "Llegada estimada";
            // 
            // dtpLlegada
            // 
            this.dtpLlegada.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLlegada.Location = new System.Drawing.Point(140, 153);
            this.dtpLlegada.Name = "dtpLlegada";
            this.dtpLlegada.Size = new System.Drawing.Size(300, 23);
            this.dtpLlegada.TabIndex = 9;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(24, 189);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(45, 15);
            this.lblEstado.TabIndex = 10;
            this.lblEstado.Text = "Estado";
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(140, 186);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(300, 23);
            this.cmbEstado.TabIndex = 11;
            // 
            // chkPrecioEspecial
            // 
            this.chkPrecioEspecial.AutoSize = true;
            this.chkPrecioEspecial.Location = new System.Drawing.Point(24, 222);
            this.chkPrecioEspecial.Name = "chkPrecioEspecial";
            this.chkPrecioEspecial.Size = new System.Drawing.Size(109, 19);
            this.chkPrecioEspecial.TabIndex = 12;
            this.chkPrecioEspecial.Text = "Precio especial";
            this.chkPrecioEspecial.UseVisualStyleBackColor = true;
            this.chkPrecioEspecial.CheckedChanged += new System.EventHandler(this.chkPrecioEspecial_CheckedChanged);
            // 
            // nudPrecioEspecial
            // 
            this.nudPrecioEspecial.DecimalPlaces = 2;
            this.nudPrecioEspecial.Enabled = false;
            this.nudPrecioEspecial.Location = new System.Drawing.Point(140, 219);
            this.nudPrecioEspecial.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.nudPrecioEspecial.Name = "nudPrecioEspecial";
            this.nudPrecioEspecial.Size = new System.Drawing.Size(300, 23);
            this.nudPrecioEspecial.TabIndex = 13;
            // 
            // lblDuracion
            // 
            this.lblDuracion.AutoSize = true;
            this.lblDuracion.Location = new System.Drawing.Point(140, 254);
            this.lblDuracion.Name = "lblDuracion";
            this.lblDuracion.Size = new System.Drawing.Size(48, 15);
            this.lblDuracion.TabIndex = 14;
            this.lblDuracion.Text = "Duración";
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(140, 286);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 32);
            this.btnGuardar.TabIndex = 15;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(242, 286);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(96, 32);
            this.btnCancelar.TabIndex = 16;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FormViajeDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(464, 344);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.lblDuracion);
            this.Controls.Add(this.nudPrecioEspecial);
            this.Controls.Add(this.chkPrecioEspecial);
            this.Controls.Add(this.cmbEstado);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.dtpLlegada);
            this.Controls.Add(this.lblLlegada);
            this.Controls.Add(this.dtpSalida);
            this.Controls.Add(this.lblSalida);
            this.Controls.Add(this.cmbConductor);
            this.Controls.Add(this.lblConductor);
            this.Controls.Add(this.cmbBus);
            this.Controls.Add(this.lblBus);
            this.Controls.Add(this.cmbRuta);
            this.Controls.Add(this.lblRuta);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormViajeDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nuevo viaje";
            this.Shown += new System.EventHandler(this.FormViajeDialog_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecioEspecial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblRuta;
        private System.Windows.Forms.ComboBox cmbRuta;
        private System.Windows.Forms.Label lblBus;
        private System.Windows.Forms.ComboBox cmbBus;
        private System.Windows.Forms.Label lblConductor;
        private System.Windows.Forms.ComboBox cmbConductor;
        private System.Windows.Forms.Label lblSalida;
        private System.Windows.Forms.DateTimePicker dtpSalida;
        private System.Windows.Forms.Label lblLlegada;
        private System.Windows.Forms.DateTimePicker dtpLlegada;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.CheckBox chkPrecioEspecial;
        private System.Windows.Forms.NumericUpDown nudPrecioEspecial;
        private System.Windows.Forms.Label lblDuracion;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}