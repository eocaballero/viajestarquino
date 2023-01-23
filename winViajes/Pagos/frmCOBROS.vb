Public Class frmCOBROS
    Private oOPCION As String = "COBROS"
    Private oDATO As New libViajes.COBROS

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmCOBROS

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmCOBROS Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmCOBROS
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
        Me.cboFiltroAlumno.A_CargarDatos(Nothing, "(Seleccione el Contrato)")
        Me.bProcesarFiltros = True

        CargarGrilla()

    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelGRILLA(Me.cboFiltroColegio.A_Valor, Me.cboFiltroContrato.A_Valor, Me.cboFiltroAlumno.A_Valor, Me.txtFiltroDesde.A_Valor, Me.txtFiltroHasta.A_Valor, Me.txtFiltroObservaciones.A_Valor, Nothing, Me.txtFiltroCarga.A_Valor)
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If        
    End Sub

    Private Sub cmdAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAgregar.Click
        If frmCOBROSGet.Nuevo() = Windows.Forms.DialogResult.OK Then CargarGrilla()
    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        cmdModificar_Click(Nothing, Nothing)
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmCOBROSGet.Mostrar(Me.dgDatos.SelectedRows(0).Cells(0).Value, libViajes.SEGURIDAD_SESION.Actual.Permiso(Me.oOPCION, "MODIFICAR")) = Windows.Forms.DialogResult.OK Then CargarGrilla(Me.dgDatos.SelectedRows(0).Index)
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
            If ex.Message.StartsWith("MOSTRAR:") Then
                MessageBox.Show(ex.Message.Replace("MOSTRAR:", ""), Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                MessageBox.Show("La eliminación del registro ha fallado.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If

        End Try

    End Sub

    Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click
        Me.Close()
    End Sub

#Region "FILTROS"

    Dim bProcesarFiltros As Boolean = False
    Private Sub txtFiltro_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFiltroObservaciones.KeyDown

        If bProcesarFiltros Then
            ArrancarTiempo()
            If e.KeyCode = Keys.Enter Then
                PararTiempo()
                CargarGrilla()
            End If
        End If

    End Sub

    Private Sub cboFiltro_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboFiltroAlumno.SelectedIndexChanged
        txtFiltro_KeyDown(Nothing, New KeyEventArgs(Keys.Enter))
    End Sub

    Private Sub txtFiltro_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtFiltroDesde.A_ValorCambiado, txtFiltroHasta.A_ValorCambiado, txtFiltroCarga.A_ValorCambiado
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

        If Me.cboFiltroContrato.A_Valor Is Nothing Then
            Me.cboFiltroAlumno.A_CargarDatos(Nothing, "(Seleccione el Contrato)")
        Else
            Me.cboFiltroAlumno.A_CargarDatos(libViajes.ALUMNOS.SelCBO(Me.cboFiltroContrato.A_Valor))
        End If

        If bProc Then
            CargarGrilla()
        End If

        Me.bProcesarFiltros = bProc

    End Sub

    Private Sub cmdCobros_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCobros.Click
        Reportes.rptCobros(libViajes.COBROS.SelRPT_COBROS(Me.cboFiltroColegio.A_Valor, Me.cboFiltroContrato.A_Valor, Me.cboFiltroAlumno.A_Valor, Me.txtFiltroDesde.A_Valor, Me.txtFiltroHasta.A_Valor, Me.txtFiltroObservaciones.A_Valor, Nothing, Me.txtFiltroCarga.A_Valor))
    End Sub

    Private oDlg As OpenFileDialog
    Private Sub cmdPagofacil_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPagofacil.Click, cmdBanco.Click

        Dim oCNF As libViajes.CONFIGURACIONES
        Dim sLinea As String = ""
        Dim sLineas() As String
        Dim sPath As String

        If sender Is cmdBanco Then
            oDlg = Me.dlgCobros
        Else
            oDlg = Me.dlgPagoFacil
        End If

        If Not oDlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            Exit Sub
        End If

        sPath = IO.Path.GetDirectoryName(oDlg.FileName)
        If Not IO.Directory.Exists(sPath & "\procesados") Then
            IO.Directory.CreateDirectory(sPath & "\procesados")
        End If
        sPath = sPath & "\procesados\" & IO.Path.GetFileName(oDlg.FileName)

        sLineas = IO.File.ReadAllLines(oDlg.FileName)

        Try
            IO.File.Move(oDlg.FileName, sPath)
        Catch ex As Exception
        End Try

        sLinea = sLineas(0)

        If sLinea.Split("|")(0) = "P" & XLong(oCNF.Valor("PAGOFACIL_EMPRESA"), "00000", "00000") Or sLinea.Split("|")(0) = "P" & XLong(oCNF.Valor("PAGOFACIL_EMPRESA2"), "00000", "00000") Then
            PagoFacil(sLineas)
        ElseIf XDate(Mid(sLinea, 1, 8), , "yyyyMMdd") IsNot Nothing And XDate(Mid(sLinea, 9, 8), , "yyyyMMdd") IsNot Nothing Then
            SIRO(sLineas)
        Else
            Banco(sLineas)
        End If


    End Sub

    Private Sub PagoFacil(ByVal sLineas() As String)

        Dim sLinea As String = ""
        Dim sReferencia As String
        Dim nImporte As Double
        Dim dCobro As Date
        Dim nLinea As Integer = 0
        Dim oCOBD As New libViajes.COBROS_DETALLE
        Dim oCOB As New libViajes.COBROS
        Dim oCUO As New libViajes.CUOTAS
        Dim drCOB As DataRow
        Dim drCOBD As DataRow
        Dim drCUO As DataRow
        Dim oDatos As DBUtilidades.Datos.DatosMySQL
        Dim sErrores As String = ""


        oDatos = oDatos.UsarThread()

        Try
            oDatos.AbrirConexion()
            oDatos.IniciarTransaccion()

            For nLinea = 0 To sLineas.Length - 1

                Try
                    sLinea = sLineas(nLinea)

                    sReferencia = sLinea.Split("|")(3)

                    dCobro = XDate(sLinea.Split("|")(4), , "yyyyMMdd")

                    nImporte = CDbl(sLinea.Split("|")(6)) / 100

                    drCUO = oCUO.SelID(sReferencia).Rows(0)

                    If drCUO.IsNull("CUO_ID") Then
                        sErrores += "Cuota inexistente (linea " & nLinea + 1 & ")" & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show("Cuota inexistente (linea " & nLinea + 1 & ")", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    If XDouble(drCUO("CUO_COBRO_IMPORTE"), 0) > 0 Then
                        sErrores += "La cuota ya ha sido cobrada (linea " & nLinea + 1 & ")" & vbCrLf & "COLEGIO: " & drCUO("COL_NOMBRE") & vbCrLf & "CONTRATO: " & drCUO("CON_NOMBRE") & vbCrLf & "ALUMNO: " & drCUO("ALU_NOMBRE") & vbCrLf & "CUOTA: " & drCUO("CUO_NUMERO") & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show("La cuota ya ha sido cobrada" & vbCrLf & "COLEGIO: " & drCUO("COL_NOMBRE") & vbCrLf & "CONTRATO: " & drCUO("CON_NOMBRE") & vbCrLf & "ALUMNO: " & drCUO("ALU_NOMBRE") & vbCrLf & "CUOTA: " & drCUO("CUO_NUMERO"), Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    drCOB = oCOB.SelID(0).Rows(0)
                    drCOB("COB_ALU_ID") = drCUO("CUO_ALU_ID")
                    drCOB("COB_FECHA") = dCobro
                    drCOB("COB_MEDIO") = "PAGOFACIL"
                    drCOB("COB_OBSERVACIONES") = "Archivo=" & IO.Path.GetFileName(oDlg.FileName)
                    drCOB("COB_IMPORTE") = nImporte
                    drCOB("COB_ID") = oCOB.abmINSERT(drCOB)

                    drCOBD = oCOBD.SelID(0).Rows(0)
                    drCOBD("COBD_CUO_ID") = drCUO("CUO_ID")
                    drCOBD("COBD_COB_ID") = drCOB("COB_ID")
                    drCOBD("COBD_IMPORTE") = nImporte
                    drCOBD("COBD_ID") = oCOBD.abmINSERT(drCOBD)

                    drCUO("CUO_COBRO_IMPORTE") = nImporte
                    drCUO("CUO_COBRO_FECHA") = dCobro
                    drCUO("CUO_COBRO_ESTADO") = "COBRADO"
                    oCUO.abmUPDATE(drCUO)

                Catch ex As Exception
                    sErrores += "Error en el proceso (linea " & nLinea + 1 & ")" & vbCrLf & ex.Message & vbCrLf & "----------------------------------------" & vbCrLf

                End Try

            Next

            oDatos.TerminarTransaccion(True, True)

            If sErrores.Trim <> "" Then
                frmCOBROSErrores.Mostrar(sErrores)
            End If

            Reportes.rptCobros(libViajes.COBROS.SelRPT_COBROS(Nothing, Nothing, Nothing, Nothing, Nothing, "Archivo=" & IO.Path.GetFileName(oDlg.FileName), Nothing, Nothing))

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            oDatos.TerminarTransaccion(False, True)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Private Sub Banco(ByVal sLineas() As String)

        Dim sLinea As String = ""
        Dim sReferencia As String
        Dim dVenc1, dVenc2, dVenc3 As Date
        Dim nImporte, nImporte1, nImporte2, nImporte3 As Double
        Dim dCobro As Date
        Dim nChar As Integer
        Dim nSuma As Integer
        Dim sFactor As String = "9713971397139713"
        Dim nTotal As Double = 0
        Dim nLinea As Integer = 1
        Dim oCOBD As New libViajes.COBROS_DETALLE
        Dim oCOB As New libViajes.COBROS
        Dim oCUO As New libViajes.CUOTAS
        Dim drCOB As DataRow
        Dim drCOBD As DataRow
        Dim drCUO As DataRow
        Dim oDatos As DBUtilidades.Datos.DatosMySQL
        Dim sErrores As String = ""
        Dim oCNF As libViajes.CONFIGURACIONES

        oDatos = oDatos.UsarThread()

        sLinea = sLineas(0)

        If sLinea.Substring(0, 1) <> "1" Then
            MessageBox.Show("Formato de archivo incorrecto", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If sLinea.Substring(1, 4) <> XLong(oCNF.Valor("BANCO_NUMERO"), "0000", "0000") And sLinea.Substring(1, 4) <> XLong(oCNF.Valor("BANCO_NUMERO2"), "0000", "0000") Then
            MessageBox.Show("Nº de convenio no válido", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        sLinea = sLineas(sLineas.Length - 1)
        sLinea = sLinea.Substring(15, 16)
        For nChar = 0 To 15
            nSuma += XLong(sLinea.Chars(nChar)) * XLong(sFactor.Chars(nChar))
        Next
        nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))
        nSuma = 10 - nSuma
        nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))

        sLinea = sLineas(sLineas.Length - 1)
        If XLong(sLinea.Substring(sLinea.Length - 1)) <> nSuma Then
            MessageBox.Show("Digito verificador incorrecto", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            oDatos.IniciarTransaccion()

            For nLinea = 1 To sLineas.Length - 2

                Try
                    sLinea = sLineas(nLinea)

                    If sLinea.Substring(0, 1) <> "2" Then
                        sErrores += "Formato de archivo incorrecto (linea " & nLinea + 1 & ")" & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show("", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    If sLinea.Substring(1, 4) <> XLong(oCNF.Valor("BANCO_NUMERO"), "0000", "0000") And sLinea.Substring(1, 4) <> XLong(oCNF.Valor("BANCO_NUMERO2"), "0000", "0000") Then
                        sErrores += "Nº de convenio no válido (linea " & nLinea + 1 & ")" & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show("", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    If sLinea.Substring(5, 2) <> "03" Then
                        sErrores += "Grupo de convenio no válido (linea " & nLinea + 1 & ")" & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show("", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    sReferencia = sLinea.Substring(7, 16)

                    dVenc1 = XDate(Mid(sLinea, 24, 6), , "yyMMdd")
                    If dVenc1.DayOfWeek = DayOfWeek.Sunday Then dVenc1 = dVenc1.AddDays(1)
                    If dVenc1.DayOfWeek = DayOfWeek.Saturday Then dVenc1 = dVenc1.AddDays(2)
                    nImporte1 = XDouble(Mid(sLinea, 30, 9)) / 100

                    dVenc2 = dVenc1.AddDays(XLong(Mid(sLinea, 39, 2)) + 1)
                    If dVenc2.DayOfWeek = DayOfWeek.Sunday Then dVenc2 = dVenc2.AddDays(1)
                    If dVenc2.DayOfWeek = DayOfWeek.Saturday Then dVenc2 = dVenc2.AddDays(2)
                    nImporte2 = CDbl(CDbl(nImporte1 * (1 + XLong(Mid(sLinea, 41, 4)) / 10000)).ToString("0.00"))

                    dVenc3 = dVenc2.AddDays(XLong(Mid(sLinea, 45, 2)) + 1)
                    If dVenc3.DayOfWeek = DayOfWeek.Sunday Then dVenc3 = dVenc3.AddDays(1)
                    If dVenc3.DayOfWeek = DayOfWeek.Saturday Then dVenc3 = dVenc3.AddDays(2)
                    nImporte3 = CDbl(CDbl(nImporte1 * (1 + XLong(Mid(sLinea, 47, 4)) / 10000)).ToString("0.00"))

                    dCobro = XDate(Mid(sLinea, 51, 6), , "yyMMdd")

                    If dCobro.ToString("yyyyMMdd") <= dVenc1.ToString("yyyyMMdd") Then
                        nImporte = nImporte1
                    ElseIf dCobro.ToString("yyyyMMdd") <= dVenc2.ToString("yyyyMMdd") Then
                        nImporte = nImporte2
                    ElseIf dCobro.ToString("yyyyMMdd") <= dVenc3.ToString("yyyyMMdd") Then
                        nImporte = nImporte3
                    Else
                        nImporte = nImporte3
                        'MessageBox.Show("Cobro fuera de término", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    nTotal += nImporte

                    drCUO = oCUO.SelID(sReferencia).Rows(0)

                    If drCUO.IsNull("CUO_ID") Then
                        sErrores += "Cuota inexistente (linea " & nLinea + 1 & ")" & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show(" (linea " & nLinea + 1 & ")", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    If XDouble(drCUO("CUO_COBRO_IMPORTE"), 0) > 0 Then
                        sErrores += "La cuota ya ha sido cobrada (linea " & nLinea + 1 & ")" & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show("La cuota ya ha sido cobrada" & vbCrLf & "COLEGIO: " & drCUO("COL_NOMBRE") & vbCrLf & "CONTRATO: " & drCUO("CON_NOMBRE") & vbCrLf & "ALUMNO: " & drCUO("ALU_NOMBRE") & vbCrLf & "CUOTA: " & drCUO("CUO_NUMERO"), Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    drCOB = oCOB.SelID(0).Rows(0)
                    drCOB("COB_ALU_ID") = drCUO("CUO_ALU_ID")
                    drCOB("COB_FECHA") = dCobro
                    drCOB("COB_MEDIO") = "BANCO"
                    drCOB("COB_OBSERVACIONES") = "Archivo=" & IO.Path.GetFileName(oDlg.FileName)
                    drCOB("COB_IMPORTE") = nImporte
                    drCOB("COB_ID") = oCOB.abmINSERT(drCOB)

                    drCOBD = oCOBD.SelID(0).Rows(0)
                    drCOBD("COBD_CUO_ID") = drCUO("CUO_ID")
                    drCOBD("COBD_COB_ID") = drCOB("COB_ID")
                    drCOBD("COBD_IMPORTE") = nImporte
                    drCOBD("COBD_ID") = oCOBD.abmINSERT(drCOBD)

                    drCUO("CUO_COBRO_IMPORTE") = nImporte
                    drCUO("CUO_COBRO_FECHA") = dCobro
                    drCUO("CUO_COBRO_ESTADO") = "COBRADO"
                    oCUO.abmUPDATE(drCUO)

                Catch ex As Exception
                    sErrores += "Error en el proceso (linea " & nLinea + 1 & ")" & vbCrLf & ex.Message & vbCrLf & "----------------------------------------" & vbCrLf

                End Try

            Next

            sLinea = sLineas(sLineas.Length - 1)
            'If nTotal.ToString("0.00") <> CDbl(CDbl(sLinea.Substring(15, 16)) / 100).ToString("0.00") Then
            '    MessageBox.Show("El importe total no coincide", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    Exit Sub
            'End If

            oDatos.TerminarTransaccion(True, True)

            If sErrores.Trim <> "" Then
                frmCOBROSErrores.Mostrar(sErrores)
            End If

            Reportes.rptCobros(libViajes.COBROS.SelRPT_COBROS(Nothing, Nothing, Nothing, Nothing, Nothing, "Archivo=" & IO.Path.GetFileName(oDlg.FileName), Nothing, Nothing))

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            oDatos.TerminarTransaccion(False, True)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Private Sub SIRO(ByVal sLineas() As String)

        Dim sLinea As String = ""
        Dim sReferencia As String
        Dim dVenc1, dVenc2, dVenc3 As Date
        Dim nImporte, nImporte1, nImporte2, nImporte3 As Double
        Dim dCobro As Date
        Dim nChar As Integer
        Dim nSuma As Integer
        Dim sFactor As String = "9713971397139713"
        Dim nTotal As Double = 0
        Dim nLinea As Integer = 1
        Dim oCOBD As New libViajes.COBROS_DETALLE
        Dim oCOB As New libViajes.COBROS
        Dim oCUO As New libViajes.CUOTAS
        Dim drCOB As DataRow
        Dim drCOBD As DataRow
        Dim drCUO As DataRow
        Dim oDatos As DBUtilidades.Datos.DatosMySQL
        Dim sErrores As String = ""
        Dim oCNF As libViajes.CONFIGURACIONES

        oDatos = oDatos.UsarThread()

        'sLinea = sLineas(0)

        'If sLinea.Substring(0, 1) <> "1" Then
        '    MessageBox.Show("Formato de archivo incorrecto", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        '    Exit Sub
        'End If

        'If sLinea.Substring(1, 4) <> XLong(oCNF.Valor("BANCO_NUMERO"), "0000", "0000") And sLinea.Substring(1, 4) <> XLong(oCNF.Valor("BANCO_NUMERO2"), "0000", "0000") Then
        '    MessageBox.Show("Nº de convenio no válido", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        '    Exit Sub
        'End If

        'sLinea = sLineas(sLineas.Length - 1)
        'sLinea = sLinea.Substring(15, 16)
        'For nChar = 0 To 15
        '    nSuma += XLong(sLinea.Chars(nChar)) * XLong(sFactor.Chars(nChar))
        'Next
        'nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))
        'nSuma = 10 - nSuma
        'nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))

        'sLinea = sLineas(sLineas.Length - 1)
        'If XLong(sLinea.Substring(sLinea.Length - 1)) <> nSuma Then
        '    MessageBox.Show("Digito verificador incorrecto", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        '    Exit Sub
        'End If

        Try
            oDatos.AbrirConexion()
            oDatos.IniciarTransaccion()

            For nLinea = 0 To sLineas.Length - 1

                Try
                    sLinea = sLineas(nLinea)

                    dCobro = XDate(Mid(sLinea, 1, 8), , "yyyyMMdd")

                    nImporte = XDouble(Mid(sLinea, 25, 7)) / 100

                    sReferencia = Mid(sLinea, 32, 8)

                    nTotal += nImporte

                    drCUO = oCUO.SelID(sReferencia).Rows(0)


                    If drCUO.IsNull("CUO_ID") Then
                        sErrores += "Cuota inexistente (linea " & nLinea + 1 & ")" & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show(" (linea " & nLinea + 1 & ")", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    If XDouble(drCUO("CUO_COBRO_IMPORTE"), 0) > 0 Then
                        sErrores += "La cuota ya ha sido cobrada (linea " & nLinea + 1 & ")" & vbCrLf & "----------------------------------------" & vbCrLf
                        Continue For
                        'MessageBox.Show("La cuota ya ha sido cobrada" & vbCrLf & "COLEGIO: " & drCUO("COL_NOMBRE") & vbCrLf & "CONTRATO: " & drCUO("CON_NOMBRE") & vbCrLf & "ALUMNO: " & drCUO("ALU_NOMBRE") & vbCrLf & "CUOTA: " & drCUO("CUO_NUMERO"), Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Exit Sub
                    End If

                    If drCUO.IsNull("CUO_VENCIMIENTO1") Then

                        Dim drUNICA = drCUO
                        drCUO = libViajes.CUOTAS.SelID(0).Rows(0)

                        drCUO("CUO_ALU_ID") = drUNICA("CUO_ALU_ID")
                        drCUO("CUO_IMPORTE1") = nImporte
                        oCUO.abmINSERT(drCUO)
                        drCUO.AcceptChanges()

                        drUNICA("CUO_IMPORTE1") -= drCUO("CUO_IMPORTE1")
                        oCUO.abmUPDATE(drUNICA)

                    End If


                    drCOB = oCOB.SelID(0).Rows(0)
                    drCOB("COB_ALU_ID") = drCUO("CUO_ALU_ID")
                    drCOB("COB_FECHA") = dCobro
                    drCOB("COB_MEDIO") = "SIRO"
                    drCOB("COB_OBSERVACIONES") = "Archivo=" & IO.Path.GetFileName(oDlg.FileName)
                    drCOB("COB_IMPORTE") = nImporte
                    drCOB("COB_ID") = oCOB.abmINSERT(drCOB)

                    drCOBD = oCOBD.SelID(0).Rows(0)
                    drCOBD("COBD_CUO_ID") = drCUO("CUO_ID")
                    drCOBD("COBD_COB_ID") = drCOB("COB_ID")
                    drCOBD("COBD_IMPORTE") = nImporte
                    drCOBD("COBD_ID") = oCOBD.abmINSERT(drCOBD)

                    drCUO("CUO_COBRO_IMPORTE") = nImporte
                    drCUO("CUO_COBRO_FECHA") = dCobro
                    drCUO("CUO_COBRO_ESTADO") = "COBRADO"
                    oCUO.abmUPDATE(drCUO)

                Catch ex As Exception
                    sErrores += "Error en el proceso (linea " & nLinea + 1 & ")" & vbCrLf & ex.Message & vbCrLf & "----------------------------------------" & vbCrLf

                End Try

            Next

            'sLinea = sLineas(sLineas.Length - 1)
            'If nTotal.ToString("0.00") <> CDbl(CDbl(sLinea.Substring(15, 16)) / 100).ToString("0.00") Then
            '    MessageBox.Show("El importe total no coincide", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    Exit Sub
            'End If

            oDatos.TerminarTransaccion(True, True)

            If sErrores.Trim <> "" Then
                frmCOBROSErrores.Mostrar(sErrores)
            End If

            Reportes.rptCobros(libViajes.COBROS.SelRPT_COBROS(Nothing, Nothing, Nothing, Nothing, Nothing, "Archivo=" & IO.Path.GetFileName(oDlg.FileName), Nothing, Nothing))

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            oDatos.TerminarTransaccion(False, True)
            oDatos.CerrarConexion()

        End Try

    End Sub

End Class
