Public Class VOUCHERS_EGRESOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("VOUCHERS_EGRESOS", "VEGR")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim nRet As Long

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            VOUCHERS.traSTOCK(pREGISTRO("VEGR_VOU_ID"), -pREGISTRO("VEGR_CANTIDAD"))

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
        Dim drVEGR As DataRow

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drVEGR = SelID(pVALORCLAVE).Rows(0)

            VOUCHERS.traSTOCK(drVEGR("VEGR_VOU_ID"), drVEGR("VEGR_CANTIDAD"))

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
        Dim drVEGR As DataRow
        Dim nRet As Long
        Dim drAux As DataRow = SelID(pREGISTRO("VEGR_ID")).Rows(0)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drVEGR = SelID(pREGISTRO("VEGR_ID")).Rows(0)

            If drVEGR("VEGR_CANTIDAD") <> pREGISTRO("VEGR_CANTIDAD") Or drVEGR("VEGR_VOU_ID") <> pREGISTRO("VEGR_VOU_ID") Then
                VOUCHERS.traSTOCK(drVEGR("VEGR_VOU_ID"), drVEGR("VEGR_CANTIDAD"))
                VOUCHERS.traSTOCK(pREGISTRO("VEGR_VOU_ID"), -pREGISTRO("VEGR_CANTIDAD"))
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

    Public Shared Function SelGRILLA(ByVal pSERVICIO As String, ByVal pPROVEEDOR As Object, ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pCONTRATO As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT VEGR.*, VOU_SERVICIO, PRO_NOMBRE, CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ') - ', COL_NOMBRE) AS CHAR) AS CON_NOMBRE "
        sSQL += "FROM VOUCHERS_EGRESOS VEGR "
        sSQL += "INNER JOIN VOUCHERS ON VEGR_VOU_ID = VOU_ID "
        sSQL += "INNER JOIN COMPRAS_PROVEEDORES ON VOU_PRO_ID = PRO_ID "
        sSQL += "LEFT JOIN CONTRATOS ON VEGR_CON_ID = CON_ID "
        sSQL += "LEFT JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE VOU_SERVICIO LIKE CONCAT('%', COALESCE(?pSERVICIO, ''), '%') "
        sSQL += "  AND VOU_PRO_ID = COALESCE(?pPROVEEDOR, VOU_PRO_ID) "
        sSQL += "  AND DATE(VEGR_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND COALESCE(VEGR_CON_ID, 0) = COALESCE(?pCONTRATO, VEGR_CON_ID, 0) "
        sSQL += "ORDER BY VEGR_FECHA DESC, VEGR_ID DESC "

        oPar.Add("pSERVICIO", pSERVICIO)
        oPar.Add("pPROVEEDOR", pPROVEEDOR)
        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)
        oPar.Add("pCONTRATO", pCONTRATO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL += "SELECT VEGR.*, PRO_NOMBRE, VOU_PRO_ID, CON_COL_ID, VOU_SERVICIO, CAST(CONCAT(VEGR_CANTIDAD, COALESCE(CONCAT(' (',VEGR_CANTIDAD_DETALLE ,')'), '')) AS CHAR) AS VEGR_CANTIDAD_TEXTO "
        sSQL += "FROM VOUCHERS_EGRESOS VEGR "
        sSQL += "INNER JOIN VOUCHERS ON VEGR_VOU_ID = VOU_ID "
        sSQL += "INNER JOIN COMPRAS_PROVEEDORES ON VOU_PRO_ID = PRO_ID "
        sSQL += "LEFT JOIN CONTRATOS ON VEGR_CON_ID = CON_ID "
        sSQL += "WHERE VEGR_ID = ?pID"

        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
