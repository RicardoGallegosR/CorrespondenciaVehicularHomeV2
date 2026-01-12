using System;
using System.Drawing;
using System.Windows.Forms;
using CorrespondenciaVehicular.Analisis;

using CorrespondenciaVehicular.Analisis.ModelosVehiculares;

namespace CorrespondenciaVehicular.Forms.frmModeloVehicular {
    public partial class frmAltaMarca:Form  {
        #region Declaracion de Variables iniciales
        public int panelX = 0, panelY = 0;
        private AnalisisModeloVehicular amv = new AnalisisModeloVehicular();
        private cmbGenericos genericos = new cmbGenericos();
        private AnalisisAltaMarcaSubmarca AMS = new AnalisisAltaMarcaSubmarca();
        private int bloqueoCmbSubmarca = 0;
        private int dgvClearCell = 0;
        private Color colorAzulMedio = ColorTranslator.FromHtml("#1E90FF");
        public frmAltaMarca() {
            InitializeComponent();
        }

        private void frmAltaMarca_Load(object sender, EventArgs e) {

        }

        public Panel GetPanel() {
            ResetForm();
            return pnlPrincipal;
        }
        #endregion

        protected void dgvUpdate (string Marca, string SubMarca) {
            dgvMarcasSubmarcas.DataSource = null;
            dgvMarcasSubmarcas.DataSource = AMS.dtSubmarcasMarcas(Marca, SubMarca);
        }
        
        
        
                
        private void txtMarca_TextChanged(object sender, EventArgs e) {
            txtMarca.Text = txtMarca.Text.ToUpper();
            txtMarca.SelectionStart = txtMarca.Text.Length;
        }

        private void txtSubMarca_TextChanged(object sender, EventArgs e) {
            txtSubMarca.Text = txtSubMarca.Text.ToUpper();
            txtSubMarca.SelectionStart = txtSubMarca.Text.Length;
        }
        private void ChangeSubmarca () {
            if (txtSubMarca.Text.Equals("") & txtMarca.Text.Equals("") & bloqueoCmbSubmarca == 0) {
                cmbSubMarca = genericos.cmbBloquear(cmbSubMarca);
                bloqueoCmbSubmarca = 1;
            } else if ((!txtSubMarca.Text.Equals("") | !txtMarca.Text.Equals("")) & bloqueoCmbSubmarca == 1) {
                cmbSubMarca = genericos.cmbDesbloquear(cmbSubMarca);
                cmbSubMarca = genericos.cmbReset(cmbSubMarca, AMS.dtSubmarcasMarcas(txtMarca.Text, txtSubMarca.Text), "SubMarca");
                bloqueoCmbSubmarca = 0;
            } else {
                cmbSubMarca = genericos.cmbReset(cmbSubMarca, AMS.dtSubmarcasMarcas(txtMarca.Text, txtSubMarca.Text), "SubMarca");
            }
        }

        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e) {
            /*if (cmbMarca.Text.Equals(genericos.OtraOpcion())) {
                verNewMarca();
            } else {
                ocultarNewMarca();
            }
            cmbSubMarca = genericos.cmbReset(cmbSubMarca, AMS.dtSubmarcasMarcas(cmbMarca.Text, txtSubMarca.Text), "SubMarca");
            dgvUpdate(cmbMarca.Text,txtSubMarca.Text);
            //*/

            CambiosCmb();
        }

