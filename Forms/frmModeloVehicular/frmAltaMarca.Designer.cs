namespace CorrespondenciaVehicular.Forms.frmModeloVehicular {
    partial class frmAltaMarca {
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
            this.btnAgregarSubMarca = new System.Windows.Forms.Button();
            this.txtInsertSubMarca = new System.Windows.Forms.TextBox();
            this.cmbSubMarca = new System.Windows.Forms.ComboBox();
            this.txtSubMarca = new System.Windows.Forms.TextBox();
            this.lblSubMarca = new System.Windows.Forms.Label();
            this.lblMarcasUnicas = new System.Windows.Forms.Label();
            this.cmbMarca = new System.Windows.Forms.ComboBox();
            this.btnAgregarMarca = new System.Windows.Forms.Button();
            this.txtInsertMarca = new System.Windows.Forms.TextBox();
            this.lblNew = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.dgvMarcasSubmarcas = new System.Windows.Forms.DataGridView();
            this.pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarcasSubmarcas)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.Color.White;
            this.pnlPrincipal.Controls.Add(this.btnAgregarSubMarca);
            this.pnlPrincipal.Controls.Add(this.txtInsertSubMarca);
            this.pnlPrincipal.Controls.Add(this.cmbSubMarca);
            this.pnlPrincipal.Controls.Add(this.txtSubMarca);
            this.pnlPrincipal.Controls.Add(this.lblSubMarca);
            this.pnlPrincipal.Controls.Add(this.lblMarcasUnicas);
            this.pnlPrincipal.Controls.Add(this.cmbMarca);
            this.pnlPrincipal.Controls.Add(this.btnAgregarMarca);
            this.pnlPrincipal.Controls.Add(this.txtInsertMarca);
            this.pnlPrincipal.Controls.Add(this.lblNew);
            this.pnlPrincipal.Controls.Add(this.lblBuscar);
            this.pnlPrincipal.Controls.Add(this.txtMarca);
            this.pnlPrincipal.Controls.Add(this.lblMarca);
            this.pnlPrincipal.Controls.Add(this.dgvMarcasSubmarcas);
            this.pnlPrincipal.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlPrincipal.Location = new System.Drawing.Point(-3, 0);
            this.pnlPrincipal.Margin = new System.Windows.Forms.Padding(5);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(1472, 760);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // btnAgregarSubMarca
            // 
            this.btnAgregarSubMarca.Location = new System.Drawing.Point(913, 97);
            this.btnAgregarSubMarca.Name = "btnAgregarSubMarca";
            this.btnAgregarSubMarca.Size = new System.Drawing.Size(100, 33);
            this.btnAgregarSubMarca.TabIndex = 13;
            this.btnAgregarSubMarca.Text = "Agregar";
            this.btnAgregarSubMarca.UseVisualStyleBackColor = true;
            this.btnAgregarSubMarca.Click += new System.EventHandler(this.btnAgregarSubMarca_Click);
            // 
            // txtInsertSubMarca
            // 
            this.txtInsertSubMarca.Location = new System.Drawing.Point(676, 99);
            this.txtInsertSubMarca.Name = "txtInsertSubMarca";
            this.txtInsertSubMarca.Size = new System.Drawing.Size(231, 31);
            this.txtInsertSubMarca.TabIndex = 12;
            this.txtInsertSubMarca.TextChanged += new System.EventHandler(this.txtInsertSubMarca_TextChanged);
            this.txtInsertSubMarca.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInsertSubMarca_KeyDown);
            // 
            // cmbSubMarca
            // 
            this.cmbSubMarca.FormattingEnabled = true;
            this.cmbSubMarca.Location = new System.Drawing.Point(447, 97);
            this.cmbSubMarca.Name = "cmbSubMarca";
            this.cmbSubMarca.Size = new System.Drawing.Size(197, 30);
            this.cmbSubMarca.TabIndex = 11;
            this.cmbSubMarca.SelectedIndexChanged += new System.EventHandler(this.cmbSubMarca_SelectedIndexChanged);
            // 
            // txtSubMarca
            // 
            this.txtSubMarca.Location = new System.Drawing.Point(191, 96);
            this.txtSubMarca.Name = "txtSubMarca";
            this.txtSubMarca.Size = new System.Drawing.Size(231, 31);
            this.txtSubMarca.TabIndex = 10;
            this.txtSubMarca.TextChanged += new System.EventHandler(this.txtSubMarca_TextChanged);
            this.txtSubMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSubMarca_KeyPress);
            // 
            // lblSubMarca
            // 
            this.lblSubMarca.AutoSize = true;
            this.lblSubMarca.Location = new System.Drawing.Point(56, 99);
            this.lblSubMarca.Name = "lblSubMarca";
            this.lblSubMarca.Size = new System.Drawing.Size(110, 22);
            this.lblSubMarca.TabIndex = 9;
            this.lblSubMarca.Text = "Sub Marca";
            // 
            // lblMarcasUnicas
            // 
            this.lblMarcasUnicas.AutoSize = true;
            this.lblMarcasUnicas.Location = new System.Drawing.Point(443, 21);
            this.lblMarcasUnicas.Name = "lblMarcasUnicas";
            this.lblMarcasUnicas.Size = new System.Drawing.Size(141, 22);
            this.lblMarcasUnicas.TabIndex = 8;
            this.lblMarcasUnicas.Text = "Valores Unicos";
            // 
            // cmbMarca
            // 
            this.cmbMarca.FormattingEnabled = true;
            this.cmbMarca.Location = new System.Drawing.Point(447, 49);
            this.cmbMarca.Name = "cmbMarca";
            this.cmbMarca.Size = new System.Drawing.Size(197, 30);
            this.cmbMarca.TabIndex = 7;
            this.cmbMarca.SelectedIndexChanged += new System.EventHandler(this.cmbMarca_SelectedIndexChanged);
            // 
            // btnAgregarMarca
            // 
            this.btnAgregarMarca.Location = new System.Drawing.Point(913, 49);
            this.btnAgregarMarca.Name = "btnAgregarMarca";
            this.btnAgregarMarca.Size = new System.Drawing.Size(100, 33);
            this.btnAgregarMarca.TabIndex = 6;
            this.btnAgregarMarca.Text = "Agregar";
            this.btnAgregarMarca.UseVisualStyleBackColor = true;
            this.btnAgregarMarca.Click += new System.EventHandler(this.btnAgregarMarca_Click);
            // 
            // txtInsertMarca
            // 
            this.txtInsertMarca.Location = new System.Drawing.Point(676, 49);
            this.txtInsertMarca.Name = "txtInsertMarca";
            this.txtInsertMarca.Size = new System.Drawing.Size(231, 31);
            this.txtInsertMarca.TabIndex = 5;
            this.txtInsertMarca.TextChanged += new System.EventHandler(this.txtInsertMarca_TextChanged);
            this.txtInsertMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInsertMarca_KeyPress);
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.Location = new System.Drawing.Point(672, 21);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(73, 22);
            this.lblNew.TabIndex = 4;
            this.lblNew.Text = "Nuevo";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(187, 21);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(71, 22);
            this.lblBuscar.TabIndex = 3;
            this.lblBuscar.Text = "Buscar";
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(191, 46);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(231, 31);
            this.txtMarca.TabIndex = 2;
            this.txtMarca.TextChanged += new System.EventHandler(this.txtMarca_TextChanged);
            this.txtMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMarca_KeyPress);
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(95, 49);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(71, 22);
            this.lblMarca.TabIndex = 1;
            this.lblMarca.Text = "Marca";
            // 
            // dgvMarcasSubmarcas
            // 
            this.dgvMarcasSubmarcas.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            this.dgvMarcasSubmarcas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMarcasSubmarcas.Location = new System.Drawing.Point(25, 305);
            this.dgvMarcasSubmarcas.Margin = new System.Windows.Forms.Padding(5);
            this.dgvMarcasSubmarcas.Name = "dgvMarcasSubmarcas";
            this.dgvMarcasSubmarcas.Size = new System.Drawing.Size(1422, 437);
            this.dgvMarcasSubmarcas.TabIndex = 0;
            this.dgvMarcasSubmarcas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMarcasSubmarcas_CellClick);
            // 
            // frmAltaMarca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1436, 762);
            this.Controls.Add(this.pnlPrincipal);
            this.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmAltaMarca";
            this.Text = "Alta De Marcas";
            this.Load += new System.EventHandler(this.frmAltaMarca_Load);
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarcasSubmarcas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.DataGridView dgvMarcasSubmarcas;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Button btnAgregarMarca;
        private System.Windows.Forms.TextBox txtInsertMarca;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.TextBox txtInsertSubMarca;
        private System.Windows.Forms.ComboBox cmbSubMarca;
        private System.Windows.Forms.TextBox txtSubMarca;
        private System.Windows.Forms.Label lblSubMarca;
        private System.Windows.Forms.Label lblMarcasUnicas;
        private System.Windows.Forms.ComboBox cmbMarca;
        private System.Windows.Forms.Button btnAgregarSubMarca;
    }
}