using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using CorrespondenciaVehicular.Analisis;
using CorrespondenciaVehicular.Analisis.ModelosVehiculares;
using CorrespondenciaVehicular.Analisis.Correspondencia;
using CorrespondenciaVehicular.Mensajes;

namespace CorrespondenciaVehicular.Forms.frmModeloVehicular {
    public partial class frmCarryOver:Form {
        #region ValoresIniciales
        private string expresionYear = @"^(19|20)\d{2}$";
        private AnalisisCarryOver ACO = new AnalisisCarryOver();
        private Mensajes_ m = new Mensajes_();
        private BloqueosDesbloqueos BD = new BloqueosDesbloqueos();
        public int panelX = 0, panelY = 0, diferencia = 3;
        private bool boolYearInicial, boolYearFinal;
        private int dgvClearCell = 0;
        private Color colorAzulMedio = ColorTranslator.FromHtml("#1E90FF");
        private AnalisisBuscador AB = new AnalisisBuscador();




        public frmCarryOver() {
            InitializeComponent();
        }
        public Panel GetPanel() {
            ResetForm();
            return pnlPrincipal;
        }
        #endregion

        #region actualizar/insertar
        #region Boton COI
        private void btnCOI_Click(object sender, EventArgs e) {
            BuscarDGVCOI(int.Parse(txtMVId.Text), int.Parse(txtInitialYear.Text));
            clear();
        }
        #endregion
        #region Control COI
        private void BuscarDGVCOI(int MVId, int InitialYear) {
            DataGridViewRow filaEncontrada = null;
            foreach (DataGridViewRow fila in dgvMV.Rows) {
                string valorCelda = fila.Cells["ModeloVehicularId"].Value.ToString();
                if (valorCelda.Equals(MVId.ToString())) {
                    filaEncontrada = fila;
                    break;
                }
            }
            if (filaEncontrada != null) {
                int ModeloInicial = int.Parse(filaEncontrada.Cells["ModeloInicial"].Value.ToString());
                int ModeloFinal = int.Parse(filaEncontrada.Cells["ModeloFinal"].Value.ToString());

                if (InitialYear <= ModeloFinal && ModeloInicial != InitialYear) {
                    ACO.updateCOI(MVId, InitialYear);
                } else {
                    m.MensajeError($"Para hacer un carry over inverso asegúrese que el nuevo ModeloInicial sea menor o igual que ModeloFinal así mismo debe ser diferente al viejo valor de ModeloInicial");
                }
            } else {
                m.MensajeError("No se encontro ese ModeloVehicularId");
            }
        }
        #endregion

        #region BotonCO
        private void btnCO_Click(object sender, EventArgs e) {
            BuscarDGVCO(int.Parse(txtMVId.Text), int.Parse(txtFinalYear.Text));
            clear();
        }
        #endregion
        #region Control CO
        private void BuscarDGVCO(int MVId, int FinalYear) {
            DataGridViewRow filaEncontrada = null;
            foreach (DataGridViewRow fila in dgvMV.Rows) {
                string valorCelda = fila.Cells["ModeloVehicularId"].Value.ToString();
                if (valorCelda.Equals(MVId.ToString())) {
                    filaEncontrada = fila;
                    break;
                }
            }
            if (filaEncontrada != null) {
                int ModeloInicial = int.Parse(filaEncontrada.Cells["ModeloInicial"].Value.ToString());
                int ModeloFinal = int.Parse(filaEncontrada.Cells["ModeloFinal"].Value.ToString());

                if (FinalYear >= ModeloInicial && ModeloFinal != FinalYear) {
                    ACO.updateCO(MVId, FinalYear);
                } else {
                    m.MensajeError($"Para hacer un carry over asegúrese que el nuevo ModeloFinal sea mayor o igual que ModeloInicial así mismo debe ser diferente al viejo valor de ModeloFinal");
                }
            } else {
                m.MensajeError("No se encontro ese ModeloVehicularId");
            }
        }
        #endregion

