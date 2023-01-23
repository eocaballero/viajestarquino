Public Class frmPRODUCTOS_INGRESOSGet_PIND
    Private oDATO As New libViajes.PRODUCTOS_INGRESOS_DETALLES
    Private drDATO As DataRow

    Public Shared Function Mostrar(ByVal pRow As DataRow, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmPRODUCTOS_INGRESOSGet_PIND(pRow, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(ByVal pRow As DataRow, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = pRow
        Me.cboPIND_PRD_ID.A_CargarDatos(libViajes.PRODUCTOS.SelCBO())

        'Carga los datos
        Me.cboPIND_PRD_ID.A_Valor = drDATO("PIND_PRD_ID")
        Me.txtPIND_CANTIDAD.A_Valor = XLong(drDATO("PIND_CANTIDAD"), 1)
        Me.txtPIND_PRECIO.A_Valor = drDATO("PIND_PRECIO")
        Me.txtPIND_TOTAL.A_Valor = Me.txtPIND_PRECIO.A_Valor(0) * Me.txtPIND_CANTIDAD.A_Valor(0)

        If Not pEditar Then
            Me.txtPIND_CANTIDAD.ReadOnly = True
            Me.txtPIND_PRECIO.ReadOnly = True
            Me.cboPIND_PRD_ID.Enabled = False
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Not Validar() Then
            Exit Sub
        End If

        Try
            drDATO("PIND_PRD_ID") = Me.cboPIND_PRD_ID.A_Valor(DBNull.Value)
            drDATO("PIND_CANTIDAD") = Me.txtPIND_CANTIDAD.A_Valor(DBNull.Value)
            drDATO("PIND_PRECIO") = Me.txtPIND_PRECIO.A_Valor(DBNull.Value)
            drDATO("PIND_TOTAL") = Me.txtPIND_TOTAL.A_Valor(DBNull.Value)
            drDATO("PRD_NOMBRE") = Me.cboPIND_PRD_ID.A_Valor2("PRD_NOMBRE")

            Me.DialogResult = Windows.Forms.DialogResult.OK

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        'If XLong(drDATO("PIND_ID"), 0) = 0 Then drDATO.Delete()
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        If Me.cboPIND_PRD_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el producto", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboPIND_PRD_ID.Focus()
            Return False
        End If

        If Me.txtPIND_CANTIDAD.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la cantidad", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPIND_CANTIDAD.Focus()
            Return False
        End If

        If Me.txtPIND_PRECIO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el precio", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPIND_PRECIO.Focus()
            Return False
        End If

        Return True

    End Function

    Private Sub txtPIND_CANTIDAD_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtPIND_CANTIDAD.A_ValorCambiado, txtPIND_PRECIO.A_ValorCambiado
        Me.txtPIND_TOTAL.A_Valor = Me.txtPIND_CANTIDAD.A_Valor(0) * Me.txtPIND_PRECIO.A_Valor(0)
    End Sub

End Class