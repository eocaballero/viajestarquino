Public Class frmVENDEDORES_COMISIONES
    Private oOPCION As String = "VENDEDORES_COMISIONES"
    Private oDATO As New libViajes.VENDEDORES_COMISIONES

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmVENDEDORES_COMISIONES

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmVENDEDORES_COMISIONES Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmVENDEDORES_COMISIONES
        Else
            frmAux = oControl2
        End If

        frmAux.MdiParent = pMDI
        frmAux.Show()
        frmAux.Activate()

    End Sub

    Private Sub frmForm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Me.cboFiltroVendedor.A_CargarDatos(libViajes.VENDEDORES.SelCBO())
        Me.txtFiltroAno.A_Valor = Date.Now.Year
        bFiltrar = True
        CargarGrilla()

    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelGRILLA(Me.cboFiltroVendedor.A_Valor, Me.txtFiltroAno.A_Valor)
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If
    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        cmdModificar_Click(Nothing, Nothing)
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            frmVENDEDORES_COMISIONESGet.Mostrar(Me.dgDatos.SelectedRows(0).Cells("cCOM_VEN_ID").Value, Me.dgDatos.SelectedRows(0).Cells("cCOM_ANO").Value)
        End If
    End Sub

    Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click
        Me.Close()
    End Sub

#Region "FILTROS"

    Private bFiltrar As Boolean = False
    Private Sub txtFiltro_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        If Not bFiltrar Then Exit Sub

        ArrancarTiempo()
        If e.KeyCode = Keys.Enter Then
            PararTiempo()
            CargarGrilla()
        End If

    End Sub

    Private Sub txtFiltroAno_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFiltroAno.LostFocus
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    Private Sub cboFiltro_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboFiltroVendedor.SelectedIndexChanged
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    'Private Sub txtFiltro_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtFiltroAno.A_ValorCambiado
    '    txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    'End Sub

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

    Private Sub cmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdImprimir.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            Reportes.rptVendedoresComisiones(Me.dgDatos.SelectedRows(0).Cells("cCOM_VEN_ID").Value, Me.dgDatos.SelectedRows(0).Cells("cCOM_ANO").Value)
        End If
    End Sub

    
End Class