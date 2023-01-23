Public Class frmINGRESOSGet
    Private oDATO As New libViajes.INGRESOS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmINGRESOSGet
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmINGRESOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        drDATO = oDATO.SelID(pID).Rows(0)

        Me.cboING_MPG_ID.A_CargarDatos(libViajes.MEDIOS_PAGOS.SelCBO())

        Me.cboING_MPG_ID.A_Valor = drDATO("ING_MPG_ID")
        Me.cboING_EMPRESA.A_Valor = drDATO("ING_EMPRESA")
        Me.txtING_CONCEPTO.A_Valor = drDATO("ING_CONCEPTO")
        Me.txtING_IMPORTE.A_Valor = drDATO("ING_IMPORTE")
        Me.txtING_FECHA.A_Valor = XDate(drDATO("ING_FECHA"), Date.Now)
        Me.txtING_OBSERVACIONES.A_Valor = drDATO("ING_OBSERVACIONES")

        If Not pEditar Then
            Me.txtING_CONCEPTO.ReadOnly = True
            Me.txtING_FECHA.ReadOnly = True
            Me.txtING_IMPORTE.ReadOnly = True
            Me.txtING_OBSERVACIONES.ReadOnly = True
            Me.cboING_MPG_ID.Enabled = False
            Me.cboING_EMPRESA.Enabled = False
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Not Validar() Then
            Exit Sub
        End If

        drDATO("ING_EMPRESA") = Me.cboING_EMPRESA.A_Valor
        drDATO("ING_MPG_ID") = Me.cboING_MPG_ID.A_Valor
        drDATO("ING_FECHA") = Me.txtING_FECHA.A_Valor(DBNull.Value)
        drDATO("ING_CONCEPTO") = Me.txtING_CONCEPTO.A_Valor(DBNull.Value)
        drDATO("ING_IMPORTE") = Me.txtING_IMPORTE.A_Valor(DBNull.Value)
        drDATO("ING_OBSERVACIONES") = Me.txtING_OBSERVACIONES.A_Valor(DBNull.Value)
        oDATO.abmREPLACE(drDATO)

        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        If Me.cboING_MPG_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el medio de pago", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboING_MPG_ID.Focus()
            Return False
        End If

        If Me.cboING_EMPRESA.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar la empresa", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboING_EMPRESA.Focus()
            Return False
        End If

        If Me.txtING_CONCEPTO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el concepto", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtING_CONCEPTO.Focus()
            Return False
        End If

        If Me.txtING_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtING_FECHA.Focus()
            Return False
        End If

        If Me.txtING_IMPORTE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el importe", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtING_IMPORTE.Focus()
            Return False
        End If

        'If Me.txtTotal.A_Valor(0) <= 0 Then
        '    MessageBox.Show("Debe ingresar el importe total INGrado", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '    Me.txtTotal.Focus()
        '    Return False
        'End If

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