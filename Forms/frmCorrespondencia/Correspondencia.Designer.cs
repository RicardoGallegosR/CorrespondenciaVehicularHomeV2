namespace CorrespondenciaVehicular.Forms
{
    partial class Correspondencia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Correspondencia));
            this.txtModeloVehicularId = new System.Windows.Forms.TextBox();
            this.lblModeloVehicularId = new System.Windows.Forms.Label();
            this.lblTablaMaestraId = new System.Windows.Forms.Label();
            this.txtTablaMaestraId = new System.Windows.Forms.TextBox();
            this.lblCatalogoVehicularId = new System.Windows.Forms.Label();
            this.txtCatalogoVehicularId = new System.Windows.Forms.TextBox();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.btnMultiple = new System.Windows.Forms.Button();
            this.dgvMarcasSubMarcas = new System.Windows.Forms.DataGridView();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtSubMarca = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblSubMarca = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.ofdReadExcel = new System.Windows.Forms.OpenFileDialog();
            this.pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarcasSubMarcas)).BeginInit();
            this.SuspendLayout();
            // 
            // txtModeloVehicularId
            // 
            this.txtModeloVehicularId.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.txtModeloVehicularId.Location = new System.Drawing.Point(520, 11);
            this.txtModeloVehicularId.Name = "txtModeloVehicularId";
            this.txtModeloVehicularId.Size = new System.Drawing.Size(244, 30);
            this.txtModeloVehicularId.TabIndex = 0;
            this.txtModeloVehicularId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbModeloVehicular_KeyPress);
            // 
            // lblModeloVehicularId
            // 
            this.lblModeloVehicularId.AutoSize = true;
            this.lblModeloVehicularId.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblModeloVehicularId.Location = new System.Drawing.Point(353, 14);
            this.lblModeloVehicularId.Name = "lblModeloVehicularId";
            this.lblModeloVehicularId.Size = new System.Drawing.Size(185, 22);
            this.lblModeloVehicularId.TabIndex = 1;
            this.lblModeloVehicularId.Text = "ModeloVehicularId";
            // 
            // lblTablaMaestraId
            // 
            this.lblTablaMaestraId.AutoSize = true;
            this.lblTablaMaestraId.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblTablaMaestraId.Location = new System.Drawing.Point(376, 44);
            this.lblTablaMaestraId.Name = "lblTablaMaestraId";
            this.lblTablaMaestraId.Size = new System.Drawing.Size(153, 22);
            this.lblTablaMaestraId.TabIndex = 2;
            this.lblTablaMaestraId.Text = "TablaMaestraId";
            // 
            // txtTablaMaestraId
            // 
            this.txtTablaMaestraId.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.txtTablaMaestraId.Location = new System.Drawing.Point(520, 44);
            this.txtTablaMaestraId.Name = "txtTablaMaestraId";
            this.txtTablaMaestraId.Size = new System.Drawing.Size(244, 30);
            this.txtTablaMaestraId.TabIndex = 3;
            this.txtTablaMaestraId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbTablaMaestra_KeyPress);
            // 
            // lblCatalogoVehicularId
            // 
            this.lblCatalogoVehicularId.AutoSize = true;
            this.lblCatalogoVehicularId.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.lblCatalogoVehicularId.Location = new System.Drawing.Point(336, 84);
            this.lblCatalogoVehicularId.Name = "lblCatalogoVehicularId";
            this.lblCatalogoVehicularId.Size = new System.Drawing.Size(204, 22);
            this.lblCatalogoVehicularId.TabIndex = 4;
            this.lblCatalogoVehicularId.Text = "CatalogoVehicularId";
            // 
            // txtCatalogoVehicularId
            // 
            this.txtCatalogoVehicularId.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.txtCatalogoVehicularId.Location = new System.Drawing.Point(520, 77);
            this.txtCatalogoVehicularId.Name = "txtCatalogoVehicularId";
            this.txtCatalogoVehicularId.Size = new System.Drawing.Size(244, 30);
            this.txtCatalogoVehicularId.TabIndex = 5;
            this.txtCatalogoVehicularId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbCatalogoVehicular_KeyPress);
            // 
            // btnInsertar
            // 
            this.btnInsertar.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.btnInsertar.Location = new System.Drawing.Point(613, 113);
            this.btnInsertar.Name = "btnInsertar";
            this.btnInsertar.Size = new System.Drawing.Size(89, 42);
            this.btnInsertar.TabIndex = 6;
            this.btnInsertar.Text = "Insertar";
            this.btnInsertar.UseVisualStyleBackColor = true;
            this.btnInsertar.Click += new System.EventHandler(this.btnInsertar_Click);
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.Color.Transparent;
            this.pnlPrincipal.Controls.Add(this.btnMultiple);
            this.pnlPrincipal.Controls.Add(this.txtCatalogoVehicularId);
            this.pnlPrincipal.Controls.Add(this.dgvMarcasSubMarcas);
            this.pnlPrincipal.Controls.Add(this.txtTablaMaestraId);
            this.pnlPrincipal.Controls.Add(this.txtModeloVehicularId);
            this.pnlPrincipal.Controls.Add(this.lblModeloVehicularId);
            this.pnlPrincipal.Controls.Add(this.lblCatalogoVehicularId);
            this.pnlPrincipal.Controls.Add(this.lblTablaMaestraId);
            this.pnlPrincipal.Controls.Add(this.btnBuscar);
            this.pnlPrincipal.Controls.Add(this.txtSubMarca);
            this.pnlPrincipal.Controls.Add(this.txtMarca);
            this.pnlPrincipal.Controls.Add(this.lblSubMarca);
            this.pnlPrincipal.Controls.Add(this.lblMarca);
            this.pnlPrincipal.Controls.Add(this.btnInsertar);
            this.pnlPrincipal.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlPrincipal.Location = new System.Drawing.Point(11, 10);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(776, 426);
            this.pnlPrincipal.TabIndex = 7;
            // 
            // btnMultiple
            // 
            this.btnMultiple.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.btnMultiple.Location = new System.Drawing.Point(357, 113);
            this.btnMultiple.Name = "btnMultiple";
            this.btnMultiple.Size = new System.Drawing.Size(172, 42);
            this.btnMultiple.TabIndex = 22;
            this.btnMultiple.Text = "Insertar Multiple";
            this.btnMultiple.UseVisualStyleBackColor = true;
            this.btnMultiple.Click += new System.EventHandler(this.btnMultiple_Click);
            // 
            // dgvMarcasSubMarcas
            // 
            this.dgvMarcasSubMarcas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMarcasSubMarcas.Location = new System.Drawing.Point(21, 175);
            this.dgvMarcasSubMarcas.Name = "dgvMarcasSubMarcas";
            this.dgvMarcasSubMarcas.Size = new System.Drawing.Size(743, 248);
            this.dgvMarcasSubMarcas.TabIndex = 21;
            this.dgvMarcasSubMarcas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMarcasSubMarcas_CellClick);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(150, 90);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(128, 42);
            this.btnBuscar.TabIndex = 20;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // txtSubMarca
            // 
            this.txtSubMarca.Location = new System.Drawing.Point(150, 53);
            this.txtSubMarca.Name = "txtSubMarca";
            this.txtSubMarca.Size = new System.Drawing.Size(197, 31);
            this.txtSubMarca.TabIndex = 19;
            this.txtSubMarca.TextChanged += new System.EventHandler(this.txtSubMarca_TextChanged);
            this.txtSubMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSubMarca_KeyPress);
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(150, 14);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(197, 31);
            this.txtMarca.TabIndex = 18;
            this.txtMarca.TextChanged += new System.EventHandler(this.txtMarca_TextChanged);
            this.txtMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMarca_KeyPress);
            // 
            // lblSubMarca
            // 
            this.lblSubMarca.AutoSize = true;
            this.lblSubMarca.Location = new System.Drawing.Point(17, 51);
            this.lblSubMarca.Name = "lblSubMarca";
            this.lblSubMarca.Size = new System.Drawing.Size(105, 22);
            this.lblSubMarca.TabIndex = 17;
            this.lblSubMarca.Text = "SubMarca";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(17, 16);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(71, 22);
            this.lblMarca.TabIndex = 16;
            this.lblMarca.Text = "Marca";
            // 
            // ofdReadExcel
            // 
            this.ofdReadExcel.Filter = "Excel Files (*.xlsx)|*.xlsx|All file (*.*)|*.*";
            // 
            // Correspondencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlPrincipal);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Correspondencia";
            this.Text = "Correspondencia";
            this.Load += new System.EventHandler(this.Correspondencia_Load);
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarcasSubMarcas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtModeloVehicularId;
        private System.Windows.Forms.Label lblModeloVehicularId;
        private System.Windows.Forms.Label lblTablaMaestraId;
        private System.Windows.Forms.TextBox txtTablaMaestraId;
        private System.Windows.Forms.Label lblCatalogoVehicularId;
        private System.Windows.Forms.TextBox txtCatalogoVehicularId;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.DataGridView dgvMarcasSubMarcas;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtSubMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblSubMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Button btnMultiple;
        private System.Windows.Forms.OpenFileDialog ofdReadExcel;
    }
}