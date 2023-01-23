Public Class frmCOLEGIOSGet
    Private oDATO As New libViajes.COLEGIOS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmCOLEGIOSGet
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmCOLEGIOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        drDATO = oDATO.SelID(pID).Rows(0)

        Me.txtCOL_MAIL.CharacterCasing = CharacterCasing.Normal

        Me.txtCOL_NOMBRE.A_Valor = drDATO("COL_NOMBRE")
        Me.txtCOL_MAIL.A_Valor = drDATO("COL_MAIL")
        Me.txtCOL_TELEFONO.A_Valor = drDATO("COL_TELEFONO")
        Me.txtCOL_POBLACION.A_Valor = drDATO("COL_POBLACION")
        Me.txtCOL_CODIGO.A_Valor = drDATO("COL_CODIGO")
        Me.txtCOL_CODIGO_LOCALIDAD.A_Valor = drDATO("COL_CODIGO_LOCALIDAD")

        If Not pEditar Then
            Me.txtCOL_NOMBRE.ReadOnly = True
            Me.txtCOL_MAIL.ReadOnly = True
            Me.txtCOL_TELEFONO.ReadOnly = True
            Me.txtCOL_POBLACION.ReadOnly = True
            Me.txtCOL_CODIGO.ReadOnly = True
            Me.txtCOL_CODIGO_LOCALIDAD.ReadOnly = True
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

            drDATO("COL_NOMBRE") = Me.txtCOL_NOMBRE.A_Valor(DBNull.Value)
            drDATO("COL_MAIL") = Me.txtCOL_MAIL.A_Valor(DBNull.Value)
            drDATO("COL_TELEFONO") = Me.txtCOL_TELEFONO.A_Valor(DBNull.Value)
            drDATO("COL_POBLACION") = Me.txtCOL_POBLACION.A_Valor(DBNull.Value)
            drDATO("COL_CODIGO") = Me.txtCOL_CODIGO.A_Valor(DBNull.Value)
            drDATO("COL_CODIGO_LOCALIDAD") = Me.txtCOL_CODIGO_LOCALIDAD.A_Valor(DBNull.Value)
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

        If Me.txtCOL_NOMBRE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el nombre", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOL_NOMBRE.Focus()
            Return False
        End If

        If Me.txtCOL_CODIGO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el código del colegio", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOL_CODIGO.Focus()
            Return False
        End If

        If Me.txtCOL_MAIL.A_Valor IsNot Nothing Then
            If Not DBUtilidades.Utilidades.Validaciones.ValidarMail(Me.txtCOL_MAIL.A_Valor) Then
                MessageBox.Show("El mail ingresado no es válido", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtCOL_MAIL.Focus()
                Return False
            End If
        End If

        If Me.txtCOL_CODIGO_LOCALIDAD.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el código de la población/localidad", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOL_CODIGO_LOCALIDAD.Focus()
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