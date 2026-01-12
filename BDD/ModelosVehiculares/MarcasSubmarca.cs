using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Connection;

namespace CorrespondenciaVehicular.BDD.ModelosVehiculares {
    class MarcasSubmarca {
        private string GetConnection() {
            Conexion cnx = new Conexion();
            return cnx.ConnectionBDD();
        }
        public DataTable GetSubmarcasMarcas(string Marca, string SubMarca) {
            #region store GetSubmarcasMarcas
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Catalogos.GetSubmarcasMarcas", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@Marca", SqlDbType.VarChar).Value = Marca;
                        command.Parameters.Add("@SubMarca", SqlDbType.VarChar).Value = SubMarca;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("BDD.MarcasSubMarca\n"+ex.Message);
                }
                return dt;
            }
            #endregion
        }
        
        public DataTable GetMarcasSubmarcas(string Marca, string SubMarca) {
            #region store GetMarcasSubmarcas
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Catalogos.GetMarcasSubmarcas", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@Marca", SqlDbType.VarChar).Value = Marca;
                        command.Parameters.Add("@SubMarca", SqlDbType.VarChar).Value = SubMarca;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("BDD.MarcasSubMarca\n" + ex.Message);
                }
                return dt;
            }
            #endregion
        }


        public DataTable INSERTAR_MARCA (string Marca) {
            #region store Catalogos.INSERTAR_MARCA 
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("Catalogos.INSERTAR_MARCA", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@Marca", SqlDbType.VarChar).Value = Marca;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("BDD.MarcasSubMarca\n" + ex.Message);
                }
                return dt;
            }
            #endregion
        }




    }
}
