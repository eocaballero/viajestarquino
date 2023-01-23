Public Class PRODUCTOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("PRODUCTOS", "PRD")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pNOMBRE As Object, ByVal pFALTANTES As String) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * "
        sSQL += "FROM PRODUCTOS "
        sSQL += "WHERE PRD_NOMBRE LIKE CONCAT('%', COALESCE(?pNOMBRE, ''), '%') "

        If XString(pFALTANTES, "N") = "S" Then
            sSQL += "  AND COALESCE(PRD_STOCK, 0) < COALESCE(PRD_STOCK_MINIMO) "
        End If

        sSQL += "ORDER BY PRD_NOMBRE"

        oPar.Add("pNOMBRE", pNOMBRE)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String

        sSQL = "SELECT PRD_ID, PRD_NOMBRE "
        sSQL += "FROM PRODUCTOS "
        sSQL += "ORDER BY 2"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM PRODUCTOS WHERE PRD_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

    Public Shared Sub traSTOCK(ByVal pID As Object, ByVal pCANTIDAD As Object)

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "UPDATE PRODUCTOS SET PRD_STOCK = COALESCE(PRD_STOCK, 0) + ?pCANTIDAD WHERE PRD_ID = ?pID"
        oPar.Add("pCANTIDAD", pCANTIDAD)
        oPar.Add("pID", pID)
        AUXILIAR.EjecutarConsulta(sSQL, oPar)

    End Sub

End Class
