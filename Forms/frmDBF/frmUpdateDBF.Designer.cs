namespace CorrespondenciaVehicular {
    partial class frmUpdateDBF {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose (bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent () {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUpdateDBF));
            this.btnEjecutar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.lblDBF = new System.Windows.Forms.Label();
            this.lblTblMaestra = new System.Windows.Forms.Label();
            this.pnlF1 = new System.Windows.Forms.Panel();
            this.pnlDBF = new System.Windows.Forms.Panel();
            this.pnlBDD = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.pnlF1.SuspendLayout();
            this.pnlDBF.SuspendLayout();
            this.pnlBDD.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnEjecutar
            // 
            this.btnEjecutar.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEjecutar.Location = new System.Drawing.Point(399, 424);
            this.btnEjecutar.Name = "btnEjecutar";
            this.btnEjecutar.Size = new System.Drawing.Size(75, 23);
            this.btnEjecutar.TabIndex = 0;
            this.btnEjecutar.Text = "Ejecutar";
            this.btnEjecutar.UseVisualStyleBackColor = true;
            this.btnEjecutar.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView1.Location = new System.Drawing.Point(0, 58);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(488, 110);
            this.dataGridView1.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "DBF Files|t_maestr*.dbf";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView2.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView2.Location = new System.Drawing.Point(7, 26);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(464, 128);
            this.dataGridView2.TabIndex = 2;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // lblDBF
            // 
            this.lblDBF.AutoEllipsis = true;
            this.lblDBF.BackColor = System.Drawing.Color.Transparent;
            this.lblDBF.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDBF.Location = new System.Drawing.Point(7, 16);
            this.lblDBF.Name = "lblDBF";
            this.lblDBF.Size = new System.Drawing.Size(419, 36);
            this.lblDBF.TabIndex = 3;
            this.lblDBF.Text = "DBF se encontraron X una vez y Y dobles ceros ";
            // 
            // lblTblMaestra
            // 
            this.lblTblMaestra.AutoEllipsis = true;
            this.lblTblMaestra.BackColor = System.Drawing.Color.Transparent;
            this.lblTblMaestra.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTblMaestra.Location = new System.Drawing.Point(4, 0);
            this.lblTblMaestra.Name = "lblTblMaestra";
            this.lblTblMaestra.Size = new System.Drawing.Size(447, 50);
            this.lblTblMaestra.TabIndex = 4;
            this.lblTblMaestra.Text = "TblMaestra se encontraron X una vez y Y dobles ceros ";
            // 
            // pnlF1
            // 
            this.pnlF1.BackColor = System.Drawing.Color.Transparent;
            this.pnlF1.Controls.Add(this.btnEjecutar);
            this.pnlF1.Controls.Add(this.pnlDBF);
            this.pnlF1.Controls.Add(this.pnlBDD);
            this.pnlF1.Location = new System.Drawing.Point(0, 2);
            this.pnlF1.Name = "pnlF1";
            this.pnlF1.Size = new System.Drawing.Size(488, 458);
            this.pnlF1.TabIndex = 5;
            // 
            // pnlDBF
            // 
            this.pnlDBF.BackColor = System.Drawing.Color.Transparent;
            this.pnlDBF.Controls.Add(this.dataGridView1);
            this.pnlDBF.Controls.Add(this.lblDBF);
            this.pnlDBF.Location = new System.Drawing.Point(0, 218);
            this.pnlDBF.Name = "pnlDBF";
            this.pnlDBF.Size = new System.Drawing.Size(488, 168);
            this.pnlDBF.TabIndex = 4;
            // 
            // pnlBDD
            // 
            this.pnlBDD.BackColor = System.Drawing.Color.Transparent;
            this.pnlBDD.Controls.Add(this.dataGridView2);
            this.pnlBDD.Controls.Add(this.lblTblMaestra);
            this.pnlBDD.Location = new System.Drawing.Point(3, 3);
            this.pnlBDD.Name = "pnlBDD";
            this.pnlBDD.Size = new System.Drawing.Size(540, 171);
            this.pnlBDD.TabIndex = 3;
            // 
            // frmUpdateDBF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(488, 461);
            this.Controls.Add(this.pnlF1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmUpdateDBF";
            this.Text = "Actualización DBF";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.pnlF1.ResumeLayout(false);
            this.pnlDBF.ResumeLayout(false);
            this.pnlBDD.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEjecutar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Label lblDBF;
        private System.Windows.Forms.Label lblTblMaestra;
        private System.Windows.Forms.Panel pnlF1;
        private System.Windows.Forms.Panel pnlDBF;
        private System.Windows.Forms.Panel pnlBDD;
    }
}

