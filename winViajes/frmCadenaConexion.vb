Public Class frmCadenaConexion

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Me.txtServidor.Text.Trim = "" Then
            MessageBox.Show("Debe ingresar el nombre del servidor", "Conexion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtServidor.Focus()
            Exit Sub
        End If

        If Me.txtPuerto.Text.Trim = "" Then
            MessageBox.Show("Debe ingresar el número de puerto", "Conexion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPuerto.Focus()
            Exit Sub
        End If

        If Me.txtBase.Text.Trim = "" Then
            MessageBox.Show("Debe ingresar el nombre de la base de datos", "Conexion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtBase.Focus()
            Exit Sub
        End If

        If Me.txtUsuario.Text.Trim = "" Then
            MessageBox.Show("Debe ingresar el nombre de usuario", "Conexion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtUsuario.Focus()
            Exit Sub
        End If

        If Me.txtClave.Text.Trim = "" Then
            MessageBox.Show("Debe ingresar la clave del usuario", "Conexion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtClave.Focus()
            Exit Sub
        End If

        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Me.txtBase.CharacterCasing = CharacterCasing.Normal
        Me.txtClave.CharacterCasing = CharacterCasing.Normal
        Me.txtPuerto.CharacterCasing = CharacterCasing.Normal
        Me.txtServidor.CharacterCasing = CharacterCasing.Normal
        Me.txtUsuario.CharacterCasing = CharacterCasing.Normal

    End Sub

End Class