using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CorrespondenciaVehicular.BDD.Correspondencia;
using CorrespondenciaVehicular.Excel;
using CorrespondenciaVehicular.Forms.frmOtros;
using CorrespondenciaVehicular.Mensajes;


namespace CorrespondenciaVehicular.Analisis.Correspondencia {
    class AnalisisInsertar {
        #region Variables iniciales 
        private Insertar CI = new Insertar ();
        private Mensajes_ m = new Mensajes_();
        private int answer;
        #endregion

        public void iCorrespondencia (int ModeloVehicularId, int TablaMaestraId, int CatalogoVehicularId = 0) {
            #region Insertar Correspondencia Vehicular
            DataTable dt = new DataTable();
            dt = CI.setCorrespondenciaVehicular(ModeloVehicularId, TablaMaestraId, CatalogoVehicularId);
            answer = Convert.ToInt32(dt.Rows[0]["Respuesta"]);
            if (answer == 0) {
                m.MensaInformation($"Registro ModeloVehicularId {ModeloVehicularId}, TablaMaestraID {TablaMaestraId} agregado.");
            } else if (answer == 1) {
                int ErrorSeverity = Convert.ToInt32(dt.Rows[0]["ErrorSeverity"]),
                        ErrorState = Convert.ToInt32(dt.Rows[0]["ErrorState"]);
                string ErrorMessage = dt.Rows[0]["ErrorMessage"].ToString();
                m.MensajeError($"ERROR INSESPERADO PARA\nModeloVehicularId {ModeloVehicularId}\nTablaMaestraID {TablaMaestraId}\nCOMUNIQUESE CON SU ADMINISTRADOR.");
            } else if (answer == 2) {
                m.MensaInformation($"Registro ModeloVehicularId {ModeloVehicularId}, TablaMaestraID {TablaMaestraId} activado.");
            } else if (answer == 3) {
                m.MensaInformation($"Registro ModeloVehicularId {ModeloVehicularId}, TablaMaestraID {TablaMaestraId} previamente agregado.");
            } else if (answer == 4) {
                m.MensajeWarning($"Resgistro {TablaMaestraId} previamente agregado.");
            } else if (answer == 5) {
                m.MensajeWarning($"Resgistro {ModeloVehicularId} previamente agregado.");
            }
            #endregion
        }

        #region SaveExel
        public void SaveExcel (string path, DataTable dt) {
            Save sa = new Save();
            sa.LoadData(path, dt);
        }
        #endregion

