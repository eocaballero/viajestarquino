Public Class frmCUOTASGenerarDetalle
    Private drDATO As DataRow
    Private nTotal As Double

    Public Shared Function Mostrar(ByRef pRow As DataRow, ByVal pTotal As Double) As DialogResult
        Dim frmAux As New frmCUOTASGenerarDetalle(pRow, pTotal)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(ByRef pRow As DataRow, ByVal pTotal As Double)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = pRow

        'Carga los datos
        'Me.txtCUO_CANTIDAD.A_Valor = drDATO("CUO_CANTIDAD")
        'Me.txtCUO_DESDE.A_Valor = drDATO("CUO_DESDE")
        'Me.txtCUO_IMPORTE.A_Valor = drDATO("CUO_IMPORTE1")
        'Me.txtCUO_IMPORTE1.A_Valor = drDATO("CUO_IMPORTE1")
        'Me.txtCUO_IMPORTE2.A_Valor = drDATO("CUO_IMPORTE2")
        'Me.txtCUO_IMPORTE3.A_Valor = drDATO("CUO_IMPORTE3")
        'Me.txtCUO_TOTAL.A_Valor = drDATO("CUO_TOTAL")
        'Me.txtCUO_VENC1.A_Valor = drDATO("CUO_VENC1")
        'Me.txtCUO_VENC2.A_Valor = drDATO("CUO_VENC2")
        'Me.txtCUO_VENC3.A_Valor = drDATO("CUO_VENC3")

        nTotal = pTotal - XDouble(drDATO.Table.Compute("SUM(CUO_TOTAL)", "CUO_TOTAL IS NOT NULL"), 0)
        Me.txtCUO_TOTAL.A_Valor = nTotal
        If drDATO.Table.Rows.Count() > 1 Then
            Me.txtCUO_DESDE.A_Valor = CDate(drDATO.Table.Rows(drDATO.Table.Rows.Count - 2)("CUO_DESDE")).AddMonths(drDATO.Table.Rows(drDATO.Table.Rows.Count - 2)("CUO_CANTIDAD"))
            'Me.txtCUO_DESDE.ReadOnly = True
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Not Validar() Then
            Exit Sub
        End If

        drDATO("CUO_IMPORTE1") = Me.txtCUO_IMPORTE1.A_Valor(DBNull.Value)
        drDATO("CUO_IMPORTE2") = Me.txtCUO_IMPORTE2.A_Valor(DBNull.Value)
        drDATO("CUO_IMPORTE3") = Me.txtCUO_IMPORTE3.A_Valor(DBNull.Value)
        drDATO("CUO_VENC1") = Me.txtCUO_VENC1.A_Valor(DBNull.Value)
        drDATO("CUO_VENC2") = Me.txtCUO_VENC2.A_Valor(DBNull.Value)
        drDATO("CUO_VENC3") = Me.txtCUO_VENC3.A_Valor(DBNull.Value)
        drDATO("CUO_TOTAL") = Me.txtCUO_TOTAL.A_Valor(DBNull.Value)
        drDATO("CUO_CANTIDAD") = Me.txtCUO_CANTIDAD.A_Valor(DBNull.Value)
        drDATO("CUO_DESDE") = Me.txtCUO_DESDE.A_Valor(DBNull.Value)

        drDATO("CUO_ESCALONADAS") = IIf(Me.chkEscalonadas.Checked, "S", "N")
        drDATO("CUO_AJUSTE") = Me.txtAjuste.A_Valor(0)
        drDATO("CUO_TOTALPLAN") = Me.txtTotal.A_Valor(0)


        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        If Me.txtCUO_TOTAL.A_Valor(0) <= 0 Then
            MessageBox.Show("Debe ingresar el monto total a financiar y el mismo debe ser mayor que cero", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_TOTAL.Focus()
            Return False
        End If

        If Me.txtCUO_CANTIDAD.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la cantidad de cuotas a generar", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_IMPORTE1.Focus()
            Return False
        End If
        
        If Me.txtCUO_DESDE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el mes de la 1º cuota", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_DESDE.Focus()
            Return False
        End If

        If Me.txtCUO_VENC1.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el día del 1º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_VENC1.Focus()
            Return False
        End If

        If Me.txtCUO_VENC2.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el día del 2º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_VENC2.Focus()
            Return False
        ElseIf Me.txtCUO_VENC2.A_Valor <= Me.txtCUO_VENC1.A_Valor Then
            MessageBox.Show("El día del 2º vencimiento debe ser mayor que el del 1º", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_VENC2.Focus()
            Return False
        End If

        If Me.txtCUO_IMPORTE2.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el importe del 2º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_IMPORTE2.Focus()
            Return False
        ElseIf Me.txtCUO_IMPORTE2.A_Valor(0) < Me.txtCUO_IMPORTE1.A_Valor(0) Then
            MessageBox.Show("El importe del 2º vencimiento debe ser mayor o igual que el del 1º", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_IMPORTE2.Focus()
            Return False
        End If

        If Me.txtCUO_VENC3.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el día del 3º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_VENC3.Focus()
            Return False
        ElseIf Me.txtCUO_VENC3.A_Valor <= Me.txtCUO_VENC2.A_Valor Then
            MessageBox.Show("El día del 3º vencimiento debe ser mayor que el del 2º", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_VENC3.Focus()
            Return False
        End If

        If Me.txtCUO_IMPORTE3.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el importe del 3º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_IMPORTE3.Focus()
            Return False
        ElseIf Me.txtCUO_IMPORTE3.A_Valor(0) < Me.txtCUO_IMPORTE2.A_Valor(0) Then
            MessageBox.Show("El importe del 3º vencimiento debe ser mayor o igual que el del 2º", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_IMPORTE3.Focus()
            Return False
        End If

        Return True

    End Function

    Private Sub frmGet_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            If MessageBox.Show("Desea salir sin grabar y perder los datos que ha modificado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub txtCUO_TOTAL_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCUO_TOTAL.A_ValorCambiado
        CalcularTotales()
    End Sub

    Private Sub txtSaldo_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtSaldo.A_ValorCambiado
        CalcularTotales()
    End Sub

    Private Sub txtCUO_CANTIDAD_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCUO_CANTIDAD.A_ValorCambiado
        CalcularTotales()
    End Sub

    Private Sub txtCUO_IMPORTE_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCUO_IMPORTE.A_ValorCambiado
        CalcularTotales()
    End Sub

    Private bCalculando As Boolean = False
    Private Sub CalcularTotales()

        If bCalculando Then
            Exit Sub
        End If

        bCalculando = True

        If rbTotal.Checked Then

            If Me.txtCUO_TOTAL.A_Valor(0) > 0 Then
                If Me.txtCUO_CANTIDAD.A_Valor(0) > 0 Then
                    Me.txtCUO_IMPORTE.A_Valor = Me.txtCUO_TOTAL.A_Valor(0) / Me.txtCUO_CANTIDAD.A_Valor()
                Else
                    Me.txtCUO_IMPORTE.A_Valor = Nothing
                End If
                Me.txtSaldo.A_Valor = nTotal - Me.txtCUO_TOTAL.A_Valor
            Else
                Me.txtCUO_IMPORTE.A_Valor = Nothing
                Me.txtSaldo.A_Valor = Nothing
            End If


        ElseIf rbCuota.Checked Then

            If Me.txtCUO_IMPORTE.A_Valor(0) > 0 Then
                If Me.txtCUO_CANTIDAD.A_Valor(0) > 0 Then
                    Me.txtCUO_TOTAL.A_Valor = Me.txtCUO_IMPORTE.A_Valor(0) * Me.txtCUO_CANTIDAD.A_Valor()
                    Me.txtSaldo.A_Valor = nTotal - Me.txtCUO_TOTAL.A_Valor
                Else
                    Me.txtCUO_TOTAL.A_Valor = Nothing
                    Me.txtSaldo.A_Valor = Nothing
                End If
            Else
                Me.txtCUO_TOTAL.A_Valor = Nothing
                Me.txtSaldo.A_Valor = Nothing
            End If

        Else

            If Me.txtSaldo.A_Valor(0) > 0 Then
                If Me.txtCUO_CANTIDAD.A_Valor(0) > 0 Then
                    Me.txtCUO_IMPORTE.A_Valor = Me.txtCUO_TOTAL.A_Valor(0) / Me.txtCUO_CANTIDAD.A_Valor()
                Else
                    Me.txtCUO_IMPORTE.A_Valor = Nothing
                End If
                Me.txtCUO_TOTAL.A_Valor = nTotal - txtSaldo.A_Valor
            Else
                Me.txtCUO_IMPORTE.A_Valor = Nothing
                Me.txtCUO_TOTAL.A_Valor = Nothing
            End If

        End If

        If Me.txtCUO_IMPORTE.A_Valor(0) > 0 Then
            Me.txtCUO_IMPORTE1.A_Valor = Me.txtCUO_IMPORTE.A_Valor
            Me.txtCUO_IMPORTE2.A_Valor = Me.txtCUO_IMPORTE.A_Valor * (100 + XDouble(libViajes.CONFIGURACIONES.Valor("RECARGO2"), 0)) / 100
            Me.txtCUO_IMPORTE3.A_Valor = Me.txtCUO_IMPORTE.A_Valor * (100 + XDouble(libViajes.CONFIGURACIONES.Valor("RECARGO3"), 0)) / 100
        Else
            Me.txtCUO_IMPORTE1.A_Valor = Nothing
            Me.txtCUO_IMPORTE2.A_Valor = Nothing
            Me.txtCUO_IMPORTE3.A_Valor = Nothing
        End If

        bCalculando = False

    End Sub

    Private Sub rbTotal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbTotal.CheckedChanged, rbCuota.CheckedChanged, rbSaldo.CheckedChanged

        Me.txtCUO_TOTAL.ReadOnly = Not rbTotal.Checked
        Me.txtCUO_IMPORTE.ReadOnly = Not rbCuota.Checked
        Me.txtSaldo.ReadOnly = Not rbSaldo.Checked

    End Sub


    Private sAjuste = ""

    
    Private Sub txtAjuste_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtAjuste.A_ValorCambiado
        If sAjuste = "" Then
            sAjuste = "Ajuste"
            'cambio los valores del otro campo
            txtTotal.A_Valor = txtCUO_TOTAL.A_Valor + txtCUO_TOTAL.A_Valor * txtAjuste.A_Valor(0) * (txtCUO_CANTIDAD.A_Valor(0) - 1) / 100
            CalcularCuotas2()
        End If
        sAjuste = ""
    End Sub

    Private Sub txtTotal_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtTotal.A_ValorCambiado
        If sAjuste = "" Then
            sAjuste = "Total"
            'cambio los valores del otro campo
            txtAjuste.A_Valor = (txtTotal.A_Valor - txtCUO_TOTAL.A_Valor) * 100 / (txtCUO_TOTAL.A_Valor * (txtCUO_CANTIDAD.A_Valor(0) - 1))
            CalcularCuotas2()
        End If
        sAjuste = ""
    End Sub


    Private Sub CalcularCuotas2()

        Try

            Dim nCuotaInicial As Double = txtCUO_IMPORTE.A_Valor(0)
            Dim nInteresTotal As Double = txtTotal.A_Valor(0) - txtCUO_TOTAL.A_Valor(0)
            Dim nCuota As Integer = txtCUO_CANTIDAD.A_Valor(0)



            Dim dtRet As New DataTable
            dtRet.Columns.Add("CUOTA", GetType(Integer))
            dtRet.Columns.Add("VENCIMIENTO", GetType(Date))
            dtRet.Columns.Add("IMPORTE", GetType(Double))


            Dim nPartes As Integer = 0
            While nCuota >= 1

                nPartes += nCuota - 1
                nCuota -= 1

            End While


            For i = 1 To txtCUO_CANTIDAD.A_Valor(0)

                If chkEscalonadas.Checked Then
                    dtRet.LoadDataRow(New Object() {i, CDate(Date.Now).AddMonths(i - 1), nCuotaInicial + (nInteresTotal / nPartes) * (i - 1)}, True)
                Else
                    dtRet.LoadDataRow(New Object() {i, CDate(Date.Now).AddMonths(i - 1), nCuotaInicial + (nInteresTotal / txtCUO_CANTIDAD.A_Valor(0))}, True)
                End If


            Next



            dgDatos.AutoGenerateColumns = False
            dgDatos.DataSource = New DataView(dtRet, "", "CUOTA", DataViewRowState.CurrentRows)

        Catch ex As Exception
            dgDatos.AutoGenerateColumns = False
            dgDatos.DataSource = Nothing

        End Try
        

    End Sub

    Private Sub chkEscalonadas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkEscalonadas.CheckedChanged
        CalcularCuotas2()
    End Sub

End Class