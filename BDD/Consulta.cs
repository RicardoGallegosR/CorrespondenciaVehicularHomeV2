using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Connection;


namespace CorrespondenciaVehicular.BDD {
    class Consulta {
        private Conexion cnx = new Conexion();
        public DataTable storeTCorrespondenciaVehicular () {
            #region store Tabla [Vehiculos].[CorrespondenciaVehicular]
            string connectionString = cnx.ConnectionBDD();
            string query =
                /*@"
SELECT * 
FROM Vehiculos.CorrespondenciaVehicular 
WHERE Activo = 1
";//*/

@"
SELECT MV.ModeloVehicularId,  Corre.TablaMaestraId 
FROM Vehiculos.ModelosVehiculares2024 MV 
LEFT JOIN Vehiculos.CorrespondenciaVehicular Corre ON MV.ModeloVehicularId = Corre.ModeloVehicularId 
WHERE Corre.Activo = 1 
AND MV.Activo = 1 
AND Corre.TablaMaestraId != 0 
ORDER BY MV.ModeloVehicularId ASC ";
            using (SqlConnection connection = new SqlConnection(connectionString)) {
                DataTable dt = new DataTable();
                try {
                    using (SqlCommand command = new SqlCommand(query, connection)) {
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

        public DataTable storeICorrespondenciaVehicular () {
            #region store Tabla CorresponciaVehicular
            
            string connectionString = cnx.ConnectionBDD();
            string query =
                @" 
SELECT MV.ModeloVehicularId,Corre.TablaMaestraId, Marca, Submarca, Combustible, DblCeroVeces, Cilindros, ModeloInicial, ModeloFinal, ProtocoloVerificacion
FROM SIVEV.Vehiculos.ModelosVehiculares2024 MV
INNER JOIN Sivev.Catalogos.Submarcas2024 Sm ON MV.SubmarcaId = Sm.SubmarcaId 
INNER JOIN Sivev.Catalogos.Marcas2024 M ON Sm.MarcaId = M.MarcaId 
INNER JOIN Sivev.Vehiculos.Carrocerias C ON MV.CarroceriaId = C.CarroceriaId 
INNER JOIN Sivev.Vehiculos.Combustibles Com ON MV.CombustibleId = Com.CombustibleId
INNER JOIN Sivev.Vehiculos.TiposTracciones TT ON MV.TipoTraccionId = TT.TipoTraccionId
INNER JOIN Sivev.Vehiculos.CategoriasVehiculos CV ON MV.CategoriaVehiculoId = CV.CategoriaVehiculoId
INNER JOIN Sivev.Verificaciones.ProtocolosVerificaciones PV ON MV.ProtocoloVerificacionId = PV.ProtocoloVerificacionId
LEFT JOIN Sivev.Vehiculos.CorrespondenciaVehicular Corre ON MV.ModeloVehicularId = Corre.ModeloVehicularId
WHERE MV.Activo = 1 AND Corre.Activo = 1 AND DblCeroVeces > 0
ORDER BY MV.ModeloVehicularId
";
            using (SqlConnection connection = new SqlConnection(connectionString)) {
                DataTable dt = new DataTable();
                try {
                    using (SqlCommand command = new SqlCommand(query, connection)) {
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
        
        public string InsertarCorrespondenciaVehicular(int ModeloVehicular, int TablaMaestra, int Catalogo) {
            #region store Insertar [Vehiculos].[CorrespondenciaVehicular]
            string query = $"{ModeloVehicular}\n{TablaMaestra}\n{Catalogo}";
            string respuesta;
            DataTable dtQuery = new DataTable();
            /*using (SqlConnection connection = new SqlConnection(Conexion ())) {
                try {
                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                        dataAdapter.Fill(dtQuery);
                    }
                } catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }    
            }*/
            //MessageBox.Show($"Se ejecuta query {query}\n en {connectionString}");
            try {
                respuesta = dtQuery.Rows[0]["Respuesta"].ToString();
            }catch {
                respuesta = "respuesta";
            }
            return respuesta;
            #endregion
        }
    }
}
