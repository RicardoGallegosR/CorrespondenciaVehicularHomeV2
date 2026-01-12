using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
/**/
using CorrespondenciaVehicular.Analisis;
using CorrespondenciaVehicular.Analisis.ModelosVehiculares;


namespace CorrespondenciaVehicular.Forms.frmModeloVehicular {
    public partial class frmInsertModeloVehicular:Form {
        public int panelX = 0, panelY = 0;
        private Panel pnlPrincipal = new Panel();
        private cmbGenericos genericos = new cmbGenericos();


        public frmInsertModeloVehicular() {
            InitializeComponent();
        }

       

        private void btnSiguiente_Click(object sender, EventArgs e) {
            pnlMarcaSubMarca.Visible = false;
            pnlModelCarroceriaCombustible.Visible = true;
        }

        private void frmInsertModeloVehicular_Load(object sender, EventArgs e) {
            ResetForm();
            Controls.Add(pnlPrincipal);
            resetCMB();
            
        }

        private void btnAtras_Click(object sender, EventArgs e) {
            pnlModelCarroceriaCombustible.Visible = false;
            pnlMarcaSubMarca.Visible = true;
        }

        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e) {
            #region Configuracion SubMarca desde Marca
            AnalisisModeloVehicular amv = new AnalisisModeloVehicular();
            cmbSubMarca.Items.Clear();
            cmbSubMarca.Items.Insert(0, genericos.resetCmb());
            cmbSubMarca.SelectedIndex = 0;
            if (cmbMarca.Text.Equals(genericos.OtraOpcion())) {
                txtGetMarca.Visible = true;
                txtGetSubMarca.Visible = true;
                txtMarca.ReadOnly = true;
                txtSubmarca.ReadOnly = true;
                lblNewMarcaSubMarca.Visible = true;
                dgvResultados.DataSource = null;
            } else {
                txtGetMarca.Visible = false;
                txtGetSubMarca.Visible = false;
                txtMarca.ReadOnly = false;
                txtSubmarca.ReadOnly = false;
                lblNewMarcaSubMarca.Visible = false;

                foreach (DataRow row in amv.dtSubmarca(cmbMarca.SelectedItem.ToString()).Rows) {
                    cmbSubMarca.Items.Add(row["Submarca"].ToString());
                }
                cmbSubMarca.Items.Add(genericos.OtraOpcion());
            }
            #endregion
        }

        private void cmbSubMarca_SelectedIndexChanged(object sender, EventArgs e) {
            #region Configuracion SubMarca desde SubMarca
            if (cmbSubMarca.Text.Equals(genericos.OtraOpcion()) | cmbSubMarca.Text.Equals("NO_APLICA")) {
                txtGetMarca.Visible = true;
                txtGetMarca.Text = cmbMarca.Text;
                txtGetMarca.ReadOnly = true;
                txtGetSubMarca.Visible = true;
                //txtMarca.ReadOnly = true;
                txtSubmarca.ReadOnly = true;
                //dgvResultados.DataSource = null;
                lblNewMarcaSubMarca.Visible = true;
            } else {
                txtGetMarca.Visible = false;
                txtGetMarca.Text = "";
                txtGetMarca.ReadOnly = false;
                txtGetSubMarca.Visible = false;
                //txtMarca.ReadOnly = true;
                txtSubmarca.ReadOnly = false;
                //dgvResultados.DataSource = null;
                lblNewMarcaSubMarca.Visible = false;
                #endregion
                #region Cambio en subMarca y diesel
                AnalisisModeloVehicular amv = new AnalisisModeloVehicular();
                cmbMotorDiesel.Items.Clear();

                cmbMotorDiesel.Items.Insert(0, genericos.resetCmb());
                cmbMotorDiesel.SelectedIndex = 0;



                foreach (DataRow row in amv.dtMotorDiesel(cmbMarca.SelectedItem.ToString(), cmbSubMarca.SelectedItem.ToString()).Rows) {
                    cmbMotorDiesel.Items.Add(row["MotorDiesel"].ToString());
                }
                cmbMotorDiesel.Items.Add(genericos.OtraOpcion());
                #endregion
                #region update dgv en panel Marca SubMarca
                dgvResultados.DataSource = null;

                if (cmbSubMarca.Text.Equals(genericos.resetCmb()) | cmbSubMarca.Text.Equals(genericos.OtraOpcion())) {
                    if (cmbMarca.Text.Equals(genericos.resetCmb()) | cmbMarca.Text.Equals(genericos.OtraOpcion())) {
                        dgvResultados.DataSource = amv.dtFMV("", "");
                    } else {
                        dgvResultados.DataSource = amv.dtFMV(cmbMarca.Text, "");
                    }
                } else {
                    dgvResultados.DataSource = amv.dtFMV(cmbMarca.Text, cmbSubMarca.Text);
                }

                #endregion
            }

        }


