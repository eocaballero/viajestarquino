Public Class frmPRODUCTOS_ARQUEO2
    Private oOPCION As String = "PRODUCTOS"
    Private oDATO As New libViajes.PRODUCTOS

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmPRODUCTOS_ARQUEO2

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmPRODUCTOS_ARQUEO2 Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmPRODUCTOS_ARQUEO2
        Else
            frmAux = oControl2
        End If

        frmAux.MdiParent = pMDI
        frmAux.Show()
        frmAux.Activate()

    End Sub

    Private Sub frmForm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarGrilla()
        bProcesarFiltros = True
    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelGRILLA(Me.txtFiltroNombre.A_Valor, Me.chkFiltroStock.A_Valor)
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If
    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        cmdModificar_Click(Nothing, Nothing)
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Me.dgDatos.SelectedRows.Count > 0 Then

            Dim drAux As DataRow = CType(Me.dgDatos.SelectedRows(0).DataBoundItem, DataRowView).Row
            Dim sRet As String = XString(InputBox("Ingrese la cantidad real en existencia.", Me.Text, drAux("REAL").Value), "")
            If sRet <> "" Then
                If XLong(sRet, -1) < 0 Then
                    MessageBox.Show("La cantidad ingresada debe ser un número mayor o igual a cero.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    cmdModificar_Click(sender, e)
                Else
                    drAux("REAL") = XLong(sRet, DBNull.Value)
                End If
            End If

        Else

            MessageBox.Show("Seleccione un producto.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End If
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

    Private Sub chkFiltro_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    Private Sub cboFiltro_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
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

    Private Sub dgDatos_RowPrePaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPrePaintEventArgs) Handles dgDatos.RowPrePaint

        If XLong(CType(dgDatos.Rows(e.RowIndex).DataBoundItem, DataRowView).Row("PRD_STOCK"), 0) < XLong(CType(dgDatos.Rows(e.RowIndex).DataBoundItem, DataRowView).Row("PRD_STOCK_MINIMO"), 0) Then
            dgDatos.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.Red
            dgDatos.Rows(e.RowIndex).DefaultCellStyle.SelectionBackColor = Color.Red
            dgDatos.Rows(e.RowIndex).DefaultCellStyle.SelectionForeColor = Color.White
        End If

    End Sub

    Private Sub dgDatos_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellContentClick
        cmdModificar_Click(Nothing, Nothing)
    End Sub

End Class