Imports DBUtilidades.Utilidades.Conversiones

Public Class VENDEDORES_PAGOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("VENDEDORES_PAGOS", "PAGV")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pVENDEDOR As Object, ByVal pANO As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New Parametros

        sSQL += "SELECT PAGV_ID, PAGV_FECHA, PAGV_IMPORTE, VEN_NOMBRE, PAGV_ANO "
        sSQL += "FROM VENDEDORES_PAGOS "
        sSQL += "INNER JOIN VENDEDORES ON PAGV_VEN_ID = VEN_ID "
        sSQL += "WHERE DATE(PAGV_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND VEN_ID = COALESCE(?pVENDEDOR, VEN_ID) "
        sSQL += "  AND COALESCE(PAGV_ANO, 0) = COALESCE(?pANO, PAGV_ANO, 0) "
        sSQL += "ORDER BY PAGV_FECHA DESC "

        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)
        oPar.Add("pVENDEDOR", pVENDEDOR)
        oPar.Add("pANO", pANO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT PAGV.* "
        sSQL += "FROM VENDEDORES_PAGOS PAGV "
        sSQL += "WHERE PAGV_ID = ?pID"
        oPar.Add("pID", pID)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

#End Region

End Class
