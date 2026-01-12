using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Connection;


namespace CorrespondenciaVehicular.BDD.ModelosVehiculares { 
    class CarryOver {
        #region Obtener la conexion a la BDD
        private string GetConnection() {
            Conexion cnx = new Conexion();
            return cnx.ConnectionBDD();
        }
        #endregion 
        public DataTable update_CO(int ModeloVehicularId, int ModeloFinal) {
            #region Catalogos.UpdateModeloFinal 
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Catalogos.UpdateModeloFinal", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ModeloVehicularId", SqlDbType.VarChar).Value = ModeloVehicularId;
                        command.Parameters.Add("@ModeloFinal", SqlDbType.VarChar).Value = ModeloFinal;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("BDD.CarryOver\n" + ex.Message);
                }
                return dt;
            }
            #endregion
        }
        public DataTable update_COI(int ModeloVehicularId, int ModeloInicial) {
            #region Catalogos.UpdateModeloInicial 
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Catalogos.UpdateModeloInicial", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ModeloVehicularId", SqlDbType.VarChar).Value = ModeloVehicularId;
                        command.Parameters.Add("@ModeloInicial", SqlDbType.VarChar).Value = ModeloInicial;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("BDD.CarryOver\n" + ex.Message);
                }
                return dt;
            }
            #endregion
        }
        public DataTable insert_CP(int ModeloVehicularId, int ModeloInicial, int ModeloFinal) {
            # region Catalogos.CarryOverCasoParticular
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Catalogos.CarryOverCasoParticular", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ModeloVehicularId", SqlDbType.VarChar).Value = ModeloVehicularId;
                        command.Parameters.Add("@ModeloInicial", SqlDbType.VarChar).Value = ModeloInicial;
                        command.Parameters.Add("@ModeloFinal", SqlDbType.VarChar).Value = ModeloFinal;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("BDD.CarryOver\n" + ex.Message);
                }
                return dt;
            }
            #endregion
        }


    }
}
