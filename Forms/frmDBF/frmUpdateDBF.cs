using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using CorrespondenciaVehicular.BDD;
using CorrespondenciaVehicular.DBF;
using CorrespondenciaVehicular.Analisis;

namespace CorrespondenciaVehicular {
    public partial class frmUpdateDBF:Form {
        private readDBF rd = new readDBF();
        private Consulta getBDD = new Consulta();
        public DataTable dtBDD = new DataTable();
        public DataTable dtDBF = new DataTable();
        private BackupBDF bk = new BackupBDF();
        public string OpenPath;
        private saveDBF sdbf = new saveDBF();
        private ComparacionTablaMaestraCatalogos CTC = new ComparacionTablaMaestraCatalogos();
        public int panelX = 0, panelY = 0;
        private int X = 0, Y = 0;

        public frmUpdateDBF () {
            InitializeComponent();
            CenterToScreen();
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;
            ControlBox = false;
            AutoScaleMode = AutoScaleMode.None;
            Icon = Properties.Resources.coche_electrico;
        }


        private void button1_Click (object sender, EventArgs e) {
            // LECTURA DE DE DBF
            if (openFileDialog1.ShowDialog() == DialogResult.OK) {
                OpenPath = "";
                OpenPath = openFileDialog1.FileName.Replace("\\", "\\\\");
                btnEjecutar.Enabled = false;


                dtDBF = CTC.GetDBF(OpenPath,dtBDD);
                if (dtDBF.Columns.Count > 1) {
                    dataGridView1.DataSource = dtDBF;
                    X = 0; Y = 0;
                    foreach (DataRow row in dtDBF.Rows) {
                        if (Convert.ToInt32(row["REF_00"]) == 2){
                            X++;
                        } else if (Convert.ToInt32(row["REF_00"]) == 3) {
                            Y++;
                        }
                    }
                    lblDBF.Text = $"En el DBF se encontraron {X} vehiculos candidatos al holograma 00 por una ocasión  y {Y} candidatos al holograma 00 por dos ocasiones.";
                    ViewDBF();
                    //CTC.BddVSDbf(dtBDD, dtDBF, OpenPath);
                    //dtDBF = CTC.GetDBF(OpenPath);
                    bk.DeleteBk(OpenPath);
                    dataGridView1.DataSource = dtDBF;
                    
                }
                else {
                    MessageBox.Show("Vuelva a ingresar otro archivo");
                    
                }
                btnEjecutar.Enabled = true;
                btnEjecutar.BackColor = SystemColors.ButtonFace;
                btnEjecutar.ForeColor = SystemColors.ControlText;
            }
        }


        private void Form1_Load (object sender, EventArgs e) {
            ResetForm();
            
        }

        private void Salir () {
            #region Salir
            if (MessageBox.Show("Los datos son iguales en tabla Maestra y en Catalogos Vehiculares \n¿Desea Salir?", "Salir",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes) {
                Close();
            }
            #endregion
        }

        public Panel GetPanel () {
            ResetForm();
            return pnlF1;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) {

        }

        private void ResetForm() {
            
            #region Formato de proporciones para un monitor de mxn dimenciones
            if (panelX == 0 && panelY == 0) {
                pnlF1.Size = new Size(Width, Height);
                pnlF1.Location = new Point((int)Math.Ceiling(.004 * Width), 0);
            } else {
                pnlF1.Size = new Size((int)Math.Ceiling(.98 * panelX), (int)Math.Ceiling(.95 * panelY));
                pnlF1.Location = new Point((int)Math.Ceiling(.004* panelX), 0);
            }

            
            pnlBDD.Size = new Size((int)Math.Ceiling(0.75 * pnlF1.Width), (int)Math.Ceiling(0.35 * pnlF1.Height));
            pnlDBF.Size = new Size((int)Math.Ceiling(0.75 * pnlF1.Width), (int)Math.Ceiling(0.35 * pnlF1.Height));

            pnlDBF.Controls.Add(dataGridView1);
            pnlDBF.Controls.Add(lblDBF);

            pnlBDD.Controls.Add(dataGridView2);
            pnlBDD.Controls.Add(lblTblMaestra);

            pnlF1.Controls.Add(pnlBDD);
            pnlF1.Controls.Add(pnlDBF);

            pnlBDD.Location = new Point((int)Math.Ceiling(0.125 * pnlF1.Width), (int)Math.Ceiling(0.05 * pnlF1.Height));
            pnlDBF.Location = new Point((int)Math.Ceiling(0.125 * pnlF1.Width), (int)Math.Ceiling(0.45 * pnlF1.Height));
            pnlDBF.Visible = false;

            lblDBF.Size = new Size((int)Math.Ceiling(.98 * pnlDBF.Width), (int)Math.Ceiling(.15 * pnlDBF.Height));
            lblTblMaestra.Size = new Size((int)Math.Ceiling(.98 * pnlBDD.Width), (int)Math.Ceiling(.15 * pnlBDD.Height));
            lblDBF.Location = new Point(0,0);
            lblTblMaestra.Location = new Point(0,0);

            lblDBF.TextAlign = ContentAlignment.MiddleCenter;
            lblTblMaestra.TextAlign = ContentAlignment.MiddleCenter;

            dataGridView1.Size = new Size((int)Math.Ceiling(.98 * pnlDBF.Width), (int)Math.Ceiling(.85 * pnlDBF.Height));
            dataGridView2.Size = new Size((int)Math.Ceiling(.98 * pnlBDD.Width), (int)Math.Ceiling(.85 * pnlBDD.Height));

            dataGridView1.Location = new Point((int)Math.Ceiling(.01 * pnlDBF.Width), lblDBF.Height);
            dataGridView2.Location = new Point((int)Math.Ceiling(.001 * pnlBDD.Width), lblTblMaestra.Height);

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.StandardTab = true;
            dataGridView1.TabStop = false;
            dataGridView1.ScrollBars = ScrollBars.Both;


            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.ReadOnly = true;
            dataGridView2.StandardTab = true;
            dataGridView2.TabStop = false;
            dataGridView2.ScrollBars = ScrollBars.Both;
            // se expande todo
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            float x = (pnlF1.Width / 2) - (btnEjecutar.Width / 2);

            btnEjecutar.Size = new Size((int)Math.Ceiling(.1*pnlF1.Width), (int)Math.Ceiling(.045 * pnlF1.Height));
            btnEjecutar.Location = new Point((int)Math.Ceiling(x), (int)Math.Ceiling(.425 * pnlF1.Height));


            dtBDD = CTC.GetBDD();
            dataGridView2.DataSource = dtBDD;
            #endregion
            X = 0; Y = 0;
            foreach (DataRow row in dtBDD.Rows) {
                if (Convert.ToInt32(row["DblCeroVeces"]) == 1) {
                    X++;
                } else if (Convert.ToInt32(row["DblCeroVeces"]) == 2) {
                    Y++;
                }
            }
            lblTblMaestra.Text = $"En Modelos Vehiculares se encontraron {X} vehiculos candidatos al holograma 00 por una ocasión  y {Y} candidatos al holograma 00 por dos ocasiones.";//*/
        }
        
        public void ViewDBF () {
            #region Formato para modificar el pnlDBF y boton
            float x = (pnlF1.Width / 2) - (btnEjecutar.Width / 2);
            pnlDBF.Visible = true;
            btnEjecutar.Location = new Point((int)Math.Ceiling(x), (int)Math.Ceiling(.84 * pnlF1.Height));
            #endregion
        }
    }
}