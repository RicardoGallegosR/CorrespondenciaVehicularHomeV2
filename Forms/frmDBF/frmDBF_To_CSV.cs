using CorrespondenciaVehicular.Analisis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CorrespondenciaVehicular.Forms.frmDBF {
    public partial class frmDBF_To_CSV : Form {
        public string OpenPath;
        public DataTable dtDBF = new DataTable();
        private ComparacionTablaMaestraCatalogos CTC = new ComparacionTablaMaestraCatalogos();


        public frmDBF_To_CSV() {
            InitializeComponent();
        }

        private void btnAbrir_Click(object sender, EventArgs e) {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) {
                OpenPath = "";
                OpenPath = openFileDialog1.FileName.Replace("\\", "\\\\");
                btnAbrir.Enabled = false;
                CTC.GetDBFToCsv(OpenPath);
                MessageBox.Show("CSV creado en: " + OpenPath);
                Close();
            }
        }
    }
}