        #region Boton CP
        private void btnCasoParticular_Click(object sender, EventArgs e) {
            BuscarDGVCP(int.Parse(txtMVId.Text), int.Parse(txtInitialYear.Text), int.Parse(txtFinalYear.Text));
            clear();
        }
        #endregion
        #region Control CP
        private void BuscarDGVCP(int txtMVId, int txtInitialYear, int txtFinalYear) {
            DataGridViewRow filaEncontrada = null;
            foreach (DataGridViewRow fila in dgvMV.Rows) {
                string valorCelda = fila.Cells["ModeloVehicularId"].Value.ToString();
                if (valorCelda.Equals(txtMVId.ToString())) {
                    filaEncontrada = fila;
                    break;
                }
            }
            if (filaEncontrada != null) {
                int ModeloInicial = int.Parse(filaEncontrada.Cells["ModeloInicial"].Value.ToString());
                int ModeloFinal = int.Parse(filaEncontrada.Cells["ModeloFinal"].Value.ToString());
                if ((txtInitialYear >= ModeloInicial - diferencia && txtInitialYear <= ModeloInicial + diferencia) ||
                    (txtFinalYear >= ModeloFinal - diferencia && txtFinalYear <= ModeloFinal + diferencia)) {
                    ACO.InsertarCP(txtMVId, txtInitialYear, txtFinalYear);
                } else {
                    m.MensajeError($"Para crear un nuevo caso particular debe de ingresar \nun Modelo que este entre +- {diferencia} el ModeloInicial o el ModeloFinal");
                }
            } else {
                m.MensajeError("No se encontro ese ModeloVehicularId");
            }
        }
        #endregion


        #region Limpiar txt's
        private void clear () {
            txtMVId.Text = "";
            txtFinalYear.Text = "";
            txtInitialYear.Text = "";
        }
        #endregion

        #endregion

        #region Buscador con Marca y SubMarca        
        private void dgvUpdate() {
            #region Update dgv
            dgvClearCell = 0;
            dgvMV.DataSource = null;
            dgvMV.DataSource = ACO.dgvUpdate(txtMarca.Text, txtSubMarca.Text);
            #endregion
        }
        private void btnBuscar_Click(object sender, EventArgs e) {
            dgvUpdate();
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

        #region Validacion de TextBox y Errores
        


        private void txtMVId_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError("Solo se adminten números");
            }
        }

