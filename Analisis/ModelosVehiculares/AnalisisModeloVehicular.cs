using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CorrespondenciaVehicular.BDD;
using CorrespondenciaVehicular.Forms.frmModeloVehicular;

namespace CorrespondenciaVehicular.Analisis {
    class AnalisisModeloVehicular  {
        public DataTable dtMarca (string BuscarMarca) {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.stGetMarca(BuscarMarca);
        }

        public DataTable dtSubmarca(string Marca) {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.stGetSubmarca(Marca);
        }

        public DataTable dtMotorDiesel(string Marca, string SubMarca) {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getMotorDieselByMarca(Marca,SubMarca);
        }
        public DataTable dtConvertidores() {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getConvertidores();
        }
        public DataTable dtCarroceria() {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getCarroceria();
        }
        public DataTable dtCategoriaVehiculo() {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getCategoriaVehiculo();
        }
        public DataTable dtCertificadosPlantaVehiculos() {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getCertificadosPlantaVehiculos();
        }
        public DataTable dtCombustibles() {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getCombustibles();
        }
        public DataTable dtExentos() {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getExentos();
        }

        public DataTable dtTraccion() {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getTraccion();
        }
        public DataTable dtProtocoloVerificacion() {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getProtocoloVerificacion();
        }
        public DataTable dtProtocoloObd(string TipoObd) {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getProtocoloObd(TipoObd);
        }
        public DataTable dtTipoObd () {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.getTipoObd();
        }

        public DataTable dtFMV(string Marca, string SubMarca) {
            BDDModeloVehicular mv = new BDDModeloVehicular();
            return mv.GetFMV(Marca,SubMarca);
        }

    }
}
