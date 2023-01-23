Public Class PRODUCTOS_EGRESOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("PRODUCTOS_EGRESOS", "PEG")
    End Sub

    Public Overrides Sub abmDELETE(ByVal pVALORCLAVE As Long)

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim oPEGD As New PRODUCTOS_EGRESOS_DETALLES
        Dim drPEGD As DataRow
        Dim dtPEGD As DataTable

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            dtPEGD = PRODUCTOS_EGRESOS_DETALLES.SelDELETE_PEG(pVALORCLAVE)
            For Each drPEGD In dtPEGD.Rows
                oPEGD.abmDELETE(drPEGD("PEGD_ID"))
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

        sSQL += "SELECT PEG_ID, PEG_FECHA, PEG_PRODUCTOS "
        sSQL += "FROM PRODUCTOS_EGRESOS "
        sSQL += "INNER JOIN (SELECT GROUP_CONCAT(PRD_NOMBRE) AS PEG_PRODUCTOS, PEGD_PEG_ID "
        sSQL += "            FROM PRODUCTOS_EGRESOS_DETALLES "
        sSQL += "            INNER JOIN PRODUCTOS ON PEGD_PRD_ID = PRD_ID "
        sSQL += "            GROUP BY PEGD_PEG_ID)AS PEGD ON PEGD_PEG_ID = PEG_ID "
        sSQL += "WHERE DATE(PEG_FECHA) BETWEEN DATE(COALESCE(?pFECHAD, PEG_FECHA)) AND DATE(COALESCE(?pFECHAH, PEG_FECHA)) "

        If XString(pPRODUCTO, "") <> "" Then
            sSQL += "  AND PEG_ID IN (SELECT PEGD_PEG_ID "
            sSQL += "                 FROM PRODUCTOS_EGRESOS_DETALLES "
            sSQL += "                 INNER JOIN PRODUCTOS ON PEGD_PRD_ID = PRD_ID "
            sSQL += "                   AND PRD_NOMBRE LIKE CONCAT('%', COALESCE(?pPRODUCTO, ''), '%') "
            sSQL += "                 ) "
        End If

        sSQL += "ORDER BY PEG_FECHA DESC "

        oPar.Add("pFECHAD", pFECHAD)
        oPar.Add("pFECHAH", pFECHAH)
        oPar.Add("pPRODUCTO", pPRODUCTO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT PEG.* "
        sSQL += "FROM PRODUCTOS_EGRESOS PEG "
        sSQL += "WHERE PEG_ID = ?pID "

        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