        #region InsercionesMasivas
        public void InsercionesMasivas (DataTable dt) {
            int numeroColumnas = dt.Columns.Count;
            string MVId = "ModeloVehicularId", TMId="TablaMaestraId", CVId="CatalogoVehicularId";

            #region Validacion de numero de filas
            if (dt.Rows.Count < 2) {
                m.MensajeError("Error en la lectura del archivo o no cuenta con el minimo necesario (de 2 filas), para insertar masivamente.");
                return;
            }
            #endregion

            #region Validacion de numero de columnas 
            if (!(numeroColumnas == 2 | numeroColumnas == 3)) {
                m.MensajeError(
                    "El archivo excel solo debe de contener de 2 columnas:\n" +
                    $" - {MVId}\n" +
                    $" - {TMId}\n" +
                    $" - Opcionalmente una tercer columna {CVId}\n" +
                    $"\nEn caso de agregar {CVId} debera de agregar todos sus posibles valores.");
                return;
            }
            #endregion

            #region Validacion de nombre de columnas
            bool a = (ExisteColumna(dt, MVId) & ExisteColumna(dt, TMId) & numeroColumnas == 2),
                 b = ((ExisteColumna(dt, MVId) & ExisteColumna(dt, TMId) & ExisteColumna(dt, CVId)) & numeroColumnas == 3);
            if (!(a | b)) {
                m.MensajeError(
                   $"Compruebe el nombre de las columnas deben ser:\n" +
                   $" - {MVId}\n" +
                   $" - {TMId}\n" +
                   $" - {CVId} (opcional)\n" +
                   $"Y vuelva a intentarlo.");
                return;
            }
            #endregion

            #region Validacion de tipo de dato de Columnas

            #region Si el excel es chafa cambia el tipo de dato
            dt.Columns.Add("ModeloVehicularId_", typeof(int));
            dt.Columns.Add("TablaMaestraId_", typeof(int));
            dt.Columns.Add("CatalogoVehicular_", typeof(int));

            foreach (DataRow row in dt.Rows) {
                row["ModeloVehicularId_"] = Convert.ToInt32(row[MVId].ToString()); 
                row["TablaMaestraId_"] = Convert.ToInt32(row[TMId].ToString());
                if (dt.Columns.Contains(CVId)) {
                    row["CatalogoVehicular_"] = Convert.ToInt32(row[CVId].ToString());
                }
            }
            dt.Columns.Remove(MVId);
            dt.Columns.Remove(TMId);

            if (dt.Columns.Contains(CVId)) {
                dt.Columns.Remove(CVId);
                dt.Columns["CatalogoVehicular_"].ColumnName = CVId;
            }
            dt.Columns["TablaMaestraId_"].ColumnName = TMId;
            dt.Columns["ModeloVehicularId_"].ColumnName = MVId;
            #endregion

            if (!(IsInt(dt, MVId) & IsInt(dt, TMId)) &
                (numeroColumnas == 2 | (numeroColumnas == 3 & IsInt(dt, CVId))
                )) {
                m.MensajeError(
                    $"Compruebe el tipo de dato de las columnas debe ser\n" +
                    $" - INT " +
                    $"{dt.Columns[MVId].DataType} " +
                    $"{dt.Columns[TMId].DataType}"
                );
                return;
            }
            #endregion

            #region Validacion de existencia en la BDD
            DataTable dtBDD = new DataTable();
            dtBDD = CI.getCorrespondenciaAll();

            DataTable dtComparacion = new DataTable();

            dtComparacion.Columns.Add("Index", typeof(int));
            dtComparacion.Columns.Add("ValorDuplicado", typeof(int));
            dtComparacion.Columns.Add("Columna");


            HashSet<object> uniqueValuesMVId = new HashSet<object>(dtBDD.AsEnumerable().Select(row => row[MVId]));
            HashSet<object> uniqueValuesTMId = new HashSet<object>(dtBDD.AsEnumerable().Select(row => row[TMId]));
            int indice = 0;
            foreach (DataRow row in dt.Rows) {
                if (uniqueValuesMVId.Contains(row[MVId])) {
                    DataRow resultadoRow = dtComparacion.NewRow();
                    resultadoRow["Index"] = indice;
                    resultadoRow["ValorDuplicado"] = row[MVId];
                    resultadoRow["Columna"] = MVId;
                    dtComparacion.Rows.Add(resultadoRow);
                    if (uniqueValuesTMId.Contains(row[TMId])) {
                        DataRow resultadoRow2 = dtComparacion.NewRow();
                        resultadoRow2["Index"] = indice;
                        resultadoRow2["ValorDuplicado"] = row[TMId];
                        resultadoRow2["Columna"] = TMId;
                        dtComparacion.Rows.Add(resultadoRow2);
                    }
                } else if (uniqueValuesTMId.Contains(row[TMId])) {
                    DataRow resultadoRow = dtComparacion.NewRow();
                    resultadoRow["Index"] = indice;
                    resultadoRow["ValorDuplicado"] = row[TMId];
                    resultadoRow["Columna"] = TMId;
                    dtComparacion.Rows.Add(resultadoRow);
                }
                indice++;
            }

            if (dtComparacion.Rows.Count != 0) {
                m.MensajeWarning("Se detectaron valores repetidos corríjalos he intentelo de nuevo.");
                frmViewTable VT = new frmViewTable();
                VT.dt = dtComparacion;
                VT.ShowDialog();
                return;
            }
            #endregion

            m.MensaInformation("Validaciones aprobadas.\nComenzando a guardar los nuevos datos");
            #region Insercion a la BDD (salto de fe)
            CI.setMasivoCorrespondencia(dt);
            #endregion
            m.MensaInformation("Se guardaron registros con exito");
        }
        #endregion

        #region Funciones logicas rompepelotas. Sirven para la existencia de columnas y tipos de datos
        private bool ExisteColumna(DataTable dt, string Columna) {
            return dt.Columns.Contains(Columna);
        }
        private bool IsInt(DataTable dt, string Columna) {
            if (dt.Columns.Contains(Columna)) {
                return dt.Columns[Columna].DataType == typeof(int);
            }
            return false;
        }
        #endregion

    }
}
                                        