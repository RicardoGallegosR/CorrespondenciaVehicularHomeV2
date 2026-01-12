using System;
using System.Data;
using CorrespondenciaVehicular.Mensajes;
using SpreadsheetLight;

namespace CorrespondenciaVehicular.Excel {
    class Save{
        Mensajes_ m = new Mensajes_();
        public void LoadData(string pathSave, DataTable dtExcel) {
            try {
                SLDocument osDocument = new SLDocument();
                osDocument.ImportDataTable(1, 1, dtExcel, true);
                osDocument.SaveAs(pathSave);
            }catch (Exception ex) {
                m.MensajeError($"Correspondencia.Excel\n{ex.Message}");
            }
        }
    }
}
