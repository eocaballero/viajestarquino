Public Class frmCUOTASRefinanciar
    Private oDATO As New libViajes.CUOTAS

    Private oALU As New libViajes.ALUMNOS
    Private dtALU As DataTable

    Public Shared Function Nuevo(ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object) As DialogResult

        Dim frmAux As New frmCUOTASRefinanciar
        frmAux.cboCUO_COL_ID.A_Valor = pCOLEGIO
        frmAux.cboCUO_CON_ID.A_Valor = pCONTRATO
        Return frmAux.ShowDialog()

    End Function

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        Me.cboCUO_COL_ID.A_CargarDatos(libViajes.COLEGIOS.SelREFINANCIAR)
        Me.cboCUO_CON_ID.A_CargarDatos(Nothing, "(Seleccione el Colegio)")

        dtALU = oALU.SelREFINANCIAR(Nothing)
        Me.dgALU.AutoGenerateColumns = False
        Me.dgALU.DataSource = dtALU

    End Sub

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
                    oDATO.TraRefinanciar(drAux("ALU_ID"), txtCUO_TOTAL.A_Valor, drAux("ALU_CUOTA"), txtCUO_CANTIDAD.A_Valor, txtCUO_DESDE.A_Valor, txtCUO_OBSERVACIONES.A_Valor)
                ElseIf XString(drAux("CON_TIPO"), "MONTO FIJO") = "MONTO LIBRE" Then
                    oDATO.TraRefinanciarLIBRE(drAux("ALU_ID"), txtCUO_TOTAL.A_Valor, txtCUO_CANTIDAD.A_Valor, txtCUO_DESDE.A_Valor, txtCUO_OBSERVACIONES.A_Valor)
                Else
                    oDATO.TraRefinanciarINDETERMINADA(drAux("ALU_ID"), txtCUO_TOTAL.A_Valor - drAux("ALU_IMPORTE"), txtCUO_OBSERVACIONES.A_Valor)
                End If
            Next
            'If XString(Me.cboCUO_CON_ID.A_Valor2("CON_TIPO"), "MONTO FIJO") = "MONTO FIJO" Then
            '    For Each drAux In dtALU.Select("SELECCIONADA = 'S'")
            '        oDATO.TraRefinanciar(drAux("ALU_ID"), txtCUO_TOTAL.A_Valor, drAux("ALU_CUOTA"), txtCUO_CANTIDAD.A_Valor, txtCUO_DESDE.A_Valor, txtCUO_OBSERVACIONES.A_Valor)
            '    Next
            'ElseIf XString(Me.cboCUO_CON_ID.A_Valor2("CON_TIPO"), "MONTO FIJO") = "MONTO LIBRE" Then
            '    For Each drAux In dtALU.Select("SELECCIONADA = 'S'")
            '        oDATO.TraRefinanciarLIBRE(drAux("ALU_ID"), txtCUO_TOTAL.A_Valor, txtCUO_CANTIDAD.A_Valor, txtCUO_DESDE.A_Valor, txtCUO_OBSERVACIONES.A_Valor)
            '    Next
            'Else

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

        If Me.txtCUO_CANTIDAD.A_Valor Is Nothing Then
            MessageBox.Show("Debe indicar la cantidad de cuotas del plan", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_CANTIDAD.Focus()
            Return False
        End If

        If Me.txtCUO_DESDE.A_Valor Is Nothing Then
            MessageBox.Show("Debe indicar el mes de la primer cuota", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_DESDE.Focus()
            Return False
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
            Me.cboCUO_CON_ID.A_CargarDatos(libViajes.CONTRATOS.SelREFINANCIAR(Me.cboCUO_COL_ID.A_Valor))
        End If

    End Sub

    Private Sub cboCUO_CON_ID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCUO_CON_ID.SelectedIndexChanged

        dtALU = oALU.SelREFINANCIAR(cboCUO_CON_ID.A_Valor)
        Me.dgALU.AutoGenerateColumns = False
        Me.dgALU.DataSource = dtALU

        Me.txtCUO_TOTAL.A_Valor = Me.cboCUO_CON_ID.A_Valor2("CON_IMPORTE")

    End Sub

#Region "TOTALES"

    Private bTotales As Boolean = True

    Private Sub txtCUO_CANTIDAD_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCUO_CANTIDAD.A_ValorCambiado, txtCUO_TOTAL.A_ValorCambiado
        If XString(Me.cboCUO_CON_ID.A_Valor2("CON_TIPO"), "MONTO FIJO") = "MONTO FIJO" Then
            CalcularTotales()
        End If
    End Sub

    Private Sub CalcularTotales()

        If Me.txtCUO_CANTIDAD.A_Valor(0) <= 0 Then
            Exit Sub
        End If

        If Me.txtCUO_TOTAL.A_Valor(0) <= 0 Then
            Exit Sub
        End If

        Dim drAux As DataRow
        If dtALU IsNot Nothing Then
            For Each drAux In dtALU.Rows
                drAux("ALU_CUOTA") = ((Me.txtCUO_TOTAL.A_Valor(0) - drAux("ALU_IMPORTE")) + drAux("ALU_DEUDA")) / Me.txtCUO_CANTIDAD.A_Valor(0)
            Next
        End If        

    End Sub

#End Region

    Private Sub frmGet_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            If MessageBox.Show("Desea salir sin grabar y perder los datos que ha modificado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

End Class