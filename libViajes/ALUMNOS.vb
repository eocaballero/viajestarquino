Imports DBUtilidades.Utilidades.Conversiones

Public Class ALUMNOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("ALUMNOS", "ALU")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long

        pREGISTRO("ALU_ORDEN") = SelPROXIMO_ORDEN(pREGISTRO("ALU_CON_ID"))
        Return MyBase.abmINSERT(pREGISTRO)

    End Function

    'Public Overrides Sub abmDELETE(ByVal pVALORCLAVE As Long)

    '    Try
    '        MyBase.abmDELETE(pVALORCLAVE)

    '    Catch ex As Exception
    '        Dim drAux As DataRow = SelID(pVALORCLAVE).Rows(0)
    '        drAux("ALU_BAJA") = "S"
    '        abmUPDATE(drAux)

    '    End Try

    'End Sub

#Region "CONSULTAS"

    Private Shared Function SelPROXIMO_ORDEN(ByVal pCONTRATO As Long) As Long

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT MAX(ALU_ORDEN) FROM ALUMNOS WHERE ALU_CON_ID = ?pCONTRATO"
        oPar.Add("pCONTRATO", pCONTRATO)
        Return XLong(AUXILIAR.ObtenerEscalar(sSQL, oPar), 0) + 1

    End Function

    Public Shared Function SelGRILLA(ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object, ByVal pNOMBRE As Object, ByVal pBAJAD As Object, ByVal pBAJAH As Object, ByVal pANO As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT ALU.*, COL_NOMBRE, CON_NOMBRE, CON_NUMERO, CON_IMPORTE, CON_ANO, COL_CODIGO_LOCALIDAD, CON_ID, CON_TIPO, "

        sSQL += "IF(COALESCE(ALU_TIPO, CON_TIPO, 'MONTO FIJO') = 'MONTO FIJO', COALESCE(CUO_TOTAL, 0), ALU_IMPORTE - COALESCE(ALU_SENA, 0) - COALESCE(COB_TOTAL, 0)) AS ALU_DEUDA, "

        sSQL += "IF(COALESCE(ALU_CONDICION, 'NORMAL') IN ('LIBRE', 'MOJADO'), 'S', 'N') AS ALU_LIBRE, COALESCE(ALU_BAJA, 'N') AS ALU_BAJA2 "

        sSQL += "FROM ALUMNOS ALU "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "  AND COALESCE(CON_ANO, 0) = COALESCE(@pANO, CON_ANO, 0) "
        sSQL += "  AND CON_COL_ID = COALESCE(?pCOLEGIO, CON_COL_ID) "
        sSQL += "  AND CON_ID = COALESCE(?pCONTRATO, CON_ID) "
        sSQL += "  AND ALU_NOMBRE LIKE CONCAT('%', COALESCE(?pNOMBRE, ''), '%') "
        sSQL += "  AND DATE(COALESCE(ALU_BAJA_FECHA, '1900-01-01')) >= DATE(COALESCE(?pDESDE, '1900-01-01')) "
        sSQL += "  AND DATE(COALESCE(ALU_BAJA_FECHA, '2900-01-01')) <= DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "LEFT JOIN (SELECT COB_ALU_ID, SUM(COBD_IMPORTE) AS COB_TOTAL "
        sSQL += "            FROM COBROS_DETALLE "
        sSQL += "            INNER JOIN COBROS ON COBD_COB_ID = COB_ID "
        sSQL += "            GROUP BY COB_ALU_ID "
        sSQL += "           ) AS COBROS ON COB_ALU_ID = ALU_ID AND COALESCE(ALU_TIPO, CON_TIPO) = 'MONTO LIBRE' "
        sSQL += "LEFT JOIN (SELECT CUO_ALU_ID, SUM(IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO1), CUO_IMPORTE1, IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO2), CUO_IMPORTE2, CUO_IMPORTE3)) - COALESCE(CUO_COBRO_IMPORTE, 0)) AS CUO_TOTAL "
        sSQL += "            FROM CUOTAS "
        sSQL += "            WHERE CUO_COBRO_ESTADO = 'PENDIENTE' "
        sSQL += "            GROUP BY CUO_ALU_ID "
        sSQL += "           ) AS CUOTAS ON CUO_ALU_ID = ALU_ID AND COALESCE(COALESCE(ALU_TIPO, CON_TIPO), 'MONTO FIJO') = 'MONTO FIJO' "
        

        sSQL += "ORDER BY ALU_NOMBRE"

        oPar.Add("pANO", pANO)
        oPar.Add("pCOLEGIO", pCOLEGIO)
        oPar.Add("pCONTRATO", pCONTRATO)
        oPar.Add("pNOMBRE", pNOMBRE)
        oPar.Add("pDESDE", pBAJAD)
        oPar.Add("pHASTA", pBAJAH)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelGRILLACOMISIONABLES(ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT ALU.*, COL_NOMBRE, CON_NOMBRE, CON_NUMERO, CON_IMPORTE, CON_ANO, COL_CODIGO_LOCALIDAD, CON_ID, CON_TIPO, "

        sSQL += "IF(COALESCE(ALU_TIPO, CON_TIPO, 'MONTO FIJO') = 'MONTO FIJO', COALESCE(CUO_TOTAL, 0), ALU_IMPORTE - COALESCE(ALU_SENA, 0) - COALESCE(COB_TOTAL, 0)) AS ALU_DEUDA, "

        sSQL += "IF(COALESCE(ALU_CONDICION, 'NORMAL') IN ('LIBRE', 'MOJADO'), 'S', 'N') AS ALU_LIBRE, 'N' AS SELECCIONADO "

        sSQL += "FROM ALUMNOS ALU "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "LEFT JOIN (SELECT COB_ALU_ID, SUM(COBD_IMPORTE) AS COB_TOTAL "
        sSQL += "            FROM COBROS_DETALLE "
        sSQL += "            INNER JOIN COBROS ON COBD_COB_ID = COB_ID "
        sSQL += "            GROUP BY COB_ALU_ID "
        sSQL += "           ) AS COBROS ON COB_ALU_ID = ALU_ID AND COALESCE(ALU_TIPO, CON_TIPO) = 'MONTO LIBRE' "
        sSQL += "LEFT JOIN (SELECT CUO_ALU_ID, SUM(IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO1), CUO_IMPORTE1, IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO2), CUO_IMPORTE2, CUO_IMPORTE3)) - COALESCE(CUO_COBRO_IMPORTE, 0)) AS CUO_TOTAL "
        sSQL += "            FROM CUOTAS "
        sSQL += "            WHERE CUO_COBRO_ESTADO = 'PENDIENTE' "
        sSQL += "            GROUP BY CUO_ALU_ID "
        sSQL += "           ) AS CUOTAS ON CUO_ALU_ID = ALU_ID AND COALESCE(COALESCE(ALU_TIPO, CON_TIPO), 'MONTO FIJO') = 'MONTO FIJO' "
        sSQL += "WHERE COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ID = COALESCE(?pCONTRATO, CON_ID) "
        sSQL += "  AND ALU_BAJA_FECHA IS NULL "

        sSQL += "ORDER BY ALU_NOMBRE"

        oPar.Add("pCOLEGIO", pCOLEGIO)
        oPar.Add("pCONTRATO", pCONTRATO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelGENERAR(ByVal pCONTRATO As Object, ByVal pTIPO As String) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT 'N' AS SELECCIONADA, ALU_ID, ALU_NOMBRE, ALU_DNI, ALU_FECHA_NACIMIENTO, COALESCE(ALU_TIPO, CON_TIPO) AS CON_TIPO "
        sSQL += "FROM ALUMNOS "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "LEFT JOIN CUOTAS ON CUO_ALU_ID = ALU_ID "
        sSQL += "WHERE ALU_CON_ID = ?pCONTRATO "
        sSQL += "  AND CUO_ID IS NULL "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'N' "
        sSQL += "  AND COALESCE(ALU_CONDICION, 'NORMAL') = 'NORMAL' "
        sSQL += "  AND ALU_TIPO = ?pTIPO "
        sSQL += "ORDER BY ALU_NOMBRE"

        oPar.Add("pCONTRATO", pCONTRATO)
        oPar.Add("pTIPO", pTIPO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelREFINANCIAR(ByVal pCONTRATO As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT 'N' AS SELECCIONADA, ALU_ID, ALU_NOMBRE, ALU_DNI, ALU_FECHA_NACIMIENTO, ALU_IMPORTE, COALESCE(ALU_TIPO, CON_TIPO) AS CON_TIPO, "

        sSQL += "IF(COALESCE(ALU_TIPO, CON_TIPO, 'MONTO FIJO') = 'MONTO FIJO', COALESCE(CUO_TOTAL, 0), ALU_IMPORTE - COALESCE(ALU_SENA, 0) - COALESCE(COB_TOTAL, 0)) AS ALU_DEUDA "

        sSQL += "FROM ALUMNOS "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "LEFT JOIN (SELECT COB_ALU_ID, SUM(COBD_IMPORTE) AS COB_TOTAL "
        sSQL += "            FROM COBROS_DETALLE "
        sSQL += "            INNER JOIN COBROS ON COBD_COB_ID = COB_ID "
        sSQL += "            GROUP BY COB_ALU_ID "
        sSQL += "           ) AS COBROS ON COB_ALU_ID = ALU_ID AND COALESCE(ALU_TIPO, CON_TIPO) IN ('MONTO LIBRE', 'INDETERMINADA') "

        'sSQL += "LEFT JOIN (SELECT CUO_ALU_ID, SUM(IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO1), CUO_IMPORTE1, IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO2), CUO_IMPORTE2, CUO_IMPORTE3)) - COALESCE(CUO_COBRO_IMPORTE, 0)) AS CUO_TOTAL "
        sSQL += "LEFT JOIN (SELECT CUO_ALU_ID, SUM(CUO_IMPORTE1) AS CUO_TOTAL "
        sSQL += "            FROM CUOTAS "
        sSQL += "            WHERE CUO_COBRO_ESTADO = 'PENDIENTE' "
        sSQL += "            GROUP BY CUO_ALU_ID "
        sSQL += "           ) AS CUOTAS ON CUO_ALU_ID = ALU_ID AND COALESCE(COALESCE(ALU_TIPO, CON_TIPO), 'MONTO FIJO') = 'MONTO FIJO' "

        sSQL += "WHERE ALU_CON_ID = ?pCONTRATO AND IF(COALESCE(COALESCE(ALU_TIPO, CON_TIPO), 'MONTO FIJO') = 'MONTO FIJO', COALESCE(CUO_TOTAL, 0), ALU_IMPORTE - COALESCE(ALU_SENA, 0) - COALESCE(COB_TOTAL, 0)) > 0 "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'N' "
        sSQL += "ORDER BY ALU_NOMBRE"

        oPar.Add("pCONTRATO", pCONTRATO)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar)

        dtAux.Columns.Add("ALU_CUOTA", GetType(Double))

        Return dtAux

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT * FROM ALUMNOS WHERE ALU_ID = ?pID"
        oPar.Add("pID", pID)
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

    Public Shared Function SelCBO(ByVal pCONTRATO As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT ALU_ID, ALU_DNI, ALU_NOMBRE FROM ALUMNOS "
        sSQL += "WHERE ALU_CON_ID = ?pCONTRATO "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'N' "

        oPar.Add("pCONTRATO", pCONTRATO)
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, False)

        Return dtAux

    End Function

    Public Shared Function SelCBOCOBROS(ByVal pCOL As Object, ByVal pALU As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT DISTINCT ALU_ID, ALU_DNI, COALESCE(ALU_TIPO, CON_TIPO) AS CON_TIPO, "
        sSQL += "CONCAT(ALU_NOMBRE, ' (', CAST(CONCAT(CON_NUMERO, '-', COALESCE(RIGHT(CON_ANO_CONTRATO, 2), '##'), '-', LPAD(COALESCE(ALU_ORDEN, '##'), 2, '0'), '-', COALESCE(COL_CODIGO, '####'), '-', COALESCE(COL_CODIGO_LOCALIDAD, '####'), '-', RIGHT(CON_ANO, 2)) AS CHAR), ')', ' (', COL_NOMBRE, ')' ) AS ALU_NOMBRE "
        sSQL += "FROM ALUMNOS "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "INNER JOIN CUOTAS ON CUO_ALU_ID = ALU_ID AND (CUO_COBRO_FECHA IS NULL OR ALU_ID = COALESCE(?pALU, 0)) "
        sSQL += "WHERE COL_ID = COALESCE(?pCOL, COL_ID) "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'N' "

        oPar.Add("pCOL", pCOL)
        oPar.Add("pALU", pALU)
        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, False)

        Return dtAux

    End Function

    Public Shared Function SelESTADOCUENTA(ByVal pCON As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtALU As DataTable
        Dim drALU As DataRow
        Dim dtCUO As DataTable
        Dim nCUO As Integer
        Dim drCUO As DataRow
        Dim nTOTAL As Double = 0

        sSQL += "SELECT ALU_ID, ALU_ORDEN, ALU_DNI, ALU_NOMBRE, ALU_FECHA_NACIMIENTO, ALU_TELEFONO, ALU_MAIL, ALU_ACOMPANANTE, ALU_IMPORTE, COALESCE(ALU_SENA, 0.0) AS ALU_SENA, 0.0 AS ALU_SALDO "
        sSQL += "FROM ALUMNOS "
        'sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "WHERE ALU_CON_ID = ?pCON "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'N' "
        sSQL += "ORDER BY COALESCE(ALU_ACOMPANANTE, 'N'), ALU_NOMBRE, ALU_ID "

        oPar.Add("pCON", pCON)
        dtALU = AUXILIAR.ObtenerTabla(sSQL, oPar, False)


        For Each drALU In dtALU.Rows

            nTOTAL = 0
            sSQL = ""
            sSQL += "SELECT CUO_ID, CUO_NUMERO, COALESCE(CUO_IMPORTE1, CUO_COBRO_IMPORTE) AS CUO_IMPORTE, "
            sSQL += "MAX(COB_FECHA) AS CUO_COBRO_FECHA, IF(MAX(COB_MEDIO) = 'PAGOFACIL', 'P', IF(MAX(COB_MEDIO) = 'BANCO', 'B', 'M')) AS CUO_COBRO_MEDIO "
            sSQL += "FROM CUOTAS "
            sSQL += "LEFT JOIN COBROS_DETALLE ON CUO_ID = COBD_CUO_ID "
            sSQL += "LEFT JOIN COBROS ON COBD_COB_ID = COB_ID "
            sSQL += "WHERE CUO_ALU_ID = ?pALU AND CUO_COBRO_ESTADO IN ('COBRADO', 'PENDIENTE') "
            sSQL += "GROUP BY CUO_ID, CUO_NUMERO, COALESCE(CUO_IMPORTE1, CUO_COBRO_IMPORTE) "
            sSQL += "ORDER BY CUO_ID"

            oPar.Clear()
            oPar.Add("pALU", drALU("ALU_ID"))
            dtCUO = AUXILIAR.ObtenerTabla(sSQL, oPar)

            For nCUO = 0 To dtCUO.Rows.Count - 1

                drCUO = dtCUO.Rows(nCUO)

                If Not dtALU.Columns.Contains("CUOTA" & nCUO.ToString("000")) Then
                    dtALU.Columns.Add("CUOTA" & nCUO.ToString("000"), GetType(String))
                    dtALU.Columns.Add("IMPORTE" & nCUO.ToString("000"), GetType(String))
                    dtALU.Columns.Add("COBRADA" & nCUO.ToString("000"), GetType(String))
                End If

                drALU("CUOTA" & nCUO.ToString("000")) = XLong(drCUO("CUO_NUMERO"), "", "#,##0")
                drALU("IMPORTE" & nCUO.ToString("000")) = XDouble(drCUO("CUO_IMPORTE"), "", "#,##0.00")
                drALU("COBRADA" & nCUO.ToString("000")) = XDate(drCUO("CUO_COBRO_FECHA"), "", , "dd/MM/yyyy")
                If drALU("COBRADA" & nCUO.ToString("000")) <> "" Then drALU("COBRADA" & nCUO.ToString("000")) = drALU("COBRADA" & nCUO.ToString("000")) & " " & drCUO("CUO_COBRO_MEDIO")

                If drALU("COBRADA" & nCUO.ToString("000")) <> "" Then
                    nTOTAL += XDouble(drCUO("CUO_IMPORTE"), 0)
                End If

            Next

            drALU("ALU_SALDO") = XDouble(drALU("ALU_IMPORTE"), 0) - (XDouble(drALU("ALU_SENA"), 0) + nTOTAL)

        Next

        Return dtALU

    End Function

    Public Shared Function RptBAJA(ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object, ByVal pNOMBRE As Object, ByVal pDESDE As Object, ByVal pHASTA As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT ALU.*, COL_NOMBRE, CON_NUMERO, VEN_NOMBRE, COALESCE(ALU_SENA, 0) + COALESCE(COB_TOTAL, 0) AS ALU_PAGADO, COALESCE(ALU_SENA, 0) + COALESCE(COB_TOTAL, 0) - COALESCE(ALU_BAJA_REINTEGRO, 0) AS ALU_SALDO "
        sSQL += "FROM ALUMNOS ALU "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "LEFT JOIN VENDEDORES ON CON_VEN_ID = VEN_ID "
        sSQL += "LEFT JOIN (SELECT COB_ALU_ID, SUM(COBD_IMPORTE) AS COB_TOTAL "
        sSQL += "            FROM COBROS_DETALLE "
        sSQL += "            INNER JOIN COBROS ON COBD_COB_ID = COB_ID "
        sSQL += "            GROUP BY COB_ALU_ID "
        sSQL += "           ) AS COBROS ON COB_ALU_ID = ALU_ID "
        sSQL += "WHERE DATE(ALU_BAJA_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ID = COALESCE(?pCONTRATO, CON_ID) "
        sSQL += "  AND ALU_NOMBRE LIKE CONCAT('%', COALESCE(?pNOMBRE, ''), '%') "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'S' "
        sSQL += "ORDER BY ALU_NOMBRE"

        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)
        oPar.Add("pCOLEGIO", pCOLEGIO)
        oPar.Add("pCONTRATO", pCONTRATO)
        oPar.Add("pNOMBRE", pNOMBRE)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

#End Region

End Class
