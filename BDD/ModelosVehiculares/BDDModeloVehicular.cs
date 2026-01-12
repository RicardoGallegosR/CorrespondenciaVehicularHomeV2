using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Connection;

namespace CorrespondenciaVehicular.BDD {
    class BDDModeloVehicular {
        #region Obtener la conexion a la BDD
        private string GetConnection() {
            Conexion cnx = new Conexion();
            return cnx.ConnectionBDD();
        }
        #endregion

        public DataTable stGetMarca(string BuscarMarca) {
            #region store stGetMarca()
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getMarca", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@Marca", SqlDbType.VarChar).Value = BuscarMarca;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }

        public DataTable stGetSubmarca(string Marca) {
            #region store stGetSubmarca()
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("GetSubmarcaByMarca", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@Marca", SqlDbType.VarChar).Value = Marca;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }

        public DataTable getMotorDieselByMarca(string Marca, string SubMarca) {
            #region store stGetSubmarca()
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getMotorDieselByMarca", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@Marca", SqlDbType.VarChar).Value = Marca;
                        command.Parameters.Add("@SubMarca", SqlDbType.VarChar).Value = SubMarca;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }

        public DataTable getConvertidores () {
            #region obtener convertidores
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getConvertidores", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }


        public DataTable getCarroceria() {
            #region obtener Carroceria
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getCarroceria", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }

        public DataTable getCategoriaVehiculo() {
            #region obtener CategoriaVehiculo
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getCategoriaVehiculo", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }
        public DataTable getCombustibles() {
            #region obtener Combustibles
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getCombustibles", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }


        public DataTable getExentos() {
            #region obtener Exentos
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getExentos", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }


        public DataTable getTipoObd() {
            #region Tipo Obd
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getTipoObd", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }

        public DataTable getProtocoloObd(string TipoObd) {
            #region obtener Protocolo Obd
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getProtocoloObd", connection)) {
                        command.Parameters.Add("@TipoObd", SqlDbType.VarChar).Value = TipoObd;
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }


        public DataTable getTraccion() {
            #region obtener Traccion
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getTraccion", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }


        public DataTable getProtocoloVerificacion() {
            #region obtener ProtocoloVerificacion
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getProtocoloVerificacion", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }
        public DataTable getCertificadosPlantaVehiculos() {
            #region obtener CertificadosPlantaVehiculos
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("getCertificadosPlantaVehiculos", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }

        public DataTable GetFMV(string Marca, string SubMarca) {
            #region store Filtro de Modelos Vehiculares (relacionado)
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnection())) {
                try {
                    using (SqlCommand command = new SqlCommand("GetFMV", connection)) {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@Marca", SqlDbType.VarChar).Value = Marca;
                        command.Parameters.Add("@SubMarca", SqlDbType.VarChar).Value = SubMarca;
                        connection.Open();
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dt);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
                return dt;
            }
            #endregion
        }
    }
}
