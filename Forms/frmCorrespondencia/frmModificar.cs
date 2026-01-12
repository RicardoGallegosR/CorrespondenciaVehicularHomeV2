using System;
using System.Drawing;
using System.Windows.Forms;
using CorrespondenciaVehicular.Analisis;
using CorrespondenciaVehicular.Analisis.Correspondencia;
using CorrespondenciaVehicular.Mensajes;

namespace CorrespondenciaVehicular.Forms.frmCorrespondencia { 
    public partial class frmModificar:Form {
        #region Valores Iniciales
        public int panelX = 0, panelY = 0;
        private Mensajes_ m = new Mensajes_();
        private string strNumeros = "Solo se adminten números";
        private AnalisisModificar AM = new AnalisisModificar();
        private BloqueosDesbloqueos BD = new BloqueosDesbloqueos();
        private bool MV = false, TM = false, CV = false;

        public frmModificar() {
            InitializeComponent();
            ResetPanel();
        }
        #endregion

        #region Seccion de modificacion
        private void btnModificar_Click(object sender, EventArgs e) {
            ModificarMV();
        }
        private void ModificarMV () {
            AM.MCModeloVehicular(Convert.ToInt32(txtModeloVehicularId.Text), Convert.ToInt32(txtTablaMaestraId.Text), Convert.ToInt32(txtNewMVId.Text));
            Clear();
        }
        private void btnModificarCV_Click(object sender, EventArgs e) {
            ModificarCV();
        }
        private void ModificarCV () {
            AM.MCCatalogoVehiculaar(Convert.ToInt32(txtModeloVehicularId.Text), Convert.ToInt32(txtTablaMaestraId.Text), Convert.ToInt32(txtCatalogoVehicularId.Text), Convert.ToInt32(txtNewCVId.Text));
            Clear();
        }

        private void btnModificarTM_Click(object sender, EventArgs e) {
            ModificarTM();
        }
        private void ModificarTM() {
            AM.MCTablaMaestra(Convert.ToInt32(txtModeloVehicularId.Text), Convert.ToInt32(txtTablaMaestraId.Text), Convert.ToInt32(txtNewTMId.Text));
            Clear();
        }


        private void Clear () {
            #region txt's clear 
            txtModeloVehicularId.Text = "";
            txtTablaMaestraId.Text = "";
            txtCatalogoVehicularId.Text = "";
            txtNewCVId.Text = "";
            txtNewMVId.Text = "";
            txtNewTMId.Text = "";
            #endregion
        }
        #endregion

