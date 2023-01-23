Public Class VENDEDORES
    Inherits ABMBase

    Public Sub New()
        MyBase.New("VENDEDORES", "VEN")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA() As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * "
        sSQL += "FROM VENDEDORES "
        sSQL += "ORDER BY VEN_NOMBRE"

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String

        sSQL = "SELECT * "
        sSQL += "FROM VENDEDORES "
        sSQL += "ORDER BY VEN_NOMBRE "

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM VENDEDORES WHERE VEN_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
