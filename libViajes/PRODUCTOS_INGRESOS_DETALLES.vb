Public Class PRODUCTOS_INGRESOS_DETALLES
    Inherits ABMBase

    Public Sub New()
        MyBase.New("PRODUCTOS_INGRESOS_DETALLES", "PIND")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim nRet As Long

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            PRODUCTOS.TraStock(pREGISTRO("PIND_PRD_ID"), pREGISTRO("PIND_CANTIDAD"))
            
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
        Dim drPIND As DataRow

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drPIND = SelID(pVALORCLAVE).Rows(0)

            PRODUCTOS.traSTOCK(drPIND("PIND_PRD_ID"), -drPIND("PIND_CANTIDAD"))
            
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
        Dim drPIND As DataRow
        Dim nRet As Long
        Dim drAux As DataRow = SelID(pREGISTRO("PIND_ID")).Rows(0)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drPIND = SelID(pREGISTRO("PIND_ID")).Rows(0)

            If drPIND("PIND_CANTIDAD") <> pREGISTRO("PIND_CANTIDAD") Or drPIND("PIND_PRD_ID") <> pREGISTRO("PIND_PRD_ID") Then
                PRODUCTOS.traSTOCK(drPIND("PIND_PRD_ID"), -drPIND("PIND_CANTIDAD"))
                PRODUCTOS.traSTOCK(pREGISTRO("PIND_PRD_ID"), pREGISTRO("PIND_CANTIDAD"))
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

    Public Shared Function SelGRILLA(ByVal pPIN As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT PIND.*, PRD_NOMBRE, PIND_CANTIDAD*PIND_PRECIO AS PIND_TOTAL "
        sSQL += "FROM PRODUCTOS_INGRESOS_DETALLES PIND "
        sSQL += "INNER JOIN PRODUCTOS ON PIND_PRD_ID = PRD_ID "        
        sSQL += "WHERE PIND_PIN_ID = ?pPIN "

        oPar.Add("pPIN", pPIN)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM PRODUCTOS_INGRESOS_DETALLES WHERE PIND_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

    Public Shared Function SelDELETE_PIN(ByVal pPIN As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT PIND_ID FROM PRODUCTOS_INGRESOS_DETALLES WHERE PIND_PIN_ID = ?pPIN"
        oPar.Add("pPIN", pPIN)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
