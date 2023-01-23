Public Class frmCONTRATOS
    Private oOPCION As String = "CONTRATOS"
    Private oDATO As New libViajes.CONTRATOS

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmCONTRATOS

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmCONTRATOS Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmCONTRATOS
        Else
            frmAux = oControl2
        End If

        frmAux.MdiParent = pMDI
        frmAux.Show()
        frmAux.Activate()

    End Sub

    Private Sub frmForm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        PermisosAMEV(oOPCION, cmdAgregar, cmdModificar, cmdEliminar, Nothing)

        Me.cboFiltroColegio.A_CargarDatos(libViajes.COLEGIOS.SelCBO())
        Me.cboFiltroTipo.A_CargarDatos(libViajes.CONTRATOS_TIPOS.SelCBO())
        Me.bProcesarFiltros = True

        CargarGrilla()

    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelGRILLA(Me.cboFiltroColegio.A_Valor, Me.txtFiltroAno.A_Valor, Me.txtFiltroNumero.A_Valor, Me.txtFiltroNombre.A_Valor, Me.txtFiltroAnoContrato.A_Valor, Me.cboFiltroTipo.A_Valor, Me.txtFiltroSalida.A_Valor)
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If
    End Sub

    Private Sub cmdAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAgregar.Click
        If frmCONTRATOSGet.Nuevo() = Windows.Forms.DialogResult.OK Then CargarGrilla()
    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        cmdModificar_Click(Nothing, Nothing)
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmCONTRATOSGet.Mostrar(Me.dgDatos.SelectedRows(0).Cells(0).Value, libViajes.SEGURIDAD_SESION.Actual.Permiso(Me.oOPCION, "MODIFICAR")) = Windows.Forms.DialogResult.OK Then CargarGrilla(Me.dgDatos.SelectedRows(0).Index)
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

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
    End Sub

#Region "FILTROS"

    Dim bProcesarFiltros As Boolean = False
    Private Sub txtFiltro_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFiltroNombre.KeyDown, txtFiltroNumero.KeyDown, txtFiltroSalida.KeyDown

        If bProcesarFiltros Then
            ArrancarTiempo()
            If e.KeyCode = Keys.Enter Then
                PararTiempo()
                CargarGrilla()
            End If
        End If

    End Sub

    Private Sub cboFiltro_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboFiltroColegio.SelectedIndexChanged, cboFiltroTipo.SelectedIndexChanged
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    Private Sub txtFiltro_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtFiltroAno.A_ValorCambiado, txtFiltroAnoContrato.A_ValorCambiado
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

    Private Sub cmdEstadoCuenta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEstadoCuenta.Click

        If Me.dgDatos.SelectedRows.Count > 0 Then
            Reportes.rptEstadoCuenta(Me.dgDatos.SelectedRows(0).Cells(0).Value)
        End If

    End Sub

    Private Sub cmdListado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdListado.Click
        Reportes.rptContratos(libViajes.CONTRATOS.RptContratos(Me.cboFiltroColegio.A_Valor, Me.txtFiltroAno.A_Valor, Me.txtFiltroNumero.A_Valor, Me.txtFiltroNombre.A_Valor, Me.txtFiltroAnoContrato.A_Valor, Me.cboFiltroTipo.A_Valor, Me.txtFiltroSalida.A_Valor))
    End Sub

End Class
