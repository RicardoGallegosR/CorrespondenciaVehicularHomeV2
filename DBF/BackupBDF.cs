using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CorrespondenciaVehicular.DBF {
    class BackupBDF {
        public void BkDBF (string path) {
            string carpeta = Path.GetDirectoryName(path),
                dirUp = Path.GetDirectoryName(Path.GetDirectoryName(path)),
                fileBk = "t_maestr_BK_FABRICATES.dbf",
                pathBk;
            using (OleDbConnection connection = new OleDbConnection($@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={carpeta};Extended Properties=dBASE IV;")){
                connection.Open();
                if (File.Exists(path)) {
                    pathBk = $@"{dirUp}\{fileBk}";
                    if (File.Exists($@"{dirUp}\{fileBk}")) {
                        File.Delete(pathBk);
                    }
                    File.Copy(path, pathBk);
                }
                connection.Close();
            }
        }
        public void ResetDBF (string path) {
            string carpeta = Path.GetDirectoryName(path),
                file = "t_maestr_BK_FABRICATES.dbf",
                dirUp = Path.GetDirectoryName(Path.GetDirectoryName(path)),
                pathBk = $@"{dirUp}\{file}";
            using (OleDbConnection connection = new OleDbConnection($@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={carpeta};Extended Properties=dBASE IV")) {
                connection.Open();
                if (File.Exists(pathBk)) {
                    File.Delete($@"{carpeta}\t_maestr.dbf");
                    File.Copy(pathBk, $@"{carpeta}\t_maestr.dbf");
                    File.Delete($@"{pathBk}");
                } else {
                    MessageBox.Show("No se genero respaldo");
                }
            }
        }
        public void DeleteBk(string path) {
            string carpeta = Path.GetDirectoryName(path),
                file = "t_maestr_BK_FABRICATES.dbf",
                dirUp = Path.GetDirectoryName(Path.GetDirectoryName(path)),
                pathBk = $@"{dirUp}\{file}";
            using (OleDbConnection connection = new OleDbConnection($@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={carpeta};Extended Properties=dBASE IV")) {
                connection.Open();
                if (File.Exists(pathBk)) {
                    File.Delete($@"{pathBk}");
                } else {
                    //MessageBox.Show("No se genero respaldo");
                }
            }
        }
    }
}
