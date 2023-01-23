Public Class frmVENDEDORES_PAGOSGet
    Private oDATO As New libViajes.VENDEDORES_PAGOS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmVENDEDORES_PAGOSGet
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmVENDEDORES_PAGOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        Me.cboPAGV_VEN_ID.A_CargarDatos(libViajes.VENDEDORES.SelCBO())

        drDATO = oDATO.SelID(pID).Rows(0)
        Me.txtPAGV_ANO.A_Valor = drDATO("PAGV_ANO")
        Me.txtPAGV_FECHA.A_Valor = drDATO("PAGV_FECHA")
        Me.txtPAGV_IMPORTE.A_Valor = drDATO("PAGV_IMPORTE")
        Me.txtPAGV_OBSERVACIONES.A_Valor = drDATO("PAGV_OBSERVACIONES")
        Me.cboPAGV_VEN_ID.A_Valor = drDATO("PAGV_VEN_ID")

        If Not pEditar Then
            Me.txtPAGV_ANO.ReadOnly = True
            Me.txtPAGV_FECHA.ReadOnly = True
            Me.txtPAGV_IMPORTE.ReadOnly = True
            Me.txtPAGV_OBSERVACIONES.ReadOnly = True
            Me.cboPAGV_VEN_ID.Enabled = False
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim drAux As DataRow
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            drDATO("PAGV_ANO") = Me.txtPAGV_ANO.A_Valor(DBNull.Value)
            drDATO("PAGV_FECHA") = Me.txtPAGV_FECHA.A_Valor(DBNull.Value)
            drDATO("PAGV_OBSERVACIONES") = Me.txtPAGV_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("PAGV_IMPORTE") = Me.txtPAGV_IMPORTE.A_Valor(DBNull.Value)
            drDATO("PAGV_VEN_ID") = Me.cboPAGV_VEN_ID.A_Valor(DBNull.Value)
            oDATO.abmREPLACE(drDATO)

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

        If Me.txtPAGV_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPAGV_FECHA.Focus()
            Return False
        End If

        If Me.cboPAGV_VEN_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el vendedor", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboPAGV_VEN_ID.Focus()
            Return False
        End If

        If Me.txtPAGV_IMPORTE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el importe", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPAGV_IMPORTE.Focus()
            Return False
        End If

        If Me.txtPAGV_ANO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el año de comisiones abonado", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPAGV_ANO.Focus()
            Return False
        Else
            If Me.txtPAGV_ANO.A_Valor > Date.Now.Year Or Me.txtPAGV_ANO.A_Valor < Date.Now.Year - 10 Then
                MessageBox.Show("El año de comisiones ingresado no es válido", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtPAGV_ANO.Focus()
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

End Class