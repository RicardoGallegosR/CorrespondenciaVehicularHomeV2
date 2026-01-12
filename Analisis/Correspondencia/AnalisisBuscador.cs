using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using CorrespondenciaVehicular.BDD.Correspondencia;
using CorrespondenciaVehicular.Mensajes;

namespace CorrespondenciaVehicular.Analisis.Correspondencia {
    class AnalisisBuscador {
        private Buscador B = new Buscador();
        private Mensajes_ m = new Mensajes_();
        private string pattern = @"^[a-zA-Z\d-_. ]*$";


        public DataTable dgvUpdate (string Marca, string SubMarcas){
           return B.getCorrespondencia(Marca, SubMarcas);
        }

        public TextBox validacion(TextBox txt) {
            bool esValido;
            esValido = Regex.IsMatch(txt.Text, pattern);
            if (esValido) {
                txt.Text = txt.Text.ToUpper();
                txt.SelectionStart = txt.Text.Length;
            } else {
                txt.Text = "";
                m.MensajeError("No cumple con el formato,\nsolo se admiten caracteres Alfanúmericos\ny los caracteres . - _");
            }
            return txt;
        }

    }
}
