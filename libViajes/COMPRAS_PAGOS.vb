Public Class COMPRAS_PAGOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("COMPRAS_PAGOS", "PAG")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long

        pREGISTRO("PAG_FECHA_REGISTRO") = libViajes.AUXILIAR.FechaActual
        pREGISTRO("PAG_USR_ID") = libViajes.SEGURIDAD_SESION.Actual.Usuario("USR_ID")

        Return MyBase.abmINSERT(pREGISTRO)

    End Function

    Public Overrides Sub abmDELETE(ByVal pVALORCLAVE As Long)

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim oPAGD As New COMPRAS_PAGOS_DETALLES
        Dim drPAGD As DataRow
        Dim dtPAGD As DataTable
        Dim drPAG As DataRow

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drPAG = SelID(pVALORCLAVE).Rows(0)

            dtPAGD = COMPRAS_PAGOS_DETALLES.SelDELETE_PAG(pVALORCLAVE)
            For Each drPAGD In dtPAGD.Rows
                oPAGD.abmDELETE(drPAGD("PAGD_ID"))
            Next

            MyBase.abmDELETE(pVALORCLAVE)
            oDatos.TerminarTransaccion(True, bTra)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pPROVEEDOR As Object, ByVal pCOMPROBANTE As Object, ByVal pFECHAD As Object, ByVal pFECHAH As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT PAG_ID, PAG_FECHA, PRO_NOMBRE, PAG_IMPORTE "
        sSQL += "FROM COMPRAS_PAGOS "
        sSQL += "LEFT JOIN COMPRAS_PAGOS_DETALLES ON PAGD_PAG_ID = PAG_ID "
        sSQL += "LEFT JOIN COMPRAS ON PAGD_COM_ID = COM_ID "
        sSQL += "INNER JOIN COMPRAS_PROVEEDORES ON PAG_PRO_ID = PRO_ID  "
        sSQL += "WHERE COALESCE(PRO_ID, 0) = COALESCE(?pPROVEEDOR, PRO_ID, 0) "
        sSQL += "  AND DATE(PAG_FECHA) BETWEEN DATE(COALESCE(?pFECHAD, PAG_FECHA)) AND DATE(COALESCE(?pFECHAH, PAG_FECHA)) "
        sSQL += "  AND COALESCE(COM_COMPROBANTE, '') LIKE CONCAT('%', COALESCE(?pCOMPROBANTE, '%'), '%') "
        sSQL += "GROUP BY PAG_ID, PAG_FECHA, PRO_NOMBRE, PAG_IMPORTE "
        sSQL += "ORDER BY PAG_FECHA DESC "

        oPar.Add("pPROVEEDOR", pPROVEEDOR)
        oPar.Add("pFECHAD", pFECHAD)
        oPar.Add("pFECHAH", pFECHAH)
        oPar.Add("pCOMPROBANTE", pCOMPROBANTE)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * "
        sSQL += "FROM COMPRAS_PAGOS  "
        'sSQL += "LEFT JOIN (SELECT PAGD_PAG_ID, SUM(PAGD_IMPORTE) AS PAG_IMPORTE FROM COMPRAS_PAGOS_DETALLES GROUP BY PAGD_PAG_ID) AS AUX ON PAGD_PAG_ID = PAG_ID "
        sSQL += "WHERE PAG_ID = ?pID "

        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

    Public Shared Function RptFICHA(ByVal pID As Long) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL += "SELECT PAG_ID, PAG_FECHA, PAG_OBSERVACIONES, PRO_NOMBRE, PAGD_IMPORTE, COM_COMPROBANTE, COM_FECHA "
        sSQL += "FROM COMPRAS_PAGOS "
        sSQL += "INNER JOIN COMPRAS_PAGOS_DETALLES ON PAGD_PAG_ID = PAG_ID AND PAG_ID = ?pID "
        sSQL += "INNER JOIN COMPRAS ON PAGD_COM_ID = COM_ID "
        sSQL += "INNER JOIN COMPRAS_PROVEEDORES ON PAG_PRO_ID = PRO_ID "

        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, False)

    End Function

#End Region

End Class
