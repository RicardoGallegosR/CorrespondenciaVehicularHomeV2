using System;
using System.Drawing;
using System.Windows.Forms;
using CorrespondenciaVehicular.Forms.frmModeloVehicular;
using CorrespondenciaVehicular.Forms.frmCorrespondencia;
using CorrespondenciaVehicular.Forms.frmDBF;

namespace CorrespondenciaVehicular.Forms {
    public partial class Home:Form {
        private Image fondo = Properties.Resources.Fondo2;
        public Home () {
            InitializeComponent();
            CenterToScreen();
            StartPosition = FormStartPosition.CenterParent;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ControlBox = false;

            smMVDesabilitarRegistro.Enabled = false;
            smMVModificarRegistro.Enabled = false;
            smMVAltaDeVehiculo.Enabled = false;
            smModeloVehiculares.Enabled = false;
            msTmActualizarArchivo.Enabled = false;

        }

        private void actualizarArchivoToolStripMenuItem_Click (object sender, EventArgs e) {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Location = new Point(0, ms.Height);
            frmUpdateDBF f1 = new frmUpdateDBF();
            f1.panelX = pnlPrincipal.Width;
            f1.panelY = pnlPrincipal.Height;
            pnlPrincipal.Controls.Add(f1.GetPanel());
            
        }

        private void msCorrespondencia_Click(object sender, EventArgs e) {
            //pnlPrincipal.Controls.Clear();
        }

        private void Home_Load(object sender, EventArgs e) {
            #region Configuracion inicial
            WindowState = FormWindowState.Maximized;
            MaximumSize = MinimumSize = new Size(Width, Height);
            ResetPnlPrincipal();
            msCorrespondencia.Enabled = false;
            #endregion
        }

        private void msSalir_Click(object sender, EventArgs e) {
            #region opcion salir
            if (MessageBox.Show("¿Desea Salir?", "Salir", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes) {
                Close();
            }
            #endregion
        }

        private void ResetPnlPrincipal () {
            #region Fondo
            ms.Size = new Size(Width,(int)Math.Ceiling(.04 * Height));
            pnlPrincipal.Size = new Size(Width,(int)Math.Ceiling(.98 * Height));
            pnlPrincipal.Location = new Point(0,ms.Height);
            
            float x, y;
            pbFondo.Image = fondo;
            pnlPrincipal.Controls.Add(pbFondo);
            if (Width < 500 || Height < 500) {
                x = Width / 2;
                y = Height / 2;
                int newWidth = (int)Math.Ceiling(x);
                int newHeight = (int)Math.Ceiling(y);
                Image scaledImage = fondo.GetThumbnailImage(newWidth,newHeight,null,IntPtr.Zero);
                pbFondo.Image = scaledImage;
                pnlPrincipal.Controls.Clear();
                pnlPrincipal.Controls.Add(pbFondo);

                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * Width),(int)Math.Ceiling(.98 * Height));
                pbFondo.Size = new Size((int)Math.Ceiling(.98 * pnlPrincipal.Width),(int)Math.Ceiling(.98 * pnlPrincipal.Height));

                
                x = (2*pnlPrincipal.Width / 3) - (pbFondo.Width / 2);
                y = pnlPrincipal.Height / 2 - 3*pbFondo.Height / 7;
                pbFondo.Location = new Point((int)Math.Ceiling(x),(int)Math.Ceiling(y));

            } else {
                x = Width/2 - pbFondo.Width/2;
                y = Height/3 - pbFondo.Height/2;
                pbFondo.Location = new Point((int)Math.Ceiling(x),(int)Math.Ceiling(y));
            }
            #endregion
        }

        private void msCoInsertar_Click(object sender,EventArgs e) {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Location = new Point(0,ms.Height);
            Correspondencia cor = new Correspondencia();
            cor.panelX = pnlPrincipal.Width;
            cor.panelY = pnlPrincipal.Height;
            pnlPrincipal.Controls.Add(cor.GetPanel());
        }

        private void smMVInsertar_Click(object sender, EventArgs e) {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Location = new Point(0, ms.Height);
            frmInsertModeloVehicular setMV = new frmInsertModeloVehicular();
            setMV.panelX = pnlPrincipal.Width;
            setMV.panelY = pnlPrincipal.Height;/**/
            /*setMV.panelX = 1024;
            setMV.panelY = 768;/**/
            pnlPrincipal.Controls.Add(setMV.GetPanel());
        }

        private void smMVAltaDeMarca_Click(object sender, EventArgs e) {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Location = new Point(0, ms.Height);
            frmAltaMarca setAM = new frmAltaMarca();
            setAM.panelX = pnlPrincipal.Width;
            setAM.panelY = pnlPrincipal.Height;/**/
            /*setAM.panelX = 1024;
            setAM.panelY = 768;/**/
            pnlPrincipal.Controls.Add(setAM.GetPanel());
        }

        private void smMVCarryOver_Click(object sender, EventArgs e) {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Location = new Point(0, ms.Height);
            frmCarryOver setCO = new frmCarryOver();
            setCO.panelX = pnlPrincipal.Width;
            setCO.panelY = pnlPrincipal.Height;/**/
            /*setCO.panelX = 1024;
            setCO.panelY = 768;/**/
            pnlPrincipal.Controls.Add(setCO.GetPanel());
        }

        private void msCorModificar_Click(object sender, EventArgs e) {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Location = new Point(0, ms.Height);
            frmModificar FM = new frmModificar();

            FM.panelX = pnlPrincipal.Width;
            FM.panelY = pnlPrincipal.Height;/**/
            /*FM.panelX = 1024;
            FM.panelY = 768;/**/
            pnlPrincipal.Controls.Add(FM.GetPanel());
        }

        private void msCorDesabilitar_Click(object sender, EventArgs e) {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Location = new Point(0, ms.Height);
            frmDeshabilitarRegistro DR = new frmDeshabilitarRegistro();

            DR.panelX = pnlPrincipal.Width;
            DR.panelY = pnlPrincipal.Height;/**/
            /*DR.panelX = 1024;
            DR.panelY = 768;/**/
            pnlPrincipal.Controls.Add(DR.GetPanel());



        }

        private void smTMUpdMF_Click(object sender, EventArgs e) {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Location = new Point(0, ms.Height);
            frmUpdateModeloFinal f1 = new frmUpdateModeloFinal();
            f1.panelX = pnlPrincipal.Width;
            f1.panelY = pnlPrincipal.Height;

            pnlPrincipal.Controls.Add(f1.GetPanel());
        }

        private void smTMUpdOBD_Click(object sender, EventArgs e) {

        }

        private void crearCSVToolStripMenuItem_Click(object sender, EventArgs e) {
            frmDBF_To_CSV frmDBF_To_CSV = new frmDBF_To_CSV();
            frmDBF_To_CSV.ShowDialog();
        }
    }
}
