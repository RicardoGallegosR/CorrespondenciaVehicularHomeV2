using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.OleDb;
using System.Threading;




namespace CorrespondenciaVehicular {
    public partial class carga:Form {


        public DataTable dt2;
        protected float f;
        protected string path2,archivo;
        public string path, texto, texto2, texto3;
        

        public carga () {
            InitializeComponent();
        }

        private void backgroundWorker1_DoWork (object sender, DoWorkEventArgs e) {
            path2 = Path.GetDirectoryName(path);
            archivo = Path.GetFileName(path);
            string connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBASE IV";
            int Count = 0, CountLista = dt2.Rows.Count;
            string queryActualizar;
            

            foreach (DataRow row in dt2.Rows) {
                using (var connection = new OleDbConnection(connectionString)) {
                    try {
                        connection.Open();
                        if (Convert.ToInt32(row ["DblCeroVeces"]) == 1) {
                             queryActualizar = $"UPDATE {archivo} SET REF_00 = 2 WHERE ID = {row["TablaMaestraId"]} AND CILINDROS = {row ["Cilindros"]} AND ANO_DESDE = {row ["ModeloInicial"]} AND ANO_HASTA = {row ["ModeloFinal"]}";
                        }else if (Convert.ToInt32(row ["DblCeroVeces"]) == 2) {
                            queryActualizar = $"UPDATE {archivo} SET REF_00 = 3 WHERE ID = {row ["TablaMaestraId"]} AND CILINDROS = {row ["Cilindros"]} AND ANO_DESDE = {row ["ModeloInicial"]} AND ANO_HASTA = {row ["ModeloFinal"]}";
                        }else {
                            queryActualizar = $"UPDATE {archivo} SET REF_00 = 0 WHERE ID = {row ["TablaMaestraId"]} AND CILINDROS = {row ["Cilindros"]} AND ANO_DESDE = {row ["ModeloInicial"]} AND ANO_HASTA = {row ["ModeloFinal"]}";
                        }
                        OleDbCommand command = new OleDbCommand(queryActualizar, connection);
                        Count++;
                        f = Count * 100 / CountLista;
                        backgroundWorker1.ReportProgress((int) Math.Ceiling(f), row ["TablaMaestraId"].ToString());
                        command.ExecuteNonQuery();
                        command.Parameters.Clear();
                        connection.Close();
                    } catch(Exception ex) {
                        MessageBox.Show(ex.Message);
                    }
                }
                
            }//*/
        }

        private void carga_Load (object sender, EventArgs e) {
            label1.Text = texto;
            label5.Text = texto3;
            CenterToScreen();
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ControlBox = false;
            if (backgroundWorker1.IsBusy != true) {
                backgroundWorker1.RunWorkerAsync();
            }
        }

        private void backgroundWorker1_ProgressChanged (object sender, ProgressChangedEventArgs e) {
            progressBar1.Value = e.ProgressPercentage;
            label3.Text = e.UserState.ToString();

        }

        private void backgroundWorker1_RunWorkerCompleted (object sender, RunWorkerCompletedEventArgs e) {
            Close();
        }
    }
}
