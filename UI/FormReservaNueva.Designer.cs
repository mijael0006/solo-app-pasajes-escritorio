namespace UI
{
    partial class FormReservaNueva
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
            this.components = new System.ComponentModel.Container();
            this.panelCal = new System.Windows.Forms.Panel();
            this.calViajes = new System.Windows.Forms.MonthCalendar();
            this.btnVerTodos = new System.Windows.Forms.Button();
            this.lblCalInfo = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblViaje = new System.Windows.Forms.Label();
            this.cmbViajes = new System.Windows.Forms.ComboBox();
            this.lblInfoViaje = new System.Windows.Forms.Label();
            this.panelAsientos = new System.Windows.Forms.Panel();
            this.lblAsientos = new System.Windows.Forms.Label();
            this.pnlAsientos = new System.Windows.Forms.FlowLayoutPanel();
            this.grillaPasajeros = new System.Windows.Forms.DataGridView();
            this.panelInferior = new System.Windows.Forms.Panel();
            this.lblMetodo = new System.Windows.Forms.Label();
            this.cmbMetodoPago = new System.Windows.Forms.ComboBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnVender = new System.Windows.Forms.Button();
            this.btnReservar = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.panelCal.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelAsientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grillaPasajeros)).BeginInit();
            this.panelInferior.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCal
            // 
            this.panelCal.Controls.Add(this.calViajes);
            this.panelCal.Controls.Add(this.btnVerTodos);
            this.panelCal.Controls.Add(this.lblCalInfo);
            this.panelCal.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelCal.Location = new System.Drawing.Point(0, 0);
            this.panelCal.Name = "panelCal";
            this.panelCal.Padding = new System.Windows.Forms.Padding(10);
            this.panelCal.Size = new System.Drawing.Size(250, 500);
            this.panelCal.TabIndex = 0;
            // 
            // calViajes
            // 
            this.calViajes.Location = new System.Drawing.Point(10, 10);
            this.calViajes.MaxSelectionCount = 1;
            this.calViajes.Name = "calViajes";
            this.calViajes.TabIndex = 0;
            this.calViajes.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.calViajes_DateChanged);
            // 
            // btnVerTodos
            // 
            this.btnVerTodos.Location = new System.Drawing.Point(10, 220);
            this.btnVerTodos.Name = "btnVerTodos";
            this.btnVerTodos.Size = new System.Drawing.Size(220, 30);
            this.btnVerTodos.TabIndex = 2;
            this.btnVerTodos.Text = "Ver todos los viajes";
            this.btnVerTodos.UseVisualStyleBackColor = true;
            this.btnVerTodos.Click += new System.EventHandler(this.btnVerTodos_Click);
            // 
            // lblCalInfo
            // 
            this.lblCalInfo.AutoEllipsis = true;
            this.lblCalInfo.ForeColor = System.Drawing.Color.FromArgb(37, 43, 54);
            this.lblCalInfo.Location = new System.Drawing.Point(10, 258);
            this.lblCalInfo.Name = "lblCalInfo";
            this.lblCalInfo.Size = new System.Drawing.Size(230, 40);
            this.lblCalInfo.TabIndex = 1;
            this.lblCalInfo.Text = "Seleccione una fecha para ver los viajes de ese día.";
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblViaje);
            this.panelTop.Controls.Add(this.cmbViajes);
            this.panelTop.Controls.Add(this.lblInfoViaje);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(984, 70);
            this.panelTop.TabIndex = 0;
            // 
            // lblViaje
            // 
            this.lblViaje.AutoSize = true;
            this.lblViaje.Location = new System.Drawing.Point(12, 14);
            this.lblViaje.Name = "lblViaje";
            this.lblViaje.Size = new System.Drawing.Size(33, 15);
            this.lblViaje.TabIndex = 0;
            this.lblViaje.Text = "Viaje";
            // 
            // cmbViajes
            // 
            this.cmbViajes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViajes.FormattingEnabled = true;
            this.cmbViajes.Location = new System.Drawing.Point(51, 10);
            this.cmbViajes.Name = "cmbViajes";
            this.cmbViajes.Size = new System.Drawing.Size(460, 23);
            this.cmbViajes.TabIndex = 1;
            this.cmbViajes.SelectedIndexChanged += new System.EventHandler(this.cmbViajes_SelectedIndexChanged);
            // 
            // lblInfoViaje
            // 
            this.lblInfoViaje.AutoSize = true;
            this.lblInfoViaje.Location = new System.Drawing.Point(527, 14);
            this.lblInfoViaje.Name = "lblInfoViaje";
            this.lblInfoViaje.Size = new System.Drawing.Size(20, 15);
            this.lblInfoViaje.TabIndex = 2;
            this.lblInfoViaje.Text = "...";
            // 
            // panelAsientos
            // 
            this.panelAsientos.Controls.Add(this.pnlAsientos);
            this.panelAsientos.Controls.Add(this.lblAsientos);
            this.panelAsientos.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAsientos.Location = new System.Drawing.Point(0, 70);
            this.panelAsientos.Name = "panelAsientos";
            this.panelAsientos.Size = new System.Drawing.Size(984, 220);
            this.panelAsientos.TabIndex = 1;
            // 
            // lblAsientos
            // 
            this.lblAsientos.AutoSize = true;
            this.lblAsientos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAsientos.Location = new System.Drawing.Point(12, 9);
            this.lblAsientos.Name = "lblAsientos";
            this.lblAsientos.Size = new System.Drawing.Size(132, 15);
            this.lblAsientos.TabIndex = 0;
            this.lblAsientos.Text = "Seleccione los asientos";
            // 
            // pnlAsientos
            // 
            this.pnlAsientos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAsientos.AutoScroll = true;
            this.pnlAsientos.Location = new System.Drawing.Point(12, 30);
            this.pnlAsientos.Name = "pnlAsientos";
            this.pnlAsientos.Size = new System.Drawing.Size(960, 180);
            this.pnlAsientos.TabIndex = 1;
            // 
            // grillaPasajeros
            // 
            this.grillaPasajeros.AllowUserToAddRows = false;
            this.grillaPasajeros.AllowUserToDeleteRows = false;
            this.grillaPasajeros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grillaPasajeros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grillaPasajeros.Location = new System.Drawing.Point(0, 290);
            this.grillaPasajeros.Name = "grillaPasajeros";
            this.grillaPasajeros.AutoGenerateColumns = false;
            this.grillaPasajeros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grillaPasajeros.RowHeadersVisible = false;
            this.grillaPasajeros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.grillaPasajeros.Size = new System.Drawing.Size(984, 150);
            this.grillaPasajeros.TabIndex = 2;
            // 
            // panelInferior
            // 
            this.panelInferior.Controls.Add(this.lblMetodo);
            this.panelInferior.Controls.Add(this.cmbMetodoPago);
            this.panelInferior.Controls.Add(this.lblTotal);
            this.panelInferior.Controls.Add(this.btnCerrar);
            this.panelInferior.Controls.Add(this.btnVender);
            this.panelInferior.Controls.Add(this.btnReservar);
            this.panelInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelInferior.Location = new System.Drawing.Point(0, 440);
            this.panelInferior.Name = "panelInferior";
            this.panelInferior.Size = new System.Drawing.Size(984, 60);
            this.panelInferior.TabIndex = 3;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(12, 17);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(70, 20);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.Text = "Total: S/ 0.00";
            // 
            // lblMetodo
            // 
            this.lblMetodo.AutoSize = true;
            this.lblMetodo.Location = new System.Drawing.Point(280, 21);
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new System.Drawing.Size(55, 15);
            this.lblMetodo.TabIndex = 4;
            this.lblMetodo.Text = "Método";
            // 
            // cmbMetodoPago
            // 
            this.cmbMetodoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMetodoPago.FormattingEnabled = true;
            this.cmbMetodoPago.Location = new System.Drawing.Point(341, 17);
            this.cmbMetodoPago.Name = "cmbMetodoPago";
            this.cmbMetodoPago.Size = new System.Drawing.Size(150, 23);
            this.cmbMetodoPago.TabIndex = 5;
            // 
            // btnReservar
            // 
            this.btnReservar.Enabled = false;
            this.btnReservar.Location = new System.Drawing.Point(560, 13);
            this.btnReservar.Name = "btnReservar";
            this.btnReservar.Size = new System.Drawing.Size(130, 32);
            this.btnReservar.TabIndex = 0;
            this.btnReservar.Text = "Reservar";
            this.btnReservar.UseVisualStyleBackColor = true;
            this.btnReservar.Click += new System.EventHandler(this.btnReservar_Click);
            // 
            // btnVender
            // 
            this.btnVender.Enabled = false;
            this.btnVender.Location = new System.Drawing.Point(696, 13);
            this.btnVender.Name = "btnVender";
            this.btnVender.Size = new System.Drawing.Size(130, 32);
            this.btnVender.TabIndex = 1;
            this.btnVender.Text = "Vender (crear + pagar)";
            this.btnVender.UseVisualStyleBackColor = true;
            this.btnVender.Click += new System.EventHandler(this.btnVender_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(832, 13);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 32);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // FormReservaNueva
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1234, 500);
            this.Controls.Add(this.panelCal);
            this.Controls.Add(this.grillaPasajeros);
            this.Controls.Add(this.panelInferior);
            this.Controls.Add(this.panelAsientos);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormReservaNueva";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nueva reserva / venta de boletos";
            this.Shown += new System.EventHandler(this.FormReservaNueva_Shown);
            this.panelCal.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelAsientos.ResumeLayout(false);
            this.panelAsientos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grillaPasajeros)).EndInit();
            this.panelInferior.ResumeLayout(false);
            this.panelInferior.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelCal;
        private System.Windows.Forms.MonthCalendar calViajes;
        private System.Windows.Forms.Button btnVerTodos;
        private System.Windows.Forms.Label lblCalInfo;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblViaje;
        private System.Windows.Forms.ComboBox cmbViajes;
        private System.Windows.Forms.Label lblInfoViaje;
        private System.Windows.Forms.Panel panelAsientos;
        private System.Windows.Forms.Label lblAsientos;
        private System.Windows.Forms.FlowLayoutPanel pnlAsientos;
        private System.Windows.Forms.DataGridView grillaPasajeros;
        private System.Windows.Forms.Panel panelInferior;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblMetodo;
        private System.Windows.Forms.ComboBox cmbMetodoPago;
        private System.Windows.Forms.Button btnReservar;
        private System.Windows.Forms.Button btnVender;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ToolTip toolTip;
    }
}