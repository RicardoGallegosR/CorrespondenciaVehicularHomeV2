using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Correspondencia;
using CorrespondenciaVehicular.Mensajes;

namespace CorrespondenciaVehicular.Analisis.Correspondencia {
    class AnalisisDesactivar {
        private Desactivar D = new Desactivar();
        private Mensajes_ m = new Mensajes_();
        public void Desactivar(int ModeloVehicularId, int TablaMaestraId) {
            Respuesta (D.spCorrespondenciaVehicularDesactivar(ModeloVehicularId, TablaMaestraId), ModeloVehicularId, TablaMaestraId);
        }

        private void Respuesta(DataTable dt, int ModeloVehicularId, int TablaMaestraId) {
            int answer = Convert.ToInt32(dt.Rows[0]["Respuesta"]);

            if (answer == 0) {
                m.MensajeWarning($"Resgistro Modelo Vehicular {ModeloVehicularId}, Tabla Maestra {TablaMaestraId} no encontrado.");
            } else if (answer == 1) {
                int     ErrorSeverity   = Convert.ToInt32(dt.Rows[0]["ErrorSeverity"]),
                        ErrorState      = Convert.ToInt32(dt.Rows[0]["ErrorState"]);
                string  ErrorMessage    = dt.Rows[0]["ErrorMessage"].ToString();
                m.MensajeError($"ERROR INSESPERADO PARA\nModeloVehicularId {ModeloVehicularId}\n TablaMaestraID {TablaMaestraId}\nCOMUNIQUESE CON SU ADMINISTRADOR.");
                m.MensajeError($"{ErrorMessage}\n{ErrorSeverity}\n{ErrorState}");
            } else if (answer == 2) {
                m.MensaInformation($"Registro Modelo Vehicular {ModeloVehicularId}, Tabla Maestra {TablaMaestraId} DESACTIVADO.");
            } else if (answer == 3) {
                m.MensaInformation($"Registro Modelo Vehicular {ModeloVehicularId}, Tabla Maestra {TablaMaestraId} DESACTIVADO.");
            } 
        }
    }
}
