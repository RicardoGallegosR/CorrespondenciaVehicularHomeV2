namespace CorrespondenciaVehicular.Forms.frmDBF {
    partial class frmUpdateModeloFinal {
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
            this.pnlF1 = new System.Windows.Forms.Panel();
            this.lblBDD = new System.Windows.Forms.Label();
            this.lblDBF = new System.Windows.Forms.Label();
            this.pnlBDD = new System.Windows.Forms.Panel();
            this.pnlDBF = new System.Windows.Forms.Panel();
            this.btnEjecutar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.pnlF1.SuspendLayout();
            this.pnlBDD.SuspendLayout();
            this.pnlDBF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlF1
            // 
            this.pnlF1.BackColor = System.Drawing.Color.Transparent;
            this.pnlF1.Controls.Add(this.btnEjecutar);
            this.pnlF1.Controls.Add(this.pnlDBF);
            this.pnlF1.Controls.Add(this.pnlBDD);
            this.pnlF1.Controls.Add(this.lblDBF);
            this.pnlF1.Controls.Add(this.lblBDD);
            this.pnlF1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlF1.Location = new System.Drawing.Point(13, 13);
            this.pnlF1.Name = "pnlF1";
            this.pnlF1.Size = new System.Drawing.Size(775, 425);
            this.pnlF1.TabIndex = 0;
            // 
            // lblBDD
            // 
            this.lblBDD.AutoSize = true;
            this.lblBDD.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBDD.Location = new System.Drawing.Point(167, 0);
            this.lblBDD.Name = "lblBDD";
            this.lblBDD.Size = new System.Drawing.Size(526, 24);
            this.lblBDD.TabIndex = 0;
            this.lblBDD.Text = "Se encontraron X registros de Modelos Vehiculares";
            // 
            // lblDBF
            // 
            this.lblDBF.AutoSize = true;
            this.lblDBF.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDBF.Location = new System.Drawing.Point(134, 173);
            this.lblDBF.Name = "lblDBF";
            this.lblDBF.Size = new System.Drawing.Size(627, 24);
            this.lblDBF.TabIndex = 1;
            this.lblDBF.Text = "Se detectaron x registros para actualizar la Tabla Maestras :D";
            // 
            // pnlBDD
            // 
            this.pnlBDD.BackColor = System.Drawing.Color.Transparent;
            this.pnlBDD.Controls.Add(this.dataGridView1);
            this.pnlBDD.Location = new System.Drawing.Point(3, 24);
            this.pnlBDD.Name = "pnlBDD";
            this.pnlBDD.Size = new System.Drawing.Size(769, 146);
            this.pnlBDD.TabIndex = 2;
            // 
            // pnlDBF
            // 
            this.pnlDBF.BackColor = System.Drawing.Color.Transparent;
            this.pnlDBF.Controls.Add(this.dataGridView2);
            this.pnlDBF.Location = new System.Drawing.Point(3, 197);
            this.pnlDBF.Name = "pnlDBF";
            this.pnlDBF.Size = new System.Drawing.Size(769, 181);
            this.pnlDBF.TabIndex = 3;
            // 
            // btnEjecutar
            // 
            this.btnEjecutar.Location = new System.Drawing.Point(550, 381);
            this.btnEjecutar.Name = "btnEjecutar";
            this.btnEjecutar.Size = new System.Drawing.Size(170, 41);
            this.btnEjecutar.TabIndex = 4;
            this.btnEjecutar.Text = "ejecutar";
            this.btnEjecutar.UseVisualStyleBackColor = true;
            this.btnEjecutar.Click += new System.EventHandler(this.btnEjecutar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(762, 139);
            this.dataGridView1.TabIndex = 0;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(3, 3);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(762, 175);
            this.dataGridView2.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "DBF Files|t_maestr*.dbf";
            // 
            // frmUpdateModeloFinal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlF1);
            this.Name = "frmUpdateModeloFinal";
            this.Text = "frmUpdateModeloFinal";
            this.pnlF1.ResumeLayout(false);
            this.pnlF1.PerformLayout();
            this.pnlBDD.ResumeLayout(false);
            this.pnlDBF.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlF1;
        private System.Windows.Forms.Label lblBDD;
        private System.Windows.Forms.Label lblDBF;
        private System.Windows.Forms.Panel pnlBDD;
        private System.Windows.Forms.Panel pnlDBF;
        private System.Windows.Forms.Button btnEjecutar;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}