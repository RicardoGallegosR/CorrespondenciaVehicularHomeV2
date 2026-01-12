namespace CorrespondenciaVehicular.Forms {
    partial class Errores {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Errores));
            this.dgvDBF = new System.Windows.Forms.DataGridView();
            this.lblDBF = new System.Windows.Forms.Label();
            this.btnContinuar = new System.Windows.Forms.Button();
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.pnlDublicados = new System.Windows.Forms.Panel();
            this.dgvDublicados = new System.Windows.Forms.DataGridView();
            this.lblDublicados = new System.Windows.Forms.Label();
            this.pnlDBF = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDBF)).BeginInit();
            this.pnlPrincipal.SuspendLayout();
            this.pnlDublicados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDublicados)).BeginInit();
            this.pnlDBF.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDBF
            // 
            this.dgvDBF.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDBF.Location = new System.Drawing.Point(28, 42);
            this.dgvDBF.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvDBF.Name = "dgvDBF";
            this.dgvDBF.Size = new System.Drawing.Size(484, 139);
            this.dgvDBF.TabIndex = 0;
            // 
            // lblDBF
            // 
            this.lblDBF.AutoSize = true;
            this.lblDBF.BackColor = System.Drawing.Color.Transparent;
            this.lblDBF.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDBF.Location = new System.Drawing.Point(38, 17);
            this.lblDBF.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDBF.Name = "lblDBF";
            this.lblDBF.Size = new System.Drawing.Size(442, 20);
            this.lblDBF.TabIndex = 1;
            this.lblDBF.Text = "No se encontraron los siguientes datos en el archivo DBF";
            // 
            // btnContinuar
            // 
            this.btnContinuar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContinuar.Location = new System.Drawing.Point(197, 437);
            this.btnContinuar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnContinuar.Name = "btnContinuar";
            this.btnContinuar.Size = new System.Drawing.Size(158, 49);
            this.btnContinuar.TabIndex = 2;
            this.btnContinuar.Text = "Continuar";
            this.btnContinuar.UseVisualStyleBackColor = true;
            this.btnContinuar.Click += new System.EventHandler(this.btnContinuar_Click);
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.Color.Transparent;
            this.pnlPrincipal.Controls.Add(this.pnlDublicados);
            this.pnlPrincipal.Controls.Add(this.pnlDBF);
            this.pnlPrincipal.Controls.Add(this.btnContinuar);
            this.pnlPrincipal.Location = new System.Drawing.Point(18, 18);
            this.pnlPrincipal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(557, 494);
            this.pnlPrincipal.TabIndex = 3;
            // 
            // pnlDublicados
            // 
            this.pnlDublicados.BackColor = System.Drawing.Color.Transparent;
            this.pnlDublicados.Controls.Add(this.dgvDublicados);
            this.pnlDublicados.Controls.Add(this.lblDublicados);
            this.pnlDublicados.Location = new System.Drawing.Point(4, 211);
            this.pnlDublicados.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlDublicados.Name = "pnlDublicados";
            this.pnlDublicados.Size = new System.Drawing.Size(547, 216);
            this.pnlDublicados.TabIndex = 4;
            // 
            // dgvDublicados
            // 
            this.dgvDublicados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDublicados.Location = new System.Drawing.Point(28, 39);
            this.dgvDublicados.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvDublicados.Name = "dgvDublicados";
            this.dgvDublicados.Size = new System.Drawing.Size(486, 165);
            this.dgvDublicados.TabIndex = 1;
            // 
            // lblDublicados
            // 
            this.lblDublicados.AutoSize = true;
            this.lblDublicados.BackColor = System.Drawing.Color.Transparent;
            this.lblDublicados.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDublicados.Location = new System.Drawing.Point(24, 14);
            this.lblDublicados.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDublicados.Name = "lblDublicados";
            this.lblDublicados.Size = new System.Drawing.Size(371, 20);
            this.lblDublicados.TabIndex = 0;
            this.lblDublicados.Text = "Se encontraron los siguientes datos dublicados";
            // 
            // pnlDBF
            // 
            this.pnlDBF.BackColor = System.Drawing.Color.Transparent;
            this.pnlDBF.Controls.Add(this.lblDBF);
            this.pnlDBF.Controls.Add(this.dgvDBF);
            this.pnlDBF.Location = new System.Drawing.Point(4, 5);
            this.pnlDBF.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlDBF.Name = "pnlDBF";
            this.pnlDBF.Size = new System.Drawing.Size(547, 196);
            this.pnlDBF.TabIndex = 3;
            // 
            // Errores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 511);
            this.Controls.Add(this.pnlPrincipal);
            this.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Errores";
            this.Text = "Mensaje";
            this.Load += new System.EventHandler(this.Errores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDBF)).EndInit();
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlDublicados.ResumeLayout(false);
            this.pnlDublicados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDublicados)).EndInit();
            this.pnlDBF.ResumeLayout(false);
            this.pnlDBF.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDBF;
        private System.Windows.Forms.Label lblDublicados;
        private System.Windows.Forms.Label lblDBF;
        private System.Windows.Forms.Button btnContinuar;
        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlDBF;
        private System.Windows.Forms.Panel pnlDublicados;
        private System.Windows.Forms.DataGridView dgvDublicados;
    }
}