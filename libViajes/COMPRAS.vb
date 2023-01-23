Public Class COMPRAS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("COMPRAS", "COM")
    End Sub

    Public Overrides Sub abmDELETE(ByVal pVALORCLAVE As Long)

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            MyBase.abmDELETE(pVALORCLAVE)
            oDatos.TerminarTransaccion(True, bTra)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pPROVEEDOR As Object, ByVal pFECHAD As Object, ByVal pFECHAH As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT COM_ID, COM_FECHA, PRO_NOMBRE, COM_IMPORTE, COM_COMPROBANTE "
        sSQL += "FROM COMPRAS "
        sSQL += "INNER JOIN COMPRAS_PROVEEDORES ON COM_PRO_ID = PRO_ID  "
        sSQL += "WHERE PRO_ID = COALESCE(?pPROVEEDOR, PRO_ID) "
        sSQL += "  AND DATE(COM_FECHA) BETWEEN DATE(COALESCE(?pFECHAD, COM_FECHA)) AND DATE(COALESCE(?pFECHAH, COM_FECHA)) "
        sSQL += "ORDER BY COM_FECHA DESC "

        oPar.Add("pPROVEEDOR", pPROVEEDOR)
        oPar.Add("pFECHAD", pFECHAD)
        oPar.Add("pFECHAH", pFECHAH)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * "
        sSQL += "FROM COMPRAS  "
        sSQL += "WHERE COM_ID = ?pID "

        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

#Region "TRANSACCIONES"

    Public Shared Sub traPAGADO(ByVal pID As Object, ByVal pIMPORTE As Object)

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "UPDATE COMPRAS SET COM_PAGADO = COALESCE(COM_PAGADO, 0) + ?pIMPORTE WHERE COM_ID = ?pID"
        oPar.Add("pIMPORTE", pIMPORTE)
        oPar.Add("pID", pID)
        AUXILIAR.EjecutarConsulta(sSQL, oPar)

    End Sub

#End Region

End Class
