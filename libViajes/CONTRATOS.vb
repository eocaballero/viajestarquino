Imports DBUtilidades.Utilidades.Conversiones

Public Class CONTRATOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("CONTRATOS", "CON")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pCOLEGIO As Object, ByVal pANO As Object, ByVal pNUMERO As Object, ByVal pNOMBRE As Object, ByVal pANOCONTRATO As Object, ByVal pTIPO As Object, ByVal pSALIDA As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT CON_ID, CON_ANO, CON_NUMERO, CON_IMPORTE, CON_NOMBRE, COL_NOMBRE "
        sSQL += "FROM CONTRATOS "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ANO = COALESCE(?pANO, CON_ANO) "
        sSQL += "  AND CON_NUMERO = COALESCE(?pNUMERO, CON_NUMERO) "
        sSQL += "  AND CON_NOMBRE LIKE CONCAT('%', COALESCE(?pNOMBRE, ''), '%') "
        sSQL += "  AND CON_ANO_CONTRATO = COALESCE(?pANOCONTRATO, CON_ANO_CONTRATO) "
        sSQL += "  AND COALESCE(CON_CONT_ID, 0) = COALESCE(?pTIPO, CON_CONT_ID, 0) "
        sSQL += "  AND COALESCE(CON_SALIDA, '') LIKE CONCAT('%', COALESCE(?pSALIDA, ''), '%') "
        sSQL += "ORDER BY CON_ANO DESC, COL_NOMBRE"

        oPar.Add("pCOLEGIO", pCOLEGIO)
        oPar.Add("pANO", pANO)
        oPar.Add("pNUMERO", pNUMERO)
        oPar.Add("pNOMBRE", pNOMBRE)
        oPar.Add("pANOCONTRATO", pANOCONTRATO)
        oPar.Add("pTIPO", pTIPO)
        oPar.Add("pSALIDA", pSALIDA)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT * FROM CONTRATOS WHERE CON_ID = ?pID"
        oPar.Add("pID", pID)
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

    Public Shared Function SelESTADOCUENTA(ByVal pID As Long) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL += "SELECT CON_NOMBRE, CON_ANO, CONCAT(COL_NOMBRE, ' (', COALESCE(COL_CODIGO, 'XXX'), ')') AS COL_NOMBRE, CONCAT(COALESCE(COL_POBLACION, 'XXX'), ' (', COALESCE(COL_CODIGO_LOCALIDAD, 'XXX'), ')') AS COL_LOCALIDAD "
        sSQL += "FROM CONTRATOS "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE CON_ID = ?pID"

        oPar.Add("pID", pID)
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

    Public Shared Function SelARCHIVO(ByVal pID As Long) As Object

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        
        sSQL = "SELECT CON_ARCHIVO FROM CONTRATOS_BIN WHERE CON_ID = ?pID LIMIT 1"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerEscalar(sSQL, oPar)

    End Function

    Public Shared Function SelCBO(ByVal pCOLEGIO As Long) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL += "SELECT CON_ID, CON_NUMERO, CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ') - ', COL_NOMBRE) AS CHAR) AS CON_NOMBREyCOLEGIO, CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ')') AS CHAR) AS CON_NOMBRE, CON_TIPO "
        sSQL += "FROM CONTRATOS "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE CON_COL_ID = ?pCOLEGIO"

        oPar.Add("pCOLEGIO", pCOLEGIO)
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, False)

        Return dtAux

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL += "SELECT CON_ID, CON_NUMERO, CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ') - ', COL_NOMBRE) AS CHAR) AS CON_NOMBREyCOLEGIO, CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ') - ', COL_NOMBRE) AS CHAR) AS CON_NOMBRE "
        sSQL += "FROM CONTRATOS "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "ORDER BY 2 "

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, False)

        Return dtAux

    End Function

    Public Shared Function SelGENERAR(ByVal pCOLEGIO As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT DISTINCT CON_ID, CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ')') AS CHAR) AS CON_NOMBRE, CON_IMPORTE "
        sSQL += "FROM CONTRATOS "
        sSQL += "INNER JOIN ALUMNOS ON ALU_CON_ID = CON_ID "
        sSQL += "LEFT JOIN CUOTAS ON CUO_ALU_ID = ALU_ID "
        sSQL += "WHERE CUO_ID IS NULL AND CON_COL_ID = ?pCOLEGIO "
        sSQL += "ORDER BY CON_NOMBRE, CON_ANO DESC "

        oPar.Add("pCOLEGIO", pCOLEGIO)
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, False)

        Return dtAux

    End Function

    Public Shared Function SelREFINANCIAR(ByVal pCOLEGIO As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT DISTINCT CON_ID, CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ')') AS CHAR) AS CON_NOMBRE, CON_IMPORTE, COALESCE(ALU_TIPO, CON_TIPO) AS CON_TIPO "
        sSQL += "FROM CONTRATOS "
        sSQL += "INNER JOIN ALUMNOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN CUOTAS ON CUO_ALU_ID = ALU_ID AND COALESCE(CUO_COBRO_ESTADO, '') NOT IN ('COBRADO', 'REFINANCIADO') "
        sSQL += "WHERE CON_COL_ID = ?pCOLEGIO "
        sSQL += "ORDER BY CON_NOMBRE, CON_ANO DESC "

        oPar.Add("pCOLEGIO", pCOLEGIO)
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, False)

        Return dtAux

    End Function

    Public Shared Function SelSiguienteNumero(ByVal pANO As Long) As Long

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT MAX(CON_NUMERO) FROM CONTRATOS WHERE CON_ANO_CONTRATO = ?pANO AND CAST(CON_NUMERO AS UNSIGNED) > 0 "
        oPar.Add("pANO", pANO)

        Return XLong(AUXILIAR.ObtenerEscalar(sSQL, oPar), 0) + 1

    End Function

    Public Shared Function RptContratos(ByVal pCOLEGIO As Object, ByVal pANO As Object, ByVal pNUMERO As Object, ByVal pNOMBRE As Object, ByVal pANOCONTRATO As Object, ByVal pTIPO As Object, ByVal pSALIDA As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros
        Dim dtAux As DataTable
        Dim drAux As DataRow
        Dim oAux() As Long

        sSQL = "SELECT CON_ID, CON_ANO, CON_NOMBRE, COL_NOMBRE, COL_CODIGO_LOCALIDAD, CON_SALIDA, CON_NTS, CON_PAX, CONT_ID, CONT_NOMBRE "
        sSQL += "FROM CONTRATOS "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "LEFT JOIN CONTRATOS_TIPOS ON CON_CONT_ID = CONT_ID "
        sSQL += "WHERE COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ANO = COALESCE(?pANO, CON_ANO) "
        sSQL += "  AND CON_NUMERO = COALESCE(?pNUMERO, CON_NUMERO) "
        sSQL += "  AND CON_NOMBRE LIKE CONCAT('%', COALESCE(?pNOMBRE, ''), '%') "
        sSQL += "  AND CON_ANO_CONTRATO = COALESCE(?pANOCONTRATO, CON_ANO_CONTRATO) "
        sSQL += "  AND COALESCE(CON_CONT_ID, 0) = COALESCE(?pTIPO, CON_CONT_ID, 0) "
        sSQL += "  AND COALESCE(CON_SALIDA, '') LIKE CONCAT('%', COALESCE(?pSALIDA, ''), '%') "
        'sSQL += "ORDER BY CON_ANO DESC, COL_NOMBRE"

        oPar.Add("pCOLEGIO", pCOLEGIO)
        oPar.Add("pANO", pANO)
        oPar.Add("pNUMERO", pNUMERO)
        oPar.Add("pNOMBRE", pNOMBRE)
        oPar.Add("pANOCONTRATO", pANOCONTRATO)
        oPar.Add("pTIPO", pTIPO)
        oPar.Add("pSALIDA", pSALIDA)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar)

        dtAux.Columns.Add("CON_PAGANDO", GetType(Long))
        dtAux.Columns.Add("CON_ENTREGA", GetType(Long))
        dtAux.Columns.Add("CON_CARGADOS", GetType(Long))

        For Each drAux In dtAux.Rows
            oAux = RptContratos_PaxEstados(drAux("CON_ID"))
            drAux("CON_PAGANDO") = oAux(0)
            drAux("CON_ENTREGA") = oAux(1)
            drAux("CON_CARGADOS") = oAux(2)
        Next

        Return dtAux

    End Function

    Public Shared Function RptContratos_PaxEstados(ByVal pCONTRATO As Object) As Long()

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        Dim dtAux As DataTable
        Dim drAux As DataRow

        Dim oRet(2) As Long
        oRet(0) = 0 'PAGANDO
        oRet(1) = 0 'C/ENTREGA
        oRet(2) = 0 'CARGADOS

        sSQL += "SELECT ALU_ID, ALU_IMPORTE, COALESCE(ALU_SENA, 0.0) + COALESCE(SUM(LEAST(COBD_IMPORTE, COALESCE(CUO_IMPORTE1, 999999))), 0) AS COBRADO "
        sSQL += "FROM ALUMNOS "
        sSQL += "LEFT JOIN CUOTAS ON CUO_ALU_ID = ALU_ID "
        sSQL += "LEFT JOIN COBROS_DETALLE ON COBD_CUO_ID = CUO_ID "
        sSQL += "WHERE COALESCE(ALU_BAJA, 'N') = 'N' "
        sSQL += "  AND ALU_CON_ID = ?pCONTRATO "
        sSQL += "GROUP BY ALU_ID, ALU_IMPORTE, ALU_SENA "

        oPar.Add("pCONTRATO", pCONTRATO)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar)
        For Each drAux In dtAux.Rows
            'If XDouble(drAux("ALU_IMPORTE"), 0) * 0.2 <= XDouble(drAux("COBRADO"), 0) And XDouble(drAux("ALU_IMPORTE"), 0) > 0 Then
            If XDouble(drAux("ALU_IMPORTE"), 0) * 0.2 <= XDouble(drAux("COBRADO"), 0) Then
                oRet(0) += 1
            ElseIf XDouble(drAux("COBRADO"), 0) > 0 And XDouble(drAux("ALU_IMPORTE"), 0) > 0 Then
                oRet(1) += 1
            End If
            oRet(2) += 1
        Next

        Return oRet

    End Function

#End Region

#Region "TRANSACCIONES"

    Public Shared Sub DelARCHIVO(ByVal pID As Long)

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "UPDATE CONTRATOS_BIN SET CON_ARCHIVO = NULL WHERE CON_ID = ?pID"
        oPar.Add("pID", pID)
        AUXILIAR.EjecutarConsulta(sSQL, oPar)

    End Sub

    Public Shared Sub InsARCHIVO(ByVal pID As Long, ByVal pARCHIVO As Object)

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "REPLACE INTO CONTRATOS_BIN(CON_ID, CON_ARCHIVO) VALUES(?pID, ?pARCHIVO)"
        oPar.Add("pID", pID)
        oPar.Add("pARCHIVO", pARCHIVO)
        AUXILIAR.EjecutarConsulta(sSQL, oPar)

    End Sub

#End Region

End Class
