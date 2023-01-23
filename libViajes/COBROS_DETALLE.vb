Imports DBUtilidades.Utilidades.Conversiones

Public Class COBROS_DETALLE
    Inherits ABMBase

    Public Sub New()
        MyBase.New("COBROS_DETALLE", "COBD")
    End Sub

    Public Overrides Sub abmDELETE(ByVal pVALORCLAVE As Long)

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim drCUO As DataRow
        Dim oCUO As New CUOTAS
        Dim drCOBD As DataRow

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drCOBD = SelID(pVALORCLAVE).Rows(0)
            drCUO = oCUO.SelID(drCOBD("COBD_CUO_ID")).Rows(0)

            drCUO("CUO_COBRO_IMPORTE") = XDouble(drCUO("CUO_COBRO_IMPORTE"), 0) - drCOBD("COBD_IMPORTE")
            drCUO("CUO_COBRO_ESTADO") = "PENDIENTE"
            oCUO.abmUPDATE(drCUO)

            MyBase.abmDELETE(pVALORCLAVE)

            oDatos.TerminarTransaccion(True, bTra)

        Catch ex As Exception
            oDatos.TerminarTransaccion(False, bTra)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

#Region "CONSULTAS"

    Public Shared Function SelCOB(ByVal pCOB As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT * "
        sSQL += "FROM CUOTAS "
        sSQL += "INNER JOIN COBROS_DETALLE ON COBD_CUO_ID = CUO_ID "
        sSQL += "  AND COBD_COB_ID = ?pCOB "
        
        oPar.Add("pCOB", pCOB)
        
        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelGRILLA(ByVal pCOB As Object, ByVal pALU As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT *, COALESCE(COBD_IMPORTE, 0) + COALESCE(IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO1), CUO_IMPORTE1, IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO2), CUO_IMPORTE2, CUO_IMPORTE3)), CUO_IMPORTE1) - COALESCE(CUO_COBRO_IMPORTE, 0) AS CUO_SALDO "
        sSQL += "FROM CUOTAS "
        sSQL += "LEFT JOIN COBROS_DETALLE ON COBD_CUO_ID = CUO_ID "
        sSQL += "  AND COBD_COB_ID = ?pCOB "        
        sSQL += "WHERE CUO_ALU_ID = ?pALU "
        sSQL += "  AND (CUO_COBRO_ESTADO = 'PENDIENTE' OR COBD_ID IS NOT NULL) " 'QUE ESTEN PENDIENTES O PERTENEZCAN AL COBRO
        sSQL += "ORDER BY CUO_NUMERO"

        oPar.Add("pCOB", pCOB)
        oPar.Add("pALU", pALU)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT * "
        sSQL += "FROM COBROS_DETALLE "
        sSQL += "INNER JOIN CUOTAS ON COBD_CUO_ID = CUO_ID "
        sSQL += "WHERE COBD_ID = ?pID"
        oPar.Add("pID", pID)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

#End Region

End Class
