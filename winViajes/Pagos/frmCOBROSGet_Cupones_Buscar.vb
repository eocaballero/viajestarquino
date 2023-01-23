Public Class frmCOBROSGet_Cupones_Buscar

    Public Shared Function Buscar() As Long
        Dim frmAux As New frmCOBROSGet_Cupones_Buscar()
        If frmAux.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Return frmAux.dgCUO.CurrentRow.Cells(0).Value
        Else
            Return 0
        End If
    End Function

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        Me.cboCOB_ALU_ID.A_CargarDatos(libViajes.ALUMNOS.SelCBOCOBROS(Nothing, Nothing))

    End Sub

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

        If Me.dgCUO.CurrentRow Is Nothing Then
            MessageBox.Show("Debe seleccionar una cuota", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.dgCUO.Focus()
            Return False
        End If

        Return True

    End Function

    Private Sub cboAlumno_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCOB_ALU_ID.SelectedIndexChanged
        Me.dgCUO.AutoGenerateColumns = False
        Me.dgCUO.DataSource = libViajes.COBROS_DETALLE.SelGRILLA(Nothing, Me.cboCOB_ALU_ID.A_Valor(0))        
    End Sub

End Class