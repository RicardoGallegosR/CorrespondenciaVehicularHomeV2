using System;
using System.IO;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorrespondenciaVehicular.Utils {
    public class CsvUtil {
        public static string DataTableToCsvFile(DataTable dt, string dbfPathFile) {
            if (dt == null) throw new ArgumentNullException(nameof(dt));
            if (string.IsNullOrWhiteSpace(dbfPathFile)) throw new ArgumentException("Ruta inválida.", nameof(dbfPathFile));

            string dir = Path.GetDirectoryName(dbfPathFile) ?? "";
            string nameNoExt = Path.GetFileNameWithoutExtension(dbfPathFile);
            string csvPath = Path.Combine(dir, nameNoExt + ".csv");

            var sb = new StringBuilder();

            // Encabezados
            sb.AppendLine(string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => CsvEscape(c.ColumnName))));

            // Filas
            foreach (DataRow row in dt.Rows) {
                sb.AppendLine(string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => CsvEscape(row[c]))));
            }

            // UTF-8 con BOM para que Excel lo abra bien con acentos
            File.WriteAllText(csvPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            return csvPath; // devuelvo la ruta generada
        }

        private static string CsvEscape(object value) {
            if (value == null || value == DBNull.Value) return "";

            string s = Convert.ToString(value) ?? "";
            bool mustQuote = s.Contains(',') || s.Contains('"') || s.Contains('\n') || s.Contains('\r');

            if (s.Contains('"'))
                s = s.Replace("\"", "\"\""); // escape de comillas

            return mustQuote ? $"\"{s}\"" : s;
        }
    }
}
