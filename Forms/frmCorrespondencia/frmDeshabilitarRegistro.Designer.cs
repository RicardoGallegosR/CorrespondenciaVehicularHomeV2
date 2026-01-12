namespace CorrespondenciaVehicular.Forms.frmCorrespondencia
{
    partial class frmDeshabilitarRegistro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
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
        private void InitializeComponent() {
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.dgvMarcasSubMarcas = new System.Windows.Forms.DataGridView();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtSubMarca = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblSubMarca = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.txtTablaMaestraId = new System.Windows.Forms.TextBox();
            this.txtModeloVehicularId = new System.Windows.Forms.TextBox();
            this.lblTablaMaestraId = new System.Windows.Forms.Label();
            this.lblModeloVehicularId = new System.Windows.Forms.Label();
            this.btnDeshabilitar = new System.Windows.Forms.Button();
            this.pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarcasSubMarcas)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.SystemColors.Control;
            this.pnlPrincipal.Controls.Add(this.dgvMarcasSubMarcas);
            this.pnlPrincipal.Controls.Add(this.btnBuscar);
            this.pnlPrincipal.Controls.Add(this.txtSubMarca);
            this.pnlPrincipal.Controls.Add(this.txtMarca);
            this.pnlPrincipal.Controls.Add(this.lblSubMarca);
            this.pnlPrincipal.Controls.Add(this.lblMarca);
            this.pnlPrincipal.Controls.Add(this.txtTablaMaestraId);
            this.pnlPrincipal.Controls.Add(this.txtModeloVehicularId);
            this.pnlPrincipal.Controls.Add(this.lblTablaMaestraId);
            this.pnlPrincipal.Controls.Add(this.lblModeloVehicularId);
            this.pnlPrincipal.Controls.Add(this.btnDeshabilitar);
            this.pnlPrincipal.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlPrincipal.Location = new System.Drawing.Point(-4, 0);
            this.pnlPrincipal.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(1474, 767);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // dgvMarcasSubMarcas
            // 
            this.dgvMarcasSubMarcas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMarcasSubMarcas.Location = new System.Drawing.Point(16, 347);
            this.dgvMarcasSubMarcas.Name = "dgvMarcasSubMarcas";
            this.dgvMarcasSubMarcas.Size = new System.Drawing.Size(1404, 403);
            this.dgvMarcasSubMarcas.TabIndex = 10;
            this.dgvMarcasSubMarcas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMarcasSubMarcas_CellClick);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(447, 184);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(128, 42);
            this.btnBuscar.TabIndex = 9;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // txtSubMarca
            // 
            this.txtSubMarca.Location = new System.Drawing.Point(413, 128);
            this.txtSubMarca.Name = "txtSubMarca";
            this.txtSubMarca.Size = new System.Drawing.Size(197, 31);
            this.txtSubMarca.TabIndex = 8;
            this.txtSubMarca.TextChanged += new System.EventHandler(this.txtSubMarca_TextChanged);
            this.txtSubMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSubMarca_KeyPress);
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(413, 78);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(197, 31);
            this.txtMarca.TabIndex = 7;
            this.txtMarca.TextChanged += new System.EventHandler(this.txtMarca_TextChanged);
            this.txtMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMarca_KeyPress);
            // 
            // lblSubMarca
            // 
            this.lblSubMarca.AutoSize = true;
            this.lblSubMarca.Location = new System.Drawing.Point(302, 137);
            this.lblSubMarca.Name = "lblSubMarca";
            this.lblSubMarca.Size = new System.Drawing.Size(105, 22);
            this.lblSubMarca.TabIndex = 6;
            this.lblSubMarca.Text = "SubMarca";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(314, 87);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(71, 22);
            this.lblMarca.TabIndex = 5;
            this.lblMarca.Text = "Marca";
            // 
            // txtTablaMaestraId
            // 
            this.txtTablaMaestraId.Location = new System.Drawing.Point(819, 128);
            this.txtTablaMaestraId.Name = "txtTablaMaestraId";
            this.txtTablaMaestraId.Size = new System.Drawing.Size(298, 31);
            this.txtTablaMaestraId.TabIndex = 4;
            this.txtTablaMaestraId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTablaMaestraId_KeyPress);
            // 
            // txtModeloVehicularId
            // 
            this.txtModeloVehicularId.Location = new System.Drawing.Point(819, 78);
            this.txtModeloVehicularId.Name = "txtModeloVehicularId";
            this.txtModeloVehicularId.Size = new System.Drawing.Size(298, 31);
            this.txtModeloVehicularId.TabIndex = 3;
            this.txtModeloVehicularId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtModeloVehicularId_KeyPress);
            // 
            // lblTablaMaestraId
            // 
            this.lblTablaMaestraId.AutoSize = true;
            this.lblTablaMaestraId.Location = new System.Drawing.Point(644, 137);
            this.lblTablaMaestraId.Name = "lblTablaMaestraId";
            this.lblTablaMaestraId.Size = new System.Drawing.Size(153, 22);
            this.lblTablaMaestraId.TabIndex = 2;
            this.lblTablaMaestraId.Text = "TablaMaestraId";
            // 
            // lblModeloVehicularId
            // 
            this.lblModeloVehicularId.AutoSize = true;
            this.lblModeloVehicularId.Location = new System.Drawing.Point(616, 87);
            this.lblModeloVehicularId.Name = "lblModeloVehicularId";
            this.lblModeloVehicularId.Size = new System.Drawing.Size(185, 22);
            this.lblModeloVehicularId.TabIndex = 1;
            this.lblModeloVehicularId.Text = "ModeloVehicularId";
            // 
            // btnDeshabilitar
            // 
            this.btnDeshabilitar.Location = new System.Drawing.Point(875, 184);
            this.btnDeshabilitar.Name = "btnDeshabilitar";
            this.btnDeshabilitar.Size = new System.Drawing.Size(128, 42);
            this.btnDeshabilitar.TabIndex = 0;
            this.btnDeshabilitar.Text = "Desactivar";
            this.btnDeshabilitar.UseVisualStyleBackColor = true;
            this.btnDeshabilitar.Click += new System.EventHandler(this.btnDeshabilitar_Click);
            // 
            // frmDeshabilitarRegistro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1428, 762);
            this.Controls.Add(this.pnlPrincipal);
            this.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "frmDeshabilitarRegistro";
            this.Text = "Deshabilitar Registro Correspondencia";
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarcasSubMarcas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.TextBox txtTablaMaestraId;
        private System.Windows.Forms.TextBox txtModeloVehicularId;
        private System.Windows.Forms.Label lblTablaMaestraId;
        private System.Windows.Forms.Label lblModeloVehicularId;
        private System.Windows.Forms.Button btnDeshabilitar;
        private System.Windows.Forms.DataGridView dgvMarcasSubMarcas;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtSubMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblSubMarca;
        private System.Windows.Forms.Label lblMarca;
    }
}