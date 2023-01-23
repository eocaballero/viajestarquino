Public Class frmPRODUCTOS_INGRESOSGet
    Private Shared oDATO As New libViajes.PRODUCTOS_INGRESOS
    Private drDATO As DataRow

    Private dtPIND As DataTable
    Private oPIND As New libViajes.PRODUCTOS_INGRESOS_DETALLES

    Public Shared Function Nuevo(ByVal pCLIENTE As Object) As DialogResult

        'If Not Licencia.LicenciaValidarRegistros("PRODUCTOS_INGRESOS", DemoRegistrosTransacciones) Then Return Windows.Forms.DialogResult.Cancel

        Dim drAux As DataRow = oDATO.SelID(0).Rows(0)
        Dim frmAux As New frmPRODUCTOS_INGRESOSGet(drAux)

        Return frmAux.ShowDialog()

    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult

        Dim drAux As DataRow = oDATO.SelID(pID).Rows(0)
        Dim frmAux As New frmPRODUCTOS_INGRESOSGet(drAux, pEditar)
        Return frmAux.ShowDialog()

    End Function

    Public Sub New(ByRef pDato As DataRow, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = pDato

        Me.txtPIN_FECHA.A_Valor = XDate(drDATO("PIN_FECHA"), FechaActual)
        Me.txtPIN_OBSERVACIONES.A_Valor = drDATO("PIN_OBSERVACIONES")

        dtPIND = oPIND.SelGRILLA(XLong(drDATO("PIN_ID"), 0))
        Me.dgDetalle.AutoGenerateColumns = False
        Me.dgDetalle.DataSource = dtPIND

        If Not pEditar Then
            Me.txtPIN_FECHA.ReadOnly = True
            Me.txtPIN_OBSERVACIONES.ReadOnly = True
            Me.cmdPIND_Editar.Enabled = False
            Me.cmdPIND_Agregar.Enabled = False
            Me.cmdPIND_Eliminar.Enabled = False
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            drDATO("PIN_FECHA") = Me.txtPIN_FECHA.A_Valor(DBNull.Value)
            drDATO("PIN_OBSERVACIONES") = Me.txtPIN_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("PIN_ID") = oDATO.abmREPLACE(drDATO)

            GrabarDetalle()

            oDatos.TerminarTransaccion(True, bTra)

            Me.DialogResult = Windows.Forms.DialogResult.OK

        Catch ex As Exception
            oDatos.TerminarTransaccion(False, bTra)
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub GrabarDetalle()

        Dim drAux As DataRow

        For Each drAux In dtPIND.Select("", "", DataViewRowState.Deleted)
            drAux.RejectChanges()
            oPIND.abmDELETE(drAux("PIND_ID"))
            drAux.Delete()
        Next

        For Each drAux In dtPIND.Select("", "", DataViewRowState.CurrentRows)

            If XDouble(drAux("PIND_CANTIDAD"), 0) = 0 And XLong(drAux("PIND_ID"), 0) > 0 Then
                oPIND.abmDELETE(drAux("PIND_ID"))
            End If

            If XDouble(drAux("PIND_CANTIDAD"), 0) > 0 And XLong(drAux("PIND_ID"), 0) > 0 Then
                oPIND.abmUPDATE(drAux)
            End If

            If XDouble(drAux("PIND_CANTIDAD"), 0) > 0 And XLong(drAux("PIND_ID"), 0) = 0 Then
                drAux("PIND_PIN_ID") = drDATO("PIN_ID")
                oPIND.abmINSERT(drAux)
            End If

        Next

    End Sub

    Private Function Validar() As Boolean

        If Me.txtPIN_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPIN_FECHA.Focus()
            Return False
        End If

        If dtPIND.Select("PIND_CANTIDAD > 0", "", DataViewRowState.CurrentRows).Length = 0 Then
            MessageBox.Show("Debe ingresar el detalle del ingreso", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return False
        End If

        Return True

    End Function

    Private Sub cmdPIND_Editar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPIND_Editar.Click

        If Me.dgDetalle.CurrentRow IsNot Nothing Then
            If frmPRODUCTOS_INGRESOSGet_PIND.Mostrar(CType(Me.dgDetalle.CurrentRow.DataBoundItem, DataRowView).Row, True) = Windows.Forms.DialogResult.OK Then

            End If
        Else
            MessageBox.Show("Debe seleccionar el registro que desea modificar.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

    End Sub

    Private Sub cmdPIND_Eliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPIND_Eliminar.Click

        If Me.dgDetalle.CurrentRow IsNot Nothing Then
            If MessageBox.Show("Esta seguro que desea eliminar el registro actual?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                CType(Me.dgDetalle.CurrentRow.DataBoundItem, DataRowView).Row.Delete()
            End If
        Else
            MessageBox.Show("Debe seleccionar el registro que desea eliminar.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

    End Sub

    Private Sub cmdPIND_Agregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPIND_Agregar.Click

        Dim drAux As DataRow = dtPIND.NewRow
        If frmPRODUCTOS_INGRESOSGet_PIND.Mostrar(drAux, True) = Windows.Forms.DialogResult.OK Then
            dtPIND.Rows.Add(drAux)
        End If
        
    End Sub


End Class