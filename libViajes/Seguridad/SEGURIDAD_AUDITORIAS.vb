Public Class SEGURIDAD_AUDITORIAS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("SEGURIDAD_AUDITORIAS", "AUD")
        Me.oAUDITAR = False
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long

        pREGISTRO("AUD_USR_ID") = SEGURIDAD_SESION.Actual.Usuario("USR_ID")
        pREGISTRO("AUD_FECHA") = AUXILIAR.FechaActual
        Return MyBase.abmINSERT(pREGISTRO)

    End Function

    Private Shadows Function abmREPLACE(ByRef pDATOS As DataTable) As Object
        Return Nothing
    End Function

    Private Shadows Function abmREPLACE(ByVal pREGISTRO As DataRow) As Long
        Return 0
    End Function

    Private Shadows Function abmUPDATE(ByVal pREGISTRO As DataRow) As Long
        Return 0
    End Function

#Region "CONSULTAS"

    'Public Shared Function SelGRILLA(ByVal pFECHAD As Object, ByVal pFECHAH As Object, ByVal pMOTIVO As Object, _
    '                          ByVal pUSUARIO As Object, ByVal pTABLA As Object, ByVal pIP As Object, _
    '                          ByVal pPALABRA_CLAVE As Object, ByVal pORDEN As Object, ByVal pLIMITE As Object) As DataTable

    '    Dim oPar As New Parametros
    '    Dim sSQL As String

    '    If pLIMITE > 0 Then
    '        sSQL = "SELECT TOP " & pLIMITE
    '    Else
    '        sSQL = "SELECT"
    '    End If

    '    sSQL += " AUD_FECHA, AUD_MOTIVO, AUD_TABLA, USR_NOMBRE, AUD_IP, AUD_OBSERVACIONES, AUD_VALOR_ORIGINAL, AUD_VALOR_NUEVO "
    '    sSQL += "FROM AUDITORIAS "
    '    sSQL += "LEFT JOIN USUARIOS ON AUD_USR_ID = USR_ID "
    '    sSQL += "WHERE " & SQL.DATEFORMAT("AUD_FECHA") & " BETWEEN " & SQL.DATEFORMAT("COALESCE(@pFECHAD, AUD_FECHA)") & " AND " & SQL.DATEFORMAT("COALESCE(@pFECHAH, AUD_FECHA)") & " "
    '    sSQL += "  AND AUD_MOTIVO = COALESCE(@pMOTIVO, AUD_MOTIVO) "
    '    sSQL += "  AND COALESCE(USR_NOMBRE, '') LIKE '%' + COALESCE(@pUSUARIO, '') + '%' "
    '    sSQL += "  AND COALESCE(AUD_TABLA, '') LIKE '%' + COALESCE(@pTABLA, '') + '%' "
    '    sSQL += "  AND COALESCE(AUD_IP, '') LIKE '%' + COALESCE(@pIP, '') + '%' "
    '    sSQL += "  AND COALESCE(AUD_OBSERVACIONES, '') LIKE '%' + COALESCE(@pPALABRA_CLAVE, '') + '%' "

    '    If XString(pORDEN, "") <> "" Then
    '        sSQL += "ORDER BY " & pORDEN
    '    Else
    '        sSQL += "ORDER BY AUD_FECHA DESC"
    '    End If

    '    oPar.Add("pFECHAD", pFECHAD)
    '    oPar.Add("pFECHAH", pFECHAH)
    '    oPar.Add("pMOTIVO", pMOTIVO)
    '    oPar.Add("pUSUARIO", pUSUARIO)
    '    oPar.Add("pTABLA", pTABLA)
    '    oPar.Add("pIP", pIP)
    '    oPar.Add("pPALABRA_CLAVE", pPALABRA_CLAVE)
    '    oPar.Add("pORDEN", pORDEN)
    '    oPar.Add("pLIMITE", pLIMITE)

    '    Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    'End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim dtRet As DataTable
        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT * FROM SEGURIDAD_AUDITORIAS WHERE AUD_ID = @pID"
        oPar.Add("pID", pID)
        dtRet = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        If pID = 0 Then
            dtRet.Rows(0)("AUD_USR_ID") = SEGURIDAD_SESION.Actual.Usuario("USR_ID")
        End If

        Return dtRet

    End Function

#End Region

#Region "TRANSACCIONES"

    Public Shared Sub Registrar(ByVal pMOTIVO As String, ByVal pOBSERVACIONES As String)

        Dim oAUD As New SEGURIDAD_AUDITORIAS
        Dim drAUD As DataRow

        drAUD = oAUD.SelID(0).Rows(0)
        drAUD("AUD_MOTIVO") = pMOTIVO
        drAUD("AUD_OBSERVACIONES") = pOBSERVACIONES
        
        oAUD.abmINSERT(drAUD)

    End Sub

#End Region

#Region "AUXILIARES"

    Public Shared Function auxMOTIVOS() As DataTable

        Dim dtAux As New DataTable
        Dim drAux As DataRow

        dtAux.Columns.Add("NOMBRE", GetType(String))
        dtAux.Columns.Add("ID", GetType(String))

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "INGRESO ACEPTADO"
        drAux("ID") = "INGRESO ACEPTADO"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "INGRESO RECHAZADO - USUARIO O CLAVE INCORRECTOS"
        drAux("ID") = "INGRESO RECHAZADO - USUARIO O CLAVE INCORRECTOS"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "REGISTRO CREADO"
        drAux("ID") = "REGISTRO CREADO"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "REGISTRO MODIFICADO"
        drAux("ID") = "REGISTRO MODIFICADO"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "REGISTRO ELIMINADO"
        drAux("ID") = "REGISTRO ELIMINADO"

        dtAux.AcceptChanges()
        Return dtAux

    End Function

    Public Shared Function auxMOTIVOSTABLAS() As DataTable

        Dim dtAux As New DataTable
        Dim drAux As DataRow

        dtAux.Columns.Add("NOMBRE", GetType(String))
        dtAux.Columns.Add("ID", GetType(String))

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "REGISTRO CREADO"
        drAux("ID") = "REGISTRO CREADO"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "REGISTRO MODIFICADO"
        drAux("ID") = "REGISTRO MODIFICADO"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "REGISTRO ELIMINADO"
        drAux("ID") = "REGISTRO ELIMINADO"

        dtAux.AcceptChanges()
        Return dtAux

    End Function

#End Region

End Class
