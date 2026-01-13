
using CorrespondenciaVehicular.BDD;
using CorrespondenciaVehicular.DBF;
using CorrespondenciaVehicular.Forms;
using CorrespondenciaVehicular.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CorrespondenciaVehicular.Analisis {
    class ComparacionTablaMaestraCatalogos {
        #region Cosas utiles
        private DataTable dtBDD = new DataTable();
        private DataTable dtDBF = new DataTable();
        private Consulta getBDD = new Consulta();
        private readDBF rd = new readDBF();
        private BackupBDF bk = new BackupBDF();
        private saveDBF sdbf = new saveDBF();

        private int unoTblMaestr, dosTblMaestr, unoDBF, dosDBF;
        private string path, pathBk, archivo, IDDBF2, IDDBF3;
        #endregion

        public DataTable GetBDD () {
            #region GetBDD
            dtBDD = getBDD.storeICorrespondenciaVehicular();
            unoTblMaestr = 0;
            dosTblMaestr = 0;
            foreach (DataRow row in dtBDD.Rows) {
                if (Convert.ToInt32(row["DblCeroVeces"]) == 1) {
                    unoTblMaestr++;
                } else if (Convert.ToInt32(row["DblCeroVeces"]) == 2) {
                    dosTblMaestr++;
                } else {
                    continue;
                }
            }
            #endregion
            return dtBDD;
        }

        public DataTable  GetDBF (string pathFile, DataTable dtBDD) {
            #region GetDBF
            path = Path.GetDirectoryName(pathFile);
            archivo = Path.GetFileName(pathFile);
            DataTable dtFaltantes = new DataTable();
            DataTable dtNULL = new DataTable();

            if (archivo.Equals("t_maestr.dbf")) {
                try {
                    bk.BkDBF($@"{path}\{archivo}");
                    dtDBF = rd.ReadDBF(path, archivo);
                    if (dtDBF.Columns.Count == 47) {
                        return dtDBF;
                    }
                    MessageBox.Show($"Debe de ser la TM grande >:v");
                } catch (Exception ex) {
                    bk.ResetDBF(pathFile);
                    MessageBox.Show(ex.Message);
                }
            } else {
                MessageBox.Show($"Archivo no valido");
            }
            return null;
            #endregion
        }


        public void GetDBFToCsv(string pathFile) {
            #region GetDBF
            var reader = new readDBF(); // instancia
            DataTable dt = reader.ReadDBF(  path: Path.GetDirectoryName(pathFile) ?? "",
                                            archivo: Path.GetFileName(pathFile) ?? "");
            string csvGenerado = CsvUtil.DataTableToCsvFile(dt, pathFile);
            #endregion
        }



        public void BddVSDbf (DataTable dtBDD, DataTable dtDBF, string pathFile) {

            path = Path.GetDirectoryName(pathFile);
            pathBk = Path.GetDirectoryName(path);
            archivo = Path.GetFileName(pathFile);
            try {

                bk.BkDBF($@"{path}\{Path.GetFileName(pathFile)}");
                sdbf.ResetToZero($@"{path}\{Path.GetFileName(pathFile)}");

                #region Creación de DataTables y configuración de Columnas 
                DataTable dtError = new DataTable();
                
                //Visual
                dtError.Columns.Add("ID", typeof(int));
                dtError.Columns.Add("TM_REF_00", typeof(int));
                dtError.Columns.Add("TM_CILINDROS", typeof(int));
                dtError.Columns.Add("TM_CILINDRADA", typeof(int));
                dtError.Columns.Add("TM_ANO_DESDE", typeof(int));
                dtError.Columns.Add("TM_ANO_HASTA", typeof(int));
                dtError.Columns.Add("TipoObdId", typeof(int));
                dtError.Columns.Add("TM_COMB_ORIG", typeof(int));
                dtError.Columns.Add("TM_PROTOCOLO", typeof(int));



                DataTable dtREF_00 = new DataTable();
                DataTable dtCILINDROS = new DataTable();
                DataTable dtCILINDRADA = new DataTable();
                DataTable dtANO_DESDE = new DataTable();
                DataTable dtANO_HASTA = new DataTable();
                DataTable dtOBD = new DataTable();
                DataTable dtCOMB_ORIG = new DataTable();
                DataTable dtPROTOCOLO = new DataTable();


                dtREF_00.Columns.Add("ID", typeof(int));
                dtREF_00.Columns.Add("DblCeroVeces", typeof(int));
                dtCILINDROS.Columns.Add("ID", typeof(int));
                dtCILINDROS.Columns.Add("TM_CILINDROS", typeof(int));
                dtCILINDRADA.Columns.Add("ID", typeof(int));
                dtCILINDRADA.Columns.Add("TM_CILINDRADA", typeof(int));
                dtANO_DESDE.Columns.Add("ID", typeof(int));
                dtANO_DESDE.Columns.Add("TM_ANO_DESDE", typeof(int));
                dtANO_HASTA.Columns.Add("ID", typeof(int));
                dtANO_HASTA.Columns.Add("TM_ANO_HASTA", typeof(int));
                dtOBD.Columns.Add("ID", typeof(int));
                dtOBD.Columns.Add("TipoObdId", typeof(int));
                dtCOMB_ORIG.Columns.Add("ID", typeof(int));
                dtCOMB_ORIG.Columns.Add("TM_COMB_ORIG", typeof(int));
                dtPROTOCOLO.Columns.Add("ID", typeof(int));
                dtPROTOCOLO.Columns.Add("TM_PROTOCOLO", typeof(int));
                #endregion
                /*
                foreach (DataColumn colum in dtDBF.Columns) {
                   Console.WriteLine(colum.ColumnName);
                }*/
                
                foreach (DataRow row in dtDBF.Rows) {
                    DataRow[] rows2 = dtBDD.Select($"TM='{Convert.ToInt32(row["ID"])}'");

                    if (rows2.Length > 0) {
                        foreach (DataRow selectedRow in rows2) {
                            dtREF_00.Rows.Add(selectedRow["TM"], selectedRow["DblCeroVeces"]);

                            if (row["CILINDROS"] != selectedRow["Cilindros"]) {
                                dtCILINDROS.Rows.Add(selectedRow["TM"], selectedRow["Cilindros"]);
                            }

                            if (row["CILINDRADA"] != selectedRow["Cilindrada"]) {
                                dtCILINDRADA.Rows.Add(selectedRow["TM"], selectedRow["Cilindrada"]);
                            }

                            if (row["ANO_DESDE"] != selectedRow["ModeloI"]) {
                                dtANO_DESDE.Rows.Add(selectedRow["TM"], selectedRow["ModeloI"]);
                            }
                            if (row["ANO_HASTA"] != selectedRow["ModeloF"]) {
                                dtANO_HASTA.Rows.Add(selectedRow["TM"], selectedRow["ModeloF"]);
                            }

                            dtOBD.Rows.Add(selectedRow["TM"], selectedRow["TipoObdId"]);
                            dtCOMB_ORIG.Rows.Add(selectedRow["TM"], selectedRow["CombId"]);
                            dtPROTOCOLO.Rows.Add(selectedRow["TM"], selectedRow["ProtoVId"]);
                        }
                    }
                    else {
                        dtError.Rows.Add(row["ID"],row["REF_00"], row["CILINDROS"],row["CILINDRADA"],row["ANO_DESDE"],row["ANO_HASTA"],row["OBD"],row["COMB_ORIG"],row["PROTOCOLO"]);
                    }
                }


                #region Visualización de Errores
                if (dtError.Rows.Count != 0) {
                    Errores er = new Errores();
                    if (dtError.Rows.Count > 0) {
                        er.dtErrores = dtError;
                        er.ResetForm_DobleError();
                        er.txtErrores = "Registros no encontrados en la BDD, asegurese de tener la version más reciente";
                        er.btnActivo = true;
                    } else {
                        er.dtErrores = dtError;
                        er.ResetForm_Dublicados();
                        er.txtErrores = "Registros no encontrados en el DBF, asegurese de tener la version más reciente";
                        er.txtDublicados = "Se han detectado las siguientes inconsistencias entre la comparación de la tabla Modelos Vehiculares y el archivo DBF de Tabla Maestra";
                        er.btnActivo = true;
                    }
                    er.pathFile = pathFile;
                    er.dtREF_00 = dtREF_00;
                    er.ShowDialog();
                    #endregion
                }


                updateREF_00(dtREF_00, pathFile);
                updateOBD(dtOBD, pathFile);
                updateCOMB_ORIG(dtCOMB_ORIG, pathFile); 
                updatePROTOCOLO(dtPROTOCOLO, pathFile);
                updateModeloCC(dtCILINDROS, dtCILINDRADA, dtANO_DESDE, dtANO_HASTA, pathFile);




            }
            catch (Exception ex) {
                bk.ResetDBF($@"{path}\{Path.GetFileName(pathFile)}");
                MessageBox.Show($"Error en dterror\n{ex.Message}");
            }
        }



        private async void updateREF_00(DataTable dt, string pathFile) {
            #region Actualizar los valores de REF_00
            MessageBox.Show("Se actualizaran los registros REF_00 en el archivo t_maestr.");

            try {
                string path = Path.GetDirectoryName(pathFile);
                List<string> idDBF2 = new List<string>();
                List<string> idDBF3 = new List<string>();
                List<string> idDBF4 = new List<string>();

                // Iterar sobre las filas para clasificar por REF_00
                foreach (DataRow row in dt.Rows) {
                    int refValue = Convert.ToInt32(row["DblCeroVeces"]);
                    string id = row["ID"].ToString();

                    if (refValue == 1) {
                        idDBF2.Add(id);
                    } else if (refValue == 2) {
                        idDBF3.Add(id);
                    }else if (refValue == 3) {
                        idDBF4.Add(id);
                    }
                }
                string idsDBF2 = string.Join(",", idDBF2);
                string idsDBF3 = string.Join(",", idDBF3);
                string idsDBF4 = string.Join(",", idDBF4);


                string filePath = Path.Combine(path, Path.GetFileName(pathFile));
                await sdbf.fastUpdate(filePath, idsDBF2, 2);
                await sdbf.fastUpdate(filePath, idsDBF3, 3);
                await sdbf.fastUpdate(filePath, idsDBF4, 4);

                MessageBox.Show("Registros REF_00 en el archivo t_maestr actualizados.");
                
            } catch (Exception ex) {
                MessageBox.Show($"Ocurrió un error: {ex.Message}");
            } 
        #endregion
        }
        private void updateOBD(DataTable dt, string pathFile) {
            #region Actualizar los valores de OBD
            MessageBox.Show("Se actualizaran los registros OBD en el archivo t_maestr.");

            try {
                string path = Path.GetDirectoryName(pathFile);
                List<string> idOBD0 = new List<string>();
                List<string> idOBDI = new List<string>();
                List<string> idOBDII = new List<string>();
                List<string> idEOBD = new List<string>();

                // Iterar sobre las filas para clasificar por TipoObdId
                foreach (DataRow row in dt.Rows) {
                    int refValue = Convert.ToInt32(row["TipoObdId"]);
                    string id = row["ID"].ToString();

                    if (refValue == 0) {
                        idOBD0.Add(id);
                    } else if (refValue == 1) {
                        idOBDI.Add(id);
                    } else if (refValue == 7) {
                        idEOBD.Add(id);
                    } else {
                        idOBDII.Add(id);
                    }
                }
                string idsOBD0 = string.Join(",", idOBD0);
                string idsOBDI = string.Join(",", idOBDI);
                string idsOBDII = string.Join(",", idOBDII);
                string idsEOBD = string.Join(",", idEOBD);


                string filePath = Path.Combine(path, Path.GetFileName(pathFile));
                sdbf.fastUpdateOBD(filePath, idsOBD0,idsOBDI,idsOBDII,idsEOBD, "OBD");
                //sdbf.fastUpdateOBD2(filePath, idsOBD0, idsOBDI, idsOBDII, idsEOBD, "OBD");
                MessageBox.Show("Registros OBD en el archivo t_maestr actualizados.");

            } catch (Exception ex) {
                MessageBox.Show($"Ocurrió un error: {ex.Message}");
            }
            #endregion
        }
        private void updateCOMB_ORIG(DataTable dt, string pathFile) {
            #region Actualizar los valores de REF_00
            MessageBox.Show("Se actualizaran los registros COMB_ORIG en el archivo t_maestr.");

            try {
                string path = Path.GetDirectoryName(pathFile);
                List<string> idGAS = new List<string>();
                List<string> idDIESEL = new List<string>();
                List<string> idLP = new List<string>();
                List<string> idNC = new List<string>();
                List<string> idHIBRIDO = new List<string>();
                List<string> idELECTRICO = new List<string>();

                // Iterar sobre las filas para clasificar por COMB_ORIG
                foreach (DataRow row in dt.Rows) {
                    int refValue = Convert.ToInt32(row["TM_COMB_ORIG"]);
                    string id = row["ID"].ToString();

                    if (refValue == 1) {
                        idGAS.Add(id);
                    } else if (refValue == 2) {
                        idDIESEL.Add(id);
                    } else if (refValue == 3) {
                        idLP.Add(id);
                    } else if (refValue == 4) {
                        idNC.Add(id);
                    } else if (refValue == 5) {
                        idHIBRIDO.Add(id);
                    } else if (refValue == 6) {
                        idELECTRICO.Add(id);
                    }
                }
                string idsGAS = string.Join(",", idGAS);
                string idsDIESEL = string.Join(",", idDIESEL);
                string idsLP = string.Join(",", idLP);
                string idsNC = string.Join(",", idNC);
                string idsHIBRIDO = string.Join(",", idHIBRIDO);
                string idsELECTRICO = string.Join(",", idELECTRICO);


                string filePath = Path.Combine(path, Path.GetFileName(pathFile));
                sdbf.fastUpdateCOMB_ORIG(filePath, idsGAS, idsDIESEL, idsLP, idsNC, idsHIBRIDO, idsELECTRICO);
                MessageBox.Show("Registros COMB_ORIG en el archivo t_maestr actualizados.");

            } catch (Exception ex) {
                MessageBox.Show($"Ocurrió un error: {ex.Message}");
            }
            #endregion
        }


        private void updatePROTOCOLO(DataTable dt, string pathFile) {
            #region Actualizar los valores de PROTOCOLO
            MessageBox.Show("Se actualizaran los registros PROTOCOLO en el archivo t_maestr.");

            try {
                string path = Path.GetDirectoryName(pathFile);
                List<string> idPDinamica = new List<string>();
                List<string> idPEstaica = new List<string>();
                List<string> idPDieselEstatica = new List<string>();
                List<string> idFastPass = new List<string>();

                // Iterar sobre las filas para clasificar por COMB_ORIG
                foreach (DataRow row in dt.Rows) {
                    int refValue = Convert.ToInt32(row["TM_PROTOCOLO"]);
                    string id = row["ID"].ToString();

                    if (refValue == 1) {
                        idPDinamica.Add(id);
                    } else if (refValue == 2) {
                        idPEstaica.Add(id);
                    } else if (refValue == 3) {
                        idPDieselEstatica.Add(id);
                    } else if (refValue == 4) {
                        idFastPass.Add(id);
                    } 
                }

                string idsPDinamica = string.Join(",", idPDinamica);
                string idsPEstaica = string.Join(",", idPEstaica);
                string idsPDieselEstatica = string.Join(",", idPDieselEstatica);
                string idsFastPass = string.Join(",", idFastPass);


                //Console.WriteLine($"{idsPDinamica}\n{idsPEstaica}\n{idsPDieselEstatica}\n{idsFastPass}");
                string filePath = Path.Combine(path, Path.GetFileName(pathFile));
                sdbf.fastUpdatePROTOCOLO(filePath, idsPDinamica, idsPEstaica, idsPDieselEstatica, idsFastPass);
                MessageBox.Show("Registros PROTOCOLO en el archivo t_maestr actualizados.");

            } catch (Exception ex) {
                MessageBox.Show($"Ocurrió un error: {ex.Message}");
            }
            #endregion
        }

        private void updateModeloCC(DataTable dtCILINDROS, DataTable dtCILINDRADA, DataTable dtANO_DESDE, DataTable dtANO_HASTA,  string pathFile) {
            #region Actualizar los valores diferentes de cilindros, cilindrada, modelo inicial y final
            MessageBox.Show("Se actualizaran los registros PROTOCOLO en el archivo t_maestr.");

            try { 
                
                MessageBox.Show("Se actualizaran los registros CILINDROS en el archivo t_maestr.");
                ProcessGroupedData(pathFile, dtCILINDROS, "TM_CILINDROS", "CILINDROS");
                MessageBox.Show("Registros CILINDROS en el archivo t_maestr actualizados.");
                
                
                MessageBox.Show("Se actualizaran los registros CILINDRADA en el archivo t_maestr.");
                ProcessGroupedData(pathFile, dtCILINDRADA, "TM_CILINDRADA", "CILINDRADA");
                MessageBox.Show("Registros CILINDRADA en el archivo t_maestr actualizados.");
                
                
                MessageBox.Show("Se actualizaran los registros ANO_DESDE en el archivo t_maestr.");
                ProcessGroupedData(pathFile, dtANO_DESDE, "TM_ANO_DESDE", "ANO_DESDE");
                MessageBox.Show("Registros ANO_DESDE en el archivo t_maestr actualizados.");
                

                MessageBox.Show("Se actualizaran los registros ANO_HASTA en el archivo t_maestr.");
                ProcessGroupedData(pathFile, dtANO_HASTA, "TM_ANO_HASTA", "ANO_HASTA");
                MessageBox.Show("Registros ANO_HASTA en el archivo t_maestr actualizados.");

            } catch (Exception ex) {
                MessageBox.Show($"Ocurrió un error: {ex.Message}");
            }
            #endregion
        }


        public void ProcessGroupedData(string path, DataTable dt, string groupColumnName, string columnaTM) {
            
            var groupedData = dt.AsEnumerable()
                .GroupBy(row => row.Field<int>(groupColumnName)) 
                .ToList();

            foreach (var group in groupedData) {
                int valor = group.Key; 
                List<string> idList = group.Select(row => row.Field<int>("ID").ToString()).ToList();
                string ids = string.Join(",", idList);
                sdbf.fastUpdate(path, ids, valor, columnaTM);
            }
        }

    }
}
