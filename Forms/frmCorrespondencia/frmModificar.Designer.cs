namespace CorrespondenciaVehicular.Forms.frmCorrespondencia
{
    partial class frmModificar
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
            this.lblModificar = new System.Windows.Forms.Label();
            this.btnModificarCV = new System.Windows.Forms.Button();
            this.btnModificarTM = new System.Windows.Forms.Button();
            this.lblNewValue = new System.Windows.Forms.Label();
            this.txtNewCVId = new System.Windows.Forms.TextBox();
            this.txtNewTMId = new System.Windows.Forms.TextBox();
            this.txtNewMVId = new System.Windows.Forms.TextBox();
            this.lblOldValue = new System.Windows.Forms.Label();
            this.txtCatalogoVehicularId = new System.Windows.Forms.TextBox();
            this.txtTablaMaestraId = new System.Windows.Forms.TextBox();
            this.txtModeloVehicularId = new System.Windows.Forms.TextBox();
            this.lblTablaMaestraId = new System.Windows.Forms.Label();
            this.lblCatalogoVehicularId = new System.Windows.Forms.Label();
            this.lblModeloVehicularId = new System.Windows.Forms.Label();
            this.btnModificarMV = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtSubMarca = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblSubMarca = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.dgvMarcasSubMarcas = new System.Windows.Forms.DataGridView();
            this.pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarcasSubMarcas)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.SystemColors.Control;
            this.pnlPrincipal.Controls.Add(this.dgvMarcasSubMarcas);
            this.pnlPrincipal.Controls.Add(this.btnBuscar);
            this.pnlPrincipal.Controls.Add(this.lblModificar);
            this.pnlPrincipal.Controls.Add(this.txtSubMarca);
            this.pnlPrincipal.Controls.Add(this.btnModificarCV);
            this.pnlPrincipal.Controls.Add(this.txtMarca);
            this.pnlPrincipal.Controls.Add(this.btnModificarTM);
            this.pnlPrincipal.Controls.Add(this.lblSubMarca);
            this.pnlPrincipal.Controls.Add(this.lblNewValue);
            this.pnlPrincipal.Controls.Add(this.lblMarca);
            this.pnlPrincipal.Controls.Add(this.txtNewCVId);
            this.pnlPrincipal.Controls.Add(this.txtNewTMId);
            this.pnlPrincipal.Controls.Add(this.txtNewMVId);
            this.pnlPrincipal.Controls.Add(this.lblOldValue);
            this.pnlPrincipal.Controls.Add(this.txtCatalogoVehicularId);
            this.pnlPrincipal.Controls.Add(this.txtTablaMaestraId);
            this.pnlPrincipal.Controls.Add(this.txtModeloVehicularId);
            this.pnlPrincipal.Controls.Add(this.lblTablaMaestraId);
            this.pnlPrincipal.Controls.Add(this.lblCatalogoVehicularId);
            this.pnlPrincipal.Controls.Add(this.lblModeloVehicularId);
            this.pnlPrincipal.Controls.Add(this.btnModificarMV);
            this.pnlPrincipal.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlPrincipal.Location = new System.Drawing.Point(1, 0);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(797, 450);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // lblModificar
            // 
            this.lblModificar.AutoSize = true;
            this.lblModificar.Location = new System.Drawing.Point(528, 73);
            this.lblModificar.Name = "lblModificar";
            this.lblModificar.Size = new System.Drawing.Size(95, 22);
            this.lblModificar.TabIndex = 14;
            this.lblModificar.Text = "Modificar";
            // 
            // btnModificarCV
            // 
            this.btnModificarCV.Location = new System.Drawing.Point(543, 217);
            this.btnModificarCV.Name = "btnModificarCV";
            this.btnModificarCV.Size = new System.Drawing.Size(67, 30);
            this.btnModificarCV.TabIndex = 13;
            this.btnModificarCV.Text = "CV";
            this.btnModificarCV.UseVisualStyleBackColor = true;
            this.btnModificarCV.Click += new System.EventHandler(this.btnModificarCV_Click);
            // 
            // btnModificarTM
            // 
            this.btnModificarTM.Location = new System.Drawing.Point(543, 163);
            this.btnModificarTM.Name = "btnModificarTM";
            this.btnModificarTM.Size = new System.Drawing.Size(67, 30);
            this.btnModificarTM.TabIndex = 12;
            this.btnModificarTM.Text = "TM";
            this.btnModificarTM.UseVisualStyleBackColor = true;
            this.btnModificarTM.Click += new System.EventHandler(this.btnModificarTM_Click);
            // 
            // lblNewValue
            // 
            this.lblNewValue.AutoSize = true;
            this.lblNewValue.Location = new System.Drawing.Point(379, 73);
            this.lblNewValue.Name = "lblNewValue";
            this.lblNewValue.Size = new System.Drawing.Size(127, 22);
            this.lblNewValue.TabIndex = 11;
            this.lblNewValue.Text = "Nuevo Valor";
            // 
            // txtNewCVId
            // 
            this.txtNewCVId.Location = new System.Drawing.Point(366, 216);
            this.txtNewCVId.Name = "txtNewCVId";
            this.txtNewCVId.Size = new System.Drawing.Size(140, 31);
            this.txtNewCVId.TabIndex = 10;
            this.txtNewCVId.TextChanged += new System.EventHandler(this.txtNewCVId_TextChanged);
            this.txtNewCVId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNewCVId_KeyPress);
            // 
            // txtNewTMId
            // 
            this.txtNewTMId.Location = new System.Drawing.Point(366, 162);
            this.txtNewTMId.Name = "txtNewTMId";
            this.txtNewTMId.Size = new System.Drawing.Size(140, 31);
            this.txtNewTMId.TabIndex = 9;
            this.txtNewTMId.TextChanged += new System.EventHandler(this.txtNewTMId_TextChanged);
            this.txtNewTMId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNewTMId_KeyPress);
            // 
            // txtNewMVId
            // 
            this.txtNewMVId.Location = new System.Drawing.Point(366, 110);
            this.txtNewMVId.Name = "txtNewMVId";
            this.txtNewMVId.Size = new System.Drawing.Size(140, 31);
            this.txtNewMVId.TabIndex = 8;
            this.txtNewMVId.TextChanged += new System.EventHandler(this.txtNewMVId_TextChanged);
            this.txtNewMVId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNewMVId_KeyPress);
            // 
            // lblOldValue
            // 
            this.lblOldValue.AutoSize = true;
            this.lblOldValue.Location = new System.Drawing.Point(213, 73);
            this.lblOldValue.Name = "lblOldValue";
            this.lblOldValue.Size = new System.Drawing.Size(136, 22);
            this.lblOldValue.TabIndex = 7;
            this.lblOldValue.Text = "Valor antiguo";
            // 
            // txtCatalogoVehicularId
            // 
            this.txtCatalogoVehicularId.Location = new System.Drawing.Point(209, 216);
            this.txtCatalogoVehicularId.Name = "txtCatalogoVehicularId";
            this.txtCatalogoVehicularId.Size = new System.Drawing.Size(140, 31);
            this.txtCatalogoVehicularId.TabIndex = 6;
            this.txtCatalogoVehicularId.TextChanged += new System.EventHandler(this.txtCatalogoVehicularId_TextChanged);
            this.txtCatalogoVehicularId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCatalogoVehicularId_KeyPress);
            // 
            // txtTablaMaestraId
            // 
            this.txtTablaMaestraId.Location = new System.Drawing.Point(209, 162);
            this.txtTablaMaestraId.Name = "txtTablaMaestraId";
            this.txtTablaMaestraId.Size = new System.Drawing.Size(140, 31);
            this.txtTablaMaestraId.TabIndex = 5;
            this.txtTablaMaestraId.TextChanged += new System.EventHandler(this.txtTablaMaestraId_TextChanged);
            this.txtTablaMaestraId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTablaMaestraId_KeyPress);
            // 
            // txtModeloVehicularId
            // 
            this.txtModeloVehicularId.Location = new System.Drawing.Point(209, 110);
            this.txtModeloVehicularId.Name = "txtModeloVehicularId";
            this.txtModeloVehicularId.Size = new System.Drawing.Size(140, 31);
            this.txtModeloVehicularId.TabIndex = 4;
            this.txtModeloVehicularId.TextChanged += new System.EventHandler(this.txtModeloVehicularId_TextChanged);
            this.txtModeloVehicularId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtModeloVehicularId_KeyPress);
            // 
            // lblTablaMaestraId
            // 
            this.lblTablaMaestraId.AutoSize = true;
            this.lblTablaMaestraId.Location = new System.Drawing.Point(0, 162);
            this.lblTablaMaestraId.Name = "lblTablaMaestraId";
            this.lblTablaMaestraId.Size = new System.Drawing.Size(153, 22);
            this.lblTablaMaestraId.TabIndex = 3;
            this.lblTablaMaestraId.Text = "TablaMaestraId";
            // 
            // lblCatalogoVehicularId
            // 
            this.lblCatalogoVehicularId.AutoSize = true;
            this.lblCatalogoVehicularId.Location = new System.Drawing.Point(0, 216);
            this.lblCatalogoVehicularId.Name = "lblCatalogoVehicularId";
            this.lblCatalogoVehicularId.Size = new System.Drawing.Size(204, 22);
            this.lblCatalogoVehicularId.TabIndex = 2;
            this.lblCatalogoVehicularId.Text = "CatalogoVehicularId";
            // 
            // lblModeloVehicularId
            // 
            this.lblModeloVehicularId.AutoSize = true;
            this.lblModeloVehicularId.Location = new System.Drawing.Point(0, 109);
            this.lblModeloVehicularId.Name = "lblModeloVehicularId";
            this.lblModeloVehicularId.Size = new System.Drawing.Size(185, 22);
            this.lblModeloVehicularId.TabIndex = 1;
            this.lblModeloVehicularId.Text = "ModeloVehicularId";
            // 
            // btnModificarMV
            // 
            this.btnModificarMV.Location = new System.Drawing.Point(543, 111);
            this.btnModificarMV.Name = "btnModificarMV";
            this.btnModificarMV.Size = new System.Drawing.Size(67, 30);
            this.btnModificarMV.TabIndex = 0;
            this.btnModificarMV.Text = "MV";
            this.btnModificarMV.UseVisualStyleBackColor = true;
            this.btnModificarMV.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(239, 371);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(128, 42);
            this.btnBuscar.TabIndex = 14;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // txtSubMarca
            // 
            this.txtSubMarca.Location = new System.Drawing.Point(205, 315);
            this.txtSubMarca.Name = "txtSubMarca";
            this.txtSubMarca.Size = new System.Drawing.Size(197, 31);
            this.txtSubMarca.TabIndex = 13;
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(205, 265);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(197, 31);
            this.txtMarca.TabIndex = 12;
            // 
            // lblSubMarca
            // 
            this.lblSubMarca.AutoSize = true;
            this.lblSubMarca.Location = new System.Drawing.Point(94, 324);
            this.lblSubMarca.Name = "lblSubMarca";
            this.lblSubMarca.Size = new System.Drawing.Size(105, 22);
            this.lblSubMarca.TabIndex = 11;
            this.lblSubMarca.Text = "SubMarca";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(106, 274);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(71, 22);
            this.lblMarca.TabIndex = 10;
            this.lblMarca.Text = "Marca";
            // 
            // dgvMarcasSubMarcas
            // 
            this.dgvMarcasSubMarcas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMarcasSubMarcas.Location = new System.Drawing.Point(429, 265);
            this.dgvMarcasSubMarcas.Name = "dgvMarcasSubMarcas";
            this.dgvMarcasSubMarcas.Size = new System.Drawing.Size(333, 132);
            this.dgvMarcasSubMarcas.TabIndex = 15;
            // 
            // frmModificar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlPrincipal);
            this.Name = "frmModificar";
            this.Text = "Modificar";
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarcasSubMarcas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Label lblModeloVehicularId;
        private System.Windows.Forms.Button btnModificarMV;
        private System.Windows.Forms.Label lblTablaMaestraId;
        private System.Windows.Forms.Label lblCatalogoVehicularId;
        private System.Windows.Forms.TextBox txtCatalogoVehicularId;
        private System.Windows.Forms.TextBox txtTablaMaestraId;
        private System.Windows.Forms.TextBox txtModeloVehicularId;
        private System.Windows.Forms.Label lblNewValue;
        private System.Windows.Forms.TextBox txtNewCVId;
        private System.Windows.Forms.TextBox txtNewTMId;
        private System.Windows.Forms.TextBox txtNewMVId;
        private System.Windows.Forms.Label lblOldValue;
        private System.Windows.Forms.Button btnModificarCV;
        private System.Windows.Forms.Button btnModificarTM;
        private System.Windows.Forms.Label lblModificar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtSubMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblSubMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.DataGridView dgvMarcasSubMarcas;
    }
}