        public Panel GetPanel() {
            #region Get Panel
            ResetPanel();
            return pnlPrincipal;
            #endregion
        }
        #region Seccion para admitir solo numeros 
        private void txtModeloVehicularId_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError(strNumeros);
            }
        }

        private void txtTablaMaestraId_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError(strNumeros);
            }
            
        }

        private void txtCatalogoVehicularId_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError(strNumeros);
            }
        }

        private void txtNewMVId_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = false;
                ModificarMV();
            }
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError(strNumeros);
            }
            
        }

        private void txtNewTMId_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError(strNumeros);
            }
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = false;
                ModificarTM();
            }
        }

        private void txtNewCVId_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError(strNumeros);
            }
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = false;
                ModificarCV();
            }
        }
        #endregion

        #region Cambios en txt's
        private void txtModeloVehicularId_TextChanged(object sender, EventArgs e) {
            if (txtModeloVehicularId.Text.Equals("")) {
                MV = false;
            } else {
                MV = true;
            }
            DesbloqueoTxt(MV, TM, CV);
        }

        private void txtTablaMaestraId_TextChanged(object sender, EventArgs e) {
            if (txtTablaMaestraId.Text.Equals("")) {
                TM = false;
            } else {
                TM = true;
            }
            DesbloqueoTxt(MV, TM, CV);
        }
        private void txtCatalogoVehicularId_TextChanged(object sender, EventArgs e) {
            if (txtCatalogoVehicularId.Text.Equals("")) {
                CV = false;
            } else {
                CV = true;
            }
            DesbloqueoTxt(MV, TM, CV);
        }
        private void txtNewMVId_TextChanged(object sender, EventArgs e) {
            if (txtNewMVId.Text.Equals("")) {
                btnModificarMV = BD.bloquearBtn(btnModificarMV);
            } else {
                btnModificarMV = BD.desbloquearBtn(btnModificarMV);
            }






        }

        private void txtNewTMId_TextChanged(object sender, EventArgs e) {
            if (txtNewTMId.Text.Equals("")) {
                btnModificarTM = BD.bloquearBtn(btnModificarTM);
            } else {
                btnModificarTM = BD.desbloquearBtn(btnModificarTM);
            }
        }

        private void txtNewCVId_TextChanged(object sender, EventArgs e) {
            if (txtNewCVId.Text.Equals("")) {
                btnModificarCV = BD.bloquearBtn(btnModificarCV);
            } else {
                btnModificarCV = BD.desbloquearBtn(btnModificarCV);
            }
        }
        #endregion 

        private void DesbloqueoTxt (bool MV, bool TM, bool CV) {
            if (MV & TM) {
                if (CV) {
                    txtNewCVId = BD.desbloqueatTxt(txtNewCVId);
                } else {
                    txtNewCVId = BD.bloqueatTxt(txtNewCVId);
                }
                txtNewMVId = BD.desbloqueatTxt(txtNewMVId);
                txtNewTMId = BD.desbloqueatTxt(txtNewTMId);
            } else {
                txtNewMVId = BD.bloqueatTxt(txtNewMVId);
                txtNewTMId = BD.bloqueatTxt(txtNewTMId);
                txtNewCVId = BD.bloqueatTxt(txtNewCVId);
            }
        }


        private void ResetPanel() {
            #region Ajuste de tamaños
            
            #region Modificacion del panel
            if (panelX == 0 && panelY == 0) {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * Width), (int)Math.Ceiling(.93 * Height));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * Width), (int)Math.Ceiling(.02 * Height));
            } else {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * panelX), (int)Math.Ceiling(.92 * panelY));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * panelX), (int)Math.Ceiling(.015 * panelY));
            }
            #endregion

            #region Modificacion de botones
            btnModificarMV.Size = new Size((int)Math.Ceiling(.1 * pnlPrincipal.Width), (int)Math.Ceiling(.045 * pnlPrincipal.Height));
            btnModificarTM.Size = btnModificarMV.Size;
            btnModificarCV.Size = btnModificarMV.Size;            
            #endregion

            #region Modificacion de los txtbox
            #region Modificacion de los tamaños
            float a = .17f, b = 1f, c,d,e;
            txtTablaMaestraId.Size = new Size((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            txtModeloVehicularId.Size = txtTablaMaestraId.Size;
            txtCatalogoVehicularId.Size = txtTablaMaestraId.Size;
            txtNewCVId.Size = txtTablaMaestraId.Size;
            txtNewMVId.Size = txtTablaMaestraId.Size;
            txtNewTMId.Size = txtTablaMaestraId.Size;
            #endregion

            #region Modificacion de las posiciones
            a = .3f; b = .08f;
            c = .1f + b;
            d = c + b;
            e = d + b;
            txtModeloVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            txtTablaMaestraId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d * pnlPrincipal.Height));
            txtCatalogoVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(e * pnlPrincipal.Height));
            a = .49f;
            c = .1f + b;
            d = c + b;
            e = d + b;
            txtNewMVId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            txtNewTMId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d * pnlPrincipal.Height));
            txtNewCVId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(e * pnlPrincipal.Height));
            #endregion
            #endregion

            #region Modificacion de posiciones botones 
            a = .68f;
            c = .1f + b;
            d = c + b;
            e = d + b;
            btnModificarMV.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            btnModificarTM.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d * pnlPrincipal.Height));
            btnModificarCV.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(e * pnlPrincipal.Height));
            #endregion

            

            #region Modificacion de los labels
            a = .1f; b = .08f;
            c = .11f + b;
            d = c + b;
            e = d + b;
            lblTablaMaestraId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            lblModeloVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d * pnlPrincipal.Height));
            lblCatalogoVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(e * pnlPrincipal.Height));

            a = txtCatalogoVehicularId.Location.X;
            b = txtNewCVId.Location.X;
            c = .13f;
            d = btnModificarCV.Location.X;


            lblOldValue.Location = new Point((int)Math.Ceiling(a), (int)Math.Ceiling(c * pnlPrincipal.Height));
            lblNewValue.Location = new Point((int)Math.Ceiling(b), (int)Math.Ceiling(c * pnlPrincipal.Height));
            lblModificar.Location = new Point((int)Math.Ceiling(d), (int)Math.Ceiling(c * pnlPrincipal.Height));
            #endregion

            #region Bloqueos de Txt y Btn Iniciales
            txtNewMVId = BD.bloqueatTxt(txtNewMVId);
            txtNewTMId = BD.bloqueatTxt(txtNewTMId);
            txtNewCVId = BD.bloqueatTxt(txtNewCVId);

            btnModificarMV = BD.bloquearBtn(btnModificarMV);
            btnModificarTM = BD.bloquearBtn(btnModificarTM);
            btnModificarCV = BD.bloquearBtn(btnModificarCV);
            #endregion
            /**/
            txtNewCVId.Visible = false;
            txtCatalogoVehicularId.Visible = false;
            lblCatalogoVehicularId.Visible = false;
            btnModificarCV.Visible = false;
            /**/
            #endregion
        }

        #region buscador
        private void btnBuscar_Click(object sender, EventArgs e) {

        }
        #endregion
    }
}
