Public Class COMPRAS_PROVEEDORES
    Inherits ABMBase

    Public Sub New()
        MyBase.New("COMPRAS_PROVEEDORES", "PRO")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pNOMBRE As Object) As DataTable

        Dim sSQL As String = ""
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL += "SELECT PRO_ID, PRO_NOMBRE, PRO_MAIL, PRO_TELEFONO, PRO_FAX, "
        sSQL += "COALESCE(PRO_SALDO, 0) + COALESCE(SUM(COM_IMPORTE - COALESCE(COM_PAGADO, 0)), 0) AS PRO_SALDO2 "
        sSQL += "FROM COMPRAS_PROVEEDORES "
        sSQL += "LEFT JOIN COMPRAS ON COM_PRO_ID = PRO_ID "
        sSQL += "WHERE PRO_NOMBRE LIKE CONCAT('%', COALESCE(?pNOMBRE, ''), '%') "
        sSQL += "GROUP BY PRO_ID, PRO_NOMBRE, PRO_MAIL, PRO_TELEFONO, PRO_FAX, PRO_SALDO "
        sSQL += "ORDER BY PRO_NOMBRE"

        oPar.Add("pNOMBRE", pNOMBRE)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String

        sSQL = "SELECT PRO_ID, PRO_NOMBRE, COALESCE(PRO_COSTO_FACTOR, 1.0) AS PRO_COSTO_FACTOR, PRO_SALDO "
        sSQL += "FROM COMPRAS_PROVEEDORES "
        sSQL += "ORDER BY PRO_NOMBRE"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM COMPRAS_PROVEEDORES WHERE PRO_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

    Public Shared Sub AgregarSaldo(ByVal pPRO As Long, ByVal pSALDO As Double)

        Dim oPRO As New COMPRAS_PROVEEDORES
        Dim drAux As DataRow

        drAux = oPRO.SelID(pPRO).Rows(0)
        drAux("PRO_SALDO") = XDouble(drAux("PRO_SALDO"), 0) + pSALDO
        oPRO.abmUPDATE(drAux)

    End Sub

End Class
