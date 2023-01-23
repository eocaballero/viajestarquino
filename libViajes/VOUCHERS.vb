Public Class VOUCHERS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("VOUCHERS", "VOU")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pSERVICIO As Object, ByVal pPROVEEDOR As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL += "SELECT VOU.*, PRO_NOMBRE "
        sSQL += "FROM VOUCHERS VOU "
        sSQL += "INNER JOIN COMPRAS_PROVEEDORES ON VOU_PRO_ID = PRO_ID "
        sSQL += "WHERE VOU_SERVICIO LIKE CONCAT('%', COALESCE(?pSERVICIO, ''), '%') "
        sSQL += "  AND VOU_PRO_ID = COALESCE(?pPROVEEDOR, VOU_PRO_ID) "

        'If XString(pFALTANTES, "N") = "S" Then
        '    sSQL += "  AND COALESCE(VOU_STOCK, 0) < COALESCE(VOU_STOCK_MINIMO) "
        'End If

        sSQL += "ORDER BY VOU_SERVICIO "

        oPar.Add("pSERVICIO", pSERVICIO)
        oPar.Add("pPROVEEDOR", pPROVEEDOR)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelCBO(ByVal pPROVEEDOR As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT VOU_ID, CONCAT(VOU_SERVICIO, COALESCE(CONCAT(' (', PRO_NOMBRE, ')'), '')) AS VOU_NOMBRE "
        sSQL += "FROM VOUCHERS "
        sSQL += "INNER JOIN COMPRAS_PROVEEDORES ON VOU_PRO_ID = PRO_ID "
        sSQL += "WHERE VOU_PRO_ID = COALESCE(?pPROVEEDOR, VOU_PRO_ID) "
        sSQL += "ORDER BY 2"

        oPar.Add("pPROVEEDOR", pPROVEEDOR)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM VOUCHERS WHERE VOU_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

    Public Shared Sub traSTOCK(ByVal pID As Object, ByVal pCANTIDAD As Object)

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "UPDATE VOUCHERS SET VOU_STOCK = COALESCE(VOU_STOCK, 0) + ?pCANTIDAD WHERE VOU_ID = ?pID"
        oPar.Add("pCANTIDAD", pCANTIDAD)
        oPar.Add("pID", pID)
        AUXILIAR.EjecutarConsulta(sSQL, oPar)

    End Sub

End Class
