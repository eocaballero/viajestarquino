Public Class frmVOUCHERSGet
    Private oDATO As New libViajes.VOUCHERS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmVOUCHERSGet
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmVOUCHERSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        Me.cboVOU_PRO_ID.A_CargarDatos(libViajes.COMPRAS_PROVEEDORES.SelCBO())

        drDATO = oDATO.SelID(pID).Rows(0)

        Me.txtVOU_STOCK.CharacterCasing = CharacterCasing.Normal

        Me.txtVOU_SERVICIO.A_Valor = drDATO("VOU_SERVICIO")
        Me.txtVOU_STOCK.A_Valor = drDATO("VOU_STOCK")
        Me.cboVOU_PRO_ID.A_Valor = drDATO("VOU_PRO_ID")

        If Not pEditar Then
            Me.txtVOU_SERVICIO.ReadOnly = True
            Me.txtVOU_STOCK.ReadOnly = True
            Me.cboVOU_PRO_ID.Enabled = False
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            drDATO("VOU_SERVICIO") = Me.txtVOU_SERVICIO.A_Valor(DBNull.Value)
            drDATO("VOU_STOCK") = Me.txtVOU_STOCK.A_Valor(DBNull.Value)
            drDATO("VOU_PRO_ID") = Me.cboVOU_PRO_ID.A_Valor(DBNull.Value)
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

        If Me.txtVOU_SERVICIO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el nombre del servicio", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtVOU_SERVICIO.Focus()
            Return False
        End If

        If Me.cboVOU_PRO_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el proveedor", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboVOU_PRO_ID.Focus()
            Return False
        End If

        'If Me.txtVOU_STOCK.A_Valor IsNot Nothing Then
        '    If Not DBUtilidades.Utilidades.Validaciones.ValidarMail(Me.txtVOU_STOCK.A_Valor) Then
        '        MessageBox.Show("El mail ingresado no es válido", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '        Me.txtVOU_STOCK.Focus()
        '        Return False
        '    End If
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