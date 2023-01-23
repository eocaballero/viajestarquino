Public Class COLEGIOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("COLEGIOS", "COL")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pNOMBRE As Object, ByVal pPOBLACION As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * "
        sSQL += "FROM COLEGIOS "
        sSQL += "WHERE COL_NOMBRE LIKE CONCAT('%', COALESCE(?pNOMBRE, ''), '%') "
        sSQL += "  AND COALESCE(COL_POBLACION, '') LIKE CONCAT('%', COALESCE(?pPOBLACION, ''), '%') "
        sSQL += "ORDER BY COL_NOMBRE"

        oPar.Add("pNOMBRE", pNOMBRE)
        oPar.Add("pPOBLACION", pPOBLACION)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String

        sSQL = "SELECT COL_ID, CONCAT(COL_NOMBRE, '  (', COALESCE(COL_CODIGO_LOCALIDAD, '-'), ')') AS COL_NOMBRE, COL_CODIGO, COL_CODIGO_LOCALIDAD "
        sSQL += "FROM COLEGIOS "
        sSQL += "ORDER BY 2"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelGENERAR() As DataTable

        Dim sSQL As String

        sSQL = "SELECT DISTINCT COL_ID, CONCAT(COL_NOMBRE, '  (', COALESCE(COL_CODIGO_LOCALIDAD, '-'), ')') AS COL_NOMBRE "
        sSQL += "FROM COLEGIOS "
        sSQL += "INNER JOIN CONTRATOS ON CON_COL_ID = COL_ID "
        sSQL += "INNER JOIN ALUMNOS ON ALU_CON_ID = CON_ID "
        sSQL += "LEFT JOIN CUOTAS ON CUO_ALU_ID = ALU_ID "
        sSQL += "WHERE CUO_ID IS NULL "
        sSQL += "ORDER BY 2"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelREFINANCIAR() As DataTable

        Dim sSQL As String

        sSQL = "SELECT DISTINCT COL_ID, CONCAT(COL_NOMBRE, '  (', COALESCE(COL_CODIGO_LOCALIDAD, '-'), ')') AS COL_NOMBRE "
        sSQL += "FROM COLEGIOS "
        sSQL += "INNER JOIN CONTRATOS ON CON_COL_ID = COL_ID "
        sSQL += "INNER JOIN ALUMNOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN CUOTAS ON CUO_ALU_ID = ALU_ID AND COALESCE(CUO_COBRO_ESTADO, '') NOT IN ('COBRADO', 'REFINANCIADO') "
        sSQL += "ORDER BY 2"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM COLEGIOS WHERE COL_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

#End Region

End Class
