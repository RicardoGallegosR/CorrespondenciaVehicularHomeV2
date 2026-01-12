using System;
using System.Drawing;
using System.Windows.Forms;
using CorrespondenciaVehicular.Analisis;
using CorrespondenciaVehicular.Analisis.Correspondencia;
using CorrespondenciaVehicular.Mensajes;

namespace CorrespondenciaVehicular.Forms.frmCorrespondencia {
    public partial class frmDeshabilitarRegistro:Form {

        #region Valores iniciales 
        public int panelX = 0, panelY = 0;
        private Mensajes_ m = new Mensajes_();
        private string strNumeros = "Solo se adminten números";
        private AnalisisModificar AM = new AnalisisModificar();
        private BloqueosDesbloqueos BD = new BloqueosDesbloqueos();
        private AnalisisBuscador AB = new AnalisisBuscador();
        private int dgvClearCell = 0;
        private Color colorAzulMedio = ColorTranslator.FromHtml("#1E90FF");
        private AnalisisDesactivar AD = new AnalisisDesactivar();

        public frmDeshabilitarRegistro() {
            InitializeComponent();
            ResetPanel();
        }
        #endregion

        public Panel GetPanel() {
            #region Get Panel
            ResetPanel();
            return pnlPrincipal;
            #endregion
        }

