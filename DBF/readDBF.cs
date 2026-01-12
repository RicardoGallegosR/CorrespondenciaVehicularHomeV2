using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CorrespondenciaVehicular.DBF {
    class readDBF {
        public DataTable ReadDBF (string path, string archivo) {
            DataTable dt = new DataTable();
            
            string connectionString = $@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path};Extended Properties=dBASE IV",
                consulta = $@"SELECT * FROM {archivo}";

            try {
                using (OleDbConnection connection = new OleDbConnection(connectionString)) {
                    connection.Open();
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(consulta, connection)) {
                        adapter.Fill(dt); 
                    }
                }
            }catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
            return dt;
        }
    }
}