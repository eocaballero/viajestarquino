Public Class frmCOBROSErrores

    Public Shared Sub Mostrar(ByVal pErrores As String)

        Dim frmAux As New frmCOBROSErrores
        frmAux.txtErrores.Text = pErrores
        frmAux.ShowDialog()

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

End Class