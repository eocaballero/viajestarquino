Public Class frmCUOTASGenerar
    Private oDATO As New libViajes.CUOTAS
    
    Private oALU As New libViajes.ALUMNOS
    Private dtALU As DataTable

    Private dtCuotas As DataTable

    Public Shared Function Nuevo() As DialogResult

        Dim frmAux As New frmCUOTASGenerar
        Return frmAux.ShowDialog()

    End Function

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        Me.cboCUO_COL_ID.A_CargarDatos(libViajes.COLEGIOS.SelGENERAR)
        Me.cboCUO_CON_ID.A_CargarDatos(Nothing, "(Seleccione el Colegio)")

        dtALU = oALU.SelGENERAR(Nothing, Nothing)
        Me.dgALU.AutoGenerateColumns = False
        Me.dgALU.DataSource = dtALU

        dtCuotas = GenerarTablaCuotas
        Me.dgCuotas.AutoGenerateColumns = False
        Me.dgCuotas.DataSource = dtCuotas


    End Sub

    Private Function GenerarTablaCuotas() As DataTable

        Dim dtAux As New DataTable
        dtAux.Columns.Add("CUO_TOTAL", GetType(Double))
        dtAux.Columns.Add("CUO_CANTIDAD", GetType(Long))
        dtAux.Columns.Add("CUO_IMPORTE1", GetType(Double))
        dtAux.Columns.Add("CUO_IMPORTE2", GetType(Double))
        dtAux.Columns.Add("CUO_IMPORTE3", GetType(Double))
        dtAux.Columns.Add("CUO_DESDE", GetType(Date))
        dtAux.Columns.Add("CUO_VENC1", GetType(Long))
        dtAux.Columns.Add("CUO_VENC2", GetType(Long))
        dtAux.Columns.Add("CUO_VENC3", GetType(Long))

        dtAux.Columns.Add("CUO_ESCALONADAS", GetType(String))
        dtAux.Columns.Add("CUO_AJUSTE", GetType(Double))
        dtAux.Columns.Add("CUO_TOTALPLAN", GetType(Double))

        Return dtAux

    End Function

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread(Nothing)
        Dim bTra As Boolean
        Dim drAux As DataRow

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            For Each drAux In dtALU.Select("SELECCIONADA = 'S'")
                If XString(drAux("CON_TIPO"), "MONTO FIJO") = "MONTO FIJO" Then
                    oDATO.TraGenerar(drAux("ALU_ID"), dtCuotas, Me.txtCUO_SENA.A_Valor)
                ElseIf XString(drAux("CON_TIPO"), "MONTO LIBRE") = "MONTO LIBRE" Then
                    oDATO.TraGenerarLIBRE(drAux("ALU_ID"), txtCUO_TOTAL.A_Valor, txtCUO_CANTIDAD.A_Valor, txtCUO_DESDE.A_Valor, Nothing, Me.txtCUO_SENA.A_Valor)
                Else
                    oDATO.TraGenerarINDETERMINADA(drAux("ALU_ID"), txtCUO_TOTAL.A_Valor, Me.txtCUO_SENA.A_Valor)
                End If
            Next

            'If XString(Me.cboCUO_CON_ID.A_Valor2("CON_TIPO"), "MONTO FIJO") = "MONTO FIJO" Then
            '    For Each drAux In dtALU.Select("SELECCIONADA = 'S'")
            '        oDATO.TraGenerar(drAux("ALU_ID"), dtCuotas, Me.txtCUO_SENA.A_Valor)
            '    Next
            'Else
            '    For Each drAux In dtALU.Select("SELECCIONADA = 'S'")
            '        oDATO.TraGenerarLIBRE(drAux("ALU_ID"), txtCUO_TOTAL.A_Valor, txtCUO_CANTIDAD.A_Valor, txtCUO_DESDE.A_Valor, Nothing, Me.txtCUO_SENA.A_Valor)
            '    Next
            'End If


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

    Private Function Validar() As Boolean

        If Me.cboCUO_COL_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el colegio", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCUO_COL_ID.Focus()
            Return False
        End If

        If Me.cboCUO_CON_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el contrato", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCUO_CON_ID.Focus()
            Return False
        End If

        If Me.cboALU_TIPO.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el tipo de cuotas", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboALU_TIPO.Focus()
            Return False
        End If

        If Me.txtCUO_SALDO.A_Valor(0) <= 0 Then
            MessageBox.Show("Debe ingresar el saldo a financiar y el mismo debe ser positivo", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_TOTAL.Focus()
            Return False
        End If

        If grpCuotasFijas.Visible Then

            If dtCuotas.Select("").Length = 0 Then
                MessageBox.Show("Debe indicar al menos un plan de cuotas", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.cmdAgregar.Focus()
                Return False
            End If

            If CDbl(dtCuotas.Compute("SUM(CUO_TOTAL)", "")).ToString("0.00") <> CDbl(Me.txtCUO_SALDO.A_Valor).ToString("0.00") Then
                MessageBox.Show("El total plan de cuotas no coincide con el saldo a financiar", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.cmdAgregar.Focus()
                Return False
            End If

        ElseIf grpCuotasFlexibles.Visible Then

            If Me.txtCUO_CANTIDAD.A_Valor(0) <= 0 Then
                MessageBox.Show("Debe indicar la cantidad de cuotas", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtCUO_CANTIDAD.Focus()
                Return False
            End If

            If Me.txtCUO_DESDE.A_Valor() Is Nothing Then
                MessageBox.Show("Debe indicar el mes de inicio del plan de pagos", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtCUO_DESDE.Focus()
                Return False
            End If

        End If
        

        If dtALU.Select("SELECCIONADA = 'S'").Length = 0 Then
            MessageBox.Show("Debe seleccionar el menos un alumno", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.dgALU.Focus()
            Return False
        End If

        Return True

    End Function

    Private Sub cboCUO_COL_ID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCUO_COL_ID.SelectedIndexChanged

        If Me.cboCUO_COL_ID.A_Valor Is Nothing Then
            Me.cboCUO_CON_ID.A_CargarDatos(Nothing, "(Seleccione el Colegio)")
        Else
            Me.cboCUO_CON_ID.A_CargarDatos(libViajes.CONTRATOS.SelGENERAR(Me.cboCUO_COL_ID.A_Valor))
        End If

    End Sub

    Private Sub cboCUO_CON_ID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCUO_CON_ID.SelectedIndexChanged, cboALU_TIPO.SelectedIndexChanged

        Me.grpCuotasFijas.Visible = False
        Me.grpCuotasFlexibles.Visible = False

        dtALU = oALU.SelGENERAR(cboCUO_CON_ID.A_Valor, Me.cboALU_TIPO.A_Valor)
        Me.dgALU.AutoGenerateColumns = False
        Me.dgALU.DataSource = dtALU

        Me.txtCUO_TOTAL.A_Valor = Me.cboCUO_CON_ID.A_Valor2("CON_IMPORTE")

        If Me.cboCUO_CON_ID.A_Valor IsNot Nothing And Me.cboALU_TIPO.A_Valor IsNot Nothing Then
            Me.grpCuotasFijas.Visible = (XString(cboALU_TIPO.A_Valor(""), "MONTO FIJO") = "MONTO FIJO")
            Me.grpCuotasFlexibles.Visible = (XString(cboALU_TIPO.A_Valor(""), "MONTO LIBRE") = "MONTO LIBRE")
        End If
        lblCuotas.Visible = Me.grpCuotasFijas.Visible Or Me.grpCuotasFlexibles.Visible

    End Sub

#Region "TOTALES"

    Private bTotales As Boolean = True

    Private Sub txtCUO_TOTAL_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCUO_TOTAL.A_ValorCambiado, txtCUO_SENA.A_ValorCambiado

        If Me.txtCUO_TOTAL.A_Valor Is Nothing Then
            Me.txtCUO_SALDO.A_Valor = Nothing
            Exit Sub
        End If

        If Me.txtCUO_TOTAL.A_Valor <= 0 Then
            Me.txtCUO_TOTAL.A_Valor = Nothing
            Me.txtCUO_SALDO.A_Valor = Nothing
            Exit Sub
        End If

        If Me.txtCUO_SENA.A_Valor(0) <= 0 Then
            Me.txtCUO_SENA.A_Valor = Nothing
        End If

        Me.txtCUO_SALDO.A_Valor = (Me.txtCUO_TOTAL.A_Valor - Me.txtCUO_SENA.A_Valor(0))

    End Sub

#End Region

    Private Sub frmGet_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            If MessageBox.Show("Desea salir sin grabar y perder los datos que ha modificado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub cmdTodos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdTodos.Click
        Dim drAux As DataRow
        For Each drAux In dtALU.Rows
            drAux("SELECCIONADA") = "S"
        Next
    End Sub

    Private Sub cmdNinguno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNinguno.Click
        Dim drAux As DataRow
        For Each drAux In dtALU.Rows
            drAux("SELECCIONADA") = "N"
        Next
    End Sub

    Private Sub cmdAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAgregar.Click

        Dim drAux As DataRow = dtCuotas.NewRow
        dtCuotas.Rows.Add(drAux)

        If frmCUOTASGenerarDetalle.Mostrar(drAux, Me.txtCUO_SALDO.A_Valor) <> Windows.Forms.DialogResult.OK Then
            dtCuotas.Rows.Remove(drAux)
        Else
            txtCUO_SUMA.A_Valor = dtCuotas.Compute("SUM(CUO_TOTAL)", "")
        End If

    End Sub

    Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click
        If Me.dgCuotas.CurrentRow.Index = Me.dgCuotas.RowCount - 1 Then
            If MessageBox.Show("Esta seguro que desea eliminar el registro seleccionado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                dtCuotas.Rows.RemoveAt(dtCuotas.Rows.Count - 1)
                txtCUO_SUMA.A_Valor = dtCuotas.Compute("SUM(CUO_TOTAL)", "")
            End If
        Else
            MessageBox.Show("Debe eliminar los registros comenzando desde el final.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

End Class