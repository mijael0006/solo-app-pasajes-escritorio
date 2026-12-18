namespace UI
{
    partial class FormPrincipal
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.btnPerfil = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnRutas = new System.Windows.Forms.Button();
            this.btnBuses = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnReservas = new System.Windows.Forms.Button();
            this.btnViajes = new System.Windows.Forms.Button();
            this.lblUsuarios = new System.Windows.Forms.Label();
            this.lblRutas = new System.Windows.Forms.Label();
            this.lblBuses = new System.Windows.Forms.Label();
            this.lblReportes = new System.Windows.Forms.Label();
            this.lblReservas = new System.Windows.Forms.Label();
            this.lblViajes = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(37, 43, 54);
            this.panelMenu.Controls.Add(this.lblBienvenida);
            this.panelMenu.Controls.Add(this.btnPerfil);
            this.panelMenu.Controls.Add(this.btnUsuarios);
            this.panelMenu.Controls.Add(this.btnRutas);
            this.panelMenu.Controls.Add(this.btnBuses);
            this.panelMenu.Controls.Add(this.btnReportes);
            this.panelMenu.Controls.Add(this.btnReservas);
            this.panelMenu.Controls.Add(this.btnViajes);
            this.panelMenu.Controls.Add(this.lblUsuarios);
            this.panelMenu.Controls.Add(this.lblRutas);
            this.panelMenu.Controls.Add(this.lblBuses);
            this.panelMenu.Controls.Add(this.lblReportes);
            this.panelMenu.Controls.Add(this.lblReservas);
            this.panelMenu.Controls.Add(this.lblViajes);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(180, 511);
            this.panelMenu.TabIndex = 0;
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.ForeColor = System.Drawing.Color.White;
            this.lblBienvenida.Location = new System.Drawing.Point(12, 12);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(156, 46);
            this.lblBienvenida.TabIndex = 0;
            // 
            // btnViajes
            // 
            this.btnViajes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViajes.ForeColor = System.Drawing.Color.White;
            this.btnViajes.Location = new System.Drawing.Point(12, 66);
            this.btnViajes.Name = "btnViajes";
            this.btnViajes.Size = new System.Drawing.Size(156, 40);
            this.btnViajes.TabIndex = 1;
            this.btnViajes.Text = "Viajes";
            this.btnViajes.UseVisualStyleBackColor = true;
            this.btnViajes.Click += new System.EventHandler(this.btnViajes_Click);
            //
            // lblViajes
            //
            this.lblViajes.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            this.lblViajes.Location = new System.Drawing.Point(12, 106);
            this.lblViajes.Name = "lblViajes";
            this.lblViajes.Size = new System.Drawing.Size(156, 16);
            this.lblViajes.TabIndex = 2;
            this.lblViajes.Text = "Consulta y gestión";
            // 
            // btnReservas
            // 
            this.btnReservas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReservas.ForeColor = System.Drawing.Color.White;
            this.btnReservas.Location = new System.Drawing.Point(12, 128);
            this.btnReservas.Name = "btnReservas";
            this.btnReservas.Size = new System.Drawing.Size(156, 40);
            this.btnReservas.TabIndex = 3;
            this.btnReservas.Text = "Reservas";
            this.btnReservas.UseVisualStyleBackColor = true;
            this.btnReservas.Click += new System.EventHandler(this.btnReservas_Click);
            //
            // lblReservas
            //
            this.lblReservas.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            this.lblReservas.Location = new System.Drawing.Point(12, 168);
            this.lblReservas.Name = "lblReservas";
            this.lblReservas.Size = new System.Drawing.Size(156, 16);
            this.lblReservas.TabIndex = 4;
            this.lblReservas.Text = "Reservas y cobros";
            // 
            // btnReportes
            // 
            this.btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportes.ForeColor = System.Drawing.Color.White;
            this.btnReportes.Location = new System.Drawing.Point(12, 190);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(156, 40);
            this.btnReportes.TabIndex = 5;
            this.btnReportes.Text = "Reportes";
            this.btnReportes.UseVisualStyleBackColor = true;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            //
            // lblReportes
            //
            this.lblReportes.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            this.lblReportes.Location = new System.Drawing.Point(12, 230);
            this.lblReportes.Name = "lblReportes";
            this.lblReportes.Size = new System.Drawing.Size(156, 16);
            this.lblReportes.TabIndex = 6;
            this.lblReportes.Text = "Ingresos por ruta";
            // 
            // btnBuses
            // 
            this.btnBuses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuses.ForeColor = System.Drawing.Color.White;
            this.btnBuses.Location = new System.Drawing.Point(12, 252);
            this.btnBuses.Name = "btnBuses";
            this.btnBuses.Size = new System.Drawing.Size(156, 40);
            this.btnBuses.TabIndex = 7;
            this.btnBuses.Text = "Buses";
            this.btnBuses.UseVisualStyleBackColor = true;
            this.btnBuses.Click += new System.EventHandler(this.btnBuses_Click);
            //
            // lblBuses
            //
            this.lblBuses.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            this.lblBuses.Location = new System.Drawing.Point(12, 292);
            this.lblBuses.Name = "lblBuses";
            this.lblBuses.Size = new System.Drawing.Size(156, 16);
            this.lblBuses.TabIndex = 8;
            this.lblBuses.Text = "Flota y asientos";
            // 
            // btnRutas
            // 
            this.btnRutas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRutas.ForeColor = System.Drawing.Color.White;
            this.btnRutas.Location = new System.Drawing.Point(12, 314);
            this.btnRutas.Name = "btnRutas";
            this.btnRutas.Size = new System.Drawing.Size(156, 40);
            this.btnRutas.TabIndex = 9;
            this.btnRutas.Text = "Rutas";
            this.btnRutas.UseVisualStyleBackColor = true;
            this.btnRutas.Click += new System.EventHandler(this.btnRutas_Click);
            //
            // lblRutas
            //
            this.lblRutas.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            this.lblRutas.Location = new System.Drawing.Point(12, 354);
            this.lblRutas.Name = "lblRutas";
            this.lblRutas.Size = new System.Drawing.Size(156, 16);
            this.lblRutas.TabIndex = 10;
            this.lblRutas.Text = "Origen y destino";
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsuarios.ForeColor = System.Drawing.Color.White;
            this.btnUsuarios.Location = new System.Drawing.Point(12, 376);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(156, 40);
            this.btnUsuarios.TabIndex = 11;
            this.btnUsuarios.Text = "Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = true;
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            //
            // lblUsuarios
            //
            this.lblUsuarios.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            this.lblUsuarios.Location = new System.Drawing.Point(12, 416);
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.Size = new System.Drawing.Size(156, 16);
            this.lblUsuarios.TabIndex = 12;
            this.lblUsuarios.Text = "Cuentas y roles";
            // 
            // btnPerfil
            // 
            this.btnPerfil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPerfil.ForeColor = System.Drawing.Color.White;
            this.btnPerfil.Location = new System.Drawing.Point(12, 445);
            this.btnPerfil.Name = "btnPerfil";
            this.btnPerfil.Size = new System.Drawing.Size(156, 40);
            this.btnPerfil.TabIndex = 13;
            this.btnPerfil.Text = "Mi perfil";
            this.btnPerfil.UseVisualStyleBackColor = true;
            this.btnPerfil.Click += new System.EventHandler(this.btnPerfil_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 511);
            this.Controls.Add(this.panelMenu);
            this.IsMdiContainer = true;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BACKEND_APP_PASAJES";
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblUsuarios;
        private System.Windows.Forms.Label lblRutas;
        private System.Windows.Forms.Label lblBuses;
        private System.Windows.Forms.Label lblReportes;
        private System.Windows.Forms.Label lblReservas;
        private System.Windows.Forms.Label lblViajes;
        private System.Windows.Forms.Button btnViajes;
        private System.Windows.Forms.Button btnReservas;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnBuses;
        private System.Windows.Forms.Button btnRutas;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnPerfil;
    }
}