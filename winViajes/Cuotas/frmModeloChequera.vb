Public Class frmModeloChequera

    Dim sRet As String = ""

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        sRet = "SIRO"
        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click

        sRet = "SIRO_METSER"
        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        
    End Sub

    Public Shared Function Seleccionar() As String

        Dim frmAux As New frmModeloChequera

        If frmAux.ShowDialog = Windows.Forms.DialogResult.OK Then
            Return frmAux.sRet
        End If

        Return ""

    End Function



End Class