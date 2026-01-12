# Aplicaci�n 'Correspondencia Vehicular'
---


Reglas:

	* Contar cuantos registros con 00 por una y dos ocasiones hay en sivev, mostrar la cantidad 
	   y en un gridview los registros con la posibilidad de ordenar por un campo especifico.
	* Al archivo dbf, antes de hacer cualquier actualizaci�n, crear una copia del original 
	   con el nombre t_maestr_BK_FABRICATES.dbf.
	
	* La primer actualizaci�n al archivo t_maestr.dbf es en el campo "REF_00" con el valor cero.
	* Para actualizar el campo "REF_00" del archivo t_maestr.dbf, se deberan comparar los campos: 
		* TablaMaestraId
		* Cilindros
		* ModeloInicial
		* ModeloFinal (dejarlo preparado para aumentar las condicionales). 
	- Para la Marca se necesitan los catalogos.
	* Los que sean candidatos al 00 y no cumplan las condiciones, mostrarlos en un gridview.
	* Si no diferencias proceder a actualizar, de lo contrario no se actualiza ningun registro.