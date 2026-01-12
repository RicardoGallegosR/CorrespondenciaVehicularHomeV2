using System.Windows.Forms;

namespace CorrespondenciaVehicular.Mensajes {
    class Mensajes_ {
        public void MensajeError(string Mensaje) {
            MessageBox.Show(
                    Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public void MensajeWarning (string Mensaje) {
            MessageBox.Show(
                    Mensaje, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public void MensaInformation(string Mensaje) {
            MessageBox.Show(
                    Mensaje, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
