namespace CorrespondenciaVehicular.Forms.frmModeloVehicular
{
    partial class frmCarryOver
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
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblSubMarca = new System.Windows.Forms.Label();
            this.txtSubMarca = new System.Windows.Forms.TextBox();
            this.txtFinalYear = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.txtInitialYear = new System.Windows.Forms.TextBox();
            this.txtMVId = new System.Windows.Forms.TextBox();
            this.lblFinalYear = new System.Windows.Forms.Label();
            this.btnCO = new System.Windows.Forms.Button();
            this.btnCP = new System.Windows.Forms.Button();
            this.btnCOI = new System.Windows.Forms.Button();
            this.lblMVId = new System.Windows.Forms.Label();
            this.lblInitialyear = new System.Windows.Forms.Label();
            this.dgvMV = new System.Windows.Forms.DataGridView();
            this.pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMV)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.SystemColors.Window;
            this.pnlPrincipal.Controls.Add(this.btnBuscar);
            this.pnlPrincipal.Controls.Add(this.lblMarca);
            this.pnlPrincipal.Controls.Add(this.lblSubMarca);
            this.pnlPrincipal.Controls.Add(this.txtSubMarca);
            this.pnlPrincipal.Controls.Add(this.txtFinalYear);
            this.pnlPrincipal.Controls.Add(this.txtMarca);
            this.pnlPrincipal.Controls.Add(this.txtInitialYear);
            this.pnlPrincipal.Controls.Add(this.txtMVId);
            this.pnlPrincipal.Controls.Add(this.lblFinalYear);
            this.pnlPrincipal.Controls.Add(this.btnCO);
            this.pnlPrincipal.Controls.Add(this.btnCP);
            this.pnlPrincipal.Controls.Add(this.btnCOI);
            this.pnlPrincipal.Controls.Add(this.lblMVId);
            this.pnlPrincipal.Controls.Add(this.lblInitialyear);
            this.pnlPrincipal.Controls.Add(this.dgvMV);
            this.pnlPrincipal.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlPrincipal.Location = new System.Drawing.Point(2, 3);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(804, 442);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(139, 91);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(158, 34);
            this.btnBuscar.TabIndex = 16;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(59, 30);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(71, 22);
            this.lblMarca.TabIndex = 5;
            this.lblMarca.Text = "Marca";
            // 
            // lblSubMarca
            // 
            this.lblSubMarca.AutoSize = true;
            this.lblSubMarca.Location = new System.Drawing.Point(28, 60);
            this.lblSubMarca.Name = "lblSubMarca";
            this.lblSubMarca.Size = new System.Drawing.Size(105, 22);
            this.lblSubMarca.TabIndex = 0;
            this.lblSubMarca.Text = "SubMarca";
            // 
            // txtSubMarca
            // 
            this.txtSubMarca.Location = new System.Drawing.Point(139, 57);
            this.txtSubMarca.Name = "txtSubMarca";
            this.txtSubMarca.Size = new System.Drawing.Size(158, 31);
            this.txtSubMarca.TabIndex = 12;
            this.txtSubMarca.TextChanged += new System.EventHandler(this.txtSubMarca_TextChanged);
            this.txtSubMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSubMarca_KeyPress);
            // 
            // txtFinalYear
            // 
            this.txtFinalYear.Location = new System.Drawing.Point(444, 91);
            this.txtFinalYear.Name = "txtFinalYear";
            this.txtFinalYear.Size = new System.Drawing.Size(165, 31);
            this.txtFinalYear.TabIndex = 15;
            this.txtFinalYear.TextChanged += new System.EventHandler(this.txtFinalYear_TextChanged);
            this.txtFinalYear.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFinalYear_KeyPress);
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(139, 21);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(158, 31);
            this.txtMarca.TabIndex = 11;
            this.txtMarca.TextChanged += new System.EventHandler(this.txtMarca_TextChanged);
            this.txtMarca.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMarca_KeyPress);
            // 
            // txtInitialYear
            // 
            this.txtInitialYear.Location = new System.Drawing.Point(444, 54);
            this.txtInitialYear.Name = "txtInitialYear";
            this.txtInitialYear.Size = new System.Drawing.Size(165, 31);
            this.txtInitialYear.TabIndex = 14;
            this.txtInitialYear.TextChanged += new System.EventHandler(this.txtInitialYear_TextChanged);
            this.txtInitialYear.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInitialYear_KeyPress);
            // 
            // txtMVId
            // 
            this.txtMVId.Location = new System.Drawing.Point(444, 18);
            this.txtMVId.Name = "txtMVId";
            this.txtMVId.Size = new System.Drawing.Size(165, 31);
            this.txtMVId.TabIndex = 13;
            this.txtMVId.TextChanged += new System.EventHandler(this.txtMVId_TextChanged);
            this.txtMVId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMVId_KeyPress);
            // 
            // lblFinalYear
            // 
            this.lblFinalYear.AutoSize = true;
            this.lblFinalYear.Location = new System.Drawing.Point(344, 94);
            this.lblFinalYear.Name = "lblFinalYear";
            this.lblFinalYear.Size = new System.Drawing.Size(94, 22);
            this.lblFinalYear.TabIndex = 10;
            this.lblFinalYear.Text = "Año Final";
            // 
            // btnCO
            // 
            this.btnCO.Location = new System.Drawing.Point(640, 54);
            this.btnCO.Name = "btnCO";
            this.btnCO.Size = new System.Drawing.Size(133, 34);
            this.btnCO.TabIndex = 9;
            this.btnCO.Text = "Carry Over";
            this.btnCO.UseVisualStyleBackColor = true;
            this.btnCO.Click += new System.EventHandler(this.btnCO_Click);
            // 
            // btnCP
            // 
            this.btnCP.Location = new System.Drawing.Point(640, 91);
            this.btnCP.Name = "btnCP";
            this.btnCP.Size = new System.Drawing.Size(133, 34);
            this.btnCP.TabIndex = 8;
            this.btnCP.Text = "Caso Particular";
            this.btnCP.UseVisualStyleBackColor = true;
            this.btnCP.Click += new System.EventHandler(this.btnCasoParticular_Click);
            // 
            // btnCOI
            // 
            this.btnCOI.Location = new System.Drawing.Point(640, 12);
            this.btnCOI.Name = "btnCOI";
            this.btnCOI.Size = new System.Drawing.Size(133, 34);
            this.btnCOI.TabIndex = 7;
            this.btnCOI.Text = "Carry Over Inverso";
            this.btnCOI.UseVisualStyleBackColor = true;
            this.btnCOI.Click += new System.EventHandler(this.btnCOI_Click);
            // 
            // lblMVId
            // 
            this.lblMVId.AutoSize = true;
            this.lblMVId.Location = new System.Drawing.Point(378, 21);
            this.lblMVId.Name = "lblMVId";
            this.lblMVId.Size = new System.Drawing.Size(60, 22);
            this.lblMVId.TabIndex = 6;
            this.lblMVId.Text = "MVId";
            // 
            // lblInitialyear
            // 
            this.lblInitialyear.AutoSize = true;
            this.lblInitialyear.Location = new System.Drawing.Point(333, 60);
            this.lblInitialyear.Name = "lblInitialyear";
            this.lblInitialyear.Size = new System.Drawing.Size(105, 22);
            this.lblInitialyear.TabIndex = 3;
            this.lblInitialyear.Text = "Año Inicial";
            // 
            // dgvMV
            // 
            this.dgvMV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMV.Location = new System.Drawing.Point(10, 131);
            this.dgvMV.Name = "dgvMV";
            this.dgvMV.Size = new System.Drawing.Size(776, 304);
            this.dgvMV.TabIndex = 0;
            this.dgvMV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMV_CellClick);
            // 
            // frmCarryOver
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlPrincipal);
            this.Name = "frmCarryOver";
            this.Text = "Carry Over";
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.TextBox txtInitialYear;
        private System.Windows.Forms.TextBox txtMVId;
        private System.Windows.Forms.TextBox txtSubMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblFinalYear;
        private System.Windows.Forms.Button btnCO;
        private System.Windows.Forms.Button btnCP;
        private System.Windows.Forms.Button btnCOI;
        private System.Windows.Forms.Label lblMVId;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblSubMarca;
        private System.Windows.Forms.Label lblInitialyear;
        private System.Windows.Forms.DataGridView dgvMV;
        private System.Windows.Forms.TextBox txtFinalYear;
        private System.Windows.Forms.Button btnBuscar;
    }
}