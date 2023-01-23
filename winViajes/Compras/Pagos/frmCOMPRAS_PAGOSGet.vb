Public Class frmCOMPRAS_PAGOSGet
    Private oDATO As New libViajes.COMPRAS_PAGOS
    Private drDATO As DataRow
    Private dtPAGD As DataTable
    Private oPAGD As New libViajes.COMPRAS_PAGOS_DETALLES

    Public Shared Function Nuevo(ByVal pPROVEEDOR As Object) As DialogResult

        Dim frmAux As New frmCOMPRAS_PAGOSGet

        frmAux.cboPAG_PRO_ID.A_Valor = pPROVEEDOR

        Return frmAux.ShowDialog()

    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmCOMPRAS_PAGOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = oDATO.SelID(pID).Rows(0)

        cboPAG_PRO_ID.A_CargarDatos(libViajes.COMPRAS_PROVEEDORES.SelCBO())

        'Carga los datos
        Me.cboPAG_PRO_ID.A_Valor = drDATO("PAG_PRO_ID")
        Me.txtPAG_FECHA.A_Valor = XDate(drDATO("PAG_FECHA"), FechaActual)
        Me.txtPAG_OBSERVACIONES.A_Valor = drDATO("PAG_OBSERVACIONES")
        Me.txtPAG_IMPORTE.A_Valor = drDATO("PAG_IMPORTE")

        bCalcular = True
        CalcularTotal()

        If Not pEditar Then
            Me.cboPAG_PRO_ID.Enabled = False
            Me.cmdProveedor.Enabled = False
            Me.txtPAG_IMPORTE.ReadOnly = True
            Me.txtPAG_FECHA.ReadOnly = True
            Me.txtPAG_OBSERVACIONES.ReadOnly = True
            Me.cmdAceptar.Enabled = False
        End If

        If pID > 0 Then
            Me.cboPAG_PRO_ID.Enabled = False
            Me.cmdProveedor.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean
        Dim oPRO As New libViajes.COMPRAS_PROVEEDORES

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            drDATO("PAG_PRO_ID") = Me.cboPAG_PRO_ID.A_Valor(DBNull.Value)
            drDATO("PAG_FECHA") = Me.txtPAG_FECHA.A_Valor(DBNull.Value)
            drDATO("PAG_OBSERVACIONES") = Me.txtPAG_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("PAG_IMPORTE") = Me.txtPAG_IMPORTE.A_Valor(DBNull.Value)
            drDATO("PAG_ID") = oDATO.abmREPLACE(drDATO)

            GrabarDetalle()

            oDatos.TerminarTransaccion(True, bTra)

            Me.DialogResult = Windows.Forms.DialogResult.OK

        Catch ex As Exception
            drDATO.RejectChanges()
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

        For Each drAux In dtPAGD.Select("", "", DataViewRowState.CurrentRows)

            If XDouble(drAux("PAGD_IMPORTE"), 0) = 0 And XLong(drAux("PAGD_ID"), 0) > 0 Then
                oPAGD.abmDELETE(drAux("PAGD_ID"))
            End If

            If XDouble(drAux("PAGD_IMPORTE"), 0) > 0 And XLong(drAux("PAGD_ID"), 0) > 0 Then
                oPAGD.abmUPDATE(drAux)
            End If

            If XDouble(drAux("PAGD_IMPORTE"), 0) > 0 And XLong(drAux("PAGD_ID"), 0) = 0 Then
                drAux("PAGD_PAG_ID") = drDATO("PAG_ID")
                drAux("PAGD_COM_ID") = drAux("COM_ID")
                oPAGD.abmINSERT(drAux)
            End If

        Next

    End Sub

    Private Function Validar() As Boolean

        If Me.cboPAG_PRO_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el proveedor", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboPAG_PRO_ID.Focus()
            Return False
        End If

        If Me.txtPAG_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPAG_FECHA.Focus()
            Return False
        End If

        If Me.txtPAG_IMPORTE.A_Valor(0) < 0 Then
            MessageBox.Show("Debe ingresar el importe abonado y debe ser mayor a cero", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPAG_IMPORTE.Focus()
            Return False
        ElseIf Me.txtPAG_IMPORTE.A_Valor(0) > Me.txtPRO_DEUDA.A_Valor(0) Then
            MessageBox.Show("El importe abonado no puede ser mayor que la deuda total", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPAG_IMPORTE.Focus()
            Return False
        End If

        Return True

    End Function

    Private bCalcular As Boolean = False
    Private Sub CalcularTotal()

        If Not bCalcular Then Exit Sub

        Me.txtPRO_DEUDA.A_Valor = dtPAGD.Compute("SUM(COM_SALDO)", "")
        Me.txtPAG_SALDO.A_Valor = Me.txtPRO_DEUDA.A_Valor(0) - Me.txtPAG_IMPORTE.A_Valor(0)

        Dim drAux As DataRow
        Dim nPAGO As Double = Me.txtPAG_IMPORTE.A_Valor(0)

        For Each drAux In dtPAGD.Rows
            drAux("PAGD_SALDO") = drAux("COM_SALDO")
            If nPAGO > drAux("PAGD_SALDO") Then
                nPAGO = nPAGO - drAux("PAGD_SALDO")
                drAux("PAGD_IMPORTE") = drAux("PAGD_SALDO")
                drAux("PAGD_SALDO") = 0
            Else
                drAux("PAGD_SALDO") = drAux("PAGD_SALDO") - nPAGO
                drAux("PAGD_IMPORTE") = nPAGO
                nPAGO = 0
            End If
        Next

    End Sub

    Private Sub cmdProveedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdProveedor.Click

        Dim nPRO As Long = frmCOMPRAS_PROVEEDORES.Seleccionar()
        If nPRO > 0 Then
            cboPAG_PRO_ID.A_Valor = nPRO
            If cboPAG_PRO_ID.A_Valor Is Nothing Then
                cboPAG_PRO_ID.A_CargarDatos(libViajes.COMPRAS_PROVEEDORES.SelCBO())
                cboPAG_PRO_ID.A_Valor = nPRO
            End If
        End If

    End Sub

    Private Sub cboPAG_PRO_ID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPAG_PRO_ID.SelectedIndexChanged

        dtPAGD = oPAGD.SelGRILLA(drDATO("PAG_ID"), Me.cboPAG_PRO_ID.A_Valor)
        Me.dgDetalle.AutoGenerateColumns = False
        Me.dgDetalle.DataSource = dtPAGD

        CalcularTotal()

    End Sub

    Private Sub txtPAG_IMPORTE_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtPAG_IMPORTE.A_ValorCambiado
        CalcularTotal()
    End Sub

    Private Sub cmdSubir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSubir.Click

        Dim drAct As DataRow
        Dim nPos As Integer
        Dim drNew As DataRow

        If Me.dgDetalle.SelectedRows.Count > 0 Then

            drAct = CType(Me.dgDetalle.SelectedRows(0).DataBoundItem, DataRowView).Row
            nPos = dtPAGD.Rows.IndexOf(drAct)
            If nPos > 0 Then

                drNew = drAct.Table.NewRow
                DBUtilidades.Utilidades.Tablas.CopiarDataRow(drAct, drNew)

                dtPAGD.Rows.Remove(drAct)
                dtPAGD.Rows.InsertAt(drNew, nPos - 1)

                dgDetalle.ClearSelection()
                dgDetalle.Rows(nPos - 1).Selected = True

                CalcularTotal()

            End If

        End If

    End Sub

    Private Sub cmdBajar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBajar.Click

        Dim drAct As DataRow
        Dim nPos As Integer
        Dim drNew As DataRow

        If Me.dgDetalle.SelectedRows.Count > 0 Then

            drAct = CType(Me.dgDetalle.SelectedRows(0).DataBoundItem, DataRowView).Row
            nPos = dtPAGD.Rows.IndexOf(drAct)
            If nPos < dtPAGD.Rows.Count - 1 Then

                drNew = drAct.Table.NewRow
                DBUtilidades.Utilidades.Tablas.CopiarDataRow(drAct, drNew)

                dtPAGD.Rows.Remove(drAct)
                dtPAGD.Rows.InsertAt(drNew, nPos + 1)

                dgDetalle.ClearSelection()
                dgDetalle.Rows(nPos + 1).Selected = True

                CalcularTotal()

            End If

        End If

    End Sub

End Class