        private void txtInitialYear_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError("Solo se adminten números");
            }
        }
        private void txtFinalYear_KeyPress(object sender, KeyPressEventArgs e) {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) {
                e.Handled = true;
                m.MensajeError("Solo se adminten números");
            }
        }

        #endregion


        #region Bloqueo y desbloqueo de txt y btn
        private void txtMVId_TextChanged(object sender, EventArgs e) {
            if (txtMVId.Text.Equals("")) {
                bloquearMV();
            } else {
                desbloquearMV();
            }
        }

        #region desbloqueo de TextBox y Botones
        private void desbloquearMV() {
            txtInitialYear = BD.desbloqueatTxt(txtInitialYear);
            txtFinalYear = BD.desbloqueatTxt(txtFinalYear);
        }
        
        #endregion

        #region bloqueo de TextBox y Botones
        private void bloquearMV() {
            txtInitialYear = BD.bloqueatTxt(txtInitialYear);
            txtFinalYear = BD.bloqueatTxt(txtFinalYear);
        }
        
        #endregion



        private void txtInitialYear_TextChanged(object sender, EventArgs e) {
            bool esValido = Regex.IsMatch(txtInitialYear.Text, expresionYear);
            if (txtInitialYear.Text.Equals("")) {
                boolYearInicial = false;
            } else if (!txtInitialYear.Text.Equals("") & txtInitialYear.Text.Length == 4) {
                if (esValido) {
                    boolYearInicial = true;
                } else {
                    m.MensajeError("Solo se admiten fechas de 1900-2099");
                }
            } else if (txtInitialYear.Text.Length > 4) {
                txtInitialYear.Text = txtInitialYear.Text.Substring(0, 4);
                m.MensajeError("Solo se admiten fechas de 1900-2099");

            } else if (!txtInitialYear.Text.Equals("") & txtInitialYear.Text.Length < 4) {
                boolYearInicial = false;
            }
            desbloqueoBTN(boolYearInicial, boolYearFinal);
        }


        private void dgvMV_CellClick(object sender, DataGridViewCellEventArgs e) {
            DataGridViewRow dgvCell = dgvMV.Rows[e.RowIndex];
            txtMVId.Text = dgvCell.Cells["ModeloVehicularId"].Value.ToString();
            txtMarca.Text = dgvCell.Cells["Marca"].Value.ToString();
            txtSubMarca.Text = dgvCell.Cells["SubMarca"].Value.ToString();
            dgvMV.Rows[e.RowIndex].DefaultCellStyle.BackColor = colorAzulMedio;
            dgvMV.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
            if (dgvClearCell != 0 && dgvClearCell != e.RowIndex) {
                dgvMV.Rows[dgvClearCell].DefaultCellStyle.BackColor = Color.White;
                dgvMV.Rows[dgvClearCell].DefaultCellStyle.ForeColor = Color.Black;
            }
            dgvClearCell = e.RowIndex;
        }

        private void txtFinalYear_TextChanged(object sender, EventArgs e) {
            bool esValido = Regex.IsMatch(txtFinalYear.Text, expresionYear);
            if (txtFinalYear.Text.Equals("")) {
                boolYearFinal = false;
            } else if (!txtFinalYear.Text.Equals("") & txtFinalYear.Text.Length == 4) {
                if (esValido) {
                    boolYearFinal = true;
                } else {
                    m.MensajeError("Solo se admiten fechas de 1900-2099");
                }
            } else if (txtFinalYear.Text.Length > 4) {
                txtFinalYear.Text = txtFinalYear.Text.Substring(0, 4);
                m.MensajeError("Solo se admiten fechas de 1900-2099");
                boolYearFinal = false;

            } else if (!txtFinalYear.Text.Equals("") & txtFinalYear.Text.Length < 4) {
                boolYearFinal = false;
            }
            desbloqueoBTN(boolYearInicial, boolYearFinal);
        }


        private void desbloqueoBTN (bool boolYearInicial, bool boolYearFinal) {
            if (!boolYearInicial & !boolYearFinal) {
                btnCO = BD.bloquearBtn(btnCO);
                btnCOI = BD.bloquearBtn(btnCOI);
                btnCP = BD.bloquearBtn(btnCP);
            } else if (!boolYearInicial & boolYearFinal) {
                btnCO = BD.desbloquearBtn(btnCO);
                btnCOI = BD.bloquearBtn(btnCOI);
                btnCP = BD.bloquearBtn(btnCP);
            } else if (boolYearInicial & !boolYearFinal) {
                btnCO = BD.bloquearBtn(btnCO);
                btnCOI = BD.desbloquearBtn(btnCOI);
                btnCP = BD.bloquearBtn(btnCP);
            } else {
                btnCO = BD.bloquearBtn(btnCO);
                btnCOI = BD.bloquearBtn(btnCOI);
                if (txtFinalYear.Text.Equals(txtInitialYear.Text)) {
                    btnCP = BD.desbloquearBtn(btnCP);
                } else {
                    btnCP = BD.bloquearBtn(btnCP);
                    m.MensajeError("Las fechas deben de ser iguales");
                }
                
            }
        }
        #endregion
        private void ResetForm() {
            #region Reset
            float a, b, c, d;
            if (panelX == 0 && panelY == 0) {
                pnlPrincipal.Size = new Size(Width, Height);
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * Width), 0);
            } else {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * panelX), (int)Math.Ceiling(.95 * panelY));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * panelX), 0);
            }

            bloquearMV();
            btnCO = BD.bloquearBtn(btnCO);
            btnCOI = BD.bloquearBtn(btnCOI);
            btnCP = BD.bloquearBtn(btnCP);


            dgvMV.ReadOnly = true;
            dgvMV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMV.ScrollBars = ScrollBars.Both; 

            dgvMV.Size = new Size((int)Math.Ceiling(.98 * pnlPrincipal.Width), (int)Math.Ceiling(.65 * pnlPrincipal.Height));
            dgvMV.Location = new Point((int)Math.Ceiling(.01 * pnlPrincipal.Width), (int)Math.Ceiling(.3 * pnlPrincipal.Height));

            dgvUpdate();

            lblMarca.Location = new Point((int)Math.Ceiling(.07 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlPrincipal.Height));
            lblSubMarca.Location = new Point((int)Math.Ceiling(.07 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));

           
            txtMarca.Location = new Point((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlPrincipal.Height));
            txtSubMarca.Location = new Point((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));
            txtMarca.Size = new Size((int)Math.Ceiling(.17 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlPrincipal.Height));
            txtSubMarca.Size = new Size((int)Math.Ceiling(.17 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlPrincipal.Height));

            a = 0.04f;
            b = a;
            c = a;

            

            d = 0.16f;
            txtMarca.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            txtSubMarca.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            btnBuscar.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));

            
            txtMVId.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            txtInitialYear.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            txtFinalYear.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));

            btnCOI.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            btnCO.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            btnCP.Size = new Size((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));

            /*--------------------------------------------------------------------------*/



            a = 0.1f;
            b = 0.16f;
            c = 0.22f;

            d = 0.12f;
            lblMarca.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            lblSubMarca.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));

            d = 0.2f;
            txtMarca.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            txtSubMarca.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            btnBuscar.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));

            d = 0.55f;
            lblMVId.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            lblInitialyear.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            lblFinalYear.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));

            d = 0.63f;
            txtMVId.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            txtInitialYear.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            txtFinalYear.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));

            d = 0.8f;
            btnCOI.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(a * pnlPrincipal.Height));
            btnCO.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            btnCP.Location = new Point((int)Math.Ceiling(d * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            #endregion
        }
    }
}