        private void cmbSubMarca_SelectedIndexChanged(object sender, EventArgs e) {
            /* 
            if (cmbSubMarca.Text.Equals(genericos.OtraOpcion()) & !cmbMarca.Text.Equals(genericos.OtraOpcion())) {
                verNewSubMarca();
            } else if (cmbSubMarca.Text.Equals(genericos.OtraOpcion()) & cmbMarca.Text.Equals(genericos.OtraOpcion())) {
                MessageBox.Show("Seleccione alguna marca");
            } else if  (!(cmbSubMarca.Text.Equals(genericos.OtraOpcion()) | cmbSubMarca.Text.Equals(genericos.resetCmb()) | cmbMarca.Text.Equals(genericos.OtraOpcion()) | cmbMarca.Text.Equals(genericos.resetCmb()))) {
                dgvUpdate(txtMarca.Text, cmbSubMarca.Text);
            }
            else {
                ocultarNewSubMarca();
            }
            //*/
            CambiosCmb();
        }
        private void CambiosCmb() {
            if (!cmbMarca.Text.Equals(genericos.OtraOpcion())
                & !cmbMarca.Text.Equals(genericos.resetCmb())
                & !cmbSubMarca.Text.Equals(genericos.OtraOpcion())
                & !cmbSubMarca.Text.Equals(genericos.resetCmb())
                ) {
                dgvUpdate(cmbMarca.Text, cmbSubMarca.Text);
                
            }
            /*else if (!cmbMarca.Text.Equals(genericos.OtraOpcion())
                    & !cmbMarca.Text.Equals(genericos.resetCmb())
                    & !cmbSubMarca.Text.Equals(genericos.OtraOpcion())
                    & cmbSubMarca.Text.Equals(genericos.resetCmb())
                    ){
                dgvUpdate(cmbMarca.Text, txtSubMarca.Text);
            }*/else if (cmbMarca.Text.Equals(genericos.OtraOpcion())) {
                verNewMarca();
            }else if (cmbMarca.Text.Equals(genericos.resetCmb())
                    & cmbSubMarca.Text.Equals(genericos.OtraOpcion())
                ) {
                MessageBox.Show("Seleccione una Marca",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }else if (!cmbMarca.Text.Equals(genericos.OtraOpcion())
                    & !cmbMarca.Text.Equals(genericos.resetCmb())
                    & cmbSubMarca.Text.Equals(genericos.OtraOpcion())
                ) {
                verNewSubMarca();
            }



        }
        private void verNewSubMarca() {
            if (cmbSubMarca.Text.Equals(genericos.OtraOpcion()) & cmbMarca.SelectedIndex != -1) {
                lblNew.Visible = true;
            } else {
                lblNew.Visible = false;
            }
            txtSubMarca.ReadOnly = true;
            txtSubMarca.Enabled = false;
            txtSubMarca.BackColor = Color.FromArgb(204, 204, 204);
            txtSubMarca.ForeColor = Color.FromArgb(51, 51, 51);

            dgvMarcasSubmarcas.DataSource = null;
            txtInsertSubMarca.Visible = true;
            btnAgregarSubMarca.Visible = true;
        }
        private void ocultarNewSubMarca() {
            if (!cmbSubMarca.Text.Equals(genericos.OtraOpcion()) & cmbMarca.SelectedIndex != -1) {
                lblNew.Visible = false;
            } else {
                lblNew.Visible = true;
            }
            txtSubMarca.Enabled = true;
            txtSubMarca.BackColor = Color.White;
            txtSubMarca.ForeColor = Color.Black;
            txtInsertSubMarca.Text = "";
            txtSubMarca.ReadOnly = false;
            txtInsertSubMarca.Visible = false;
            btnAgregarSubMarca.Visible = false;
           
        }


        private void verNewMarca() {
            lblNew.Visible = true;
            txtMarca.ReadOnly = true;
            txtMarca.Enabled = false;
            txtMarca.BackColor = Color.FromArgb(204, 204, 204); 
            txtMarca.ForeColor = Color.FromArgb(51, 51, 51); 
            dgvMarcasSubmarcas.DataSource = null;
            txtInsertMarca.Visible = true;
            btnAgregarMarca.Visible = true;

            txtSubMarca.Visible = false;
            txtSubMarca.Text = "";
            cmbSubMarca.Visible = false;
            lblSubMarca.Visible = false;

            txtInsertSubMarca.Visible = false;
            btnAgregarSubMarca.Visible = false;
        }
        private void ocultarNewMarca() {
            lblNew.Visible = false;
            txtMarca.Enabled = true;
            txtMarca.BackColor = Color.White;
            txtMarca.ForeColor = Color.Black;
            txtInsertMarca.Text = "";
            txtMarca.ReadOnly = false;
            txtInsertMarca.Visible = false;
            btnAgregarMarca.Visible = false;

            txtSubMarca.Visible = true;
            cmbSubMarca.Visible = true;
            lblSubMarca.Visible = true;


        }

        private void btnAgregarMarca_Click(object sender, EventArgs e) {
            insertar(1);
        }
        private void txtInsertMarca_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                insertar(1);
            }
        }

        private void insertar (int Tipo) {
            #region insertar
            int resultado;
            string txt = "";
            if (Tipo == 1) {
                txt = txtInsertMarca.Text;                
            }else if (Tipo == 2) {
                txt = txtInsertSubMarca.Text;
            }
            
            resultado = AMS.Insertar(txt);
            if (resultado == 1) {
                txtInsertMarca.Text = "";
                txtInsertSubMarca.Text = "";
                MessageBox.Show(
                    "No cumple con el formato,\nsolo se admiten caracteres Alfanúmericos\ny los caracteres . - _", 
                    "Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error
                    );
            } else if (resultado == 0) {
                MessageBox.Show($"Se guardo el registro {txt}");
            } else if (resultado == 2){
                MessageBox.Show($"El se activo el registro {txt}");
            }else if (resultado == 3) {
                MessageBox.Show($"El registro {txt} ya existente");
            } else if (resultado == 4) {
                MessageBox.Show($"El registro {txt} no fue encontrado");
            } else {
                MessageBox.Show($"Error inesperado");
            }

            txtInsertMarca.Text = "";
            txtMarca.Text = "";
            cmbMarca = genericos.cmbReset(cmbMarca, amv.dtMarca(txtMarca.Text), "Marca");

            txtInsertSubMarca.Text = "";
            txtSubMarca.Text = "";
            cmbSubMarca = genericos.cmbReset(cmbSubMarca, amv.dtSubmarca(txtSubMarca.Text), "SubMarca");
            dgvUpdate(txtMarca.Text, txtSubMarca.Text);
            #endregion
        }

        private void txtInsertMarca_TextChanged(object sender, EventArgs e) {
            txtInsertMarca.Text = txtInsertMarca.Text.ToUpper();
            txtInsertMarca.SelectionStart = txtInsertMarca.Text.Length;

        }

        private void btnAgregarSubMarca_Click(object sender, EventArgs e) {
            insertar(2);
        }

        

        private void txtInsertSubMarca_KeyDown(object sender, KeyEventArgs e) {
            insertar(2);
        }

        
        private void txtMarca_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                dgvUpdate(txtMarca.Text, txtSubMarca.Text);
                cmbMarca = genericos.cmbReset(cmbMarca, amv.dtMarca(txtMarca.Text), "Marca");
                ChangeSubmarca();
            }
        }

        private void txtSubMarca_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                dgvUpdate(txtMarca.Text, txtSubMarca.Text);
                cmbMarca = genericos.cmbReset(cmbMarca, AMS.dtMarcasSubmarcas(txtMarca.Text, txtSubMarca.Text), "Marca");
                ChangeSubmarca();
            }
        }

        private void txtInsertSubMarca_TextChanged(object sender, EventArgs e) {

        }

        private void dgvMarcasSubmarcas_CellClick(object sender, DataGridViewCellEventArgs e) {
            DataGridViewRow dgvCell = dgvMarcasSubmarcas.Rows[e.RowIndex];
            txtMarca.Text = dgvCell.Cells["Marca"].Value.ToString();
            txtSubMarca.Text = dgvCell.Cells["SubMarca"].Value.ToString();
            dgvMarcasSubmarcas.Rows[e.RowIndex].DefaultCellStyle.BackColor = colorAzulMedio;
            dgvMarcasSubmarcas.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
            if (dgvClearCell != 0 && dgvClearCell != e.RowIndex) {
                dgvMarcasSubmarcas.Rows[dgvClearCell].DefaultCellStyle.BackColor = Color.White;
                dgvMarcasSubmarcas.Rows[dgvClearCell].DefaultCellStyle.ForeColor = Color.Black;
            }
            dgvClearCell = e.RowIndex;
        }

        private void ResetForm() {
            #region Reset
            if (panelX == 0 && panelY == 0) {
                pnlPrincipal.Size = new Size(Width, Height);
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * Width), 0);
            } else {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * panelX), (int)Math.Ceiling(.95 * panelY));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * panelX), 0);
            }
            txtInsertMarca.Visible = false;
            lblNew.Visible = false;
            btnAgregarMarca.Visible = false;
            txtInsertSubMarca.Visible = false;
            btnAgregarSubMarca.Visible = false;

            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarca = genericos.cmbReset(cmbMarca, amv.dtMarca(txtMarca.Text), "Marca");
            cmbSubMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubMarca = genericos.cmbReset(cmbSubMarca, AMS.dtSubmarcasMarcas(txtMarca.Text, txtSubMarca.Text), "SubMarca");

            dgvMarcasSubmarcas.ReadOnly = true;
            dgvMarcasSubmarcas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMarcasSubmarcas.Size = new Size((int)Math.Ceiling(.98 * pnlPrincipal.Width), (int)Math.Ceiling(.5 * pnlPrincipal.Height));
            dgvMarcasSubmarcas.Location = new Point((int)Math.Ceiling(.01 * pnlPrincipal.Width), (int)Math.Ceiling(.45 * pnlPrincipal.Height));
            dgvUpdate(txtMarca.Text,txtSubMarca.Text);

            lblMarca.Location = new Point((int)Math.Ceiling(.07 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlPrincipal.Height));
            lblSubMarca.Location = new Point((int)Math.Ceiling(.07 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));

            lblBuscar.Location = new Point((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.02 * pnlPrincipal.Height));
            txtMarca.Location = new Point((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlPrincipal.Height));
            txtSubMarca.Location = new Point((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));
            txtMarca.Size = new Size((int)Math.Ceiling(.17 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlPrincipal.Height));
            txtSubMarca.Size = new Size((int)Math.Ceiling(.17 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlPrincipal.Height));

            lblMarcasUnicas.Location = new Point((int)Math.Ceiling(.4 * pnlPrincipal.Width), (int)Math.Ceiling(.02 * pnlPrincipal.Height));
            cmbMarca.Location = new Point((int)Math.Ceiling(.4 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlPrincipal.Height));
            cmbMarca.Size = new Size((int)Math.Ceiling(.15 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlPrincipal.Height));
            cmbSubMarca.Location = new Point((int)Math.Ceiling(.4 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));
            cmbSubMarca.Size = new Size((int)Math.Ceiling(.15 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlPrincipal.Height));

            lblNew.Location = new Point((int)Math.Ceiling(.6 * pnlPrincipal.Width), (int)Math.Ceiling(.02 * pnlPrincipal.Height));
            txtInsertMarca.Location = new Point((int)Math.Ceiling(.6 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlPrincipal.Height));
            txtInsertSubMarca.Location = new Point((int)Math.Ceiling(.6 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));
            txtInsertMarca.Size = new Size((int)Math.Ceiling(.17 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlPrincipal.Height));
            txtInsertSubMarca.Size = new Size((int)Math.Ceiling(.17 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlPrincipal.Height));

            btnAgregarMarca.Location = new Point((int)Math.Ceiling(.8 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlPrincipal.Height));
            btnAgregarSubMarca.Location = new Point((int)Math.Ceiling(.8 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));
            #endregion
        }
    }
}
