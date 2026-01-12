using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Connection;


namespace CorrespondenciaVehicular.BDD.Correspondencia {
    class Insertar {
        #region Conexion
        private string GetConnection() {
            Conexion cnx = new Conexion();
            return cnx.ConnectionBDD();
        }
        #endregion

        public DataTable setCorrespondenciaVehicular(int ModeloVehicularId, int TablaMaestraId, int CatalogoVehicularId = 0) {
            #region Vehiculos.setCorrespondenciaVehicular
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Vehiculos.setCorrespondenciaVehicular", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ModeloVehicularId", SqlDbType.Int).Value = ModeloVehicularId;
                        command.Parameters.Add("@TablaMaestraId", SqlDbType.Int).Value = TablaMaestraId;
                        command.Parameters.Add("@CatalogoVehicularId", SqlDbType.Int).Value = CatalogoVehicularId;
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

        public DataTable getCorrespondenciaAll() {
            #region Vehiculos.getCorrespondenciaAll
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Vehiculos.getCorrespondenciaAll", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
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

         public void setMasivoCorrespondencia(DataTable dt) {
            try {
                using (SqlConnection connection = new SqlConnection(GetConnection())) {
                    connection.Open();
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection)) {
                        bulkCopy.DestinationTableName = "Vehiculos.CorrespondenciaVehicular";
                        bulkCopy.WriteToServer(dt);
                    }
                }
            }catch (Exception ex) {
                MessageBox.Show("BDD.Correspondencia\n" + ex.Message);
            }
            
        }

    }
}
