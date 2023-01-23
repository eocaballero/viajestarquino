Public Class frmCOBROSGet_Cupones_Cuota
    Private oDATO As New libViajes.CUOTAS
    Public drDATO As DataRow

    Public Sub New(ByVal pID As Long, ByVal pBarras As String)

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
        Me.txtALU_CODIGO.A_Valor = drDATO("ALU_CODIGO")
        Me.txtCUO_IMPORTE1.A_Valor = drDATO("CUO_IMPORTE1")
        Me.txtCUO_IMPORTE2.A_Valor = drDATO("CUO_IMPORTE2")
        Me.txtCUO_IMPORTE3.A_Valor = drDATO("CUO_IMPORTE3")
        Me.txtCUO_VENCIMIENTO1.A_Valor = drDATO("CUO_VENCIMIENTO1")
        Me.txtCUO_VENCIMIENTO2.A_Valor = drDATO("CUO_VENCIMIENTO2")
        Me.txtCUO_VENCIMIENTO3.A_Valor = drDATO("CUO_VENCIMIENTO3")
        Me.txtBarras.Text = pBarras

        If XString(drDATO("CON_TIPO"), "MONTO FIJO") <> "MONTO FIJO" Then
            Me.txtCOB_IMPORTE.ReadOnly = False
            'Me.txtCUO_IMPORTE1.Enabled = False
            'Me.txtCUO_IMPORTE2.Enabled = False
            'Me.txtCUO_IMPORTE3.Enabled = False
        Else
            'Me.txtCUO_IMPORTE1.Enabled = False
            'Me.txtCUO_IMPORTE2.Enabled = False
            'Me.txtCUO_IMPORTE3.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Not Validar() Then
            Exit Sub
        End If

        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        If Me.txtCOB_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha de cobro", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOB_FECHA.Focus()
            Return False
        End If

        If Me.txtCOB_IMPORTE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el importe cobrado", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOB_IMPORTE.Focus()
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

    Private Sub chk1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chk1.Click, chk2.Click, chk3.Click

        chk1.Checked = False
        chk2.Checked = False
        chk3.Checked = False

        Select Case CType(sender, Control).Name
            Case "chk1"
                Me.txtCOB_FECHA.A_Valor = Me.txtCUO_VENCIMIENTO1.A_Valor
                Me.txtCOB_IMPORTE.A_Valor = Me.txtCUO_IMPORTE1.A_Valor
                Me.chk1.Checked = True
            Case "chk2"
                Me.txtCOB_FECHA.A_Valor = Me.txtCUO_VENCIMIENTO2.A_Valor
                Me.txtCOB_IMPORTE.A_Valor = Me.txtCUO_IMPORTE2.A_Valor
                Me.chk2.Checked = True
            Case "chk3"
                Me.txtCOB_FECHA.A_Valor = Me.txtCUO_VENCIMIENTO3.A_Valor
                Me.txtCOB_IMPORTE.A_Valor = Me.txtCUO_IMPORTE3.A_Valor
                Me.chk3.Checked = True
        End Select

    End Sub

End Class