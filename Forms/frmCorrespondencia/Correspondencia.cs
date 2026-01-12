using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;


using CorrespondenciaVehicular.Analisis;
using CorrespondenciaVehicular.Analisis.Correspondencia;
using CorrespondenciaVehicular.BDD;
using CorrespondenciaVehicular.Excel;
using CorrespondenciaVehicular.Forms.frmCorrespondencia;
using CorrespondenciaVehicular.Mensajes;

namespace CorrespondenciaVehicular.Forms {
    public partial class Correspondencia:Form {
        #region Valores iniciales  
        private AnalisisInsertar AI = new AnalisisInsertar();
        public int panelX = 0, panelY = 0 ;
        private Consulta bdd = new Consulta();
        private AnalisisInsertar AInsertar = new AnalisisInsertar();
        private int dgvClearCell = 0;
        private string strNumeros = "Solo se adminten números";
        private AnalisisModificar AM = new AnalisisModificar();
        private BloqueosDesbloqueos BD = new BloqueosDesbloqueos();
        private AnalisisBuscador AB = new AnalisisBuscador();
        private Color colorAzulMedio = ColorTranslator.FromHtml("#1E90FF");
        private Mensajes_ m = new Mensajes_();
        private Read RE = new Read();

        public Correspondencia() {
            InitializeComponent();
            CenterToScreen();
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;
            ControlBox = false;
            AutoScaleMode = AutoScaleMode.None;
        }
        private void Correspondencia_Load(object sender, EventArgs e) {
            ResetPanel();
        }
        #endregion

