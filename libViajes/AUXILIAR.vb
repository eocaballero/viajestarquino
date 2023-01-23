Public Class AUXILIAR

    Public Shared Function auxSINO() As DataTable

        Dim dtAux As New DataTable
        Dim drAux As DataRow

        dtAux.Columns.Add("NOMBRE", GetType(String))
        dtAux.Columns.Add("ID", GetType(String))

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "SI"
        drAux("ID") = "SI"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "NO"
        drAux("ID") = "NO"

        dtAux.AcceptChanges()
        Return dtAux

    End Function

    Public Shared Function auxSN() As DataTable

        Dim dtAux As New DataTable
        Dim drAux As DataRow

        dtAux.Columns.Add("NOMBRE", GetType(String))
        dtAux.Columns.Add("ID", GetType(String))

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "SI"
        drAux("ID") = "S"

        drAux = dtAux.NewRow
        dtAux.Rows.Add(drAux)
        drAux("NOMBRE") = "NO"
        drAux("ID") = "N"

        dtAux.AcceptChanges()
        Return dtAux

    End Function

    Public Shared Function ObtenerEscalar(ByVal pSQL As String, ByVal pParametros As Parametros) As Object

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        
        Try
            oDatos.AbrirConexion()
            Return oDatos.ObtenerEscalar(pSQL, pParametros)

        Catch ex As Exception
            Throw ex

        Finally
            oDatos.CerrarConexion()

        End Try

    End Function

    Public Shared Function ObtenerTabla(ByVal pSQL As String, ByVal pParametros As Parametros, Optional ByVal pUnaFila As Boolean = False) As DataTable

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim dtRet As DataTable
        
        Try
            oDatos.AbrirConexion()
            dtRet = oDatos.ObtenerTabla(pSQL, pParametros, pUnaFila)
            Return dtRet

        Catch ex As Exception
            Throw ex

        Finally
            oDatos.CerrarConexion()

        End Try

    End Function

    Public Shared Function EjecutarConsulta(ByVal pSQL As String, ByVal pParametros As Parametros) As Long

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim nRet As Long
        
        Try
            oDatos.AbrirConexion()
            nRet = oDatos.EjecutarConsulta(pSQL, pParametros)
            Return nRet

        Catch ex As Exception
            Throw ex

        Finally
            oDatos.CerrarConexion()

        End Try

    End Function

    Public Shared Function ValidarClave(ByVal pCLAVE As String) As Boolean

        Dim bSegura As Boolean = True

        Dim oReg As System.Text.RegularExpressions.Regex
        If CStr(pCLAVE).Length < 6 Then
            bSegura = False
        End If

        oReg = New System.Text.RegularExpressions.Regex(".*[a-z].*")
        If Not oReg.IsMatch(pCLAVE) Then
            bSegura = False
        End If

        oReg = New System.Text.RegularExpressions.Regex(".*[A-Z].*")
        If Not oReg.IsMatch(pCLAVE) Then
            bSegura = False
        End If

        oReg = New System.Text.RegularExpressions.Regex(".*[0-9].*")
        If Not oReg.IsMatch(pCLAVE) Then
            bSegura = False
        End If

        Return bSegura

    End Function

    Public Shared Property Parametro(ByVal pClave As String) As Object
        Get

            Dim sSQL As String = "SELECT PAR_VALOR FROM PARAMETROS WHERE PAR_CLAVE = ?pCLAVE"
            Dim oPar As New DBUtilidades.Datos.Parametros
            Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()

            oPar.Add("pCLAVE", pClave)
            Return oDatos.ObtenerEscalar(sSQL, oPar)

        End Get
        Set(ByVal value As Object)

            Dim sSQL As String = "UPDATE PARAMETROS SET PAR_VALOR = ?pVALOR WHERE PAR_CLAVE = ?pCLAVE"
            Dim oPar As New DBUtilidades.Datos.Parametros
            Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()

            oPar.Add("pVALOR", value)
            oPar.Add("pCLAVE", pClave)
            oDatos.EjecutarConsulta(sSQL, oPar)

        End Set
    End Property

    Public Shared ReadOnly Property FechaActual() As Date
        Get
            Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
            Return oDatos.ObtenerFechaServidor
        End Get
    End Property

    Public Shared Function ToBase64(ByVal data() As Byte) As String
        If data Is Nothing Then Throw New ArgumentNullException("data")
        Return Convert.ToBase64String(data)
    End Function

    Public Shared Function FromBase64(ByVal base64 As String) As Byte()
        If base64 Is Nothing Then Throw New ArgumentNullException("base64")
        Return Convert.FromBase64String(base64)
    End Function

End Class

Public Module SQL

    Public Function DATEFORMAT(ByVal pVALOR) As String

        Return "CONVERT(VARCHAR(10), " & pVALOR & ", 111)"
        'Return "CONVERT(VARCHAR(10), " & pVALOR & ", 102)"

    End Function

End Module