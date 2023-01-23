Public Class frmCOMPRASGet
    Private oDATO As New libViajes.COMPRAS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DataRow

        Dim frmAux As New frmCOMPRASGet
        If frmAux.ShowDialog = Windows.Forms.DialogResult.OK Then
            Return frmAux.drDATO
        End If
        Return Nothing

    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmCOMPRASGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        cboCOM_PRO_ID.A_CargarDatos(libViajes.COMPRAS_PROVEEDORES.SelCBO())

        drDATO = oDATO.SelID(pID).Rows(0)

        'Carga los datos
        Me.cboCOM_PRO_ID.A_Valor = drDATO("COM_PRO_ID")
        Me.txtCOM_FECHA.A_Valor = drDATO("COM_FECHA")
        Me.txtCOM_OBSERVACIONES.A_Valor = drDATO("COM_OBSERVACIONES")
        Me.txtCOM_IMPORTE.A_Valor = drDATO("COM_IMPORTE")
        Me.txtCOM_COMPROBANTE.A_Valor = drDATO("COM_COMPROBANTE")

        If Not pEditar Then
            Me.cboCOM_PRO_ID.Enabled = False
            Me.txtCOM_IMPORTE.ReadOnly = True
            Me.txtCOM_COMPROBANTE.ReadOnly = True
            Me.txtCOM_FECHA.ReadOnly = True
            Me.txtCOM_OBSERVACIONES.ReadOnly = True
            Me.cmdAceptar.Enabled = False            
        End If

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread
        Dim bTra As Boolean

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            drDATO("COM_PRO_ID") = Me.cboCOM_PRO_ID.A_Valor(DBNull.Value)
            drDATO("COM_FECHA") = Me.txtCOM_FECHA.A_Valor(DBNull.Value)
            drDATO("COM_IMPORTE") = Me.txtCOM_IMPORTE.A_Valor(DBNull.Value)
            drDATO("COM_COMPROBANTE") = Me.txtCOM_COMPROBANTE.A_Valor(DBNull.Value)
            drDATO("COM_OBSERVACIONES") = Me.txtCOM_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("COM_ID") = oDATO.abmREPLACE(drDATO)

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

        If Me.cboCOM_PRO_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el proveedor", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCOM_PRO_ID.Focus()
            Return False
        End If

        If Me.txtCOM_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOM_FECHA.Focus()
            Return False
        End If

        If Me.txtCOM_IMPORTE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el importe", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOM_IMPORTE.Focus()
            Return False
        End If

        Return True

    End Function

End Class