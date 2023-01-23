Public Class MEDIOS_PAGOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("MEDIOS_PAGOS", "MPG")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA() As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * "
        sSQL += "FROM MEDIOS_PAGOS "
        sSQL += "ORDER BY MPG_NOMBRE"

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String

        sSQL = "SELECT MPG_ID, MPG_NOMBRE "
        sSQL += "FROM MEDIOS_PAGOS "
        sSQL += "ORDER BY 2"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM MEDIOS_PAGOS WHERE MPG_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
