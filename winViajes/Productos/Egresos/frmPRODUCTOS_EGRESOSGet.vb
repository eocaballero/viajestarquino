Public Class frmPRODUCTOS_EGRESOSGet
    Private Shared oDATO As New libViajes.PRODUCTOS_EGRESOS
    Private drDATO As DataRow

    Private dtPEGD As DataTable
    Private oPEGD As New libViajes.PRODUCTOS_EGRESOS_DETALLES

    Public Shared Function Nuevo(ByVal pCLIENTE As Object) As DialogResult

        'If Not Licencia.LicenciaValidarRegistros("PRODUCTOS_EGRESOS", DemoRegistrosTransacciones) Then Return Windows.Forms.DialogResult.Cancel

        Dim drAux As DataRow = oDATO.SelID(0).Rows(0)
        Dim frmAux As New frmPRODUCTOS_EGRESOSGet(drAux)

        Return frmAux.ShowDialog()

    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult

        Dim drAux As DataRow = oDATO.SelID(pID).Rows(0)
        Dim frmAux As New frmPRODUCTOS_EGRESOSGet(drAux, pEditar)
        Return frmAux.ShowDialog()

    End Function

    Public Sub New(ByRef pDato As DataRow, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = pDato

        Me.txtPEG_FECHA.A_Valor = XDate(drDATO("PEG_FECHA"), FechaActual)
        Me.txtPEG_OBSERVACIONES.A_Valor = drDATO("PEG_OBSERVACIONES")

        dtPEGD = oPEGD.SelGRILLA(XLong(drDATO("PEG_ID"), 0))
        Me.dgDetalle.AutoGenerateColumns = False
        Me.dgDetalle.DataSource = dtPEGD

        If Not pEditar Then
            Me.txtPEG_FECHA.ReadOnly = True
            Me.txtPEG_OBSERVACIONES.ReadOnly = True
            Me.cmdPEGD_Editar.Enabled = False
            Me.cmdPEGD_Agregar.Enabled = False
            Me.cmdPEGD_Eliminar.Enabled = False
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

            drDATO("PEG_FECHA") = Me.txtPEG_FECHA.A_Valor(DBNull.Value)
            drDATO("PEG_OBSERVACIONES") = Me.txtPEG_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("PEG_ID") = oDATO.abmREPLACE(drDATO)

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

        For Each drAux In dtPEGD.Select("", "", DataViewRowState.Deleted)
            drAux.RejectChanges()
            oPEGD.abmDELETE(drAux("PEGD_ID"))
            drAux.Delete()
        Next

        For Each drAux In dtPEGD.Select("", "", DataViewRowState.CurrentRows)

            If XDouble(drAux("PEGD_CANTIDAD"), 0) = 0 And XLong(drAux("PEGD_ID"), 0) > 0 Then
                oPEGD.abmDELETE(drAux("PEGD_ID"))
            End If

            If XDouble(drAux("PEGD_CANTIDAD"), 0) > 0 And XLong(drAux("PEGD_ID"), 0) > 0 Then
                oPEGD.abmUPDATE(drAux)
            End If

            If XDouble(drAux("PEGD_CANTIDAD"), 0) > 0 And XLong(drAux("PEGD_ID"), 0) = 0 Then
                drAux("PEGD_PEG_ID") = drDATO("PEG_ID")
                oPEGD.abmINSERT(drAux)
            End If

        Next

    End Sub

    Private Function Validar() As Boolean

        If Me.txtPEG_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPEG_FECHA.Focus()
            Return False
        End If

        If dtPEGD.Select("PEGD_CANTIDAD > 0", "", DataViewRowState.CurrentRows).Length = 0 Then
            MessageBox.Show("Debe ingresar el detalle del ingreso", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return False
        End If

        Return True

    End Function

    Private Sub cmdPEGD_Editar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPEGD_Editar.Click

        If Me.dgDetalle.CurrentRow IsNot Nothing Then
            If frmPRODUCTOS_EGRESOSGet_PEGD.Mostrar(CType(Me.dgDetalle.CurrentRow.DataBoundItem, DataRowView).Row, True) = Windows.Forms.DialogResult.OK Then

            End If
        Else
            MessageBox.Show("Debe seleccionar el registro que desea modificar.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

    End Sub

    Private Sub cmdPEGD_Eliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPEGD_Eliminar.Click

        If Me.dgDetalle.CurrentRow IsNot Nothing Then
            If MessageBox.Show("Esta seguro que desea eliminar el registro actual?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                CType(Me.dgDetalle.CurrentRow.DataBoundItem, DataRowView).Row.Delete()
            End If
        Else
            MessageBox.Show("Debe seleccionar el registro que desea eliminar.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

    End Sub

    Private Sub cmdPEGD_Agregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPEGD_Agregar.Click

        Dim drAux As DataRow = dtPEGD.NewRow
        If frmPRODUCTOS_EGRESOSGet_PEGD.Mostrar(drAux, True) = Windows.Forms.DialogResult.OK Then
            dtPEGD.Rows.Add(drAux)
        End If

    End Sub


End Class