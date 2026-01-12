using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CorrespondenciaVehicular.Forms.frmCorrespondencia {
    public partial class frmFormato:Form {
        #region Variables iniciales
        public string openFile = "", saveFile = "";

        public frmFormato() {
            InitializeComponent();
            reset();
        }
        private void frmFormato_Load(object sender, EventArgs e) {
            reset();
        }
        #endregion

        private void btnCrear_Click(object sender, EventArgs e) {
            #region Save File
            sfdGuardar.Title = "Guardar como ...";
            sfdGuardar.Filter = "Excel Files (*.xlsx)|*.xlsx|All file (*.*)|*.*";
            sfdGuardar.FileName = "";
            if (sfdGuardar.ShowDialog() == DialogResult.OK) {
                saveFile = sfdGuardar.FileName;
                Close();
            }
            #endregion
        }

        private void btnBuscarFormato_Click(object sender, EventArgs e) {
            #region Open File
            ofdAbir.Title = "Seleccionar archivo";
            ofdAbir.Filter = "Excel Files (*.xlsx)|*.xlsx|All file (*.*)|*.*";
            ofdAbir.FileName = "";
            if (ofdAbir.ShowDialog() == DialogResult.OK) {
                openFile = ofdAbir.FileName;
                Close();
            }
            #endregion
        }

        private void reset () {
            #region Change location and size
            #region Modificacion FRM
            CenterToScreen();
            MaximizeBox = false;
            MinimizeBox = false;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            Width = Screen.PrimaryScreen.Bounds.Width / 3;
            Height = Screen.PrimaryScreen.Bounds.Height / 3;
            #endregion

            #region Modificación Panel
            pnlPrincipal.Width = 94 * Width / 100;
            pnlPrincipal.Height = 84 * Height / 100;
            pnlPrincipal.Location = new Point((int)Math.Ceiling(.012 * Width), (int)Math.Ceiling(.018 * Height));
            #endregion

            #region lbl Mamalon
            lblMensaje.Location = new Point(pnlPrincipal.Width/2 - lblMensaje.Width/2, pnlPrincipal.Height/10);
            lblMensaje2.Location = new Point(pnlPrincipal.Width / 2 - lblMensaje2.Width / 2, 3 * pnlPrincipal.Height / 10);
            #endregion

            #region btn
                #region Tamaño
            btnBuscarFormato.Size = new Size((int)Math.Ceiling(.4*pnlPrincipal.Width), (int)Math.Ceiling(.15*pnlPrincipal.Height));
            btnCrear.Size = new Size((int)Math.Ceiling(.4*pnlPrincipal.Width), (int)Math.Ceiling(.15*pnlPrincipal.Height));
                #endregion
                #region Posicion
            btnBuscarFormato.Location = new Point((int)Math.Ceiling(.05 * pnlPrincipal.Width), (int)Math.Ceiling(.65 * pnlPrincipal.Height));
            btnCrear.Location = new Point((int)Math.Ceiling(.55 * pnlPrincipal.Width), (int)Math.Ceiling(.65 * pnlPrincipal.Height));
            #endregion
            #endregion
            #endregion
        }
    }
}
