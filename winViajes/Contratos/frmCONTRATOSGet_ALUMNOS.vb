Public Class frmCONTRATOSGet_ALUMNOS
    Public drALU As DataRow
    Public oDatos As DataTable

    Public Shared Function Nuevo(ByVal pDatos As DataTable, ByVal pCON As Long, ByVal pCOMISIONABLE As Object, ByVal pTIPO As Object) As DialogResult

        Dim frmAux As New frmCONTRATOSGet_ALUMNOS()

        frmAux.oDatos = pDatos
        frmAux.drALU = pDatos.NewRow
        frmAux.drALU("ALU_CON_ID") = pCON
        frmAux.cboALU_CONDICION.A_Valor = "NORMAL"
        frmAux.cboALU_TIPO.A_Valor = XString(pTIPO, DBNull.Value)
        frmAux.txtALU_IMPORTE_COMISIONABLE.A_Valor = pCOMISIONABLE

        Return frmAux.ShowDialog

    End Function

    Public Shared Function Mostrar(ByVal pDatos As DataTable, ByVal pID As Long, Optional ByVal pEditar As Boolean = True) As DialogResult

        Dim frmAux As New frmCONTRATOSGet_ALUMNOS

        frmAux.oDatos = pDatos
        frmAux.drALU = pDatos.Select("ALU_ID = " & pID)(0)

        frmAux.txtALU_DNI.A_Valor = frmAux.drALU("ALU_DNI")
        frmAux.txtALU_NOMBRE.A_Valor = frmAux.drALU("ALU_NOMBRE")
        frmAux.txtALU_FECHA_NACIMIENTO.A_Valor = frmAux.drALU("ALU_FECHA_NACIMIENTO")
        frmAux.txtALU_MAIL.A_Valor = frmAux.drALU("ALU_MAIL")
        frmAux.txtALU_TELEFONO.A_Valor = frmAux.drALU("ALU_TELEFONO")
        frmAux.txtALU_OBSERVACIONES.A_Valor = frmAux.drALU("ALU_OBSERVACIONES")
        frmAux.chkALU_ACOMPANANTE.A_Valor = frmAux.drALU("ALU_ACOMPANANTE")

        frmAux.chkALU_BAJA.A_Valor = frmAux.drALU("ALU_BAJA")
        frmAux.txtALU_BAJA_FECHA.A_Valor = frmAux.drALU("ALU_BAJA_FECHA")
        frmAux.txtALU_BAJA_MOTIVO.A_Valor = frmAux.drALU("ALU_BAJA_MOTIVO")
        frmAux.txtALU_BAJA_OBSERVACIONES.A_Valor = frmAux.drALU("ALU_BAJA_OBSERVACIONES")
        frmAux.txtALU_BAJA_REINTEGRO.A_Valor = frmAux.drALU("ALU_BAJA_REINTEGRO")

        frmAux.cboALU_CONDICION.A_Valor = XString(frmAux.drALU("ALU_CONDICION"), "NORMAL")
        frmAux.cboALU_TIPO.A_Valor = XString(frmAux.drALU("ALU_TIPO"), frmAux.drALU("CON_TIPO"))
        frmAux.txtALU_IMPORTE.A_Valor = frmAux.drALU("ALU_IMPORTE")
        frmAux.txtALU_IMPORTE_COMISIONABLE.A_Valor = frmAux.drALU("ALU_IMPORTE_COMISIONABLE")

        If libViajes.CUOTAS.SelGRILLA(Nothing, Nothing, frmAux.drALU("ALU_CON_ID"), frmAux.drALU("ALU_NOMBRE"), Nothing, Nothing, Nothing).Rows.Count > 0 Then
            frmAux.cboALU_TIPO.Enabled = False
            frmAux.cboALU_CONDICION.Enabled = False
        End If

        If Not pEditar Then
            frmAux.txtALU_BAJA_FECHA.ReadOnly = True
            frmAux.txtALU_BAJA_MOTIVO.ReadOnly = True
            frmAux.txtALU_BAJA_OBSERVACIONES.ReadOnly = True
            frmAux.txtALU_BAJA_REINTEGRO.ReadOnly = True
            frmAux.txtALU_DNI.ReadOnly = True
            frmAux.txtALU_FECHA_NACIMIENTO.ReadOnly = True
            frmAux.txtALU_IMPORTE.ReadOnly = True
            frmAux.txtALU_IMPORTE_COMISIONABLE.ReadOnly = True
            frmAux.txtALU_MAIL.ReadOnly = True
            frmAux.txtALU_NOMBRE.ReadOnly = True
            frmAux.txtALU_TELEFONO.ReadOnly = True
            frmAux.cboALU_CONDICION.Enabled = False
            frmAux.cboALU_TIPO.Enabled = False
            frmAux.chkALU_ACOMPANANTE.Enabled = False
            frmAux.chkALU_BAJA.Enabled = False
        End If

        Return frmAux.ShowDialog

    End Function

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        Me.txtALU_MAIL.CharacterCasing = CharacterCasing.Normal

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        If Not Validar() Then
            Exit Sub
        End If

        drALU("ALU_DNI") = Me.txtALU_DNI.A_Valor(DBNull.Value)
        drALU("ALU_NOMBRE") = Me.txtALU_NOMBRE.A_Valor(DBNull.Value)
        drALU("ALU_FECHA_NACIMIENTO") = Me.txtALU_FECHA_NACIMIENTO.A_Valor(DBNull.Value)
        drALU("ALU_MAIL") = Me.txtALU_MAIL.A_Valor(DBNull.Value)
        drALU("ALU_TELEFONO") = Me.txtALU_TELEFONO.A_Valor(DBNull.Value)
        drALU("ALU_OBSERVACIONES") = Me.txtALU_OBSERVACIONES.A_Valor(DBNull.Value)
        drALU("ALU_ACOMPANANTE") = Me.chkALU_ACOMPANANTE.A_Valor(DBNull.Value)

        drALU("ALU_BAJA") = Me.chkALU_BAJA.A_Valor(DBNull.Value)
        drALU("ALU_BAJA_FECHA") = Me.txtALU_BAJA_FECHA.A_Valor(DBNull.Value)
        drALU("ALU_BAJA_MOTIVO") = Me.txtALU_BAJA_MOTIVO.A_Valor(DBNull.Value)
        drALU("ALU_BAJA_OBSERVACIONES") = Me.txtALU_BAJA_OBSERVACIONES.A_Valor(DBNull.Value)
        drALU("ALU_BAJA_REINTEGRO") = Me.txtALU_BAJA_REINTEGRO.A_Valor(DBNull.Value)

        drALU("ALU_TIPO") = Me.cboALU_TIPO.A_Valor(DBNull.Value)
        drALU("ALU_CONDICION") = Me.cboALU_CONDICION.A_Valor(DBNull.Value)
        drALU("ALU_IMPORTE_COMISIONABLE") = Me.txtALU_IMPORTE_COMISIONABLE.A_Valor(DBNull.Value)

        drALU("ALU_LIBRE") = IIf(drALU("ALU_CONDICION") = "LIBRE" Or drALU("ALU_CONDICION") = "MOJADO", "S", "N")

        If drALU.RowState = DataRowState.Detached Then
            drALU("ALU_ID") = XLong(oDatos.Compute("MAX(ALU_ID)", ""), 0) + 1
            oDatos.Rows.Add(drALU)
        End If

        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Retry
    End Sub

    Private Function Validar() As Boolean

        If Me.txtALU_DNI.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el DNI", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtALU_DNI.Focus()
            Return False
        End If

        If Me.txtALU_NOMBRE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el nombre", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtALU_NOMBRE.Focus()
            Return False
        End If

        If Me.cboALU_TIPO.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el tipo de cuota a generar", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboALU_TIPO.Focus()
            Return False
        End If

        If Me.cboALU_CONDICION.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar la condición", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboALU_CONDICION.Focus()
            Return False
        End If

        If Me.txtALU_IMPORTE_COMISIONABLE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el importe comisionable", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtALU_IMPORTE_COMISIONABLE.Focus()
            Return False
        End If

        If Me.chkALU_BAJA.Checked Then

            If Me.txtALU_BAJA_FECHA.A_Valor Is Nothing Then
                MessageBox.Show("Debe ingresar la fecha de baja", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtALU_BAJA_FECHA.Focus()
                Return False
            End If

            If Me.txtALU_BAJA_MOTIVO.A_Valor Is Nothing Then
                MessageBox.Show("Debe ingresar el motivo de baja", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtALU_BAJA_MOTIVO.Focus()
                Return False
            End If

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

    Private Sub chkALU_BAJA_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkALU_BAJA.CheckedChanged

        Me.txtALU_BAJA_FECHA.ReadOnly = Not Me.chkALU_BAJA.Checked
        Me.txtALU_BAJA_MOTIVO.ReadOnly = Not Me.chkALU_BAJA.Checked
        Me.txtALU_BAJA_OBSERVACIONES.ReadOnly = Not Me.chkALU_BAJA.Checked
        Me.txtALU_BAJA_REINTEGRO.ReadOnly = Not Me.chkALU_BAJA.Checked

        If Not Me.chkALU_BAJA.Checked Then
            Me.txtALU_BAJA_FECHA.A_Valor = Nothing
            Me.txtALU_BAJA_MOTIVO.A_Valor = Nothing
            Me.txtALU_BAJA_OBSERVACIONES.A_Valor = Nothing
            Me.txtALU_BAJA_REINTEGRO.A_Valor = Nothing
        End If

    End Sub

End Class