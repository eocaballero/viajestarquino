Public Class frmPRODUCTOSGet
    Private oDATO As New libViajes.PRODUCTOS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmPRODUCTOSGet
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmPRODUCTOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        drDATO = oDATO.SelID(pID).Rows(0)

        Me.txtPRD_STOCK.CharacterCasing = CharacterCasing.Normal

        Me.txtPRD_NOMBRE.A_Valor = drDATO("PRD_NOMBRE")
        Me.txtPRD_STOCK.A_Valor = drDATO("PRD_STOCK")
        Me.txtPRD_STOCK_MINIMO.A_Valor = drDATO("PRD_STOCK_MINIMO")

        If Not pEditar Then
            Me.txtPRD_NOMBRE.ReadOnly = True
            Me.txtPRD_STOCK.ReadOnly = True
            Me.txtPRD_STOCK_MINIMO.ReadOnly = True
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

            drDATO("PRD_NOMBRE") = Me.txtPRD_NOMBRE.A_Valor(DBNull.Value)
            drDATO("PRD_STOCK_MINIMO") = Me.txtPRD_STOCK_MINIMO.A_Valor(DBNull.Value)
            drDATO("PRD_STOCK") = Me.txtPRD_STOCK.A_Valor(DBNull.Value)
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

        If Me.txtPRD_NOMBRE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el nombre", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPRD_NOMBRE.Focus()
            Return False
        End If

        'If Me.txtPRD_STOCK.A_Valor IsNot Nothing Then
        '    If Not DBUtilidades.Utilidades.Validaciones.ValidarMail(Me.txtPRD_STOCK.A_Valor) Then
        '        MessageBox.Show("El mail ingresado no es válido", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '        Me.txtPRD_STOCK.Focus()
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