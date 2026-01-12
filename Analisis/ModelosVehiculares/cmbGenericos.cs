using System.Data;
using System.Drawing;
using System.Windows.Forms;


namespace CorrespondenciaVehicular.Analisis.ModelosVehiculares{
    class cmbGenericos{
        public string resetCmb() {
            return "------------------------";
        }
        public string OtraOpcion() {
            return "OTRO";
        }

        public ComboBox cmbReset (ComboBox cmb, DataTable dt, string columna) {
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Items.Clear();
            if (dt.Rows.Count == 1) {
                cmb.Items.Insert(0, dt.Rows[0][columna].ToString());
                cmb.SelectedIndex = 0;
            } else {
                cmb.Items.Insert(0, resetCmb());
                cmb.SelectedIndex = 0;
                foreach (DataRow row in dt.Rows) {
                    cmb.Items.Add(row[columna].ToString());
                }
            }
            cmb.Items.Add(OtraOpcion());
            return cmb;
        }



        public ComboBox cmbBloquear (ComboBox cmb) {
            cmb.Items.Clear();
            cmb.Enabled = false;
            cmb.BackColor = Color.LightGray;
            cmb.ForeColor = Color.DarkGray;
            cmb.DropDownStyle = ComboBoxStyle.Simple;
            return cmb;
        }
        public ComboBox cmbDesbloquear (ComboBox cmb) {
            cmb.Enabled = true;
            cmb.BackColor = Color.White;
            cmb.ForeColor = Color.Black;
            cmb.DropDownStyle = ComboBoxStyle.DropDown;
            return cmb;
        }
    }
}
