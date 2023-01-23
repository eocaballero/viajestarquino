Public Class frmCOBROSGet_Importe
    Private drDATO As DataRow

    Public Shared Function Mostrar(ByRef pRow As DataRow) As DialogResult
        Dim frmAux As New frmCOBROSGet_Importe(pRow)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(ByRef pRow As DataRow)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        drDATO = pRow

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        Me.txtCUO_SALDO.A_Valor = drDATO("CUO_SALDO")
        Me.txtCOBD_IMPORTE.A_Valor = XDouble(drDATO("COBD_IMPORTE"), drDATO("CUO_SALDO"))

        If drDATO("CUO_COBRO_ESTADO") = "COBRADO" Then
            Me.chkCOBRADA.Checked = True
        End If

        If drDATO.IsNull("CUO_VENCIMIENTO1") Then
            Me.chkCOBRADA.Visible = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Not Validar() Then
            Exit Sub
        End If

        drDATO("COBD_IMPORTE") = Me.txtCOBD_IMPORTE.A_Valor(DBNull.Value)
        drDATO("CUO_COBRO_ESTADO") = IIf(Me.chkCOBRADA.Checked, "COBRADO", "PENDIENTE")

        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        

        Return True

    End Function

    Private Sub txtCOBD_IMPORTE_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCOBD_IMPORTE.A_ValorCambiado

        If Me.txtCOBD_IMPORTE.A_Valor(0) >= Me.txtCUO_SALDO.A_Valor(0) Then
            Me.chkCOBRADA.Checked = True
            Me.chkCOBRADA.Enabled = False
        Else
            Me.chkCOBRADA.Checked = False
            Me.chkCOBRADA.Enabled = True
        End If

    End Sub

End Class