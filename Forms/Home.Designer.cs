namespace CorrespondenciaVehicular.Forms {
    partial class Home {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose (bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent () {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            this.ms = new System.Windows.Forms.MenuStrip();
            this.msCorrespondencia = new System.Windows.Forms.ToolStripMenuItem();
            this.msCoInsertar = new System.Windows.Forms.ToolStripMenuItem();
            this.msCorModificar = new System.Windows.Forms.ToolStripMenuItem();
            this.msCorDesabilitar = new System.Windows.Forms.ToolStripMenuItem();
            this.smTablaMaestra = new System.Windows.Forms.ToolStripMenuItem();
            this.msTmActualizarArchivo = new System.Windows.Forms.ToolStripMenuItem();
            this.smTMUpdMF = new System.Windows.Forms.ToolStripMenuItem();
            this.smTMUpdOBD = new System.Windows.Forms.ToolStripMenuItem();
            this.smModeloVehiculares = new System.Windows.Forms.ToolStripMenuItem();
            this.smMVAltaDeMarca = new System.Windows.Forms.ToolStripMenuItem();
            this.smMVAltaDeVehiculo = new System.Windows.Forms.ToolStripMenuItem();
            this.smMVCarryOver = new System.Windows.Forms.ToolStripMenuItem();
            this.smMVDesabilitarRegistro = new System.Windows.Forms.ToolStripMenuItem();
            this.smMVModificarRegistro = new System.Windows.Forms.ToolStripMenuItem();
            this.msSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.pbFondo = new System.Windows.Forms.PictureBox();
            this.crearCSVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ms.SuspendLayout();
            this.pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFondo)).BeginInit();
            this.SuspendLayout();
            // 
            // ms
            // 
            this.ms.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msCorrespondencia,
            this.smTablaMaestra,
            this.smModeloVehiculares,
            this.msSalir});
            this.ms.Location = new System.Drawing.Point(0, 0);
            this.ms.Name = "ms";
            this.ms.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.ms.Size = new System.Drawing.Size(681, 29);
            this.ms.TabIndex = 0;
            this.ms.Text = "menuStrip1";
            // 
            // msCorrespondencia
            // 
            this.msCorrespondencia.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msCoInsertar,
            this.msCorModificar,
            this.msCorDesabilitar});
            this.msCorrespondencia.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.msCorrespondencia.Name = "msCorrespondencia";
            this.msCorrespondencia.Size = new System.Drawing.Size(147, 25);
            this.msCorrespondencia.Text = "Correspondecia";
            this.msCorrespondencia.Click += new System.EventHandler(this.msCorrespondencia_Click);
            // 
            // msCoInsertar
            // 
            this.msCoInsertar.Name = "msCoInsertar";
            this.msCoInsertar.Size = new System.Drawing.Size(172, 26);
            this.msCoInsertar.Text = "Insertar";
            this.msCoInsertar.Click += new System.EventHandler(this.msCoInsertar_Click);
            // 
            // msCorModificar
            // 
            this.msCorModificar.Name = "msCorModificar";
            this.msCorModificar.Size = new System.Drawing.Size(172, 26);
            this.msCorModificar.Text = "Modificar";
            this.msCorModificar.Click += new System.EventHandler(this.msCorModificar_Click);
            // 
            // msCorDesabilitar
            // 
            this.msCorDesabilitar.Name = "msCorDesabilitar";
            this.msCorDesabilitar.Size = new System.Drawing.Size(172, 26);
            this.msCorDesabilitar.Text = "Deshabilitar";
            this.msCorDesabilitar.Click += new System.EventHandler(this.msCorDesabilitar_Click);
            // 
            // smTablaMaestra
            // 
            this.smTablaMaestra.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msTmActualizarArchivo,
            this.smTMUpdMF,
            this.smTMUpdOBD,
            this.crearCSVToolStripMenuItem});
            this.smTablaMaestra.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smTablaMaestra.Name = "smTablaMaestra";
            this.smTablaMaestra.Size = new System.Drawing.Size(135, 25);
            this.smTablaMaestra.Text = "Tabla Maestra";
            // 
            // msTmActualizarArchivo
            // 
            this.msTmActualizarArchivo.Name = "msTmActualizarArchivo";
            this.msTmActualizarArchivo.Size = new System.Drawing.Size(217, 26);
            this.msTmActualizarArchivo.Text = "Actualizar REF_00";
            this.msTmActualizarArchivo.Click += new System.EventHandler(this.actualizarArchivoToolStripMenuItem_Click);
            // 
            // smTMUpdMF
            // 
            this.smTMUpdMF.Name = "smTMUpdMF";
            this.smTMUpdMF.Size = new System.Drawing.Size(217, 26);
            this.smTMUpdMF.Text = "Actualizar TM";
            this.smTMUpdMF.Click += new System.EventHandler(this.smTMUpdMF_Click);
            // 
            // smTMUpdOBD
            // 
            this.smTMUpdOBD.Enabled = false;
            this.smTMUpdOBD.Name = "smTMUpdOBD";
            this.smTMUpdOBD.Size = new System.Drawing.Size(217, 26);
            this.smTMUpdOBD.Text = "Actualizar OBD";
            this.smTMUpdOBD.Click += new System.EventHandler(this.smTMUpdOBD_Click);
            // 
            // smModeloVehiculares
            // 
            this.smModeloVehiculares.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smMVAltaDeMarca,
            this.smMVAltaDeVehiculo,
            this.smMVCarryOver,
            this.smMVDesabilitarRegistro,
            this.smMVModificarRegistro});
            this.smModeloVehiculares.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smModeloVehiculares.Name = "smModeloVehiculares";
            this.smModeloVehiculares.Size = new System.Drawing.Size(174, 25);
            this.smModeloVehiculares.Text = "Modelo Vehiculares";
            // 
            // smMVAltaDeMarca
            // 
            this.smMVAltaDeMarca.Name = "smMVAltaDeMarca";
            this.smMVAltaDeMarca.Size = new System.Drawing.Size(228, 26);
            this.smMVAltaDeMarca.Text = "Alta de Marca";
            this.smMVAltaDeMarca.Click += new System.EventHandler(this.smMVAltaDeMarca_Click);
            // 
            // smMVAltaDeVehiculo
            // 
            this.smMVAltaDeVehiculo.Name = "smMVAltaDeVehiculo";
            this.smMVAltaDeVehiculo.Size = new System.Drawing.Size(228, 26);
            this.smMVAltaDeVehiculo.Text = "Alta de Vehiculo";
            this.smMVAltaDeVehiculo.Click += new System.EventHandler(this.smMVInsertar_Click);
            // 
            // smMVCarryOver
            // 
            this.smMVCarryOver.Name = "smMVCarryOver";
            this.smMVCarryOver.Size = new System.Drawing.Size(228, 26);
            this.smMVCarryOver.Text = "Carry Over";
            this.smMVCarryOver.Click += new System.EventHandler(this.smMVCarryOver_Click);
            // 
            // smMVDesabilitarRegistro
            // 
            this.smMVDesabilitarRegistro.Name = "smMVDesabilitarRegistro";
            this.smMVDesabilitarRegistro.Size = new System.Drawing.Size(228, 26);
            this.smMVDesabilitarRegistro.Text = "Desabilitar Registro";
            // 
            // smMVModificarRegistro
            // 
            this.smMVModificarRegistro.Name = "smMVModificarRegistro";
            this.smMVModificarRegistro.Size = new System.Drawing.Size(228, 26);
            this.smMVModificarRegistro.Text = "Modificar Registro";
            // 
            // msSalir
            // 
            this.msSalir.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.msSalir.Name = "msSalir";
            this.msSalir.Size = new System.Drawing.Size(52, 25);
            this.msSalir.Text = "Salir";
            this.msSalir.Click += new System.EventHandler(this.msSalir_Click);
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.Color.Transparent;
            this.pnlPrincipal.Controls.Add(this.pbFondo);
            this.pnlPrincipal.Location = new System.Drawing.Point(0, 39);
            this.pnlPrincipal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(681, 587);
            this.pnlPrincipal.TabIndex = 1;
            // 
            // pbFondo
            // 
            this.pbFondo.ErrorImage = null;
            this.pbFondo.Image = ((System.Drawing.Image)(resources.GetObject("pbFondo.Image")));
            this.pbFondo.InitialImage = null;
            this.pbFondo.Location = new System.Drawing.Point(55, 4);
            this.pbFondo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pbFondo.Name = "pbFondo";
            this.pbFondo.Size = new System.Drawing.Size(583, 615);
            this.pbFondo.TabIndex = 0;
            this.pbFondo.TabStop = false;
            // 
            // crearCSVToolStripMenuItem
            // 
            this.crearCSVToolStripMenuItem.Name = "crearCSVToolStripMenuItem";
            this.crearCSVToolStripMenuItem.Size = new System.Drawing.Size(217, 26);
            this.crearCSVToolStripMenuItem.Text = "Crear CSV";
            this.crearCSVToolStripMenuItem.Click += new System.EventHandler(this.crearCSVToolStripMenuItem_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(681, 629);
            this.Controls.Add(this.pnlPrincipal);
            this.Controls.Add(this.ms);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Home";
            this.Text = "Correspondencia Vehicular";
            this.Load += new System.EventHandler(this.Home_Load);
            this.ms.ResumeLayout(false);
            this.ms.PerformLayout();
            this.pnlPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbFondo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip ms;
        private System.Windows.Forms.ToolStripMenuItem msCorrespondencia;
        private System.Windows.Forms.ToolStripMenuItem msCoInsertar;
        private System.Windows.Forms.ToolStripMenuItem msCorModificar;
        private System.Windows.Forms.ToolStripMenuItem smTablaMaestra;
        private System.Windows.Forms.ToolStripMenuItem msTmActualizarArchivo;
        private System.Windows.Forms.ToolStripMenuItem msSalir;
        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.PictureBox pbFondo;
        private System.Windows.Forms.ToolStripMenuItem smModeloVehiculares;
        private System.Windows.Forms.ToolStripMenuItem smMVAltaDeVehiculo;
        private System.Windows.Forms.ToolStripMenuItem smMVAltaDeMarca;
        private System.Windows.Forms.ToolStripMenuItem smMVCarryOver;
        private System.Windows.Forms.ToolStripMenuItem smMVDesabilitarRegistro;
        private System.Windows.Forms.ToolStripMenuItem smMVModificarRegistro;
        private System.Windows.Forms.ToolStripMenuItem msCorDesabilitar;
        private System.Windows.Forms.ToolStripMenuItem smTMUpdMF;
        private System.Windows.Forms.ToolStripMenuItem smTMUpdOBD;
        private System.Windows.Forms.ToolStripMenuItem crearCSVToolStripMenuItem;
    }
}