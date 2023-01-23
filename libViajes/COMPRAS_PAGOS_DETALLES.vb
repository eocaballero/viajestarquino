Public Class COMPRAS_PAGOS_DETALLES
    Inherits ABMBase

    Public Sub New()
        MyBase.New("COMPRAS_PAGOS_DETALLES", "PAGD")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim nRet As Long

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            COMPRAS.traPAGADO(pREGISTRO("PAGD_COM_ID"), pREGISTRO("PAGD_IMPORTE"))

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
        Dim drPAGD As DataRow

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            drPAGD = SelID(pVALORCLAVE).Rows(0)
            COMPRAS.traPAGADO(drPAGD("PAGD_COM_ID"), -drPAGD("PAGD_IMPORTE"))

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
        Dim nRet As Long
        Dim drAux As DataRow = SelID(pREGISTRO("PAGD_ID")).Rows(0)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion

            abmDELETE(pREGISTRO("PAGD_ID"))
            nRet = abmINSERT(pREGISTRO)

            oDatos.TerminarTransaccion(True, bTra)
            Return nRet

        Catch ex As Exception
            Throw ex

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Function

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pPAG As Object, ByVal pPRO As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT PAGD.*, COM_ID, COM_FECHA, COM_COMPROBANTE, COM_IMPORTE, COM_PAGADO, COM_IMPORTE - (COALESCE(COM_PAGADO, 0) - COALESCE(PAGD_IMPORTE, 0)) AS COM_SALDO, (COM_IMPORTE - COM_PAGADO) AS PAGD_SALDO "
        sSQL += "FROM COMPRAS "
        sSQL += "LEFT JOIN COMPRAS_PAGOS_DETALLES PAGD ON COM_ID = PAGD_COM_ID AND PAGD_PAG_ID = ?pPAG "
        sSQL += "WHERE PAGD_PAG_ID IS NOT NULL OR COALESCE(COM_PAGADO, 0) < COM_IMPORTE AND COM_PRO_ID = ?pPRO "
        sSQL += "ORDER BY COALESCE(PAGD_ID, 99999999), COM_FECHA "

        oPar.Add("pPAG", pPAG)
        oPar.Add("pPRO", pPRO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM COMPRAS_PAGOS_DETALLES WHERE PAGD_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

    Public Shared Function SelDELETE_PAG(ByVal pPAG As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT PAGD_ID FROM COMPRAS_PAGOS_DETALLES WHERE PAGD_PAG_ID = ?pPAG"
        oPar.Add("pPAG", pPAG)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, False)

    End Function

#End Region

End Class
