Public Class frmAFIP

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Not Validar() Then
            Exit Sub
        End If

        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        If Me.txtDesde.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha inicial", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtDesde.Focus()
            Return False
        End If

        If Me.txtHasta.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha final", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtHasta.Focus()
            Return False
        End If

        If Me.cboEMPRESA.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar la empresa", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboEMPRESA.Focus()
            Return False
        End If

        Return True

    End Function

End Class