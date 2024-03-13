Public Class frmCUOTAS
    Private oOPCION As String = "CUOTAS"
    Private oDATO As New libViajes.CUOTAS

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmCUOTAS

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmCUOTAS Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmCUOTAS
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
        Me.cboFiltroContrato.A_CargarDatos(Nothing, "(Seleccione el Colegio)")
        Me.cboFiltroEstado.SelectedIndex = 1
        Me.bProcesarFiltros = True

        CargarGrilla()

    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelGRILLA(Me.txtFiltroCuota.A_Valor, Me.cboFiltroColegio.A_Valor, Me.cboFiltroContrato.A_Valor, Me.txtFiltroNombre.A_Valor, Me.txtFiltroDesde.A_Valor, Me.txtFiltroHasta.A_Valor, Me.cboFiltroEstado.A_Valor)
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If
    End Sub

    Private Sub cmdAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAgregar.Click
        If frmCUOTASGenerar.Nuevo() = Windows.Forms.DialogResult.OK Then CargarGrilla()
    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        cmdModificar_Click(Nothing, Nothing)
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmCUOTASGet.Mostrar(Me.dgDatos.SelectedRows(0).Cells(0).Value, libViajes.SEGURIDAD_SESION.Actual.Permiso(Me.oOPCION, "MODIFICAR")) = Windows.Forms.DialogResult.OK Then CargarGrilla(Me.dgDatos.SelectedRows(0).Index)
        End If
    End Sub

    Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click

        Dim drAux As DataGridViewRow

        If Me.dgDatos.SelectedRows.Count > 0 Then
            If MessageBox.Show("Desea eliminar el/los registro/s seleccionado/s?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                For Each drAux In dgDatos.SelectedRows
                    Try
                        oDATO.abmDELETE(drAux.Cells(0).Value)
                    Catch ex As Exception
                        If ex.Message.Contains("FK_COBD_CUO") Then
                            MessageBox.Show("La cuota no puede ser eliminada porque posee cobros realizados.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Else
                            MessageBox.Show("La eliminación del registro ha fallado.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        End If

                    End Try
                Next
                CargarGrilla(Me.dgDatos.SelectedRows(0).Index - 1)
            End If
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

    Private Sub cmdCobros_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim sLinea As String = ""
        Dim sLineas() As String
        Dim sReferencia As String
        Dim dVenc1, dVenc2, dVenc3 As Date
        Dim nImporte1, nImporte2 As Double
        Dim dCobro As Date

        If Not Me.dlgCobros.ShowDialog = Windows.Forms.DialogResult.OK Then
            Exit Sub
        End If

        sLineas = IO.File.ReadAllLines(Me.dlgCobros.FileName)

        For Each sLinea In sLineas

            sReferencia = Mid(sLinea, 8, 16) 'aca debería guardar el identificador de la cuota

            dVenc1 = XDate(Mid(sLinea, 24, 6), , "yyMMdd")
            nImporte1 = XDouble(Mid(sLinea, 30, 9)) / 100

            dVenc2 = dVenc1.AddDays(XLong(Mid(sLinea, 39, 2)))
            nImporte2 = nImporte1 * (1 + XLong(Mid(sLinea, 41, 4)) / 10000)

            dVenc3 = dVenc2.AddDays(XLong(Mid(sLinea, 45, 2)))
            nImporte2 = nImporte2 * (1 + XLong(Mid(sLinea, 47, 4)) / 10000)

            dCobro = XDate(Mid(sLinea, 51, 6), , "yyMMdd")


        Next

    End Sub

    Private Sub cmdChequera_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBanco.Click

        Dim dtAux As DataTable = CType(dgDatos.DataSource, DataTable).Clone
        Dim drRow As DataGridViewRow

        For Each drRow In dgDatos.SelectedRows
            dtAux.Rows.Add(CType(drRow.DataBoundItem, DataRowView).Row.ItemArray)
        Next

        Dim sModelo As String = frmModeloChequera.Seleccionar()
        If sModelo <> "" Then
            Reportes.rptChequera(dtAux, sModelo, 10)
        End If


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

    Private Sub cmdRefinanciar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRefinanciar.Click
        If frmCUOTASRefinanciar.Nuevo(Me.cboFiltroColegio.A_Valor, Me.cboFiltroContrato.A_Valor) = Windows.Forms.DialogResult.OK Then CargarGrilla()
    End Sub

    Private Sub cmdPDF_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPDF.Click

        Dim dtAux As DataTable = CType(dgDatos.DataSource, DataTable).Clone
        Dim drRow As DataGridViewRow
        For Each drRow In dgDatos.SelectedRows
            dtAux.Rows.Add(CType(drRow.DataBoundItem, DataRowView).Row.ItemArray)
        Next

        Dim sModelo As String = frmModeloChequera.Seleccionar()
        If sModelo <> "" Then
            Reportes.rptChequeraPDF(dtAux, sModelo)
        End If

    End Sub

    Private Sub cmdDebitos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDebitos.Click

        dlgDebitos.FileName = "30714493309." & Date.Now.ToString("yyyyMMdd")
        If dlgDebitos.ShowDialog <> Windows.Forms.DialogResult.OK Then
            Exit Sub
        End If

        Dim dtAux As DataTable = CType(dgDatos.DataSource, DataTable).Clone
        Dim drRow As DataGridViewRow

        For Each drRow In dgDatos.SelectedRows
            dtAux.Rows.Add(CType(drRow.DataBoundItem, DataRowView).Row.ItemArray)
        Next

        Dim oSB As New System.Text.StringBuilder

        Dim sCabecera As String = ""
        sCabecera += "0"
        sCabecera += "400"
        sCabecera += "0000"
        sCabecera += Date.Now.ToString("yyyyMMdd")
        sCabecera += "0".PadLeft(264, "0")

        oSB.AppendLine(sCabecera)

        For Each drAux As DataRow In dtAux.Select("CUO_VENCIMIENTO1 IS NOT NULL")

            drAux("CUO_VENCIMIENTO2") = XDate(drAux("CUO_VENCIMIENTO2"), drAux("CUO_VENCIMIENTO1"))
            drAux("CUO_VENCIMIENTO3") = XDate(drAux("CUO_VENCIMIENTO3"), drAux("CUO_VENCIMIENTO2"))
            drAux("CUO_IMPORTE2") = XDouble(drAux("CUO_IMPORTE2"), drAux("CUO_IMPORTE1"))
            drAux("CUO_IMPORTE3") = XDouble(drAux("CUO_IMPORTE3"), drAux("CUO_IMPORTE2"))

            Dim sLinea As String = ""

            sLinea += "5"
            sLinea += CLng(drAux("CUO_ALU_ID")).ToString("000000000")
            sLinea += "5150059150"

            sLinea += CLng(drAux("CUO_ID")).ToString("000000000000000")
            sLinea += "0"
            sLinea += CDate(drAux("CUO_VENCIMIENTO1")).ToString("MMyy")
            sLinea += "0"
            sLinea += CDate(drAux("CUO_VENCIMIENTO1")).ToString("yyyyMMdd")
            sLinea += CDbl(drAux("CUO_IMPORTE1")).ToString("000000000.00").Replace(".", "").Replace(",", "")
            sLinea += CDate(drAux("CUO_VENCIMIENTO2")).ToString("yyyyMMdd")
            sLinea += CDbl(drAux("CUO_IMPORTE2")).ToString("000000000.00").Replace(".", "").Replace(",", "")
            sLinea += CDate(drAux("CUO_VENCIMIENTO3")).ToString("yyyyMMdd")
            sLinea += CDbl(drAux("CUO_IMPORTE3")).ToString("000000000.00").Replace(".", "").Replace(",", "")
            sLinea += "".PadLeft(19, "0")
            sLinea += CLng(drAux("CUO_ALU_ID")).ToString("000000000")
            sLinea += "5150059150"

            sLinea += "Emprender V y T".ToUpper().PadRight(15, " ")
            sLinea += CStr("Cuota ".ToUpper() & drAux("CUO_NUMERO")).PadRight(25, " ")
            sLinea += "Emprender V y T".ToUpper().PadRight(15, " ")
            sLinea += "".PadLeft(60, " ")
            sLinea += "".PadLeft(29, "0")

            oSB.AppendLine(sLinea)

        Next

        Dim sPie As String = ""
        sPie += "9"
        sPie += "400"
        sPie += "0000"
        sPie += Date.Now.ToString("yyyyMMdd")
        sPie += dtAux.Rows.Count().ToString("0000000")
        sPie += "".PadLeft(7, "0")
        sPie += CDbl(dtAux.Compute("SUM(CUO_IMPORTE1)", "")).ToString("000000000.00").Replace(".", "").Replace(",", "")
        sPie += "".PadLeft(239, "0")

        oSB.AppendLine(sPie)

        System.IO.File.WriteAllText(dlgDebitos.FileName, oSB.ToString())

        MessageBox.Show("El archivo se ha generado satisfactoriamente.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        'If sender Is cmdPagoFacil Then
        '    Reportes.rptChequera(dtAux, "PAGOFACIL")
        'Else
        'Reportes.rptChequera(dtAux, "BANCO")

        'End If

    End Sub

End Class
