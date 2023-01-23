Public Class frmSEGURIDAD_USUARIOSGet
    Private oDATO As New libViajes.SEGURIDAD_USUARIOS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmSEGURIDAD_USUARIOSGet
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmSEGURIDAD_USUARIOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = oDATO.SelID(pID).Rows(0)

        Me.dgUGR.AutoGenerateColumns = False
        Me.dgUGR.DataSource = (New libViajes.SEGURIDAD_USUARIOSxGRUPOS).SelGRILLA(pID)

        'Carga los datos
        Me.txtUSR_NOMBRE.A_Valor = drDATO("USR_NOMBRE")
        Me.txtUSR_LOGIN.A_Valor = drDATO("USR_LOGIN")

        If Not pEditar Then
            Me.txtUSR_NOMBRE.ReadOnly = True
            Me.txtUSR_LOGIN.ReadOnly = True
            Me.dgUGR.ReadOnly = True
            Me.cmdAceptar.Enabled = False
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim frmAux As frmSEGURIDAD_CAMBIARCLAVE
        Dim nUSR As Long
        Dim oUGR As New libViajes.SEGURIDAD_USUARIOSxGRUPOS
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()


            nUSR = XLong(drDATO("USR_ID"), 0)
            drDATO("USR_LOGIN") = Me.txtUSR_LOGIN.A_Valor(DBNull.Value)
            drDATO("USR_NOMBRE") = Me.txtUSR_NOMBRE.A_Valor(DBNull.Value)
            oDATO.abmREPLACE(drDATO)

            For Each drAux In CType(dgUGR.DataSource, DataTable).Select("UGR_SELECCIONADA = 'S' AND UGR_ID IS NULL")
                drAux("UGR_USR_ID") = drDATO("USR_ID")
                oUGR.abmREPLACE(drAux)
            Next

            For Each drAux In CType(dgUGR.DataSource, DataTable).Select("UGR_SELECCIONADA = 'N' AND UGR_ID IS NOT NULL")
                oUGR.abmDELETE(drAux("UGR_ID"))
            Next

            If nUSR = 0 Then
                frmAux = New frmSEGURIDAD_CAMBIARCLAVE(drDATO("USR_ID"))
                While frmAux.ShowDialog <> Windows.Forms.DialogResult.OK
                    MessageBox.Show("Debe ingresar la clave para el nuevo usuario")
                End While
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

        If Me.txtUSR_LOGIN.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el nombre de inicio de sesión del usuario", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtUSR_LOGIN.Focus()
            Return False
        End If

        If Me.txtUSR_NOMBRE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el nombre del usuario", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtUSR_NOMBRE.Focus()
            Return False
        End If

        Return True

    End Function

    'Private Sub dgUGR_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgUGR.CellContentClick

    '    Dim drAux As DataRow

    '    If Me.dgUGR.ReadOnly = False Then
    '        If e.ColumnIndex = 1 Then
    '            drAux = CType(Me.dgUGR.DataSource, DataTable).Select("UGR_GRP_ID = " & Me.dgUGR.Rows(e.RowIndex).Cells(0).Value)(0)
    '            drAux("UGR_SELECCIONADA") = IIf(drAux("UGR_SELECCIONADA") = "S", "N", "S")
    '        End If
    '    End If

    'End Sub

    Private Sub frmGet_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            If MessageBox.Show("Desea salir sin grabar y perder los datos que ha modificado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

End Class