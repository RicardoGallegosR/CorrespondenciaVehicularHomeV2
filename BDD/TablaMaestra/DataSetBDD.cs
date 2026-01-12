using CorrespondenciaVehicular.BDD.Connection;
using DocumentFormat.OpenXml.CustomXmlDataProperties;
using System;
using System.Data;
using System.Data.SqlClient;

namespace CorrespondenciaVehicular.BDD.TablaMaestra {
    internal class DataSetBDD {

        private readonly string _connection;
        private readonly string _query;
        public DataSetBDD(string connection, string query) {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _query = query ?? throw new ArgumentNullException(nameof(query));
        }

        public DataTable spConsultarQuery() {
            using (SqlConnection cnx = new SqlConnection(_connection)) {
                using (SqlCommand cmd = new SqlCommand(_query, cnx)) {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandType = CommandType.Text;
                    try {
                        cnx.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd)) {
                            adapter.Fill(dt);
                        }
                        return dt;
                    } catch (Exception ex) {
                        throw new Exception("Error executing stored procedure: " + ex.Message);
                    }
                }
            }
        }
    }
}
