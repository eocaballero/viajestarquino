Public Class frmVOUCHERS_EGRESOS
    Private oSELECCION As Boolean = False
    Private oOPCION As String = "VOUCHERS_EGRESOS"
    Private oDATO As New libViajes.VOUCHERS_EGRESOS

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmVOUCHERS_EGRESOS

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmVOUCHERS_EGRESOS Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmVOUCHERS_EGRESOS
        Else
            frmAux = oControl2
        End If

        frmAux.MdiParent = pMDI
        frmAux.Show()
        frmAux.Activate()

    End Sub

    Public Shared Function Seleccionar(ByVal pPROVEEDOR As Object) As Long

        Dim frmAux As New frmVOUCHERS_EGRESOS

        frmAux.oSELECCION = True
        frmAux.tblDatos.Controls.Remove(frmAux.tblBotones1)
        frmAux.tblDatos.Controls.Add(frmAux.tblBotones2)
        frmAux.tblDatos.SetRow(frmAux.tblBotones2, 0)
        frmAux.tblBotones2.Visible = True
        frmAux.MinimizeBox = False
        frmAux.StartPosition = FormStartPosition.CenterScreen
        frmAux.Text = "Seleccione un artículo"

        If XLong(pPROVEEDOR, 0) > 0 Then
            frmAux.cboFiltroProveedor.A_Valor = pPROVEEDOR
            frmAux.cboFiltroProveedor.Enabled = False
        End If

        If frmAux.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Return frmAux.dgDatos.CurrentRow.Cells("cVEGR_ID").Value
        End If
        Return 0

    End Function

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        PermisosAMEV(oOPCION, cmdAgregar, cmdModificar, cmdEliminar, Nothing)

        Me.cboFiltroProveedor.A_CargarDatos(libViajes.COMPRAS_PROVEEDORES.SelCBO())
        Me.cboFiltroContrato.A_CargarDatos(libViajes.CONTRATOS.SelCBO())

    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelGRILLA(Me.txtFiltroServicio.A_Valor, Me.cboFiltroProveedor.A_Valor, Me.txtFiltroFechaD.A_Valor, Me.txtFiltroFechaH.A_Valor, Me.cboFiltroContrato.A_Valor)
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If
    End Sub

    Private Sub cmdAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAgregar.Click
        Dim drAux As DataRow = frmVOUCHERS_EGRESOSGet.Nuevo()
        If drAux IsNot Nothing Then
            CargarGrilla()
        End If
    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        If oSELECCION Then
            cmdAceptar_Click(Nothing, Nothing)
        Else
            cmdModificar_Click(Nothing, Nothing)
        End If
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmVOUCHERS_EGRESOSGet.Mostrar(Me.dgDatos.SelectedRows(0).Cells(0).Value, Permiso(Me.oOPCION, "MODIFICAR")) = Windows.Forms.DialogResult.OK Then CargarGrilla(Me.dgDatos.SelectedRows(0).Index)
        End If
    End Sub

    Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click

        Try
            If Me.dgDatos.SelectedRows.Count > 0 Then
                If MessageBox.Show("Desea eliminar el registro seleccionado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                    oDATO.abmDELETE(Me.dgDatos.SelectedRows(0).Cells(0).Value)
                    CargarGrilla(Me.dgDatos.SelectedRows(0).Index - 1)
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("La eliminación del registro ha fallado.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try

    End Sub

    Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click
        Me.Close()
    End Sub

#Region "FILTROS"

    Private Sub txtFiltro_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFiltroServicio.KeyDown

        ArrancarTiempo()
        If e.KeyCode = Keys.Enter Then
            PararTiempo()
            CargarGrilla()
        End If

    End Sub

    Private Sub cboFiltro_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboFiltroProveedor.SelectedIndexChanged
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    Private Sub txtFiltro_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtFiltroFechaD.A_ValorCambiado, txtFiltroFechaH.A_ValorCambiado
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    Private nTiempo As Integer = 0
    Private Sub tmrFiltros_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmrFiltros.Tick
        nTiempo += 1
        If nTiempo >= 2 Then
            txtFiltro_KeyDown(Me, New KeyEventArgs(Keys.Enter))
        End If
    End Sub

    Private Sub PararTiempo()
        Me.tmrFiltros.Enabled = False
        nTiempo = 0
    End Sub

    Private Sub ArrancarTiempo()
        Me.tmrFiltros.Enabled = True
        nTiempo = 0
    End Sub

#End Region

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click
        If Me.dgDatos.CurrentRow Is Nothing Then
            MessageBox.Show("Debe seleccionar la compra.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub cmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdImprimir.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            Reportes.rptVouchersEgresosFicha(oDATO.SelID(Me.dgDatos.SelectedRows(0).Cells(0).Value))
        End If
    End Sub

End Class
