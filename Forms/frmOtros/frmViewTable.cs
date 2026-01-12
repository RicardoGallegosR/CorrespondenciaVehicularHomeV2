using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CorrespondenciaVehicular.Forms.frmOtros{
    public partial class frmViewTable:Form {
        public DataTable dt = new DataTable();

        public frmViewTable() {
            InitializeComponent();
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ViewTable_Load(object sender, EventArgs e) {
            dataGridView1.DataSource = dt;
        }
    }
}
