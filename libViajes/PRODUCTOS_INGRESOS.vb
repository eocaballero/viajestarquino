Public Class PRODUCTOS_INGRESOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("PRODUCTOS_INGRESOS", "PIN")
    End Sub

    Public Overrides Sub abmDELETE(ByVal pVALORCLAVE As Long)

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim oPIND As New PRODUCTOS_INGRESOS_DETALLES
        Dim drPIND As DataRow
        Dim dtPIND As DataTable

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            dtPIND = PRODUCTOS_INGRESOS_DETALLES.SelDELETE_PIN(pVALORCLAVE)
            For Each drPIND In dtPIND.Rows
                oPIND.abmDELETE(drPIND("PIND_ID"))
            Next

            MyBase.abmDELETE(pVALORCLAVE)
            oDatos.TerminarTransaccion(True, bTra)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pPRODUCTO As Object, ByVal pFECHAD As Object, ByVal pFECHAH As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT PIN_ID, PIN_FECHA, PIN_PRODUCTOS "
        sSQL += "FROM PRODUCTOS_INGRESOS "
        sSQL += "INNER JOIN (SELECT GROUP_CONCAT(PRD_NOMBRE) AS PIN_PRODUCTOS, PIND_PIN_ID "
        sSQL += "            FROM PRODUCTOS_INGRESOS_DETALLES "
        sSQL += "            INNER JOIN PRODUCTOS ON PIND_PRD_ID = PRD_ID "
        sSQL += "            GROUP BY PIND_PIN_ID)AS PIND ON PIND_PIN_ID = PIN_ID "
        sSQL += "WHERE DATE(PIN_FECHA) BETWEEN DATE(COALESCE(?pFECHAD, PIN_FECHA)) AND DATE(COALESCE(?pFECHAH, PIN_FECHA)) "

        If XString(pPRODUCTO, "") <> "" Then
            sSQL += "  AND PIN_ID IN (SELECT PIND_PIN_ID "
            sSQL += "                 FROM PRODUCTOS_INGRESOS_DETALLES "
            sSQL += "                 INNER JOIN PRODUCTOS ON PIND_PRD_ID = PRD_ID "
            sSQL += "                   AND PRD_NOMBRE LIKE CONCAT('%', COALESCE(?pPRODUCTO, ''), '%') "
            sSQL += "                 ) "
        End If

        sSQL += "ORDER BY PIN_FECHA DESC "

        oPar.Add("pFECHAD", pFECHAD)
        oPar.Add("pFECHAH", pFECHAH)
        oPar.Add("pPRODUCTO", pPRODUCTO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT PIN.* "
        sSQL += "FROM PRODUCTOS_INGRESOS PIN "
        sSQL += "WHERE PIN_ID = ?pID "

        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
