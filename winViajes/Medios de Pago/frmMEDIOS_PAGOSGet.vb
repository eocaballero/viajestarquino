Public Class frmMEDIOS_PAGOSGet
    Private oDATO As New libViajes.MEDIOS_PAGOS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmMEDIOS_PAGOSGet
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmMEDIOS_PAGOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        drDATO = oDATO.SelID(pID).Rows(0)
        Me.txtMPG_NOMBRE.A_Valor = drDATO("MPG_NOMBRE")

        If Not pEditar Then
            Me.txtMPG_NOMBRE.ReadOnly = True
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

            drDATO("MPG_NOMBRE") = Me.txtMPG_NOMBRE.A_Valor(DBNull.Value)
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

        If Me.txtMPG_NOMBRE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el nombre", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtMPG_NOMBRE.Focus()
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