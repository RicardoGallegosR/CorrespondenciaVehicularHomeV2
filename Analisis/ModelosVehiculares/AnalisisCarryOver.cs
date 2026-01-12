using System;
using System.Data;
using CorrespondenciaVehicular.BDD;
using CorrespondenciaVehicular.Mensajes;
using CorrespondenciaVehicular.BDD.ModelosVehiculares;

namespace CorrespondenciaVehicular.Analisis.ModelosVehiculares {
    class AnalisisCarryOver {
        #region Declaracion de variables
        private BDDModeloVehicular BDDMV = new BDDModeloVehicular();
        private CarryOver CO = new CarryOver();
        private Mensajes_ m = new Mensajes_();
        private DataTable dt = new DataTable();
        private int answer;
        #endregion

        #region Actualizacion de dgv
        public DataTable dgvUpdate(string Marca, string SubMarca) {
            return BDDMV.GetFMV(Marca,SubMarca);
        }
        #endregion

        #region Respuestas
        private void Respuesta (DataTable dt, int ModeloVehicularId) {
            answer = Convert.ToInt32(dt.Rows[0]["Respuesta"]);
             if (answer == 0) {
                m.MensajeError("Error inesperado");
            }else if (answer == 1) {
                m.MensaInformation($"Resgistro {ModeloVehicularId} agregado/actualizado");
            }else if (answer == 2) {
                m.MensaInformation($"Registro {ModeloVehicularId} actualizado");
            }else if (answer == 3) {
                m.MensajeWarning($"Resgistro {ModeloVehicularId} previamente agregado/actualizado");
            }
        }
        #endregion

        #region Llamar a BDD
        public void updateCO (int ModeloVehicularId, int ModeloFinall) {
            Respuesta(CO.update_CO(ModeloVehicularId, ModeloFinall), ModeloVehicularId);
            
        }
        public void updateCOI(int ModeloVehicularId, int ModeloInicial) {
            Respuesta(CO.update_COI( ModeloVehicularId, ModeloInicial), ModeloVehicularId);
        }
        public void InsertarCP(int ModeloVehicularId, int ModeloInicial, int ModeloFinal) {
            if (ModeloInicial <= ModeloFinal) {
                Respuesta(CO.insert_CP(ModeloVehicularId, ModeloInicial, ModeloFinal), ModeloVehicularId);
            } else {
                m.MensajeWarning($"El resgistro {ModeloVehicularId} debe de ingresar en Modelo Innicial una año menor a {ModeloFinal}");
            }
            
        }
        #endregion

    }
}