        private void ResetPanel() {
            #region Ajuste de tamaños
            /**/
            #region Modificacion del panel
            if (panelX == 0 && panelY == 0) {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * Width), (int)Math.Ceiling(.93 * Height));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * Width), (int)Math.Ceiling(.02 * Height));
            } else {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * panelX), (int)Math.Ceiling(.92 * panelY));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * panelX), (int)Math.Ceiling(.015 * panelY));
            }
            #endregion
            float a = .3f, b = 1f, c = b +.08f, d = c+b, e = d+b;
            
            #region Modificacion de los txtbox
            #region Modificacion de los tamaños
            a = .2f;
            b = 1f;
            txtTablaMaestraId.Size = new Size((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            txtModeloVehicularId.Size = txtTablaMaestraId.Size;
            txtMarca.Size = txtTablaMaestraId.Size;
            txtSubMarca.Size = txtTablaMaestraId.Size;
            #endregion

            #region Modificacion de las posiciones
            a = .25f; b = .08f;
            c = .05f;
            d = c + b;
            txtMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            txtSubMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d * pnlPrincipal.Height));

            a = .61f; 
            txtModeloVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            txtTablaMaestraId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d * pnlPrincipal.Height));
            #endregion
            #endregion

            #region Modificacion de los labels
            a = .17f; b = .08f * pnlPrincipal.Height;
            c = txtMarca.Location.Y;
            d = c + b;
            lblMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c));
            lblSubMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d));

            a = .47f;
            lblModeloVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c));
            lblTablaMaestraId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d));
            #endregion

            #region Modificacion de botones
            #region Tamaño
            btnDeshabilitar.Size = new Size((int)Math.Ceiling(.1 * pnlPrincipal.Width), (int)Math.Ceiling(.045 * pnlPrincipal.Height));
            btnBuscar.Size = btnDeshabilitar.Size;
            #endregion
            #region Modificacion de posiciones botones 

            a = txtMarca.Location.X + .25f * txtMarca.Width;
            b = .08f* pnlPrincipal.Height;
            c = txtSubMarca.Location.Y + b;
            btnBuscar.Location = new Point((int)Math.Ceiling(a), (int)Math.Ceiling(c));
            a = txtTablaMaestraId.Location.X + .25f * txtTablaMaestraId.Width;
            c = txtTablaMaestraId.Location.Y + b;
            btnDeshabilitar.Location = new Point((int)Math.Ceiling(a), (int)Math.Ceiling(c));
            #endregion
            #endregion

            #region Modificacion de dgv
            dgvMarcasSubMarcas.ReadOnly = true;
            dgvMarcasSubMarcas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMarcasSubMarcas.ScrollBars = ScrollBars.Both;

            dgvMarcasSubMarcas.Size = new Size((int)Math.Ceiling(.98 * pnlPrincipal.Width), (int)Math.Ceiling(.65 * pnlPrincipal.Height));
            dgvMarcasSubMarcas.Location = new Point((int)Math.Ceiling(.01 * pnlPrincipal.Width), (int)Math.Ceiling(.3 * pnlPrincipal.Height));

            dgvUpdate();
            #endregion
            /**/
            #endregion
        }

        #region DATA_GRID_VIEW MAMALON
        private void dgvMarcasSubMarcas_CellClick(object sender, DataGridViewCellEventArgs e) {
            DataGridViewRow dgvCell = dgvMarcasSubMarcas.Rows[e.RowIndex];
            txtModeloVehicularId.Text = dgvCell.Cells["ModeloVehicularId"].Value.ToString();
            txtTablaMaestraId.Text = dgvCell.Cells["TablaMaestraId"].Value.ToString();
            txtMarca.Text = dgvCell.Cells["Marca"].Value.ToString();
            txtSubMarca.Text = dgvCell.Cells["SubMarca"].Value.ToString();
            dgvMarcasSubMarcas.Rows[e.RowIndex].DefaultCellStyle.BackColor = colorAzulMedio;
            dgvMarcasSubMarcas.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
            if (dgvClearCell != 0 && dgvClearCell != e.RowIndex) {
                dgvMarcasSubMarcas.Rows[dgvClearCell].DefaultCellStyle.BackColor = Color.White;
                dgvMarcasSubMarcas.Rows[dgvClearCell].DefaultCellStyle.ForeColor = Color.Black;
            }
            dgvClearCell = e.RowIndex;
        }

        private void btnBuscar_Click(object sender, EventArgs e) {
            dgvUpdate();
        }

        private void dgvUpdate() {
            #region Update dgv
            dgvClearCell = 0;
            dgvMarcasSubMarcas.DataSource = null;
            dgvMarcasSubMarcas.DataSource = AB.dgvUpdate(txtMarca.Text, txtSubMarca.Text);
            #endregion
        }
        #endregion

        #region txt MAMALON
        private void txtModeloVehicularId_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError(strNumeros);
            }
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = false;
                if (!txtModeloVehicularId.Text.Equals("") & !txtTablaMaestraId.Text.Equals("")) {
                    Desactivar(Convert.ToInt32(txtModeloVehicularId.Text), Convert.ToInt32(txtTablaMaestraId.Text));
                }
            }
        }

        private void txtTablaMaestraId_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError(strNumeros);
            }
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = false;
                if (!txtModeloVehicularId.Text.Equals("") & !txtTablaMaestraId.Text.Equals("")) {
                    Desactivar(Convert.ToInt32(txtModeloVehicularId.Text), Convert.ToInt32(txtTablaMaestraId.Text));
                }
            }
        }
        private void txtMarca_TextChanged(object sender, EventArgs e) {
            txtMarca = AB.validacion(txtMarca);
        }

        private void txtSubMarca_TextChanged(object sender, EventArgs e) {
            txtSubMarca = AB.validacion(txtSubMarca);
        }

        private void txtMarca_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = false;
                dgvUpdate();
            }
        }

        private void txtSubMarca_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = false;
                dgvUpdate();
            }
        }
        #endregion

        #region DESACTIVACION DE REGISTROS 
        private void btnDeshabilitar_Click(object sender, EventArgs e) {
            if (!txtModeloVehicularId.Text.Equals("") & !txtTablaMaestraId.Text.Equals("")) {
                Desactivar(Convert.ToInt32(txtModeloVehicularId.Text), Convert.ToInt32(txtTablaMaestraId.Text));
            } else {
                if (txtModeloVehicularId.Text.Equals("")) {
                    m.MensajeWarning("No se ingreso ModeloV");
                }
            }
        }

        private void Desactivar(int ModeloVehicularId, int TablaMaestraId) {
            AD.Desactivar(ModeloVehicularId, TablaMaestraId);
            clearValues();
            dgvUpdate();
        }
        private void clearValues() {
            txtModeloVehicularId.Text = "";
            txtTablaMaestraId.Text = "";
            txtMarca.Text = "";
            txtSubMarca.Text = "";
        }
        #endregion
    }
}
