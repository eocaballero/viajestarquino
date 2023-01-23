Public Class frmCOBROSGet_Cupones
    Private oCOB As New libViajes.COBROS
    Private drCOB As DataRow
    Private oCOBD As New libViajes.COBROS_DETALLE
    Private drCOBD As DataRow
    Private dtDATOS As DataTable

    Public Shared Function Mostrar() As DialogResult
        Dim frmAux As New frmCOBROSGet_Cupones()
        Return frmAux.ShowDialog()
    End Function

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        dtDATOS = GetTablaDatos()
        Me.dgCUO.AutoGenerateColumns = False
        Me.dgCUO.DataSource = dtDATOS

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim drAux As DataRow
        Dim oCUOTA As New libViajes.CUOTAS
        Dim oCOBD As New libViajes.COBROS_DETALLE
        Dim drCUO As DataRow
        Dim nVarios As Long = oCOB.SelSiguienteVarios()

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            oDatos.IniciarTransaccion()

            For Each drAux In dtDATOS.Rows

                drCOB = oCOB.SelID(0).Rows(0)
                drCOB("COB_ALU_ID") = drAux("ALU_ID")
                drCOB("COB_FECHA") = drAux("COB_FECHA")
                drCOB("COB_AJUSTE") = DBNull.Value
                drCOB("COB_IMPORTE") = drAux("COB_IMPORTE")
                drCOB("COB_OBSERVACIONES") = drAux("COB_OBSERVACIONES")
                drCOB("COB_MEDIO") = Me.txtCOB_MEDIO.A_Valor
                drCOB("COB_VARIOS") = nVarios
                oCOB.abmREPLACE(drCOB)

                drCOBD = oCOBD.SelID(0).Rows(0)
                drCOBD("COBD_COB_ID") = drCOB("COB_ID")
                drCOBD("COBD_CUO_ID") = drAux("CUO_ID")
                drCOBD("COBD_IMPORTE") = drAux("COB_IMPORTE")
                oCOBD.abmINSERT(drCOBD)

                drCUO = oCUOTA.SelID(drAux("CUO_ID")).Rows(0)
                drCUO("CUO_COBRO_IMPORTE") = XDouble(drCUO("CUO_COBRO_IMPORTE"), 0) + drAux("COB_IMPORTE")
                drCUO("CUO_COBRO_FECHA") = drAux("COB_FECHA")
                drCUO("CUO_COBRO_ESTADO") = IIf(drCUO("CUO_COBRO_IMPORTE") >= XDouble(drCUO("CUO_IMPORTE1"), 0), "COBRADO", drCUO("CUO_COBRO_ESTADO"))
                oCUOTA.abmUPDATE(drCUO)

            Next

            oDatos.TerminarTransaccion(True, True)
            MessageBox.Show("Todos los pagos han sido registrados satisfactoriamente.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Reportes.rptCobros(libViajes.COBROS.SelRPT_COBROS(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, nVarios, Nothing))
            Me.DialogResult = Windows.Forms.DialogResult.OK

        Catch ex As Exception
            oDatos.TerminarTransaccion(False, True)
            MessageBox.Show("Ha ocurrido un error al procesar la solicitud.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            oDatos.TerminarTransaccion(False, True)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        If Me.dtDATOS.Rows.Count = 0 Then
            MessageBox.Show("Debe registrar las cuotas a cobrar", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return False
        End If

        If Me.txtCOB_MEDIO.A_Valor Is Nothing Then
            MessageBox.Show("Debe indicar el medio de cobro", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOB_MEDIO.Focus()
            Return False
        End If

        Return True

    End Function

    Private Sub CalcularTotal()

        'Dim nImporte As Double = 0

        'Try
        '    nImporte = XDouble(CType(Me.dgCUO.DataSource, DataTable).Compute("SUM(COBD_IMPORTE)", "COBD_IMPORTE IS NOT NULL"), 0)
        'Catch ex As Exception
        'End Try

        'Me.lblCOB_IMPORTE.Text = nImporte.ToString("#,##0.00")
        'Me.txtTotal.A_Valor = nImporte + Me.txtCOB_AJUSTE.A_Valor(0)

    End Sub

    Private Sub dgCUO_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgCUO.CellClick

        'Dim drAux As DataRow

        'If Me.cmdAceptar.Enabled Then
        '    If e.ColumnIndex = 9 And e.RowIndex >= 0 Then

        '        drAux = CType(dgCUO.DataSource, DataTable).Select("CUO_ID = " & dgCUO.Rows(e.RowIndex).Cells(0).Value)(0)
        '        If drAux("CUO_COBRO_ESTADO") = "REFINANCIADO" Then
        '            MessageBox.Show("Este registro no puede ser modificado porque la cuota ha sido refinanciada.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '            Exit Sub
        '        End If

        '        If frmCOBROSGet_Cupones_Importe.Mostrar(drAux) = Windows.Forms.DialogResult.OK Then
        '            CalcularTotal()
        '        End If

        '    End If
        'End If

    End Sub

    Private Sub frmGet_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            If MessageBox.Show("Desea salir sin grabar y perder los datos que ha modificado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub frmCOBROSGet_Cupones_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then



            'Apaga el timer
            Me.Timer1.Enabled = False

            'Maneja el codigo de barras
            Dim sBarras = Me.txtBarras.Text
            Dim oCNF As libViajes.CONFIGURACIONES
            Dim nCuota As Long = 0

            Me.txtBarras.Text = ""

            If e.KeyCode = Keys.A Then
                sBarras = " 0447 1 12345678 1304150149080160151015180161480 1234567890 8 8".Replace(" ", "")
            End If

            If sBarras.StartsWith("1434") Then

                'pagofacil
                If sBarras.Length = 42 Then

                    Dim sCodigo As String = sBarras.Substring(0, 40)
                    Dim nSuma As Long = 0
                    Dim sFactorPagoFacil As String = "13579357935793579357935793579357935793579357935793579357935793579357935793579357935793579"

                    For nChar = 0 To 39
                        nSuma += XLong(sCodigo.Chars(nChar)) * XLong(sFactorPagoFacil.Chars(nChar))
                    Next
                    nSuma = Math.Floor(nSuma / 2)
                    nSuma = nSuma Mod 10
                    sCodigo += CStr(nSuma) '1º digito verificador

                    nSuma = 0
                    For nChar = 0 To 40
                        nSuma += XLong(sCodigo.Chars(nChar)) * XLong(sFactorPagoFacil.Chars(nChar))
                    Next
                    nSuma = Math.Floor(nSuma / 2)
                    nSuma = nSuma Mod 10
                    sCodigo += CStr(nSuma) '2º digito verificador

                    If sCodigo = sBarras Then
                        nCuota = XLong(sCodigo.Substring(23, 8))
                    End If

                End If

            ElseIf sBarras.StartsWith(XLong(oCNF.Valor("BANCO_NUMERO"), "0000", "0000") & XLong(oCNF.Valor("BANCO_TIPO"), "00", "00")) Or sBarras.StartsWith(XLong(oCNF.Valor("BANCO_NUMERO2"), "0000", "0000") & XLong(oCNF.Valor("BANCO_TIPO2"), "00", "00")) Then

                'banco
                If sBarras.Length = 50 Then


                    Dim sCodigo As String = sBarras.Substring(0, 49)
                    Dim nSuma As Long = 0
                    Dim sFactorBanco As String = "971397139713971397139713971397139713971397139713971397139713"

                    For nChar = 0 To 48
                        nSuma += XLong(sCodigo.Chars(nChar)) * XLong(sFactorBanco.Chars(nChar))
                    Next
                    nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))
                    nSuma = 10 - nSuma
                    nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))
                    sCodigo += CStr(nSuma) 'digito verificador

                    If sCodigo = sBarras Then
                        nCuota = XLong(sCodigo.Substring(6, 16))
                    End If

                End If

            ElseIf sBarras.StartsWith("0447") Then

                'banco
                If sBarras.Length = 56 Then


                    'Dim sCodigo As String = sBarras.Substring(0, 49)
                    'Dim nSuma As Long = 0
                    'Dim sFactorBanco As String = "971397139713971397139713971397139713971397139713971397139713"

                    'For nChar = 0 To 48
                    '    nSuma += XLong(sCodigo.Chars(nChar)) * XLong(sFactorBanco.Chars(nChar))
                    'Next
                    'nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))
                    'nSuma = 10 - nSuma
                    'nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))
                    'sCodigo += CStr(nSuma) 'digito verificador

                    'If sCodigo = sBarras Then
                    nCuota = XLong(Mid(sBarras, 6, 8))
                    'End If

                End If

            Else

                'error

            End If

            'tengo nº cuota... el codigo es valido
            If nCuota > 0 Then
                MostrarCuota(nCuota)
            End If

        End If
    End Sub

    Private Sub frmCOBROSGet_Cupones_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If XLong(e.KeyChar, -1) >= 0 Then
            Me.Timer1.Enabled = False
            Me.txtBarras.Text += e.KeyChar
            Me.Timer1.Enabled = True
        Else
            Me.Timer1.Enabled = False
            Me.txtBarras.Text = ""
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Me.txtBarras.Text = ""
        Me.Timer1.Enabled = False        
    End Sub

    Private Function GetTablaDatos() As DataTable

        Dim dtAux As New DataTable
        dtAux.Columns.Add("CUO_ID", GetType(Long))
        dtAux.Columns.Add("ALU_ID", GetType(Long))
        dtAux.Columns.Add("ALU_NOMBRE", GetType(String))
        dtAux.Columns.Add("ALU_CODIGO", GetType(String))
        dtAux.Columns.Add("CUO_NUMERO", GetType(Long))
        dtAux.Columns.Add("COB_FECHA", GetType(Date))
        dtAux.Columns.Add("COB_IMPORTE", GetType(Double))
        dtAux.Columns.Add("COB_OBSERVACIONES", GetType(String))
        Return dtAux

    End Function

    Private Sub cmdAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAgregar.Click

        Me.Timer1.Enabled = False
        Me.txtBarras.Text = ""

        Dim nCuota As Long = frmCOBROSGet_Cupones_Buscar.Buscar()
        If nCuota > 0 Then
            MostrarCuota(nCuota)
        End If

    End Sub

    Private Sub dgCUO_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgCUO.CellDoubleClick
        cmdModificar_Click(sender, e)
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click
        If Me.dgCUO.CurrentRow IsNot Nothing Then
            MostrarCuota(Me.dgCUO.CurrentRow.Cells(0).Value)
        End If
    End Sub

    Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click
        If dgCUO.CurrentRow IsNot Nothing Then
            If MessageBox.Show("Esta seguro que desea quitar la cuota seleccionada?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Dim drAux As DataRow = dtDATOS.Select("CUO_ID = " & Me.dgCUO.CurrentRow.Cells(0).Value)(0)
                dtDATOS.Rows.Remove(drAux)
            End If
        End If
    End Sub

    Private Sub MostrarCuota(ByVal nCuota As Long)

        Dim drCUO As DataRow = libViajes.CUOTAS.SelID(nCuota).Rows(0)
        If XDouble(drCUO("CUO_COBRO_IMPORTE"), 0) = 0 Then

            Dim frmAux As New frmCOBROSGet_Cupones_Cuota(nCuota, "")
            If frmAux.ShowDialog = Windows.Forms.DialogResult.OK Then

                Dim drAux As DataRow
                If dtDATOS.Select("CUO_ID = " & nCuota).Length > 0 Then
                    drAux = dtDATOS.Select("CUO_ID = " & nCuota)(0)
                    drAux("COB_FECHA") = frmAux.txtCOB_FECHA.A_Valor
                    drAux("COB_IMPORTE") = frmAux.txtCOB_IMPORTE.A_Valor
                    drAux("COB_OBSERVACIONES") = frmAux.txtCOB_OBSERVACIONES.A_Valor
                Else
                    drAux = dtDATOS.NewRow
                    dtDATOS.Rows.Add(drAux)
                    drAux("CUO_ID") = nCuota
                    drAux("ALU_ID") = frmAux.drDATO("CUO_ALU_ID")
                    drAux("ALU_NOMBRE") = frmAux.drDATO("ALU_NOMBRE")
                    drAux("ALU_CODIGO") = frmAux.drDATO("ALU_CODIGO")
                    drAux("CUO_NUMERO") = frmAux.drDATO("CUO_NUMERO")
                    drAux("COB_FECHA") = frmAux.txtCOB_FECHA.A_Valor
                    drAux("COB_IMPORTE") = frmAux.txtCOB_IMPORTE.A_Valor
                    drAux("COB_OBSERVACIONES") = frmAux.txtCOB_OBSERVACIONES.A_Valor
                End If

            End If

        Else

            MessageBox.Show("La cuota ya ha sido cobrada.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End If

    End Sub

End Class