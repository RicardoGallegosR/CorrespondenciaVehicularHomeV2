using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Threading;


namespace CorrespondenciaVehicular.DBF {
    class saveDBF {
        public void Salvati (string path, DataTable dt) {
            string path2,archivo;
            path2 = Path.GetDirectoryName(path);
            archivo = Path.GetFileName(path);
           
            string connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBASE IV";

            using (OleDbConnection connection = new OleDbConnection(connectionString)) {
                connection.Open();
                string queryBorrar = $"DELETE FROM {archivo}";
                OleDbCommand comandoBorrar = new OleDbCommand(queryBorrar, connection);

                // Ejecutar el comando
                comandoBorrar.ExecuteNonQuery();
            }//*/

            foreach (DataRow row in dt.Rows) {
                using (var connection = new OleDbConnection(connectionString)) {
                    connection.Open();
                    var command = new OleDbCommand($"INSERT INTO {archivo} (ID, MARCA, IDSUBMARCA, MOTOR_DSL, COMB_ORIG, CARROCERIA, ALIM_COMB, CILINDROS, CILINDRADA, PBV, PBV_EQUIV, PBV_ASM, CONV_CATAL, OBD, C_ABS, T_TRACC, C_TRACC, T_PRUEBA, PROTOCOLO, POTMAX_RPM, ANO_DESDE, ANO_HASTA, O2_MAX, LAMDA_MAX, POT_5024, POT_2540, DOBLECERO, CERO_GASOL, CERO_GASLP, CERO_GASNC, CERO_DSL, REF_00, CHECKSUM) VALUES (@ID, @MARCA, @IDSUBMARCA, @MOTOR_DSL, @COMB_ORIG, @CARROCERIA, @ALIM_COMB, @CILINDROS, @CILINDRADA, @PBV, @PBV_EQUIV, @PBV_ASM, @CONV_CATAL, @OBD, @C_ABS, @T_TRACC, @C_TRACC, @T_PRUEBA, @PROTOCOLO, @POTMAX_RPM, @ANO_DESDE, @ANO_HASTA, @O2_MAX, @LAMDA_MAX, @POT_5024, @POT_2540, @DOBLECERO, @CERO_GASOL, @CERO_GASLP, @CERO_GASNC, @CERO_DSL, @REF_00, @CHECKSUM)", connection);

                    foreach (DataColumn column in dt.Columns) {
                        command.Parameters.AddWithValue($"@{column}", row[column]);
                    }
                    command.ExecuteNonQuery();
                    command.Parameters.Clear();
                }
            }
        }

