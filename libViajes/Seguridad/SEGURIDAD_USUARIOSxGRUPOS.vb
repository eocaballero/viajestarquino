Public Class SEGURIDAD_USUARIOSxGRUPOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("SEGURIDAD_USUARIOSxGRUPOS", "UGR")
    End Sub

    Public Function SelGRILLA(ByVal pUSUARIO As Long) As DataTable

        Dim oPar As New Parametros
        Dim sSQL As String

        sSQL = "SELECT UGR_ID, 0 AS UGR_USR_ID, GRP_ID AS UGR_GRP_ID, GRP_NOMBRE, "
        sSQL += "IF(COALESCE(UGR_ID, 0) = 0, 'N', 'S') AS UGR_SELECCIONADA "
        sSQL += "FROM SEGURIDAD_GRUPOS "
        sSQL += "LEFT JOIN SEGURIDAD_USUARIOSxGRUPOS ON UGR_GRP_ID = GRP_ID AND UGR_USR_ID = ?pUSUARIO "
        sSQL += "ORDER BY GRP_NOMBRE"

        oPar.Add("pUSUARIO", pUSUARIO)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

End Class
