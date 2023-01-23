Public Class CONTRATOS_TIPOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("CONTRATOS_TIPOS", "CONT")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA() As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * "
        sSQL += "FROM CONTRATOS_TIPOS "
        sSQL += "ORDER BY CONT_NOMBRE"

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String

        sSQL = "SELECT CONT_ID, CONT_NOMBRE "
        sSQL += "FROM CONTRATOS_TIPOS "
        sSQL += "ORDER BY 2"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM CONTRATOS_TIPOS WHERE CONT_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
