using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorrespondenciaVehicular.BDD.Connection {
    class Conexion {
        public string ConnectionBDD(string server = @"192.168.16.8", string database = "SIVEV") {
            return $"Data Source={server};Initial Catalog={database};User ID=SivevCentros;Password=CentrosSivev;";
        }
    }
}
