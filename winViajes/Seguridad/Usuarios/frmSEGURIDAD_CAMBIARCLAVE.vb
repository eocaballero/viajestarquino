Public Class frmSEGURIDAD_CAMBIARCLAVE

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Me.txtActual.Enabled Then
            If Me.txtActual.Text.Trim = "" Then
                MessageBox.Show("Debe ingresar su clave actual", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtActual.Focus()
                Exit Sub
            End If
        End If

        If Me.txtNueva.Text.Trim = "" Then
            MessageBox.Show("Debe ingresar su clave nueva", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtNueva.Focus()
            Exit Sub
        End If

        If Me.txtConfirmar.Text.Trim <> Me.txtNueva.Text.Trim Then
            MessageBox.Show("Su clave nueva no ha sido confirmada correctamente", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtConfirmar.A_Valor = Nothing
            Me.txtConfirmar.Focus()
            Exit Sub
        End If

        If Me.txtActual.Enabled Then
            If Me.txtActual.Text.Trim = Me.txtNueva.Text.Trim Then
                MessageBox.Show("Su clave nueva no puede ser igual que la actual", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtNueva.A_Valor = Nothing
                Me.txtConfirmar.A_Valor = Nothing
                Me.txtNueva.Focus()
                Exit Sub
            End If
        End If

        If Not libViajes.SEGURIDAD_USUARIOS.auxVALIDARCLAVE(Me.txtNueva.A_Valor) Then
            MessageBox.Show("La contraseña introducida no es segura, al menos debe contener, una letra mayuscula, una minuscula, un numero, y tener una longitud minima de 6", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If Me.txtActual.Enabled Then
            If Not libViajes.SEGURIDAD_USUARIOS.traCAMBIARCLAVE(Sesion.Usuario("USR_ID"), Me.txtActual.A_Valor, Me.txtNueva.A_Valor, Me.txtConfirmar.A_Valor) Then
                MessageBox.Show("Su clave no ha podido ser cambiada. Porfavor, verifique los datos ingresados", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
            MessageBox.Show("Su clave ha sido cambiada con éxito.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            If Not libViajes.SEGURIDAD_USUARIOS.traREESTABLECERCLAVE(nUsuario, Me.txtNueva.A_Valor, Me.txtConfirmar.A_Valor) Then
                MessageBox.Show("La clave no ha podido ser cambiada. Porfavor, verifique los datos ingresados", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
            MessageBox.Show("La clave ha sido cambiada con éxito.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private nUsuario As Long = 0
    Public Sub New(Optional ByVal pUsuario As Long = 0)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        Me.txtActual.CharacterCasing = CharacterCasing.Normal
        Me.txtConfirmar.CharacterCasing = CharacterCasing.Normal
        Me.txtNueva.CharacterCasing = CharacterCasing.Normal

        nUsuario = pUsuario
        If nUsuario <> 0 Then
            Me.Text = "Reestablecer Clave"
            Me.txtActual.Enabled = False
        End If

    End Sub

    Private Sub frmSEGURIDAD_CAMBIARCLAVE_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If nUsuario <> 0 Then
            Me.txtNueva.Focus()
        Else
            Me.txtActual.Focus()
        End If

    End Sub

End Class