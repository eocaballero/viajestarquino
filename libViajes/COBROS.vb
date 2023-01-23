Imports DBUtilidades.Utilidades.Conversiones

Public Class COBROS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("COBROS", "COB")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long
        pREGISTRO("COB_FECHA_CARGA") = AUXILIAR.FechaActual
        Return MyBase.abmINSERT(pREGISTRO)
    End Function

    Public Overrides Sub abmDELETE(ByVal pVALORCLAVE As Long)

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim drAux As DataRow
        Dim oCOBD As New COBROS_DETALLE
        Dim dtAux As DataTable

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            dtAux = oCOBD.SelCOB(pVALORCLAVE)
            If dtAux.Select("CUO_COBRO_ESTADO = 'REFINANCIADO'").Length > 0 Then
                Throw New Exception("MOSTRAR:El cobro no puede ser eliminado porque involucra cuotas refinanciadas.")
            End If

            For Each drAux In dtAux.Rows
                oCOBD.abmDELETE(drAux("COBD_ID"))
            Next

            MyBase.abmDELETE(pVALORCLAVE)

            oDatos.TerminarTransaccion(True, bTra)

        Catch ex As Exception
            oDatos.TerminarTransaccion(False, bTra)
            Throw ex

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object, ByVal pALUMNO As Object, ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pOBSERVACIONES As Object, ByVal pVARIOS As Object, ByVal pCARGA As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT COB_ID, COB_FECHA, COB_IMPORTE+COALESCE(COB_AJUSTE, 0) AS COB_IMPORTE, COB_MEDIO, COL_NOMBRE, CON_NOMBRE, ALU_NOMBRE, ALU_CUOTAS, ALU_DNI "
        sSQL += "FROM COBROS "
        sSQL += "INNER JOIN ALUMNOS ON COB_ALU_ID = ALU_ID "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ID = COALESCE(?pCONTRATO, CON_ID) "
        sSQL += "  AND ALU_ID = COALESCE(?pALUMNO, ALU_ID) "
        sSQL += "  AND COALESCE(COB_VARIOS, 0) = COALESCE(?pVARIOS, COB_VARIOS, 0) "
        sSQL += "  AND DATE(COB_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND COALESCE(COB_OBSERVACIONES, '') LIKE CONCAT('%', COALESCE(?pOBSERVACIONES, ''), '%') "
        sSQL += "  AND DATE(COALESCE(COB_FECHA_CARGA, '1900-01-01')) = DATE(COALESCE(?pCARGA, COB_FECHA_CARGA, '1900-01-01')) "
        sSQL += "ORDER BY COB_FECHA DESC "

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

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT COB.*, CON_ID, COL_ID "
        sSQL += "FROM COBROS COB "
        sSQL += "INNER JOIN ALUMNOS ON COB_ALU_ID = ALU_ID "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE COB_ID = ?pID"
        oPar.Add("pID", pID)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

    Public Shared Function SelRPT_COBROS(ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object, ByVal pALUMNO As Object, ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pOBSERVACIONES As Object, ByVal pVARIOS As Object, ByVal pCARGA As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT ALU_NOMBRE, ALU_DNI, COL_NOMBRE, CON_NOMBRE, CUO_NUMERO, COB_MEDIO, COB_FECHA, COBD_IMPORTE, COL_CODIGO_LOCALIDAD, CON_ANO "
        sSQL += "FROM COBROS "
        sSQL += "INNER JOIN COBROS_DETALLE ON COB_ID = COBD_COB_ID "
        sSQL += "INNER JOIN CUOTAS ON CUO_ID = COBD_CUO_ID "
        sSQL += "INNER JOIN ALUMNOS ON COB_ALU_ID = ALU_ID "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ID = COALESCE(?pCONTRATO, CON_ID) "
        sSQL += "  AND ALU_ID = COALESCE(?pALUMNO, ALU_ID) "
        sSQL += "  AND DATE(COB_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND COALESCE(COB_OBSERVACIONES, '') LIKE CONCAT('%', COALESCE(?pOBSERVACIONES, ''), '%') "
        sSQL += "  AND COALESCE(COB_VARIOS, 0) = COALESCE(?pVARIOS, COB_VARIOS, 0) "
        sSQL += "  AND DATE(COALESCE(COB_FECHA_CARGA, '1900-01-01')) = DATE(COALESCE(?pCARGA, COB_FECHA_CARGA, '1900-01-01')) "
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

    Public Shared Function SelRPT_AFIP(ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pEMPRESA As String) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT CONCAT('COLEGIO: ', COL_NOMBRE) AS NOMBRE, SUM(COBD_IMPORTE) AS IMPORTE "
        sSQL += "FROM COBROS "
        sSQL += "INNER JOIN COBROS_DETALLE ON COB_ID = COBD_COB_ID "
        sSQL += "INNER JOIN CUOTAS ON CUO_ID = COBD_CUO_ID "
        sSQL += "INNER JOIN ALUMNOS ON COB_ALU_ID = ALU_ID "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE DATE(COB_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND COB_MEDIO IN ('BANCO', 'PAGOFACIL', 'SIRO') "
        sSQL += "  AND CON_EMPRESA = ?pEMPRESA "
        sSQL += "GROUP BY COL_NOMBRE "

        sSQL += "UNION ALL "

        sSQL += "SELECT CONCAT('INGRESO: ', MPG_NOMBRE) AS NOMBRE, SUM(ING_IMPORTE) AS IMPORTE "
        sSQL += "FROM INGRESOS "
        sSQL += "INNER JOIN MEDIOS_PAGOS ON ING_MPG_ID = MPG_ID "
        sSQL += "WHERE DATE(ING_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND ING_EMPRESA = ?pEMPRESA "
        sSQL += "GROUP BY MPG_NOMBRE "

        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)
        oPar.Add("pEMPRESA", pEMPRESA)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelSiguienteVarios() As Long

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT MAX(COB_VARIOS) "
        sSQL += "FROM COBROS "
        
        Return XLong(AUXILIAR.ObtenerEscalar(sSQL, oPar), 0) + 1

    End Function

#End Region

End Class
