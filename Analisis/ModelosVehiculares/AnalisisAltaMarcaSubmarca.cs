using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Data;
using CorrespondenciaVehicular.BDD.ModelosVehiculares;

namespace CorrespondenciaVehicular.Analisis{
    class AnalisisAltaMarcaSubmarca {
        private string regrexMarca = @"^[A-Z\d-_.]*$";

        private MarcasSubmarca ms = new MarcasSubmarca();


        public DataTable dtSubmarcasMarcas(string Marca, string SubMarca) {          
             return ms.GetSubmarcasMarcas(Marca, SubMarca);
        }
        public DataTable dtMarcasSubmarcas(string Marca, string SubMarca) {
            return ms.GetMarcasSubmarcas(Marca, SubMarca);
        }

        public int Insertar (string text) {
            int Resultado = 1;
            bool esValido = Regex.IsMatch(text, regrexMarca);
            if (esValido) {
                Resultado = Convert.ToInt32(ms.INSERTAR_MARCA(text).Rows[0]["Respuesta"]);
            }
            return Resultado;
        }
    }
}
