Public Class frmCOMISIONABLES
    Private oOPCION As String = "ALUMNOS"
    Private oDATO As New libViajes.ALUMNOS

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmCOMISIONABLES

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmCOMISIONABLES Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmCOMISIONABLES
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
        Me.bProcesarFiltros = True

        CargarGrilla()

    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelGRILLACOMISIONABLES(Me.cboFiltroColegio.A_Valor, Me.cboFiltroContrato.A_Valor)
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If
    End Sub



    Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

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
    Private Sub txtFiltro_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)

        If bProcesarFiltros Then
            ArrancarTiempo()
            If e.KeyCode = Keys.Enter Then
                PararTiempo()
                CargarGrilla()
            End If
        End If

    End Sub

    Private Sub cboFiltro_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboFiltroContrato.SelectedIndexChanged
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    Private Sub txtFiltro_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String)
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

    Private Sub cmdListado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Reportes.rptAlumnos((New DataView(CType(Me.dgDatos.DataSource, DataTable), "ALU_BAJA2 = 'N'", "ALU_ACOMPANANTE, ALU_NOMBRE", DataViewRowState.CurrentRows)).ToTable())
    End Sub

    Private Sub cmdContrato_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdContrato.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmCONTRATOSGet.Mostrar(Me.dgDatos.SelectedRows(0).Cells("cCON_ID").Value, Permiso("CONTRATOS", "MODIFICAR")) = Windows.Forms.DialogResult.OK Then
                CargarGrilla()
            End If
        End If
    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim dtAux As DataTable = CType(dgDatos.DataSource, DataTable)
        Dim drRows() As DataRow = dtAux.Select("SELECCIONADO = 'S'")
        Dim drAux As DataRow

        If Me.txtALU_IMPORTE_COMISIONABLE.A_Valor IsNot Nothing Then
            For Each drAux In drRows
                drAux("ALU_IMPORTE_COMISIONABLE") = Me.txtALU_IMPORTE_COMISIONABLE.A_Valor
                oDATO.abmUPDATE(drAux)
            Next
        Else
            MessageBox.Show("Debe ingresar el importe comisionable.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

    End Sub

    Private Sub dgDatos_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellClick
        If e.ColumnIndex = 2 Then
            Dim drAux As DataRow = CType(dgDatos.Rows(e.RowIndex).DataBoundItem, DataRowView).Row
            drAux("SELECCIONADO") = IIf(XString(drAux("SELECCIONADO"), "N") = "N", "S", "N")
        End If
    End Sub

    Private Sub cmdTodos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdTodos.Click

        Dim dtAux As DataTable = CType(dgDatos.DataSource, DataTable)
        Dim drAux As DataRow

        For Each drAux In dtAux.Rows
            drAux("SELECCIONADO") = "S"
        Next

    End Sub

    Private Sub cmdNinguno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNinguno.Click

        Dim dtAux As DataTable = CType(dgDatos.DataSource, DataTable)
        Dim drAux As DataRow

        For Each drAux In dtAux.Rows
            drAux("SELECCIONADO") = "N"
        Next

    End Sub

End Class
