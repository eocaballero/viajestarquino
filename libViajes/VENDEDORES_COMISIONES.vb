Imports DBUtilidades.Utilidades.Conversiones

Public Class VENDEDORES_COMISIONES
    Inherits ABMBase

    Public Shared PORCENTAJE As Double = 50
    Public Shared CUOTAS As Long = 3
    Public Sub New()
        MyBase.New("VENDEDORES_COMISIONES", "COM")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pVENDEDOR As Object, ByVal pANO As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        Dim dtAux As DataTable
        Dim drAux As DataRow

        sSQL += "SELECT DISTINCT VEN_ID AS COM_VEN_ID, CON_ANO_CONTRATO AS COM_ANO, VEN_NOMBRE, 0.0 AS COM_IMPORTE, 0.0 AS COM_PAGADO, 0.0 AS COM_SALDO "
        sSQL += "FROM CONTRATOS "
        sSQL += "INNER JOIN VENDEDORES ON CON_VEN_ID = VEN_ID AND VEN_ID = COALESCE(?pVENDEDOR, VEN_ID) "
        sSQL += "WHERE CON_ANO_CONTRATO = COALESCE(?pANO, CON_ANO_CONTRATO) "

        sSQL += "UNION DISTINCT "

        sSQL += "SELECT DISTINCT VEN_ID AS COM_VEN_ID, PAGV_ANO AS COM_ANO, VEN_NOMBRE, 0.0 AS COM_IMPORTE, 0.0 AS COM_PAGADO, 0.0 AS COM_SALDO "
        sSQL += "FROM VENDEDORES_PAGOS "
        sSQL += "INNER JOIN VENDEDORES ON PAGV_VEN_ID = VEN_ID AND VEN_ID = COALESCE(?pVENDEDOR, VEN_ID) "
        sSQL += "WHERE PAGV_ANO = COALESCE(?pANO, PAGV_ANO) "

        sSQL += "ORDER BY 2 DESC, 1 "

        oPar.Add("pVENDEDOR", pVENDEDOR)
        oPar.Add("pANO", pANO)
        
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar)
        For Each drAux In dtAux.Rows

            Dim dtDet As DataTable = SelDETALLE(drAux("COM_VEN_ID"), drAux("COM_ANO"))
            drAux("COM_IMPORTE") = XDouble(dtDet.Compute("SUM(IMPORTE)", "TIPO='CONTRATO'"), DBNull.Value)
            drAux("COM_PAGADO") = XDouble(dtDet.Compute("SUM(IMPORTE)", "TIPO='PAGO'"), DBNull.Value)
            drAux("COM_SALDO") = XDouble(drAux("COM_IMPORTE"), 0) - XDouble(drAux("COM_PAGADO"), 0)

        Next

        Return dtAux

    End Function

    Public Shared Function SelDETALLE(ByVal pVENDEDOR As Object, ByVal pANO As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        Dim dtContratos As DataTable
        Dim dtPagos As DataTable
        Dim drAux As DataRow

        oPar.Add("pVENDEDOR", pVENDEDOR)
        oPar.Add("pANO", pANO)

        sSQL = ""
        sSQL += "SELECT CON_ID, CON_NUMERO, CON_NOMBRE, COL_NOMBRE, " 'COALESCE(ALU_BAJA, 'N') AS ALU_BAJA, "

        sSQL += "SUM(IF(COALESCE(ALU_BAJA, 'N') = 'N', 1, 0)) AS CON_PASAJEROS_TOTAL, "

        sSQL += "SUM(IF(COALESCE(ALU_CONDICION, 'NORMAL') = 'NORMAL' AND COALESCE(ALU_IMPORTE_COMISIONABLE, ALU_IMPORTE, 0) > 0 AND COALESCE(ALU_BAJA, 'N') = 'N', 1, 0)) AS CON_PASAJEROS_PAGOS, "

        sSQL += "SUM(IF(COALESCE(ALU_CONDICION, 'NORMAL') = 'NORMAL' AND COALESCE(ALU_IMPORTE_COMISIONABLE, ALU_IMPORTE, 0) = 0 AND COALESCE(ALU_BAJA, 'N') = 'N', 1, 0)) AS CON_PASAJEROS_NOCOMISIONABLES, "

        sSQL += "0 AS CON_PASAJEROS_LIBRES, "
        sSQL += "0 AS CON_PASAJEROS_COMISIONABLES, "
        sSQL += "0 AS CON_PASAJEROS_BAJA, "


        sSQL += "0.0 AS CON_COMISIONABLE, "
        sSQL += "0.0 AS IMPORTE, "
        sSQL += "0.0 AS PREVISTO, "

        sSQL += "COALESCE(CON_COMISION, 0.0) AS CON_COMISION, "
        sSQL += "'CONTRATO' AS TIPO, CURRENT_TIMESTAMP AS FECHA "

        sSQL += "FROM CONTRATOS "        
        sSQL += "INNER JOIN VENDEDORES ON CON_VEN_ID = VEN_ID AND VEN_ID = ?pVENDEDOR AND CON_ANO_CONTRATO = ?pANO "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "LEFT JOIN ALUMNOS ON ALU_CON_ID = CON_ID "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'N' "
        sSQL += "GROUP BY CON_ID, CON_NUMERO, CON_NOMBRE, COL_NOMBRE" ', COALESCE(CON_COMISION, 0.0), COALESCE(ALU_BAJA, 'N') "
        dtContratos = AUXILIAR.ObtenerTabla(sSQL, oPar)

        For Each drAux In dtContratos.Rows

            Dim dtCOM As DataTable = SelComisionable(drAux("CON_ID"))

            drAux("CON_PASAJEROS_LIBRES") = XLong(drAux("CON_PASAJEROS_TOTAL"), 0) - XLong(drAux("CON_PASAJEROS_PAGOS"), 0) - XLong(drAux("CON_PASAJEROS_NOCOMISIONABLES"), 0)
            drAux("CON_PASAJEROS_COMISIONABLES") = XLong(dtCOM.Compute("COUNT(ALU_ID)", ""), 0)
            drAux("CON_PASAJEROS_BAJA") = XLong(dtCOM.Compute("COUNT(ALU_ID)", "ALU_BAJA = 'S'"), 0)

            drAux("CON_COMISIONABLE") = XDouble(dtCOM.Compute("SUM(ALU_IMPORTE_COMISIONABLE)", ""), 0)
            drAux("IMPORTE") = XDouble(drAux("CON_COMISIONABLE"), 0) * XDouble(drAux("CON_COMISION"), 0) / 100
            drAux("PREVISTO") = (SelIMPORTEPendiente(drAux("CON_ID")) + drAux("CON_COMISIONABLE")) * XDouble(drAux("CON_COMISION"), 0) / 100

        Next

        sSQL = ""
        sSQL += "SELECT PAGV_FECHA AS FECHA, PAGV_IMPORTE AS IMPORTE, 'PAGO' AS TIPO "
        sSQL += "FROM VENDEDORES_PAGOS "
        sSQL += "WHERE PAGV_VEN_ID = ?pVENDEDOR AND PAGV_ANO = ?pANO "
        sSQL += "ORDER BY 1 DESC "
        dtPagos = AUXILIAR.ObtenerTabla(sSQL, oPar)

        DBUtilidades.Utilidades.Tablas.AgregarFilas(dtContratos, dtPagos.Select())

        Return dtContratos

    End Function

    Public Shared Function SelComisionable(ByVal pCONTRATO As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        Dim dtAux As DataTable
        Dim drAux As DataRow
        Dim drRows() As DataRow
        Dim nRet As Double = 0

        sSQL += "SELECT ALU_ID, ALU_BAJA, ALU_IMPORTE, COALESCE(ALU_IMPORTE_COMISIONABLE, ALU_IMPORTE) AS ALU_IMPORTE_COMISIONABLE, COALESCE(ALU_SENA, 0) + COALESCE(SUM(LEAST(COBD_IMPORTE, COALESCE(CUO_IMPORTE1, 999999))), 0) AS COBRADO, COUNT(DISTINCT COBD_CUO_ID) AS CUOTAS "
        sSQL += "FROM ALUMNOS "
        sSQL += "LEFT JOIN CUOTAS ON CUO_ALU_ID = ALU_ID "
        sSQL += "LEFT JOIN COBROS_DETALLE ON COBD_CUO_ID = CUO_ID "
        sSQL += "WHERE COALESCE(ALU_BAJA, 'N') = 'N' "
        sSQL += "  AND ALU_CON_ID = ?pCONTRATO "
        sSQL += "GROUP BY ALU_ID, ALU_BAJA, ALU_IMPORTE, ALU_SENA, ALU_IMPORTE_COMISIONABLE "

        oPar.Add("pCONTRATO", pCONTRATO)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar)

        drRows = dtAux.Select()

        For Each drAux In drRows
            If XDouble(drAux("ALU_IMPORTE"), 0) * PORCENTAJE / 100 <= XDouble(drAux("COBRADO"), 0) And XDouble(drAux("ALU_IMPORTE"), 0) > 0 Then
            ElseIf XLong(drAux("CUOTAS"), 0) >= CUOTAS Then
            Else
                drAux.Delete()
            End If
        Next

        dtAux.AcceptChanges()
        Return dtAux

    End Function

    Public Shared Function SelIMPORTEPendiente(ByVal pCONTRATO As Object) As Object

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        Dim dtAux As DataTable
        Dim drAux As DataRow
        Dim drRows() As DataRow
        Dim nRet As Double = 0

        sSQL += "SELECT ALU_ID, ALU_IMPORTE, COALESCE(ALU_IMPORTE_COMISIONABLE, ALU_IMPORTE) AS ALU_IMPORTE_COMISIONABLE, COALESCE(ALU_SENA, 0) + COALESCE(SUM(LEAST(COBD_IMPORTE, COALESCE(CUO_IMPORTE1, 999999))), 0) AS COBRADO, COUNT(DISTINCT COBD_CUO_ID) AS CUOTAS "
        sSQL += "FROM ALUMNOS "
        sSQL += "LEFT JOIN CUOTAS ON CUO_ALU_ID = ALU_ID "
        sSQL += "LEFT JOIN COBROS_DETALLE ON COBD_CUO_ID = CUO_ID "
        sSQL += "WHERE COALESCE(ALU_BAJA, 'N') = 'N' "
        sSQL += "  AND ALU_CON_ID = ?pCONTRATO "
        sSQL += "GROUP BY ALU_ID, ALU_IMPORTE, ALU_SENA, ALU_IMPORTE_COMISIONABLE "

        oPar.Add("pCONTRATO", pCONTRATO)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar)

        drRows = dtAux.Select()

        For Each drAux In drRows
            If XDouble(drAux("ALU_IMPORTE"), 0) * PORCENTAJE / 100 <= XDouble(drAux("COBRADO"), 0) And XDouble(drAux("ALU_IMPORTE"), 0) > 0 Then
                drAux.Delete()
            ElseIf XLong(drAux("CUOTAS"), 0) >= CUOTAS Then
                drAux.Delete()
            Else

            End If
        Next
        dtAux.AcceptChanges()


        Return XDouble(dtAux.Compute("SUM(ALU_IMPORTE_COMISIONABLE)", ""), 0)

    End Function

    Public Shared Function SelRPT_VENDEDORES_COMISIONES(ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object, ByVal pALUMNO As Object, ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pOBSERVACIONES As Object, ByVal pVARIOS As Object, ByVal pCARGA As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT ALU_NOMBRE, ALU_DNI, COL_NOMBRE, CON_NOMBRE, CUO_NUMERO, COM_MEDIO, COM_FECHA, COMD_IMPORTE, COL_CODIGO_LOCALIDAD, CON_ANO "
        sSQL += "FROM VENDEDORES_COMISIONES "
        sSQL += "INNER JOIN VENDEDORES_COMISIONES_DETALLE ON COM_ID = COMD_COM_ID "
        sSQL += "INNER JOIN CUOTAS ON CUO_ID = COMD_CUO_ID "
        sSQL += "INNER JOIN ALUMNOS ON COM_ALU_ID = ALU_ID "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ID = COALESCE(?pCONTRATO, CON_ID) "
        sSQL += "  AND ALU_ID = COALESCE(?pALUMNO, ALU_ID) "
        sSQL += "  AND DATE(COM_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND COALESCE(COM_OBSERVACIONES, '') LIKE CONCAT('%', COALESCE(?pOBSERVACIONES, ''), '%') "
        sSQL += "  AND COALESCE(COM_VARIOS, 0) = COALESCE(?pVARIOS, COM_VARIOS, 0) "
        sSQL += "  AND DATE(COALESCE(COM_FECHA_CARGA, '1900-01-01')) = DATE(COALESCE(?pCARGA, COM_FECHA_CARGA, '1900-01-01')) "
        sSQL += "ORDER BY COL_CODIGO_LOCALIDAD, COL_NOMBRE, CON_NOMBRE, ALU_NOMBRE, CUO_NUMERO "

        oPar.Add("pCOLEGIO", pCOLEGIO)
        oPar.Add("pCONTRATO", pCONTRATO)
        oPar.Add("pALUMNO", pALUMNO)
        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)
        oPar.Add("pOBSERVACIONES", pOBSERVACIONES)
        oPar.Add("pVARIOS", pVARIOS)
        oPar.Add("pCARGA", pCARGA)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

#End Region

End Class
