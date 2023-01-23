Public Class SEGURIDAD_USUARIOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("SEGURIDAD_USUARIOS", "USR")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pLOGIN As Object, ByVal pNOMBRE As Object, ByVal pGRUPO As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        oPar.Add("pLOGIN", pLOGIN)
        oPar.Add("pNOMBRE", pNOMBRE)
        oPar.Add("pGRUPO", pGRUPO)

        sSQL = "SELECT USR_ID, USR_NOMBRE, USR_LOGIN "
        sSQL += "FROM SEGURIDAD_USUARIOS "
        sSQL += "WHERE USR_LOGIN LIKE CONCAT('%', COALESCE(?pLOGIN, ''), '%') "
        sSQL += "AND USR_NOMBRE LIKE CONCAT('%', COALESCE(?pNOMBRE, ''), '%') "
        sSQL += "AND USR_ID IN (SELECT UGR_USR_ID FROM  SEGURIDAD_USUARIOSxGRUPOS WHERE UGR_GRP_ID = COALESCE(?pGRUPO, UGR_GRP_ID)) "
        sSQL += "ORDER BY USR_NOMBRE"

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelCBO() As DataTable

        Dim sSQL As String

        sSQL = "SELECT USR_ID, USR_NOMBRE "
        sSQL += "FROM SEGURIDAD_USUARIOS "
        sSQL += "ORDER BY USR_NOMBRE"

        Return AUXILIAR.ObtenerTabla(sSQL, Nothing)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM SEGURIDAD_USUARIOS WHERE USR_ID = ?pID"
        oPar.Add("pID", pID)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, True)

    End Function

    Public Shared Function SelLOGIN(ByVal pLOGIN As String, ByVal pCLAVE As String) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM SEGURIDAD_USUARIOS WHERE USR_LOGIN = ?pLOGIN AND USR_CLAVE = MD5(?pCLAVE)"
        oPar.Add("pLOGIN", pLOGIN)
        oPar.Add("pCLAVE", pCLAVE)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, False)

    End Function

    Public Function SelPERMISOS() As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT OPC_CLAVE, OPC_DESCRIPCION, "
        sSQL += "MAX(COALESCE(GOP_EJECUTAR,'N')) AS GOP_EJECUTAR, "
        sSQL += "MAX(COALESCE(GOP_AGREGAR,'N')) AS GOP_AGREGAR, "
        sSQL += "MAX(COALESCE(GOP_MODIFICAR,'N')) AS GOP_MODIFICAR, "
        sSQL += "MAX(COALESCE(GOP_ELIMINAR,'N')) AS GOP_ELIMINAR, "
        sSQL += "MAX(COALESCE(GOP_VER,'N')) AS GOP_VER "
        sSQL += "FROM SEGURIDAD_OPCIONES "
        sSQL += "LEFT JOIN (SEGURIDAD_GRUPOSxOPCIONES "
        sSQL += "INNER JOIN SEGURIDAD_USUARIOSxGRUPOS ON UGR_GRP_ID = GOP_GRP_ID AND UGR_USR_ID = ?pUSUARIO) ON OPC_CLAVE = GOP_OPC_CLAVE "
        sSQL += "GROUP BY OPC_CLAVE, OPC_DESCRIPCION ORDER BY OPC_DESCRIPCION "

        oPar.Add("pUSUARIO", SEGURIDAD_SESION.Actual.Usuario("USR_ID"))
        Return AUXILIAR.ObtenerTabla(sSQL, oPar, False)

    End Function

#End Region

#Region "TRANSACCIONES"

    Public Shared Function traCAMBIARCLAVE(ByVal pID As Long, ByVal pCLAVE As String, ByVal pNUEVA As String, _
                                    ByVal pCONFIRMAR As String) As Boolean

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim oPar As New Parametros
        Dim sSQL As String

        If pNUEVA = pCLAVE Then
            Return False
        End If

        If pNUEVA <> pCONFIRMAR Then
            Return False
        End If

        If Not auxVALIDARCLAVE(pNUEVA) Then
            Return False
        End If

        sSQL = "UPDATE SEGURIDAD_USUARIOS SET USR_CLAVE = MD5(?pNUEVA) WHERE USR_ID = ?pID AND USR_CLAVE = MD5(?pCLAVE)"
        oPar.Add("pNUEVA", pNUEVA, False)
        oPar.Add("pID", pID)
        oPar.Add("pCLAVE", pCLAVE, False)

        Return (oDatos.EjecutarConsulta(sSQL, oPar) > 0)

    End Function

    Public Shared Function traREESTABLECERCLAVE(ByVal pID As Long, ByVal pNUEVA As String, ByVal pCONFIRMAR As String) As Boolean

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim oPar As New Parametros
        Dim sSQL As String

        If pNUEVA <> pCONFIRMAR Then
            Return False
        End If

        If Not auxVALIDARCLAVE(pNUEVA) Then
            Return False
        End If

        sSQL = "UPDATE SEGURIDAD_USUARIOS SET USR_CLAVE = MD5(?pNUEVA) WHERE USR_ID = ?pID"
        oPar.Add("pNUEVA", pNUEVA, False)
        oPar.Add("pID", pID)

        Return (oDatos.EjecutarConsulta(sSQL, oPar) > 0)

    End Function

#End Region

#Region "AUXILIARES"

    Public Shared Function auxVALIDARCLAVE(ByVal pCLAVE As String) As Boolean

        Dim oReg As System.Text.RegularExpressions.Regex

        If CStr(pCLAVE).Length < 6 Then
            Return False
        End If

        oReg = New System.Text.RegularExpressions.Regex(".*[a-z].*")
        If Not oReg.IsMatch(pCLAVE) Then
            Return False
        End If

        oReg = New System.Text.RegularExpressions.Regex(".*[A-Z].*")
        If Not oReg.IsMatch(pCLAVE) Then
            Return False
        End If

        oReg = New System.Text.RegularExpressions.Regex(".*[0-9].*")
        If Not oReg.IsMatch(pCLAVE) Then
            Return False
        End If

        Return True

    End Function

    Public Shared Function auxESTADOS() As DataTable

        Dim dtAux As New DataTable
        Dim drAux As DataRow

        dtAux.Columns.Add("NOMBRE", GetType(String))
        dtAux.Columns.Add("ID", GetType(String))

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "ACTIVO"
        drAux("ID") = "ACTIVO"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "INACTIVO"
        drAux("ID") = "INACTIVO"

        dtAux.AcceptChanges()
        Return dtAux

    End Function

#End Region

End Class
