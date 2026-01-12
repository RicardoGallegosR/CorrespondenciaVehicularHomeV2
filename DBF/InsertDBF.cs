using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Data;
using System.IO;

namespace CorrespondenciaVehicular.DBF {
    class InsertDBF {
        public void InsertarM (string path, DataTable dt) {
            #region Inserciones Masivas a DBF MAMALONAS (Continua en fase de pruebas a un 95% de efectividad)
            string path2 = Path.GetDirectoryName(path),
            archivo = Path.GetFileName(path),
            connectionString = $@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={path2};Extended Properties=dBase IV;";

            using (OleDbConnection connection = new OleDbConnection(connectionString)) {
                connection.Open();

                using (OleDbCommand command = new OleDbCommand()) {
                    command.Connection = connection;
                    string columnNames = string.Join(", ", dt.Columns.Cast<DataColumn>().Select(column => column.ColumnName)),
                    placeholders = string.Join(", ", Enumerable.Repeat("?", dt.Columns.Count));

                    for (int i = 0; i < dt.Columns.Count; i++) {
                        string paramName = $"@Param{i + 1}";
                        OleDbType paramType = GetOleDbType(dt.Columns[i].DataType);
                        command.Parameters.Add(new OleDbParameter(paramName, paramType));
                    }

                    string insertQuery = $"INSERT INTO {archivo} ({columnNames}) VALUES ({placeholders})";
                    command.CommandText = insertQuery;

                    command.Transaction = connection.BeginTransaction();
                    try {
                        foreach (DataRow row in dt.Rows) {
                            foreach (DataColumn columns in dt.Columns) {
                                command.Parameters[columns.ColumnName].Value = row[columns.ColumnName];
                            }
                            command.ExecuteNonQuery();
                        }
                        command.Transaction.Commit();
                    } catch (Exception ex) {
                        command.Transaction.Rollback();
                        throw ex;
                    }
                }
            }
            #endregion
        }
        private static OleDbType GetOleDbType(Type dataType) {
            #region Obtener el tipo de dato falta checar la estructuras del tipo de dato permitidas en los DBFS y el dataTable y agregarlas
            if (dataType == typeof(int))
                return OleDbType.Integer;
            else if (dataType == typeof(string))
                return OleDbType.VarChar;
            else if (dataType == typeof(DateTime))
                return OleDbType.Date;
            throw new NotSupportedException($"El tipo de dato {dataType.Name} no tiene un mapeo a OleDbType.");
            #endregion
        }
    }
}