        private void resetCMB () {
            #region Configuracion ComboBox
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMotorDiesel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCarroceria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCombustible.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTraccion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConvertidor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTOBD.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCV.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPV.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCPB.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExcento.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbMarca.Items.Insert(0, genericos.resetCmb());
            cmbMarca.SelectedIndex = 0;
            cmbMotorDiesel.Items.Insert(0, genericos.resetCmb());
            cmbMotorDiesel.SelectedIndex = 0;
            cmbCarroceria.Items.Insert(0, genericos.resetCmb());
            cmbCarroceria.SelectedIndex = 0;
            cmbCombustible.Items.Insert(0, genericos.resetCmb());
            cmbCombustible.SelectedIndex = 0;
            cmbTraccion.Items.Insert(0, genericos.resetCmb());
            cmbTraccion.SelectedIndex = 0;
            cmbConvertidor.Items.Insert(0, genericos.resetCmb());
            cmbConvertidor.SelectedIndex = 0;
            cmbTOBD.Items.Insert(0, genericos.resetCmb());
            cmbTOBD.SelectedIndex = 0;
            cmbCV.Items.Insert(0, genericos.resetCmb());
            cmbCV.SelectedIndex = 0;
            cmbPV.Items.Insert(0, genericos.resetCmb());
            cmbPV.SelectedIndex = 0;
            cmbCPB.Items.Insert(0, genericos.resetCmb());
            cmbCPB.SelectedIndex = 0;
            cmbExcento.Items.Insert(0, genericos.resetCmb());
            cmbExcento.SelectedIndex = 0;
            #endregion
        }

