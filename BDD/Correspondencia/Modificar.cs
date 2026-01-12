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
    class Modificar {
        #region Conexion
        private string GetConnection() {
            Conexion cnx = new Conexion();
            return cnx.ConnectionBDD();
        }
        #endregion

        
        public DataTable mcModeloVehicular(int ModeloVehicularId, int TablaMaestraId, int  NewMVId) {
            #region Vehiculos.mcModeloVehicular
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Vehiculos.mcModeloVehicular", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ModeloVehicularId", SqlDbType.Int).Value = ModeloVehicularId;
                        command.Parameters.Add("@TablaMaestraId", SqlDbType.Int).Value = TablaMaestraId;
                        command.Parameters.Add("@NewMVId", SqlDbType.Int).Value = NewMVId;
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


        public DataTable mcTablaMaestra(int ModeloVehicularId, int TablaMaestraId, int NewTMId){
            #region Vehiculos.mcTablaMaestra
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Vehiculos.mcTablaMaestra", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ModeloVehicularId", SqlDbType.Int).Value = ModeloVehicularId;
                        command.Parameters.Add("@TablaMaestraId", SqlDbType.Int).Value = TablaMaestraId;
                        command.Parameters.Add("@NewTMId", SqlDbType.Int).Value = NewTMId;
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

        public DataTable mcCatalogoVehicular(int ModeloVehicularId, int TablaMaestraId, int CatalogoVehicularId, int NewCV) {
            #region Vehiculos.mcCatalogoVehicular
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Vehiculos.mcCorrespondencia", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ModeloVehicularId", SqlDbType.Int).Value = ModeloVehicularId;
                        command.Parameters.Add("@TablaMaestraId", SqlDbType.Int).Value = TablaMaestraId;
                        command.Parameters.Add("@CatalogoVehicularId", SqlDbType.Int).Value = CatalogoVehicularId;
                        command.Parameters.Add("@NewCV", SqlDbType.Int).Value = NewCV;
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
