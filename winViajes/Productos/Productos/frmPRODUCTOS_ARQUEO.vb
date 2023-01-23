Public Class frmPRODUCTOS_ARQUEO
    Private oDATO As New libViajes.PRODUCTOS
    Private dtDATOS As DataTable

    Public Shared Function Nuevo() As DialogResult
        Dim frmAux As New frmPRODUCTOS_ARQUEO
        Return frmAux.ShowDialog()
    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmPRODUCTOS_ARQUEO(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent() .
        dtDATOS = libViajes.PRODUCTOS.SelGRILLA(Nothing, Nothing)
        dtDATOS.Columns.Add("REAL", GetType(Long))

        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = dtDATOS

    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        Modificar(CType(dgDatos.Rows(e.RowIndex).DataBoundItem, DataRowView).Row)
    End Sub
    Private Sub dgDatos_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellContentClick
        If e.ColumnIndex = cEDITAR.Index Then
            Modificar(CType(dgDatos.Rows(e.RowIndex).DataBoundItem, DataRowView).Row)
        End If
    End Sub
    Private Sub Modificar(ByVal pRow As DataRow)
        Dim drAux As DataRow = pRow
        Dim sRet As String = XString(InputBox("Ingrese la cantidad real en existencia.", Me.Text, XString(drAux("REAL"), "")), "")
        If sRet <> "" Then
            If XLong(sRet, -1) < 0 Then
                MessageBox.Show("La cantidad ingresada debe ser un número mayor o igual a cero.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Modificar(pRow)
            Else
                drAux("REAL") = XLong(sRet, DBNull.Value)
            End If
        End If
    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean
        Dim drAux As DataRow

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            For Each drAux In dtDATOS.Select("REAL IS NOT NULL")
                If XLong(drAux("PRD_STOCK", DataRowVersion.Original), 0) <> XLong(drAux("REAL", DataRowVersion.Current), 0) Then
                    drAux("PRD_STOCK") = drAux("REAL")
                    oDATO.abmREPLACE(drAux)
                End If
            Next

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

        If dtDATOS.Select("REAL IS NOT NULL").Length = 0 Then
            MessageBox.Show("No ha cargado ningún dato", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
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