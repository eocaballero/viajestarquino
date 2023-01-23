Public Class SEGURIDAD_SESION

    Private Shared oSesion As SEGURIDAD_SESION
    Private Sub New()
        Me.sEstado = "CERRADA"
        Me.oPermisos = Nothing
    End Sub

    Private sEstado As String
    Public ReadOnly Property Estado() As String
        Get
            Return sEstado
        End Get
    End Property

    Private oUsuario As DataRow
    Public ReadOnly Property Usuario() As DataRow
        Get
            If oUsuario Is Nothing Then
                Dim oUSR As SEGURIDAD_USUARIOS
                oUsuario = oUSR.SelID(0).Rows(0)
            End If
            Return oUsuario
        End Get
    End Property

    Private oPermisos As DataTable
    Public ReadOnly Property Permisos() As DataTable
        Get
            Return oPermisos
        End Get
    End Property

    Public Shared Function IniciarSesion(ByVal pCODIGO As String, ByVal pCLAVE As String) As SEGURIDAD_SESION

        Dim oUSR As New SEGURIDAD_USUARIOS
        Dim dtUSR As DataTable

        oSesion = New SEGURIDAD_SESION

        dtUSR = oUSR.SelLOGIN(pCODIGO, pCLAVE)

        If dtUSR.Rows.Count = 1 Then
            oSesion.oUsuario = oUSR.SelID(dtUSR.Rows(0)("USR_ID")).Rows(0)
            oSesion.sEstado = "INGRESO ACEPTADO"
            oSesion.oPermisos = oUSR.SelPERMISOS()
        Else
            oSesion.oPermisos = Nothing
            oSesion.sEstado = "INGRESO RECHAZADO - USUARIO O CLAVE INCORRECTOS"            
        End If

        SEGURIDAD_AUDITORIAS.Registrar(oSesion.sEstado, pCODIGO)    
        Return oSesion

    End Function

    Public Shared Sub CerrarSesion()
        oSesion = New SEGURIDAD_SESION
    End Sub

    Public Shared ReadOnly Property Actual() As SEGURIDAD_SESION
        Get
            If oSesion Is Nothing Then oSesion = New SEGURIDAD_SESION
            Return oSesion
        End Get
    End Property

#Region "CONSULTAS PERMISOS"

    Public Function Permiso(ByVal pOPCION As String, Optional ByVal pPERMISO As String = "EJECUTAR") As Boolean

        Dim drRows() As DataRow

        Try
            drRows = Permisos.Select("OPC_CLAVE = '" & pOPCION & "'")
            If Not drRows.Length = 0 Then
                If drRows(0)("GOP_" & pPERMISO) = "S" Then
                    Return True
                Else
                    Return False
                End If
            End If
            Return False

        Catch ex As Exception
            Return False

        End Try

    End Function

#End Region

End Class
