namespace CorrespondenciaVehicular.Forms.frmCorrespondencia
{
    partial class frmFormato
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFormato));
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.lblMensaje2 = new System.Windows.Forms.Label();
            this.btnBuscarFormato = new System.Windows.Forms.Button();
            this.btnCrear = new System.Windows.Forms.Button();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.sfdGuardar = new System.Windows.Forms.SaveFileDialog();
            this.ofdAbir = new System.Windows.Forms.OpenFileDialog();
            this.pnlPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.SystemColors.Control;
            this.pnlPrincipal.Controls.Add(this.lblMensaje2);
            this.pnlPrincipal.Controls.Add(this.btnBuscarFormato);
            this.pnlPrincipal.Controls.Add(this.btnCrear);
            this.pnlPrincipal.Controls.Add(this.lblMensaje);
            this.pnlPrincipal.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlPrincipal.Location = new System.Drawing.Point(13, 13);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(472, 208);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // lblMensaje2
            // 
            this.lblMensaje2.AutoSize = true;
            this.lblMensaje2.Location = new System.Drawing.Point(98, 65);
            this.lblMensaje2.Name = "lblMensaje2";
            this.lblMensaje2.Size = new System.Drawing.Size(269, 44);
            this.lblMensaje2.TabIndex = 3;
            this.lblMensaje2.Text = "¿O desea buscar el archivo \r\n      previamente creado?";
            // 
            // btnBuscarFormato
            // 
            this.btnBuscarFormato.Location = new System.Drawing.Point(247, 129);
            this.btnBuscarFormato.Name = "btnBuscarFormato";
            this.btnBuscarFormato.Size = new System.Drawing.Size(158, 38);
            this.btnBuscarFormato.TabIndex = 2;
            this.btnBuscarFormato.Text = "Buscar";
            this.btnBuscarFormato.UseVisualStyleBackColor = true;
            this.btnBuscarFormato.Click += new System.EventHandler(this.btnBuscarFormato_Click);
            // 
            // btnCrear
            // 
            this.btnCrear.Location = new System.Drawing.Point(56, 129);
            this.btnCrear.Name = "btnCrear";
            this.btnCrear.Size = new System.Drawing.Size(158, 38);
            this.btnCrear.TabIndex = 1;
            this.btnCrear.Text = "Crear";
            this.btnCrear.UseVisualStyleBackColor = true;
            this.btnCrear.Click += new System.EventHandler(this.btnCrear_Click);
            // 
            // lblMensaje
            // 
            this.lblMensaje.AutoSize = true;
            this.lblMensaje.Location = new System.Drawing.Point(74, 26);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(293, 22);
            this.lblMensaje.TabIndex = 0;
            this.lblMensaje.Text = "¿Desea crear el formato Excel?";
            // 
            // ofdAbir
            // 
            this.ofdAbir.FileName = "openFileDialog1";
            // 
            // frmFormato
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(497, 233);
            this.Controls.Add(this.pnlPrincipal);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmFormato";
            this.Text = "Formato Excel";
            this.Load += new System.EventHandler(this.frmFormato_Load);
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Label lblMensaje2;
        private System.Windows.Forms.Button btnBuscarFormato;
        private System.Windows.Forms.Button btnCrear;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.SaveFileDialog sfdGuardar;
        private System.Windows.Forms.OpenFileDialog ofdAbir;
    }
}