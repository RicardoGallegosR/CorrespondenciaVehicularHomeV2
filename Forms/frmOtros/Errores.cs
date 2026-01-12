using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CorrespondenciaVehicular.Analisis;

namespace CorrespondenciaVehicular.Forms {
    public partial class Errores:Form {
        public DataTable dtErrores = new DataTable();
        public DataTable dtDublicados = new DataTable();
        public DataTable dtREF_00 = new DataTable();



        public string pathFile;
        public string txtErrores, txtDublicados;
        public bool btnActivo;

        private ComparacionTablaMaestraCatalogos CTC = new ComparacionTablaMaestraCatalogos();

        public Errores () {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ControlBox = false;
        }

        private void Errores_Load (object sender, EventArgs e) {            
            lblDBF.Text = txtErrores;
            lblDublicados.Text = txtDublicados;
            if (dtDublicados.Rows.Count != 0 && dtErrores.Rows.Count != 0) {
                ResetForm_DobleError();
            } else if (dtDublicados.Rows.Count == 0 && dtErrores.Rows.Count != 0) {
                ResetForm_DBF();
            } else if (dtDublicados.Rows.Count != 0 && dtErrores.Rows.Count == 0) {
                ResetForm_Dublicados();
            } else {
                ResetForm_DobleError();
            }
        }

        private void btnContinuar_Click(object sender,EventArgs e) {
            /*try {
                CTC.updateREF_00(dtREF_00, pathFile);
            }catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }*/
            Close();
        }

        public void ResetForm_DobleError () {
            #region Configuración Doble Error
            int x, y;
            Rectangle screenBounds = Screen.PrimaryScreen.Bounds;
            x = (int)Math.Ceiling(.7 * screenBounds.Width);
            y = (int)Math.Ceiling(.7 * screenBounds.Height);
            Size = new Size(x,y);
            CenterToScreen();
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * Width), (int)Math.Ceiling(.92 * Height));
            pnlPrincipal.Location = new Point((int)Math.Ceiling(.001 * Width), (int)Math.Ceiling(.0075 * Height));

            pnlPrincipal.Controls.Add(pnlDBF);
            pnlDBF.Size = new Size((int)Math.Ceiling(.98 * pnlPrincipal.Width), (int)Math.Ceiling(.35 * pnlPrincipal.Height));
            pnlDBF.Location = new Point((int)Math.Ceiling(.01 * pnlPrincipal.Width), (int)Math.Ceiling(.05 * pnlPrincipal.Height));

            pnlDBF.Controls.Clear();
            float x_ = pnlDBF.Width/2 - lblDBF.Width/4;
            lblDBF.Location = new Point((int)Math.Ceiling(x_), (int)Math.Ceiling(.01 * pnlDBF.Height));
            lblDBF.Text = txtErrores;
            pnlDBF.Controls.Add(lblDBF);
            dgvDBF.Size = new Size((int)Math.Ceiling(.9 * pnlDBF.Width), (int)Math.Ceiling(.75 * pnlDBF.Height));
            dgvDBF.Location = new Point((int)Math.Ceiling(.05 * pnlDBF.Width), (int)Math.Ceiling(.22 * pnlDBF.Height));
            dgvDBF.DataSource = dtErrores;
            pnlDBF.Controls.Add(dgvDBF);

            pnlDublicados.Controls.Clear();
            pnlDublicados.Size = pnlDBF.Size;
            pnlDublicados.Location = new Point((int)Math.Ceiling(.01 * pnlPrincipal.Width), (int)Math.Ceiling(.45 * pnlPrincipal.Height));
            pnlPrincipal.Controls.Add(pnlDublicados);
            x_ = pnlDBF.Width / 2 - 2*lblDBF.Width/3;
            lblDublicados.Location = new Point((int)Math.Ceiling(x_), (int)Math.Ceiling(.01 * pnlDBF.Height));
            pnlDublicados.Text = txtDublicados;
            pnlDublicados.Controls.Add(lblDublicados);
            dgvDublicados.Size = dgvDBF.Size;
            dgvDublicados.Location = new Point((int)Math.Ceiling(.05 * pnlDublicados.Width), (int)Math.Ceiling(.22 * pnlDublicados.Height));
            dgvDublicados.DataSource = dtDublicados;
            pnlDublicados.Controls.Add(dgvDublicados);

