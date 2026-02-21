Public Class frmLogin

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim sRtdo As libViajes.SEGURIDAD_SESION

        Try

            
            'General.ObtenerCodigoBarras("22120301571602752201091004100000157501000011004000")


            Me.Cursor = Cursors.WaitCursor : Me.Refresh()

            If Not Validar() Then
                Exit Sub
            End If

            sRtdo = libViajes.SEGURIDAD_SESION.IniciarSesion(Me.txtUsuario.A_Valor, Me.txtClave.A_Valor)
            Select Case sRtdo.Estado

                Case "INGRESO RECHAZADO - ACCESO NO PERMITIDO"
                    MessageBox.Show("Acceso no permitido." & vbCrLf & "Revise los datos ingresados.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.txtUsuario.Focus()

                Case "INGRESO RECHAZADO - USUARIO O CLAVE INCORRECTOS"
                    MessageBox.Show("Usuario y/o clave incorrectos." & vbCrLf & "Revise los datos ingresados.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.txtUsuario.Focus()

                    'Case "INGRESO RECHAZADO - USUARIO INACTIVO"
                    '    MessageBox.Show("Usuario bloqueado, contáctese con un administrador", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    '    Me.txtUsuario.Focus()

                Case "ERROR", "CERRADA"
                    MessageBox.Show("Ha ocurrido un error al intentar iniciar sesión." & vbCrLf & vbCrLf & "Intente nuevamente mas tarde.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.txtUsuario.Focus()

                Case "INGRESO ACEPTADO"
                    Me.Hide()
                    frmMDI = New frmPrincipal
                    frmMDI.Show()
                    Me.Dispose()

            End Select

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            Me.Cursor = Cursors.Default : Me.Refresh()

        End Try

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        End
    End Sub

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        Me.txtClave.CharacterCasing = CharacterCasing.Normal

        Me.Text += " - Versión " & Application.ProductVersion

    End Sub

    Private Function Validar() As Boolean

        If Me.txtUsuario.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el nombre de usuario", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.txtUsuario.Focus()
            Return False
        End If

        If Me.txtClave.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la clave del usuario", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.txtClave.Focus()
            Return False
        End If

        Return True

    End Function

    Private Sub frmLogin_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Conectar() Then
            End
        End If

    End Sub

End Class
