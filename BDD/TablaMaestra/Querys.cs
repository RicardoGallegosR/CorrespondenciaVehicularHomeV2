namespace CorrespondenciaVehicular.BDD.TablaMaestra {
    public class Querys {
        public string Modelos () {
            return @"
SELECT 
	MV.ModeloVehicularId AS MV,Corre.TablaMaestraId AS TM, --visual
	Marca, Submarca, --visual
	 Combustible, Com.CombustibleId AS CombId, -- hay convercion
	DblCeroVeces, Cilindros, Cilindrada, -- traer tal cual
	ModeloInicial AS ModeloI, ModeloFinal AS ModeloF, --traer tal cual
	ProtocoloVerificacion AS ProtoV, -- hay convercion
	PV.ProtocoloVerificacionId AS ProtoVId, -- hay convercion
	TipoObdId-- hay convercion
FROM SIVEV.Vehiculos.ModelosVehiculares2024 MV
    INNER JOIN Sivev.Catalogos.Submarcas2024 Sm ON MV.SubmarcaId = Sm.SubmarcaId 
    INNER JOIN Sivev.Catalogos.Marcas2024 M ON Sm.MarcaId = M.MarcaId 
    INNER JOIN Sivev.Vehiculos.Carrocerias C ON MV.CarroceriaId = C.CarroceriaId 
    INNER JOIN Sivev.Vehiculos.Combustibles Com ON MV.CombustibleId = Com.CombustibleId
    INNER JOIN Sivev.Vehiculos.TiposTracciones TT ON MV.TipoTraccionId = TT.TipoTraccionId
    INNER JOIN Sivev.Vehiculos.CategoriasVehiculos CV ON MV.CategoriaVehiculoId = CV.CategoriaVehiculoId
    INNER JOIN Sivev.Verificaciones.ProtocolosVerificaciones PV ON MV.ProtocoloVerificacionId = PV.ProtocoloVerificacionId
    LEFT JOIN Sivev.Vehiculos.CorrespondenciaVehicular Corre ON MV.ModeloVehicularId = Corre.ModeloVehicularId
WHERE MV.Activo = 1 
AND Corre.Activo = 1 
ORDER BY MV.ModeloVehicularId
";
        }
    }
}