            btnContinuar.Size = new Size((int)Math.Ceiling(.1 * pnlPrincipal.Width), (int)Math.Ceiling(.045 * pnlPrincipal.Height));
            x_ = (pnlPrincipal.Width / 2) - (btnContinuar.Width / 2);
            btnContinuar.Location = new Point((int)Math.Ceiling(x_), (int)Math.Ceiling(.9 * pnlPrincipal.Height));
            btnContinuar.Visible = btnActivo;
            pnlPrincipal.Controls.Add(btnContinuar);
            #endregion
        }

        public void ResetForm_DBF () {
            #region Configuración errores en DBF
            int x, y;
            Rectangle screenBounds = Screen.PrimaryScreen.Bounds;
            x = (int)Math.Ceiling(.7 * screenBounds.Width);
            y = (int)Math.Ceiling(.7 * screenBounds.Height);
            Size = new Size(x, y);
            CenterToScreen();
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * Width), (int)Math.Ceiling(.92 * Height));
            pnlPrincipal.Location = new Point((int)Math.Ceiling(.001 * Width), (int)Math.Ceiling(.0075 * Height));

            pnlPrincipal.Controls.Add(pnlDBF);
            pnlDBF.Size = new Size((int)Math.Ceiling(.98 * pnlPrincipal.Width), (int)Math.Ceiling(.84 * pnlPrincipal.Height));
            pnlDBF.Location = new Point((int)Math.Ceiling(.01 * pnlPrincipal.Width), (int)Math.Ceiling(.05 * pnlPrincipal.Height));

            pnlDBF.Controls.Clear();
            float x_ = pnlDBF.Width / 2 - lblDBF.Width / 4;
            lblDBF.Location = new Point((int)Math.Ceiling(x_), (int)Math.Ceiling(.01 * pnlDBF.Height));
            lblDBF.Text = txtErrores;
            pnlDBF.Controls.Add(lblDBF);
            dgvDBF.Size = new Size((int)Math.Ceiling(.9 * pnlDBF.Width), (int)Math.Ceiling(.9 * pnlDBF.Height));
            dgvDBF.Location = new Point((int)Math.Ceiling(.05 * pnlDBF.Width), (int)Math.Ceiling(.08 * pnlDBF.Height));
            dgvDBF.DataSource = dtErrores;
            pnlDBF.Controls.Add(dgvDBF);

            btnContinuar.Size = new Size((int)Math.Ceiling(.1 * pnlPrincipal.Width), (int)Math.Ceiling(.045 * pnlPrincipal.Height));
            x_ = (pnlPrincipal.Width / 2) - (btnContinuar.Width / 2);
            btnContinuar.Location = new Point((int)Math.Ceiling(x_), (int)Math.Ceiling(.9 * pnlPrincipal.Height));
            pnlPrincipal.Controls.Add(btnContinuar);
            btnContinuar.Visible = btnActivo;
            #endregion
        }

        public void ResetForm_Dublicados() {
            #region Configuración errores dublicados
            int x, y;
            Rectangle screenBounds = Screen.PrimaryScreen.Bounds;
            x = (int)Math.Ceiling(.7 * screenBounds.Width);
            y = (int)Math.Ceiling(.7 * screenBounds.Height);
            Size = new Size(x, y);
            CenterToScreen();
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * Width), (int)Math.Ceiling(.92 * Height));
            pnlPrincipal.Location = new Point((int)Math.Ceiling(.001 * Width), (int)Math.Ceiling(.0075 * Height));

            pnlPrincipal.Controls.Add(pnlDublicados);
            pnlDublicados.Size = new Size((int)Math.Ceiling(.98 * pnlPrincipal.Width), (int)Math.Ceiling(.84 * pnlPrincipal.Height));
            pnlDublicados.Location = new Point((int)Math.Ceiling(.01 * pnlPrincipal.Width), (int)Math.Ceiling(.05 * pnlPrincipal.Height));

            pnlDublicados.Controls.Clear();
            float x_ = pnlDublicados.Width / 2 - lblDublicados.Width / 2;
            lblDublicados.Location = new Point((int)Math.Ceiling(x_), (int)Math.Ceiling(.01 * pnlDublicados.Height));
            lblDublicados.Text = txtDublicados;
            pnlDublicados.Controls.Add(lblDublicados);
            dgvDublicados.Size = new Size((int)Math.Ceiling(.9 * pnlDublicados.Width), (int)Math.Ceiling(.9 * pnlDublicados.Height));
            dgvDublicados.Location = new Point((int)Math.Ceiling(.05 * pnlDublicados.Width), (int)Math.Ceiling(.08 * pnlDublicados.Height));
            dgvDublicados.DataSource = dtDublicados;
            pnlDublicados.Controls.Add(dgvDublicados);

            btnContinuar.Size = new Size((int)Math.Ceiling(.1 * pnlPrincipal.Width), (int)Math.Ceiling(.045 * pnlPrincipal.Height));
            x_ = (pnlPrincipal.Width / 2) - (btnContinuar.Width / 2);
            btnContinuar.Location = new Point((int)Math.Ceiling(x_), (int)Math.Ceiling(.9 * pnlPrincipal.Height));
            pnlPrincipal.Controls.Add(btnContinuar);
            btnContinuar.Visible = btnActivo;
            #endregion
        }
    }
}
