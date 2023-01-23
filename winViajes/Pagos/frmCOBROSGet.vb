Public Class frmCOBROSGet
    Private oDATO As New libViajes.COBROS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmCOBROSGet
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmCOBROSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        drDATO = oDATO.SelID(pID).Rows(0)

        Me.cboColegio.A_CargarDatos(libViajes.COLEGIOS.SelCBO())
        Me.cboCOB_ALU_ID.A_CargarDatos(libViajes.ALUMNOS.SelCBOCOBROS(Nothing, drDATO("COB_ALU_ID")))

        Me.cboCOB_ALU_ID.A_Valor = drDATO("COB_ALU_ID")
        Me.txtCOB_AJUSTE.A_Valor = drDATO("COB_AJUSTE")
        Me.txtCOB_FECHA.A_Valor = XDate(drDATO("COB_FECHA"), Date.Now)
        Me.txtCOB_OBSERVACIONES.A_Valor = drDATO("COB_OBSERVACIONES")

        If pEditar Then

            If XString(drDATO("COB_MEDIO"), "MOSTRADOR") = "BANCO" Then
                MessageBox.Show("El cobro ha sido realizado por banco y no puede ser modificado.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                pEditar = False
            End If

            If XString(drDATO("COB_MEDIO"), "MOSTRADOR") = "PAGOFACIL" Then
                MessageBox.Show("El cobro ha sido realizado por pagofacil y no puede ser modificado.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                pEditar = False
            End If

        End If        

        If pID > 0 Then
            Me.cboColegio.Enabled = False
            Me.cboCOB_ALU_ID.Enabled = False
        End If

        If Not pEditar Then
            Me.txtCOB_AJUSTE.ReadOnly = True
            Me.txtCOB_FECHA.ReadOnly = True
            Me.txtCOB_OBSERVACIONES.ReadOnly = True
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim drAux As DataRow
        Dim nTotal As Double
        Dim nCobrado As Double
        Dim oCUOTA As New libViajes.CUOTAS
        Dim oCOBD As New libViajes.COBROS_DETALLE

        If Not Validar() Then
            Exit Sub
        End If


        Try
            oDatos.AbrirConexion()
            oDatos.IniciarTransaccion()

            nTotal = XDouble(lblCOB_IMPORTE.Text)
            nCobrado = txtTotal.A_Valor

            drDATO("COB_ALU_ID") = Me.cboCOB_ALU_ID.A_Valor
            drDATO("COB_FECHA") = Me.txtCOB_FECHA.A_Valor(DBNull.Value)
            drDATO("COB_AJUSTE") = Me.txtCOB_AJUSTE.A_Valor(DBNull.Value)
            drDATO("COB_IMPORTE") = nTotal
            drDATO("COB_OBSERVACIONES") = Me.txtCOB_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("COB_MEDIO") = "MOSTRADOR"
            oDATO.abmREPLACE(drDATO)

            If Me.cboCOB_ALU_ID.A_Valor2("CON_TIPO") = "INDETERMINADA" Then


                Dim drUNICA As DataRow = libViajes.CUOTAS.SelCUOTAUNICA(Me.cboCOB_ALU_ID.A_Valor).Rows(0)


                For Each drAux In CType(dgCUO.DataSource, DataTable).Select("COBD_ID IS NOT NULL AND COBD_IMPORTE > 0")
                    oCOBD.abmUPDATE(drAux)

                    drAux("CUO_COBRO_IMPORTE") = XDouble(drAux("CUO_COBRO_IMPORTE"), 0) + (drAux("COBD_IMPORTE", DataRowVersion.Current) - drAux("COBD_IMPORTE", DataRowVersion.Original))
                    drAux("CUO_COBRO_FECHA") = Me.txtCOB_FECHA.A_Valor
                    drAux("CUO_COBRO_ESTADO") = "COBRADO"

                    drUNICA("CUO_IMPORTE1") += (drAux("CUO_IMPORTE1") - drAux("CUO_COBRO_IMPORTE"))
                    drAux("CUO_IMPORTE1") = drAux("CUO_COBRO_IMPORTE")

                    oCUOTA.abmUPDATE(drAux)
                Next

                For Each drAux In CType(dgCUO.DataSource, DataTable).Select("COBD_ID IS NOT NULL AND (COBD_IMPORTE = 0 OR COBD_IMPORTE IS NULL)")
                    drUNICA("CUO_IMPORTE1") += drAux("CUO_IMPORTE1")
                    oCOBD.abmDELETE(drAux("COBD_ID"))
                    oCUOTA.abmDELETE(drAux("CUO_ID"))
                Next

                For Each drAux In CType(dgCUO.DataSource, DataTable).Select("COBD_ID IS NULL AND COBD_IMPORTE > 0")

                    Dim drNew As DataRow = libViajes.CUOTAS.SelID(0).Rows(0)

                    drNew("CUO_ALU_ID") = drUNICA("CUO_ALU_ID")
                    drNew("CUO_IMPORTE1") = drAux("COBD_IMPORTE")
                    drNew("CUO_COBRO_IMPORTE") = drAux("COBD_IMPORTE")
                    drNew("CUO_COBRO_FECHA") = Me.txtCOB_FECHA.A_Valor
                    drNew("CUO_COBRO_ESTADO") = "COBRADO"
                    oCUOTA.abmINSERT(drNew)

                    drUNICA("CUO_IMPORTE1") -= drNew("CUO_IMPORTE1")

                    drAux("COBD_COB_ID") = drDATO("COB_ID")
                    drAux("COBD_CUO_ID") = drNew("CUO_ID")
                    oCOBD.abmINSERT(drAux)


                Next

                oCUOTA.abmUPDATE(drUNICA)

            Else

                For Each drAux In CType(dgCUO.DataSource, DataTable).Select("COBD_ID IS NOT NULL AND COBD_IMPORTE > 0")
                    oCOBD.abmUPDATE(drAux)
                    drAux("CUO_COBRO_IMPORTE") = XDouble(drAux("CUO_COBRO_IMPORTE"), 0) + (drAux("COBD_IMPORTE", DataRowVersion.Current) - drAux("COBD_IMPORTE", DataRowVersion.Original))
                    drAux("CUO_COBRO_FECHA") = Me.txtCOB_FECHA.A_Valor
                    oCUOTA.abmUPDATE(drAux)
                Next

                For Each drAux In CType(dgCUO.DataSource, DataTable).Select("COBD_ID IS NOT NULL AND (COBD_IMPORTE = 0 OR COBD_IMPORTE IS NULL)")
                    oCOBD.abmDELETE(drAux("COBD_ID"))
                Next

                For Each drAux In CType(dgCUO.DataSource, DataTable).Select("COBD_ID IS NULL AND COBD_IMPORTE > 0")

                    drAux("COBD_COB_ID") = drDATO("COB_ID")
                    drAux("COBD_CUO_ID") = drAux("CUO_ID")
                    oCOBD.abmINSERT(drAux)

                    drAux("CUO_COBRO_IMPORTE") = XDouble(drAux("CUO_COBRO_IMPORTE"), 0) + drAux("COBD_IMPORTE")
                    drAux("CUO_COBRO_FECHA") = Me.txtCOB_FECHA.A_Valor
                    oCUOTA.abmUPDATE(drAux)

                Next

            End If

            oDatos.TerminarTransaccion(True, True)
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

        If Me.cboCOB_ALU_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el alumno", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCOB_ALU_ID.Focus()
            Return False
        End If

        If CType(Me.dgCUO.DataSource, DataTable).Select("COBD_IMPORTE > 0").Length = 0 Then
            MessageBox.Show("Debe seleccionar al menos una cuota", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return False
        End If

        If Me.txtCOB_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha de cobro", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOB_FECHA.Focus()
            Return False
        End If

        'If Me.txtTotal.A_Valor(0) <= 0 Then
        '    MessageBox.Show("Debe ingresar el importe total cobrado", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '    Me.txtTotal.Focus()
        '    Return False
        'End If

        Return True

    End Function

    Private Sub cboAlumno_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCOB_ALU_ID.SelectedIndexChanged
        Me.dgCUO.AutoGenerateColumns = False
        Me.dgCUO.DataSource = libViajes.COBROS_DETALLE.SelGRILLA(drDATO("COB_ID"), Me.cboCOB_ALU_ID.A_Valor(0))
        CalcularTotal()
    End Sub

    Private Sub cboColegio_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboColegio.SelectedIndexChanged
        Me.cboCOB_ALU_ID.A_CargarDatos(libViajes.ALUMNOS.SelCBOCOBROS(Me.cboColegio.A_Valor, drDATO("COB_ALU_ID")))
    End Sub

    Private Sub CalcularTotal()

        Dim nImporte As Double = 0

        Try
            nImporte = XDouble(CType(Me.dgCUO.DataSource, DataTable).Compute("SUM(COBD_IMPORTE)", "COBD_IMPORTE IS NOT NULL"), 0)
        Catch ex As Exception
        End Try

        Me.lblCOB_IMPORTE.Text = nImporte.ToString("#,##0.00")
        Me.txtTotal.A_Valor = nImporte + Me.txtCOB_AJUSTE.A_Valor(0)

    End Sub

    Private Sub dgCUO_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgCUO.CellClick

        Dim drAux As DataRow

        If Me.cmdAceptar.Enabled Then
            If e.ColumnIndex = 9 And e.RowIndex >= 0 Then

                drAux = CType(dgCUO.DataSource, DataTable).Select("CUO_ID = " & dgCUO.Rows(e.RowIndex).Cells(0).Value)(0)
                If drAux("CUO_COBRO_ESTADO") = "REFINANCIADO" Then
                    MessageBox.Show("Este registro no puede ser modificado porque la cuota ha sido refinanciada.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End If

                If frmCOBROSGet_Importe.Mostrar(drAux) = Windows.Forms.DialogResult.OK Then
                    CalcularTotal()
                End If

            End If
        End If

    End Sub

    Private Sub frmGet_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            If MessageBox.Show("Desea salir sin grabar y perder los datos que ha modificado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub txtCOB_AJUSTE_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCOB_AJUSTE.A_ValorCambiado
        CalcularTotal()
    End Sub

End Class