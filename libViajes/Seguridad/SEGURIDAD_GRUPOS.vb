Public Class SEGURIDAD_GRUPOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("SEGURIDAD_GRUPOS", "GRP")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA() As DataTable

        Dim sSQL As String

        sSQL = "SELECT GRP_ID, GRP_NOMBRE "
        sSQL += "FROM SEGURIDAD_GRUPOS "
        sSQL += "ORDER BY GRP_NOMBRE"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String

        sSQL = "SELECT GRP_ID, GRP_NOMBRE "
        sSQL += "FROM SEGURIDAD_GRUPOS "
        sSQL += "ORDER BY GRP_NOMBRE"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT GRP_ID, GRP_NOMBRE FROM SEGURIDAD_GRUPOS WHERE GRP_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
