Public Class PRODUCTOS_EGRESOS_DETALLES
    Inherits ABMBase

    Public Sub New()
        MyBase.New("PRODUCTOS_EGRESOS_DETALLES", "PEGD")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim nRet As Long

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            PRODUCTOS.traSTOCK(pREGISTRO("PEGD_PRD_ID"), -pREGISTRO("PEGD_CANTIDAD"))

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
        Dim drPEGD As DataRow

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drPEGD = SelID(pVALORCLAVE).Rows(0)

            PRODUCTOS.traSTOCK(drPEGD("PEGD_PRD_ID"), drPEGD("PEGD_CANTIDAD"))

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
        Dim drPEGD As DataRow
        Dim nRet As Long
        Dim drAux As DataRow = SelID(pREGISTRO("PEGD_ID")).Rows(0)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drPEGD = SelID(pREGISTRO("PEGD_ID")).Rows(0)

            If drPEGD("PEGD_CANTIDAD") <> pREGISTRO("PEGD_CANTIDAD") Or drPEGD("PEGD_PRD_ID") <> pREGISTRO("PEGD_PRD_ID") Then
                PRODUCTOS.traSTOCK(drPEGD("PEGD_PRD_ID"), drPEGD("PEGD_CANTIDAD"))
                PRODUCTOS.traSTOCK(pREGISTRO("PEGD_PRD_ID"), -pREGISTRO("PEGD_CANTIDAD"))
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

    Public Shared Function SelGRILLA(ByVal pPEG As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT PEGD.*, PRD_NOMBRE, CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ') - ', COL_NOMBRE) AS CHAR) AS CON_NOMBREyCOLEGIO, CON_COL_ID "
        sSQL += "FROM PRODUCTOS_EGRESOS_DETALLES PEGD "
        sSQL += "INNER JOIN PRODUCTOS ON PEGD_PRD_ID = PRD_ID "
        sSQL += "LEFT JOIN CONTRATOS ON PEGD_CON_ID = CON_ID "
        sSQL += "LEFT JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE PEGD_PEG_ID = ?pPEG "

        oPar.Add("pPEG", pPEG)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM PRODUCTOS_EGRESOS_DETALLES WHERE PEGD_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

    Public Shared Function SelDELETE_PEG(ByVal pPEG As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT PEGD_ID FROM PRODUCTOS_EGRESOS_DETALLES WHERE PEGD_PEG_ID = ?pPEG"
        oPar.Add("pPEG", pPEG)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