        private void ResetPanel () {
            #region Ajuste de tamaños
            #region Panel
            if (panelX == 0 && panelY == 0) {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * Width), (int)Math.Ceiling(.93 * Height));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * Width), (int)Math.Ceiling(.015 * Height));
            } else {
                pnlPrincipal.Size = new Size((int)Math.Ceiling(.98 * panelX), (int)Math.Ceiling(.93 * panelY));
                pnlPrincipal.Location = new Point((int)Math.Ceiling(.004 * panelX), (int)Math.Ceiling(.015 * panelY));
            }
            #endregion

            float a = .3f, b = 1f, c = b + .08f, d = c + b, e = d + b, f = e + b;
            bool DesactivarCatalogo = false;
            txtCatalogoVehicularId.Visible = DesactivarCatalogo;
            lblCatalogoVehicularId.Visible = DesactivarCatalogo;

            #region Modificacion de los txtbox
            #region Modificacion de los tamaños
            a = .18f;
            b = .04f;
            if (!DesactivarCatalogo) {
                b = .04f;

            } else {
                b = .08f;
            }
            txtTablaMaestraId.Size = new Size((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            txtModeloVehicularId.Size = txtTablaMaestraId.Size;
            txtCatalogoVehicularId.Size = txtTablaMaestraId.Size;
            a = .2f;
            b = .04f;
            txtMarca.Size = new Size((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height)); ;
            txtSubMarca.Size = txtMarca.Size;
            #endregion

            #region Modificacion de las posiciones
            a = .18f; b = .06f;
            c = .03f;
            d = c + b;
            e = d + b;
            txtMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            txtSubMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d * pnlPrincipal.Height));
            txtCatalogoVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(e * pnlPrincipal.Height));

            a = .63f;
            txtModeloVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c * pnlPrincipal.Height));
            txtTablaMaestraId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d * pnlPrincipal.Height));
            txtCatalogoVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(e * pnlPrincipal.Height));
            #endregion
            #endregion

            #region Modificacion de los labels

            a = .1f; b = .06f * pnlPrincipal.Height;
            c = txtMarca.Location.Y;
            d = c + b;
            e = d + b;
            lblMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c));
            lblSubMarca.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d));

            a = .45f;
            lblModeloVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(c));
            lblTablaMaestraId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(d));
            lblCatalogoVehicularId.Location = new Point((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(e));
            #endregion

            #region Modificacion de botones
            #region Tamaño
            a = .1f;
            b = .045f;
            //btnInsertar.Size = new Size((int)Math.Ceiling(a * pnlPrincipal.Width), (int)Math.Ceiling(b * pnlPrincipal.Height));
            btnInsertar.Width = txtCatalogoVehicularId.Width/2;
            btnBuscar.Width = txtMarca.Width/2;
            btnMultiple.Width = (int)Math.Ceiling(.99 *lblCatalogoVehicularId.Width);

            #endregion
            #region Modificacion de posiciones botones 

            a = txtMarca.Location.X + .25f * txtMarca.Width;
            b = .06f * pnlPrincipal.Height;
            c = txtSubMarca.Location.Y + b;
            btnBuscar.Location = new Point((int)Math.Ceiling(a), (int)Math.Ceiling(c));
            a = txtCatalogoVehicularId.Location.X + .25f * txtCatalogoVehicularId.Width;

            
            if (!DesactivarCatalogo) {
                c = txtTablaMaestraId.Location.Y + b;
                
            } else {
                c = txtCatalogoVehicularId.Location.Y + b;
            }
            btnInsertar.Location = new Point((int)Math.Ceiling(a), (int)Math.Ceiling(c));
            a = lblCatalogoVehicularId.Location.X;
            btnMultiple.Location = new Point((int)Math.Ceiling(a), (int)Math.Ceiling(c));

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
            txtModeloVehicularId.Text = "";
            txtTablaMaestraId.Text = "";
            txtCatalogoVehicularId.Text = "";
            #endregion
        }
        #endregion

        #region Arreglo de textBox para que solo admitan números y enter para continuar
        private void txbModeloVehicular_KeyPress(object sender,KeyPressEventArgs e) {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Enter && e.KeyChar != (char)Keys.Back) {
                m.MensajeError(strNumeros);
                e.Handled = true;
                txtModeloVehicularId.Text = "";
            }
            if (e.KeyChar == (char)Keys.Enter) {
                Insertar();
            }
        }

        private void txbTablaMaestra_KeyPress(object sender,KeyPressEventArgs e) {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Enter && e.KeyChar != (char)Keys.Back) {
                m.MensajeError(strNumeros);
                e.Handled = true;
                txtTablaMaestraId.Text = "";
            }
            if (e.KeyChar == (char)Keys.Enter) {
                Insertar();
            }
        }

        private void txbCatalogoVehicular_KeyPress(object sender,KeyPressEventArgs e) {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Enter && e.KeyChar != (char)Keys.Back) {
                m.MensajeError(strNumeros);
                e.Handled = true;
                txtCatalogoVehicularId.Text = "";
            }
            if (e.KeyChar == (char)Keys.Enter) {
                Insertar();
            }
        }
        #endregion

        #region Seccion para insertar
        private void btnInsertar_Click(object sender, EventArgs e) {
            Insertar();
        }

        private void Insertar () {
            int ModeloVehicularId = 0, TablaMaestraId = 0, CatalogoVehicular = 0;
            
            #region Asignación de valores
            if (txtModeloVehicularId.Text.Equals("")) {
                m.MensajeWarning("En ModeloVehicularId no ingreso ningun elemneto");
            } else if (txtTablaMaestraId.Text.Equals("")) {
                m.MensajeWarning("En TablaMaestraId no ingreso ningun elemneto");
            } else {
                ModeloVehicularId = Convert.ToInt32(txtModeloVehicularId.Text);
                TablaMaestraId = Convert.ToInt32(txtTablaMaestraId.Text);
                if (!txtCatalogoVehicularId.Text.Equals("")) {
                    CatalogoVehicular = Convert.ToInt32(txtCatalogoVehicularId.Text);
                }

                AInsertar.iCorrespondencia(ModeloVehicularId, TablaMaestraId, CatalogoVehicular);
            }
            #endregion
            txtModeloVehicularId.Text = "";
            txtTablaMaestraId.Text = "";
            txtCatalogoVehicularId.Text = "";
        }
        #endregion

        #region txt MAMALON
       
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

        private void btnMultiple_Click(object sender, EventArgs e) {
            #region Control de Formato, para que el cliente no la riegue con el excel
            frmFormato F = new frmFormato();
            F.ShowDialog();
            string openFile = F.openFile;
            string saveFile = F.saveFile;

            //m.MensaInformation($"1) {openFile}\n2) {saveFile}");
            #endregion
            #region Toma de desiciones 
            if (openFile.Equals("") & saveFile.Equals("")) {
                #region Error
                m.MensajeError("No se ha selecionado ninguna opción, vuelva a intentarlo");
                #endregion
            } else if (!openFile.Equals("")) {
                #region Insercion Masiva Mamalona
                AI.InsercionesMasivas(RE.AbrirExcel(openFile));
                clearCampos();
                Update();
                #endregion
            } else if (!saveFile.Equals("")) {
                #region Guardar Formato Excel
                DataTable dt = new DataTable();
                DataColumn ModeloVehicularId = new DataColumn("ModeloVehicularId", typeof(int));
                DataColumn TablaMaestraId = new DataColumn("TablaMaestraId", typeof(int));
                DataColumn CatalogoVehicularId = new DataColumn("CatalogoVehicularId", typeof(int));

                dt.Columns.Add(ModeloVehicularId);
                dt.Columns.Add(TablaMaestraId);
                dt.Columns.Add(CatalogoVehicularId);

                AI.SaveExcel(saveFile, dt);
                #endregion
            }
            #endregion
        }

        private void clearCampos() {
            #region Clear
            txtMarca.Text = "";
            txtSubMarca.Text = "";
            txtModeloVehicularId.Text = "";
            txtTablaMaestraId.Text = "";
            txtCatalogoVehicularId.Text = "";
            #endregion
        }

        public Panel GetPanel() {
            #region GetPanel
            ResetPanel();
            return pnlPrincipal;
            #endregion
        }
    }
}
