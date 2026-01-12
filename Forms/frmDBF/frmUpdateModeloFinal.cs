using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using CorrespondenciaVehicular.BDD.Connection;
using CorrespondenciaVehicular.BDD.TablaMaestra;
using CorrespondenciaVehicular.Analisis;
using CorrespondenciaVehicular.DBF;
using System.IO;

namespace CorrespondenciaVehicular.Forms.frmDBF {
    public partial class frmUpdateModeloFinal : Form {
        public int panelX = 0, panelY = 0;
        private Querys querys = new Querys();
        private Conexion cnx = new Conexion();
        private DataTable dtBDD;
        private DataTable dtDBF;
        private string OpenPath;
        private ComparacionTablaMaestraCatalogos CTC = new ComparacionTablaMaestraCatalogos();
        private BackupBDF bk = new BackupBDF();
        private readDBF rd = new readDBF();



        public frmUpdateModeloFinal() {
            InitializeComponent();
            ResetForm();

        }
        public Panel GetPanel() {
            ResetForm();
            return pnlF1;
        }
        private void btnEjecutar_Click(object sender, EventArgs e) {
            // LECTURA DE DE DBF
            openFileDialog1.FileName = "";
            if (openFileDialog1.ShowDialog() == DialogResult.OK) {
                OpenPath = "";
                OpenPath = openFileDialog1.FileName.Replace("\\", "\\\\");
                btnEjecutar.Enabled = false;

                dtDBF = CTC.GetDBF(OpenPath,dtBDD);
                if (dtDBF != null && dtDBF.Columns.Count > 1) {
                    dataGridView1.DataSource = dtDBF;
                    lblDBF.Text = $"Se detectaron {dtDBF.Rows.Count} registros para actualizar la Tabla Maestras :D";
                    ViewDBF();
                    dataGridView1.DataSource = dtDBF;
                    CTC.BddVSDbf(dtBDD, dtDBF, OpenPath);
                                   } else {
                    MessageBox.Show("Vuelva a ingresar otro archivo");

                }//*/
                btnEjecutar.Enabled = true;
                btnEjecutar.BackColor = SystemColors.ButtonFace;
                btnEjecutar.ForeColor = SystemColors.ControlText;
            }
        }

        private void ResetForm() {

            #region Formato de proporciones para un monitor de mxn dimenciones
            if (panelX == 0 && panelY == 0) {
                pnlF1.Size = new Size(Width, Height);
                pnlF1.Location = new Point((int)Math.Ceiling(.004 * Width), 0);
            } else {
                pnlF1.Size = new Size((int)Math.Ceiling(.98 * panelX), (int)Math.Ceiling(.95 * panelY));
                pnlF1.Location = new Point((int)Math.Ceiling(.004 * panelX), 0);
            }

            pnlBDD.Size = new Size((int)Math.Ceiling(0.75 * pnlF1.Width), (int)Math.Ceiling(0.35 * pnlF1.Height));
            pnlDBF.Size = new Size((int)Math.Ceiling(0.75 * pnlF1.Width), (int)Math.Ceiling(0.35 * pnlF1.Height));

            pnlDBF.Controls.Add(dataGridView1);
            pnlDBF.Controls.Add(lblDBF);

            pnlBDD.Controls.Add(dataGridView2);
            pnlBDD.Controls.Add(lblBDD);

            pnlF1.Controls.Add(pnlBDD);
            pnlF1.Controls.Add(pnlDBF);

            pnlBDD.Location = new Point((int)Math.Ceiling(0.125 * pnlF1.Width), (int)Math.Ceiling(0.05 * pnlF1.Height));
            pnlDBF.Location = new Point((int)Math.Ceiling(0.125 * pnlF1.Width), (int)Math.Ceiling(0.45 * pnlF1.Height));
            pnlDBF.Visible = false;

            lblDBF.Size = new Size(
                (int)Math.Ceiling(0.98 * pnlDBF.Width),
                (int)Math.Ceiling(0.15 * pnlDBF.Height) );
            lblBDD.Size = new Size(
                (int)Math.Ceiling(0.98 * pnlBDD.Width),
                (int)Math.Ceiling(0.15 * pnlBDD.Height)
            );

            // Centrar texto en las etiquetas
            lblDBF.Location = new Point(
                (pnlDBF.Width - lblDBF.Width) / 2,
                0//(pnlDBF.Height - lblDBF.Height) / 2
            );
            lblBDD.Location = new Point(
                (pnlBDD.Width - lblBDD.Width) / 2,
               0// (pnlBDD.Height - lblBDD.Height) / 2
            );

            lblDBF.TextAlign = ContentAlignment.MiddleCenter;
            lblBDD.TextAlign = ContentAlignment.MiddleCenter;

            dataGridView1.Size = new Size((int)Math.Ceiling(.98 * pnlDBF.Width), (int)Math.Ceiling(.85 * pnlDBF.Height));
            dataGridView2.Size = new Size((int)Math.Ceiling(.98 * pnlBDD.Width), (int)Math.Ceiling(.85 * pnlBDD.Height));

            dataGridView1.Location = new Point((int)Math.Ceiling(.01 * pnlDBF.Width), lblDBF.Height);
            dataGridView2.Location = new Point((int)Math.Ceiling(.001 * pnlBDD.Width), lblBDD.Height);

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

            btnEjecutar.Size = new Size((int)Math.Ceiling(.1 * pnlF1.Width), (int)Math.Ceiling(.045 * pnlF1.Height));
            btnEjecutar.Location = new Point((int)Math.Ceiling(x), (int)Math.Ceiling(.425 * pnlF1.Height));

            DataSetBDD setBDD = new DataSetBDD(cnx.ConnectionBDD(),querys.Modelos());
            dtBDD = setBDD.spConsultarQuery();
            dataGridView2.DataSource = dtBDD;
            lblBDD.Text = $"Se encontraron {dtBDD.Rows.Count} registros de Modelos Vehiculares";//*/
            #endregion
        }

        private void ViewDBF() {
            #region Formato para modificar el pnlDBF y boton
            float x = (pnlF1.Width / 2) - (btnEjecutar.Width / 2);
            pnlDBF.Visible = true;
            btnEjecutar.Location = new Point((int)Math.Ceiling(x), (int)Math.Ceiling(.84 * pnlF1.Height));
            #endregion
        }
    }
}
