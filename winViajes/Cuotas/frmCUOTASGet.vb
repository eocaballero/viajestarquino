Public Class frmCUOTASGet
    Private oDATO As New libViajes.CUOTAS
    Private drDATO As DataRow

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmCUOTASGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = oDATO.SelID(pID).Rows(0)

        'Carga los datos
        Me.txtALU_CUOTAS.A_Valor = drDATO("ALU_CUOTAS")
        Me.txtCUO_NUMERO.A_Valor = drDATO("CUO_NUMERO")
        Me.txtCOL_NOMBRE.A_Valor = drDATO("COL_NOMBRE")
        Me.txtCON_NOMBRE.A_Valor = drDATO("CON_NOMBRE")
        Me.txtALU_NOMBRE.A_Valor = drDATO("ALU_NOMBRE")
        Me.txtCUO_IMPORTE1.A_Valor = drDATO("CUO_IMPORTE1")
        Me.txtCUO_IMPORTE2.A_Valor = drDATO("CUO_IMPORTE2")
        Me.txtCUO_IMPORTE3.A_Valor = drDATO("CUO_IMPORTE3")
        Me.txtCUO_VENCIMIENTO1.A_Valor = drDATO("CUO_VENCIMIENTO1")
        Me.txtCUO_VENCIMIENTO2.A_Valor = drDATO("CUO_VENCIMIENTO2")
        Me.txtCUO_VENCIMIENTO3.A_Valor = drDATO("CUO_VENCIMIENTO3")
        Me.txtCUO_OBSERVACIONES.A_Valor = drDATO("CUO_OBSERVACIONES")
        Me.txtCUO_COBRO_FECHA.A_Valor = drDATO("CUO_COBRO_FECHA")
        Me.txtCUO_COBRO_IMPORTE.A_Valor = drDATO("CUO_COBRO_IMPORTE")
        Me.cboCUO_COBRO_ESTADO.A_Valor = drDATO("CUO_COBRO_ESTADO")

        If pEditar Then
            If drDATO("CUO_COBRO_ESTADO") <> "PENDIENTE" Then
                MessageBox.Show("La cuota ya ha sido cobrada y no puede ser modificada.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                pEditar = False
            End If
        End If

        If XString(drDATO("CON_TIPO"), "MONTO FIJO") <> "MONTO FIJO" Then
            Me.txtCUO_IMPORTE1.Enabled = False
            Me.txtCUO_IMPORTE2.Enabled = False
            Me.txtCUO_IMPORTE3.Enabled = False
        End If

        If Not pEditar Then
            Me.txtCUO_OBSERVACIONES.ReadOnly = True
            Me.txtCUO_IMPORTE1.ReadOnly = True
            Me.txtCUO_IMPORTE2.ReadOnly = True
            Me.txtCUO_IMPORTE3.ReadOnly = True
            Me.txtCUO_VENCIMIENTO1.ReadOnly = True
            Me.txtCUO_VENCIMIENTO2.ReadOnly = True
            Me.txtCUO_VENCIMIENTO3.ReadOnly = True
            Me.cboCUO_COBRO_ESTADO.Enabled = False
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread(Nothing)
        Dim bTra As Boolean

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            If Not Me.txtCUO_IMPORTE1.ReadOnly Then
                drDATO("CUO_IMPORTE1") = Me.txtCUO_IMPORTE1.A_Valor(DBNull.Value)
                drDATO("CUO_IMPORTE2") = Me.txtCUO_IMPORTE2.A_Valor(DBNull.Value)
                drDATO("CUO_IMPORTE3") = Me.txtCUO_IMPORTE3.A_Valor(DBNull.Value)
                drDATO("CUO_VENCIMIENTO1") = Me.txtCUO_VENCIMIENTO1.A_Valor(DBNull.Value)
                drDATO("CUO_VENCIMIENTO2") = Me.txtCUO_VENCIMIENTO2.A_Valor(DBNull.Value)
                drDATO("CUO_VENCIMIENTO3") = Me.txtCUO_VENCIMIENTO3.A_Valor(DBNull.Value)
                drDATO("CUO_OBSERVACIONES") = Me.txtCUO_OBSERVACIONES.A_Valor(DBNull.Value)
                'drDATO("CUO_COBRO_ESTADO") = Me.cboCUO_COBRO_ESTADO.A_Valor(DBNull.Value)
                Math.Abs(oDATO.abmREPLACE(drDATO))                
            End If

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

        If Me.txtCUO_VENCIMIENTO1.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha del 1º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_VENCIMIENTO1.Focus()
            Return False
        End If

        If XString(drDATO("CON_TIPO"), "MONTO FIJO") = "MONTO FIJO" Then
            If Me.txtCUO_IMPORTE1.A_Valor Is Nothing Then
                MessageBox.Show("Debe ingresar el importe del 1º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtCUO_IMPORTE1.Focus()
                Return False
            End If
        End If

        If Me.txtCUO_VENCIMIENTO2.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha del 2º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_VENCIMIENTO2.Focus()
            Return False
        End If

        If XString(drDATO("CON_TIPO"), "MONTO FIJO") = "MONTO FIJO" Then
            If Me.txtCUO_IMPORTE2.A_Valor Is Nothing Then
                MessageBox.Show("Debe ingresar el importe del 2º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtCUO_IMPORTE2.Focus()
                Return False
            End If
        End If

        If Me.txtCUO_VENCIMIENTO3.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha del 3º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCUO_VENCIMIENTO3.Focus()
            Return False
        End If

        If XString(drDATO("CON_TIPO"), "MONTO FIJO") = "MONTO FIJO" Then
            If Me.txtCUO_IMPORTE3.A_Valor Is Nothing Then
                MessageBox.Show("Debe ingresar el importe del 3º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtCUO_IMPORTE3.Focus()
                Return False
            End If
        End If

        If Me.cboCUO_COBRO_ESTADO.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el estado de cobro", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCUO_COBRO_ESTADO.Focus()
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

End Class