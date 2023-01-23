Public Class frmPRODUCTOS_EGRESOSGet_PEGD
    Private oDATO As New libViajes.PRODUCTOS_EGRESOS_DETALLES
    Private drDATO As DataRow

    Public Shared Function Mostrar(ByVal pRow As DataRow, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmPRODUCTOS_EGRESOSGet_PEGD(pRow, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(ByVal pRow As DataRow, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = pRow
        cboPEGD_COL_ID.A_CargarDatos(libViajes.COLEGIOS.SelCBO())
        cboPEGD_CON_ID.A_CargarDatos(Nothing, "(Seleccione el Colegio)")
        cboPEGD_PRD_ID.A_CargarDatos(libViajes.PRODUCTOS.SelCBO())

        'Carga los datos
        Me.cboPEGD_PRD_ID.A_Valor = drDATO("PEGD_PRD_ID")
        Me.txtPEGD_CANTIDAD.A_Valor = XLong(drDATO("PEGD_CANTIDAD"), 1)
        Me.cboPEGD_COL_ID.A_Valor = drDATO("CON_COL_ID")
        Me.cboPEGD_CON_ID.A_Valor = drDATO("PEGD_CON_ID")

        If Not pEditar Then
            Me.txtPEGD_CANTIDAD.ReadOnly = True
            Me.cboPEGD_CON_ID.Enabled = False
            Me.cboPEGD_COL_ID.Enabled = False
            Me.cboPEGD_PRD_ID.Enabled = False
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Not Validar() Then
            Exit Sub
        End If

        Try
            drDATO("PEGD_CON_ID") = Me.cboPEGD_CON_ID.A_Valor(DBNull.Value)
            drDATO("PEGD_PRD_ID") = Me.cboPEGD_PRD_ID.A_Valor(DBNull.Value)
            drDATO("PEGD_CANTIDAD") = Me.txtPEGD_CANTIDAD.A_Valor(DBNull.Value)
            drDATO("PRD_NOMBRE") = Me.cboPEGD_PRD_ID.A_Valor2("PRD_NOMBRE")
            drDATO("CON_NOMBREyCOLEGIO") = XString(Me.cboPEGD_CON_ID.A_Valor2("CON_NOMBREyCOLEGIO"), DBNull.Value)
            drDATO("CON_COL_ID") = Me.cboPEGD_COL_ID.A_Valor(DBNull.Value)

            Me.DialogResult = Windows.Forms.DialogResult.OK

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        'If XLong(drDATO("PEGD_ID"), 0) = 0 Then drDATO.Delete()
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        If Me.cboPEGD_PRD_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el producto", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboPEGD_PRD_ID.Focus()
            Return False
        End If

        If Me.txtPEGD_CANTIDAD.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la cantidad", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPEGD_CANTIDAD.Focus()
            Return False
        End If

        If Me.cboPEGD_COL_ID.A_Valor IsNot Nothing Then
            If Me.cboPEGD_CON_ID.A_Valor Is Nothing Then
                MessageBox.Show("Si selecciona un colgegio debe seleccionar el contrato", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.cboPEGD_CON_ID.Focus()
                Return False
            End If
        End If

        Return True

    End Function

    Private Sub cboPEGD_COL_ID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPEGD_COL_ID.SelectedIndexChanged
        If Me.cboPEGD_COL_ID.A_Valor Is Nothing Then
            Me.cboPEGD_CON_ID.A_CargarDatos(Nothing, "(Seleccione el Colegio)")
        Else
            Me.cboPEGD_CON_ID.A_CargarDatos(libViajes.CONTRATOS.SelCBO(Me.cboPEGD_COL_ID.A_Valor))
        End If
    End Sub

End Class