        public void ResetToZero(string path) {
            string path2, archivo, connectionString, queryActualizar;
            path2 = Path.GetDirectoryName(path);
            archivo = Path.GetFileName(path);
            connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBASE IV";
            using (OleDbConnection connection = new OleDbConnection(connectionString)) {
                try {
                    queryActualizar = $"UPDATE {archivo} SET REF_00 = 0, PROTOCOLO = 0, OBD = 0, COMB_ORIG = 0";
                    connection.Open();
                    using (OleDbCommand command = new OleDbCommand(queryActualizar, connection)) {
                        command.ExecuteNonQuery();
                        command.Parameters.Clear();
                        connection.Close();
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void Update (DataTable dt, string path) {
            string pathDirectory = Path.GetDirectoryName(path), copy = $@"{pathDirectory}\t_maestr_BK.dbf";

            carga cs = new carga();
            cs.dt2 = dt;
            cs.path = path;
            cs.texto = "UPDATE";
            cs.texto3 = Path.GetFileNameWithoutExtension(path);
            cs.ShowDialog();
            //*/
        }
        public void fastUpdate_baja (string path, string Donde, int Valor) {
            string path2, archivo, queryActualizar, connectionString;
            path2 = Path.GetDirectoryName(path);
            archivo = Path.GetFileName(path);
            connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBASE IV";
            using (var connection = new OleDbConnection(connectionString)) {
                try {
                    connection.Open();
                    queryActualizar = $"UPDATE {archivo} SET REF_00 = {Valor} WHERE ID IN ({Donde})";
                    OleDbCommand command = new OleDbCommand(queryActualizar, connection);
                    command.ExecuteNonQuery();
                    command.Parameters.Clear();
                    connection.Close();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        public Task fastUpdate(string path, string donde, int valor) {
            return Task.Run(() => {
                string dir = Path.GetDirectoryName(path) ?? "";
                string archivo = Path.GetFileName(path);

                string connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={dir};Extended Properties=dBASE IV;";

                try {
                    using (var connection = new OleDbConnection(connectionString)) {
                        connection.Open();

                        // OJO: si 'donde' viene de usuario, hay riesgo de inyección. Ideal validarlo.
                        string query = $"UPDATE [{archivo}] SET REF_00 = ? WHERE ID IN ({donde})";

                        using (var cmd = new OleDbCommand(query, connection)) {
                            cmd.Parameters.AddWithValue("@p1", valor);
                            cmd.ExecuteNonQuery();
                        }
                    }
                } catch (Exception ex) {
                    // Si esto corre fuera del hilo UI, MessageBox puede dar lata.
                    // Mejor invocar al UI:
                    try {
                        if (Application.OpenForms.Count > 0) {
                            var form = Application.OpenForms[0];
                            form.BeginInvoke(new Action(() => MessageBox.Show(ex.Message)));
                        }
                    } catch { /* si no hay UI, ignora */ }
                }
            });
        }
        public void fastUpdate(string path, string Donde, int Valor, string columnaTM) {
            string path2, archivo, queryActualizar, connectionString;
            path2 = Path.GetDirectoryName(path);
            archivo = Path.GetFileName(path);
            connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBASE IV";
            using (var connection = new OleDbConnection(connectionString)) {
                try {
                    connection.Open();
                    queryActualizar = $"UPDATE {archivo} SET {columnaTM} = {Valor} WHERE ID IN ({Donde})";
                    //Console.WriteLine(queryActualizar);
                    OleDbCommand command = new OleDbCommand(queryActualizar, connection);
                    command.ExecuteNonQuery();
                    command.Parameters.Clear();
                    connection.Close();
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        public void fastUpdateOBD(string path, string OBD0, string OBDI, string OBDII, string EOBD, string columnaTM) {
            string path2, archivo, query1,query2,query3,query4, connectionString;
            path2 = Path.GetDirectoryName(path);
            archivo = Path.GetFileName(path);
            connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBASE IV";
            using (var connection = new OleDbConnection(connectionString)) {
                try {
                    connection.Open();
                    query1 = $@"UPDATE {archivo} SET {columnaTM} = 0 WHERE ID IN ({OBD0});";
                    query2 = $@"UPDATE {archivo} SET {columnaTM} = 1 WHERE ID IN ({OBDI});";
                    query3 = $@"UPDATE {archivo} SET {columnaTM} = 2 WHERE ID IN ({OBDII});";
                    query4 = $@"UPDATE  {archivo} SET {columnaTM} = 3 WHERE ID IN ({EOBD});";

                    OleDbCommand command = new OleDbCommand(query1, connection);
                    command.ExecuteNonQuery();
                    
                    command.CommandText = query2;
                    command.ExecuteNonQuery();
                    
                    command.CommandText = query3;
                    command.ExecuteNonQuery();

                    command.CommandText = query4;
                    command.ExecuteNonQuery();

                    connection.Close();
                } catch (Exception ex) {
                    MessageBox.Show($"fastUpdateOBD {ex.Message}");
                }
            }
        }


        public void fastUpdateCOMB_ORIG(string filePath, string idsGAS, string idsDIESEL, string idsLP, string idsNC, string idsHIBRIDO, string idsELECTRICO) {
            string path2, archivo, query1,query2,query3,query4,query5,query6, connectionString;
            path2 = Path.GetDirectoryName(filePath);
            archivo = Path.GetFileName(filePath);
            connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBASE IV";
            using (var connection = new OleDbConnection(connectionString)) {
                try {
                    connection.Open();
                    query1 = $@"UPDATE {archivo} SET COMB_ORIG = 1 WHERE ID IN ({idsGAS});";
                    query2 = $@"UPDATE {archivo} SET COMB_ORIG = 2 WHERE ID IN ({idsDIESEL});";
                    query3 = $@"UPDATE {archivo} SET COMB_ORIG = 3 WHERE ID IN ({idsLP});";
                    query4 = $@"UPDATE  {archivo} SET COMB_ORIG = 4 WHERE ID IN ({idsNC});";
                    query5 = $@"UPDATE  {archivo} SET COMB_ORIG = 6 WHERE ID IN ({idsHIBRIDO});";
                    query6 = $@"UPDATE  {archivo} SET COMB_ORIG = 8 WHERE ID IN ({idsELECTRICO});";

                    OleDbCommand command = new OleDbCommand(query1, connection);
                    command.ExecuteNonQuery();

                    command.CommandText = query2;
                    command.ExecuteNonQuery();

                    command.CommandText = query3;
                    command.ExecuteNonQuery();

                    command.CommandText = query4;
                    command.ExecuteNonQuery();
                    
                    command.CommandText = query5;
                    command.ExecuteNonQuery();
                    
                    command.CommandText = query6;
                    command.ExecuteNonQuery();

                    connection.Close();
                } catch (Exception ex) {
                    MessageBox.Show($"fastUpdatCOMB_ORIG {ex.Message}");
                }
            }
        }

        public void fastUpdatePROTOCOLO(string filePath,string idsPDinamica,string idsPEstaica,string idsPDieselEstatica,string idsFastPass) {
            string path2, archivo, query1,query2,query3,query4, connectionString;
            path2 = Path.GetDirectoryName(filePath);
            archivo = Path.GetFileName(filePath);
            connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBASE IV";
            using (var connection = new OleDbConnection(connectionString)) {
                try {
                    connection.Open();
                    query1 = $@"UPDATE {archivo} SET PROTOCOLO = 7 WHERE ID IN ({idsPDinamica});";
                    query2 = $@"UPDATE {archivo} SET PROTOCOLO = 2 WHERE ID IN ({idsPEstaica});";
                    query3 = $@"UPDATE {archivo} SET PROTOCOLO = 5 WHERE ID IN ({idsPDieselEstatica});";
                    query4 = $@"UPDATE  {archivo} SET PROTOCOLO = 2 WHERE ID IN ({idsFastPass});";

                    OleDbCommand command = new OleDbCommand(query1, connection);
                    command.ExecuteNonQuery();

                    command.CommandText = query2;
                    command.ExecuteNonQuery();

                    command.CommandText = query3;
                    command.ExecuteNonQuery();

                    command.CommandText = query4;
                    command.ExecuteNonQuery();

                    connection.Close();
                } catch (Exception ex) {
                    MessageBox.Show($"fastUpdatPROTOCOLO {ex.Message}");
                }
            }
        }


        





    }
}
