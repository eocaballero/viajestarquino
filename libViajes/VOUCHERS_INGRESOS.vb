Public Class VOUCHERS_INGRESOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("VOUCHERS_INGRESOS", "VING")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim nRet As Long

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            VOUCHERS.traSTOCK(pREGISTRO("VING_VOU_ID"), pREGISTRO("VING_CANTIDAD"))

            nRet = MyBase.abmINSERT(pREGISTRO)
            oDatos.TerminarTransaccion(True, bTra)

            Return nRet

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Function

    Public Overrides Sub abmDELETE(ByVal pVALORCLAVE As Long)

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim drVING As DataRow

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drVING = SelID(pVALORCLAVE).Rows(0)

            VOUCHERS.traSTOCK(drVING("VING_VOU_ID"), -drVING("VING_CANTIDAD"))

            MyBase.abmDELETE(pVALORCLAVE)
            oDatos.TerminarTransaccion(True, bTra)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Public Overrides Function abmUPDATE(ByVal pREGISTRO As System.Data.DataRow) As Long

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim drVING As DataRow
        Dim nRet As Long
        Dim drAux As DataRow = SelID(pREGISTRO("VING_ID")).Rows(0)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drVING = SelID(pREGISTRO("VING_ID")).Rows(0)

            If drVING("VING_CANTIDAD") <> pREGISTRO("VING_CANTIDAD") Or drVING("VING_VOU_ID") <> pREGISTRO("VING_VOU_ID") Then
                VOUCHERS.traSTOCK(drVING("VING_VOU_ID"), -drVING("VING_CANTIDAD"))
                VOUCHERS.traSTOCK(pREGISTRO("VING_VOU_ID"), pREGISTRO("VING_CANTIDAD"))
            End If

            nRet = MyBase.abmUPDATE(pREGISTRO)
            oDatos.TerminarTransaccion(True, bTra)

            Return nRet

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Function

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pSERVICIO As String, ByVal pPROVEEDOR As Object, ByVal pDESDE As Object, ByVal pHASTA As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT VING.*, VOU_SERVICIO, PRO_NOMBRE "
        sSQL += "FROM VOUCHERS_INGRESOS VING "
        sSQL += "INNER JOIN VOUCHERS ON VING_VOU_ID = VOU_ID "
        sSQL += "INNER JOIN COMPRAS_PROVEEDORES ON VOU_PRO_ID = PRO_ID "
        sSQL += "WHERE VOU_SERVICIO LIKE CONCAT('%', COALESCE(?pSERVICIO, ''), '%') "
        sSQL += "  AND VOU_PRO_ID = COALESCE(?pPROVEEDOR, VOU_PRO_ID) "
        sSQL += "  AND DATE(VING_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "ORDER BY VING_FECHA DESC, VING_ID DESC "

        oPar.Add("pSERVICIO", pSERVICIO)
        oPar.Add("pPROVEEDOR", pPROVEEDOR)
        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL += "SELECT VING.*, VOU_PRO_ID "
        sSQL += "FROM VOUCHERS_INGRESOS VING "
        sSQL += "INNER JOIN VOUCHERS ON VING_VOU_ID = VOU_ID "
        sSQL += "WHERE VING_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
