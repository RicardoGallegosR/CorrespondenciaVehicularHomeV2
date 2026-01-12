using System.Drawing;
using System.Windows.Forms;


namespace CorrespondenciaVehicular.Analisis {
    class BloqueosDesbloqueos {
        public TextBox bloqueatTxt(TextBox txt) {
            txt.Enabled = false;
            txt.Text = "";
            txt.BackColor = SystemColors.Control;
            txt.ForeColor = SystemColors.GrayText;
            return txt;
        }
        public Button bloquearBtn(Button btn) {
            btn.Enabled = false;
            btn.BackColor = SystemColors.Control;
            btn.ForeColor = SystemColors.GrayText;
            return btn;
        }
        public TextBox desbloqueatTxt(TextBox txt) {
            txt.Enabled = true;
            txt.BackColor = SystemColors.Window;
            txt.ForeColor = SystemColors.WindowText;
            return txt;
        }
        public Button desbloquearBtn(Button btn) {
            btn.Enabled = true;
            btn.BackColor = SystemColors.Control;
            btn.ForeColor = SystemColors.ControlText;
            return btn;
        }
    }
}
