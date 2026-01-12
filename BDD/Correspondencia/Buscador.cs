using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Connection;


namespace CorrespondenciaVehicular.BDD.Correspondencia {
    class Buscador {
        #region Conexion
        private string GetConnection() {
            Conexion cnx = new Conexion();
            return cnx.ConnectionBDD();
        }
        #endregion

        public DataTable getCorrespondencia(string MARCA, string SUBMARCA) {
            #region Vehiculos.getCorrespondencia
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Vehiculos.getCorrespondencia", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@MARCA", SqlDbType.VarChar).Value = MARCA;
                        command.Parameters.Add("@SUBMARCA", SqlDbType.VarChar).Value = SUBMARCA;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("BDD.Correspondencia\n" + ex.Message);
                }
                return dt;
            }
            #endregion
        }
    }
}
