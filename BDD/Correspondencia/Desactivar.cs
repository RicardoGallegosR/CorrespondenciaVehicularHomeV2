using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Connection;

namespace CorrespondenciaVehicular.BDD.Correspondencia {
    class Desactivar {
        #region Conexion
        private string GetConnection() {
            Conexion cnx = new Conexion();
            return cnx.ConnectionBDD();
        }
        #endregion

        public DataTable spCorrespondenciaVehicularDesactivar(int ModeloVehicularId, int TablaMaestraId) {
            #region Vehiculos.spCorrespondenciaVehicularDesactivar  
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Vehiculos.spCorrespondenciaVehicularDesactivar", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ModeloVehicularId", SqlDbType.Int).Value = ModeloVehicularId;
                        command.Parameters.Add("@TablaMaestraId", SqlDbType.Int).Value = TablaMaestraId;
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