        private void cmbTOBD_SelectedIndexChanged(object sender, EventArgs e) {
            AnalisisModeloVehicular amv = new AnalisisModeloVehicular();
            cmbOBD.Items.Clear();
            cmbOBD.Items.Insert(0, genericos.resetCmb());
            cmbOBD.SelectedIndex = 0;
            foreach (DataRow row in amv.dtProtocoloObd(cmbTOBD.SelectedItem.ToString()).Rows) {
                cmbOBD.Items.Add(row["ProtocoloObd"].ToString());
            }
            cmbOBD.Items.Add(genericos.OtraOpcion());
        }
        private void ResetForm() {
            resetCMB();
            #region Insertar Valores a ComboBox
            AnalisisModeloVehicular amv = new AnalisisModeloVehicular();
            foreach (DataRow row in amv.dtMarca(txtMarca.Text).Rows) {
                cmbMarca.Items.Add(row["Marca"].ToString());
            }
            cmbMarca.Items.Add(genericos.OtraOpcion());

            foreach (DataRow row in amv.dtConvertidores().Rows) {
                cmbConvertidor.Items.Add(row["TipoConvertidor"].ToString());
            }
            foreach (DataRow row in amv.dtTipoObd().Rows) {
                cmbTOBD.Items.Add(row["TipoObd"].ToString());
            }
            foreach (DataRow row in amv.dtCarroceria().Rows) {
                cmbCarroceria.Items.Add(row["Carroceria"].ToString());
            }

            foreach (DataRow row in amv.dtCategoriaVehiculo().Rows) {
                cmbCV.Items.Add(row["CategoriaVehiculo"].ToString());
            }

            foreach (DataRow row in amv.dtCertificadosPlantaVehiculos().Rows) {
                cmbCPB.Items.Add(row["ProtocoloCertificacionId"].ToString());
            }

            foreach (DataRow row in amv.dtCombustibles().Rows) {
                cmbCombustible.Items.Add(row["Combustible"].ToString());
            }

            foreach (DataRow row in amv.dtExentos().Rows) {
                cmbExcento.Items.Add(row["TipoExento"].ToString());
            }

            foreach (DataRow row in amv.dtTraccion().Rows) {
                cmbTraccion.Items.Add(row["TipoTraccion"].ToString());
            }

            foreach (DataRow row in amv.dtProtocoloVerificacion().Rows) {
                cmbPV.Items.Add(row["ProtocoloVerificacion"].ToString());
            }
            #endregion
            if (panelX == 0 && panelY == 0) {
                pnlPrincipal.Size = new Size(Width, Height);
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * Width), 0);
            } else {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * panelX), (int)Math.Ceiling(.95 * panelY));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * panelX), 0);
            }
            pnlPrincipal.BackColor = Color.Yellow;

            #region Configuracion Panel Marca SubMarca con dgv
            pnlMarcaSubMarca.Size = new Size((int)Math.Ceiling(.99 * pnlPrincipal.Width), (int)Math.Ceiling(0.98 * pnlPrincipal.Height));
            pnlMarcaSubMarca.Location = new Point((int)Math.Ceiling(.004 * pnlPrincipal.Width), 0);
            pnlMarcaSubMarca.Visible = false;
            pnlPrincipal.Controls.Add(pnlMarcaSubMarca);

            lblMarca.Location = new Point((int)Math.Ceiling(.07 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlMarcaSubMarca.Height));
            lblSubmarca.Location = new Point((int)Math.Ceiling(.07 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlMarcaSubMarca.Height));

            lblBuscar.Location = new Point((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.02 * pnlMarcaSubMarca.Height));
            txtMarca.Location = new Point((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlMarcaSubMarca.Height));
            txtSubmarca.Location = new Point((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlMarcaSubMarca.Height));
            txtMarca.Size = new Size((int)Math.Ceiling(.17 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlMarcaSubMarca.Height));
            txtSubmarca.Size = new Size((int)Math.Ceiling(.17 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlMarcaSubMarca.Height));


            cmbMarca.Location = new Point((int)Math.Ceiling(.4 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlMarcaSubMarca.Height));
            cmbMarca.Size = new Size((int)Math.Ceiling(.15 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlMarcaSubMarca.Height));
            cmbSubMarca.Location = new Point((int)Math.Ceiling(.4 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlMarcaSubMarca.Height));
            cmbSubMarca.Size = new Size((int)Math.Ceiling(.15 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlMarcaSubMarca.Height));

            btnBuscarMarca.Location = new Point((int)Math.Ceiling(.57 * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlMarcaSubMarca.Height));
            btnBuscarSubMarca.Location = new Point((int)Math.Ceiling(.57 * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlMarcaSubMarca.Height));

            float a = 0.68f, b;
            lblNewMarcaSubMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.02 * pnlMarcaSubMarca.Height));
            txtGetMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.06 * pnlMarcaSubMarca.Height));
            txtGetSubMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlMarcaSubMarca.Height));
            txtGetMarca.Size = new Size((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlMarcaSubMarca.Height));
            txtGetSubMarca.Size = new Size((int)Math.Ceiling(.2 * pnlPrincipal.Width), (int)Math.Ceiling(.001 * pnlMarcaSubMarca.Height));

            /*txtGetMarca.Visible = true;
            txtGetSubMarca.Visible = true;
            lblNewMarcaSubMarca.Visible = true;/**/

            txtGetMarca.Visible = false;
            txtGetSubMarca.Visible = false;
            lblNewMarcaSubMarca.Visible = false;/**/

            dgvResultados.Size = new Size((int)Math.Ceiling(.99 * pnlMarcaSubMarca.Width), (int)Math.Ceiling(.55 * pnlMarcaSubMarca.Height));
            dgvResultados.Location = new Point((int)Math.Ceiling(.004 * pnlPrincipal.Width), (int)Math.Ceiling(.3 * pnlMarcaSubMarca.Height));
            btnSiguienteMarca.Location = new Point((int)Math.Ceiling(.85 * pnlPrincipal.Width), (int)Math.Ceiling(.9 * pnlMarcaSubMarca.Height));
            #endregion

            //pnlModelCarroceriaCombustible.Controls.Clear();
            pnlModelCarroceriaCombustible.BackColor = Color.Pink;
            pnlModelCarroceriaCombustible.Size = new Size((int)Math.Ceiling(.99 * pnlPrincipal.Width), (int)Math.Ceiling(0.98 * pnlPrincipal.Height));
            pnlModelCarroceriaCombustible.Location = new Point((int)Math.Ceiling(.004 * pnlPrincipal.Width), 0);
            pnlModelCarroceriaCombustible.Visible = true;
            pnlPrincipal.Controls.Add(pnlModelCarroceriaCombustible);

            a = .03f;
            b = .25f;
            lblCarroceria.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.05 * pnlPrincipal.Height));
            lblCombustible.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));
            lblTraccion.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.19 * pnlPrincipal.Height));
            lblConvertidor.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.26 * pnlPrincipal.Height));
            lblTipoObd.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.33 * pnlPrincipal.Height));
            lblObd.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.4 * pnlPrincipal.Height));
            lblMD.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.47 * pnlPrincipal.Height));
            lblVehiculo.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.54 * pnlPrincipal.Height));
            lblProtocolo.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.61 * pnlPrincipal.Height));
            lblCPV.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.68 * pnlPrincipal.Height));
            lblExcento.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(.77 * pnlPrincipal.Height));

            cmbCarroceria.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.05 * pnlPrincipal.Height));
            cmbCombustible.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.12 * pnlPrincipal.Height));
            cmbTraccion.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.19 * pnlPrincipal.Height));
            cmbConvertidor.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.26 * pnlPrincipal.Height));
            cmbTOBD.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.33 * pnlPrincipal.Height));
            cmbOBD.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.4 * pnlPrincipal.Height));
            cmbMotorDiesel.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.47 * pnlPrincipal.Height));
            cmbCV.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.54 * pnlPrincipal.Height));
            cmbPV.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.61 * pnlPrincipal.Height));
            cmbCPB.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.68 * pnlPrincipal.Height));
            cmbExcento.Location = new Point((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(.77 * pnlPrincipal.Height));

            b = .21f;
            float c = .001f;
            cmbCarroceria.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbCombustible.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbTraccion.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbConvertidor.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbTOBD.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbOBD.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbMotorDiesel.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbCV.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbPV.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbCPB.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            cmbExcento.Size = new Size((int)Math.Ceiling(b * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));


            btnAtrasMarcaSubMarca.Location = new Point((int)Math.Ceiling(.05 * pnlPrincipal.Width), (int)Math.Ceiling(.9 * pnlMarcaSubMarca.Height));
            btnSiguienteTxts.Location = new Point((int)Math.Ceiling(.85 * pnlPrincipal.Width), (int)Math.Ceiling(.9 * pnlMarcaSubMarca.Height));

            //pnlModelCarroceriaCombustible.Controls.Add(btnAtrasMarcaSubMarca);
            //pnlModelCarroceriaCombustible.Controls.Add(btnSiguienteTxts);
        }

        private void btnBuscar_Click(object sender, EventArgs e) {
            BuscarMarcar();
        }

        private void BuscarMarcar() {
            cmbMarca.Items.Clear();
            cmbMarca.Items.Insert(0, genericos.resetCmb());
            cmbMarca.SelectedIndex = 0;
            AnalisisModeloVehicular amv = new AnalisisModeloVehicular();
            foreach (DataRow row in amv.dtMarca(txtMarca.Text).Rows) {
                cmbMarca.Items.Add(row["Marca"].ToString());
            }
            cmbMarca.Items.Add(genericos.OtraOpcion());
        }

        private void BuscarSubMarca () {
            AnalisisModeloVehicular amv = new AnalisisModeloVehicular();
            cmbSubMarca.Items.Clear();
            cmbSubMarca.Items.Insert(0, genericos.resetCmb());
            cmbSubMarca.SelectedIndex = 0;
            foreach (DataRow row in amv.dtSubmarca(txtMarca.Text).Rows) {
                cmbSubMarca.Items.Add(row["Submarca"].ToString());
            }
            cmbSubMarca.Items.Add(genericos.OtraOpcion());
        }

        private void txtMarca_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                BuscarMarcar();
            }
        }

        private void txtSubmarca_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                BuscarSubMarca();
            }
        }

        private void btnBuscarSubMarca_Click(object sender, EventArgs e) {
            BuscarSubMarca();
        }

        private void pnlMarcaSubMarca_Paint(object sender, PaintEventArgs e) {

        }



        public Panel GetPanel() {
            ResetForm();
            return pnlPrincipal;
        }
    }
}
