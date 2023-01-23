Public Class frmCUOTASRevisar
    Private oOPCION As String = "CUOTAS"
    Private oDATO As New libViajes.CUOTAS

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmCUOTASRevisar

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmCUOTASRevisar Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmCUOTASRevisar
        Else
            frmAux = oControl2
        End If

        frmAux.MdiParent = pMDI
        frmAux.Show()
        frmAux.Activate()

    End Sub

    Private Sub frmForm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Me.cboFiltroColegio.A_CargarDatos(libViajes.COLEGIOS.SelCBO())
        Me.cboFiltroContrato.A_CargarDatos(Nothing, "(Seleccione el Colegio)")
        Me.cboFiltroEstado.SelectedIndex = 1
        Me.bProcesarFiltros = True

        CargarGrilla()

    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelREVISAR(Me.txtFiltroCuota.A_Valor, Me.cboFiltroColegio.A_Valor, Me.cboFiltroContrato.A_Valor, Me.txtFiltroNombre.A_Valor, Me.txtFiltroDesde.A_Valor, Me.txtFiltroHasta.A_Valor, Me.cboFiltroEstado.A_Valor)
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If
    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        cmdModificar_Click(Nothing, Nothing)
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Me.dgDatos.SelectedRows.Count > 0 Then

        End If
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
    Private Sub txtFiltro_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFiltroNombre.KeyDown

        If bProcesarFiltros Then
            ArrancarTiempo()
            If e.KeyCode = Keys.Enter Then
                PararTiempo()
                CargarGrilla()
            End If
        End If

    End Sub

    Private Sub cboFiltro_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboFiltroEstado.SelectedIndexChanged
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    Private Sub txtFiltro_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtFiltroDesde.A_ValorCambiado, txtFiltroHasta.A_ValorCambiado, txtFiltroCuota.A_ValorCambiado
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

    Private Sub cboFiltroColegio_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboFiltroColegio.SelectedIndexChanged

        Dim bProc As Boolean = Me.bProcesarFiltros

        Me.bProcesarFiltros = False

        If Me.cboFiltroColegio.A_Valor Is Nothing Then
            Me.cboFiltroContrato.A_CargarDatos(Nothing, "(Seleccione el Colegio)")
        Else
            Me.cboFiltroContrato.A_CargarDatos(libViajes.CONTRATOS.SelCBO(Me.cboFiltroColegio.A_Valor))
        End If

        If bProc Then
            CargarGrilla()
        End If

        Me.bProcesarFiltros = bProc

    End Sub

    Private Sub cboFiltroContrato_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboFiltroContrato.SelectedIndexChanged


        Dim bProc As Boolean = Me.bProcesarFiltros

        Me.bProcesarFiltros = False

        If bProc Then
            CargarGrilla()
        End If

        Me.bProcesarFiltros = bProc

    End Sub

    Private Sub dgDatos_RowPrePaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPrePaintEventArgs) Handles dgDatos.RowPrePaint
        If Not dgDatos.Rows(e.RowIndex).Selected Then
            If XDouble(dgDatos.Rows(e.RowIndex).Cells("cCUO_SALDO").Value, 0) > 0 And XString(dgDatos.Rows(e.RowIndex).Cells("cCUO_COBRO_ESTADO").Value, "") = "PENDIENTE" Then
                dgDatos.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Red
            Else
                dgDatos.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Black
            End If
        End If
    End Sub

    

    Private Sub cmdContrato_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdContrato.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmCONTRATOSGet.Mostrar(Me.dgDatos.SelectedRows(0).Cells("cCON_ID").Value, Permiso("CONTRATOS", "MODIFICAR")) = Windows.Forms.DialogResult.OK Then
                CargarGrilla()
            End If
        End If
    End Sub

    Private Sub cmdAlumno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAlumno.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmCONTRATOSGet_ALUMNOS.Mostrar(dgDatos.DataSource, CType(Me.dgDatos.SelectedRows(0).DataBoundItem, DataRowView)("ALU_ID"), False) = Windows.Forms.DialogResult.OK Then
                CargarGrilla()
            End If
        End If        
    End Sub

    Private Sub cmdCuota_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCuota.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmCUOTASGet.Mostrar(CType(Me.dgDatos.SelectedRows(0).DataBoundItem, DataRowView)("CUO_ID"), False) = Windows.Forms.DialogResult.OK Then
                CargarGrilla()
            End If
        End If        
    End Sub

End Class
