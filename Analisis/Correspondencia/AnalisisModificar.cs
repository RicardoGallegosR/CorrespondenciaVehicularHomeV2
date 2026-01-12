using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CorrespondenciaVehicular.BDD.Correspondencia;
using CorrespondenciaVehicular.Mensajes;

namespace CorrespondenciaVehicular.Analisis.Correspondencia {
    class AnalisisModificar {
        #region valores iniciales
        private Modificar M = new Modificar();
        private Mensajes_ m = new Mensajes_();
        #endregion

        public void MCModeloVehicular (int ModeloVehicularId, int TablaMaestraId, int NewMVId) {
            DataTable dt = new DataTable();
            dt = M.mcModeloVehicular(ModeloVehicularId, TablaMaestraId, NewMVId);
            Respueta(Convert.ToInt32(dt.Rows[0]["Respuesta"]), ModeloVehicularId, TablaMaestraId, NewMVId);
        }
        public void MCTablaMaestra (int ModeloVehicularId, int TablaMaestraId, int NewTMId) {
            DataTable dt = new DataTable();
            dt = M.mcTablaMaestra(ModeloVehicularId, TablaMaestraId, NewTMId);
            Respueta(Convert.ToInt32(dt.Rows[0]["Respuesta"]), ModeloVehicularId, TablaMaestraId, NewTMId);
        }
        public void MCCatalogoVehiculaar(int ModeloVehicularId, int TablaMaestraId, int CatalogoVehicularId, int NewCV) {
            DataTable dt = new DataTable();
            dt = M.mcCatalogoVehicular(ModeloVehicularId, TablaMaestraId, CatalogoVehicularId, NewCV);
            Respueta(Convert.ToInt32(dt.Rows[0]["Respuesta"]), ModeloVehicularId, TablaMaestraId, NewCV);
        }
        private void Respueta (int answer, int ModeloVehicularId, int TablaMaestraId, int NewData) {
            if (answer == 0) {
                m.MensajeWarning($"ERROR NO SE ENCONTRO {ModeloVehicularId} PROPORCIONADO");
            } else if (answer == 1) {
                m.MensajeWarning($"ERROR NO SE ENCONTRO {TablaMaestraId} PROPORCIONADO");
            } else if (answer == 2) {
                m.MensajeWarning($"ERROR NO SE ENCONTRO EL REGISTRO CON {ModeloVehicularId}, {TablaMaestraId} PROPORCIONADOS ");
            } else if (answer == 3) {
                m.MensajeWarning($"ERROR EL NUEVO {NewData} YA EXISTE EN OTRO REGISTRO");
            } else if (answer == 4) {
                m.MensajeWarning("ERROR MISMO REGISTRO");
            } else if (answer == 5) {
                m.MensaInformation("REGISTRO ACTUALIZADO");
            }
        }
    }
}
