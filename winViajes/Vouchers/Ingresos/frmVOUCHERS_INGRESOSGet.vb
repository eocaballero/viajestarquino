Public Class frmVOUCHERS_INGRESOSGet
    Private oDATO As New libViajes.VOUCHERS_INGRESOS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DataRow

        Dim frmAux As New frmVOUCHERS_INGRESOSGet
        If frmAux.ShowDialog = Windows.Forms.DialogResult.OK Then
            Return frmAux.drDATO
        End If
        Return Nothing

    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmVOUCHERS_INGRESOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        cboVING_PRO_ID.A_CargarDatos(libViajes.COMPRAS_PROVEEDORES.SelCBO())
        cboVING_VOU_ID.A_CargarDatos(Nothing, "(Seleccione el Proveedor)")

        drDATO = oDATO.SelID(pID).Rows(0)

        'Carga los datos
        Me.cboVING_PRO_ID.A_Valor = drDATO("VOU_PRO_ID")
        Me.cboVING_VOU_ID.A_Valor = drDATO("VING_VOU_ID")
        Me.txtVING_FECHA.A_Valor = drDATO("VING_FECHA")
        Me.txtVING_OBSERVACIONES.A_Valor = drDATO("VING_OBSERVACIONES")
        Me.txtVING_IMPORTE.A_Valor = drDATO("VING_IMPORTE")
        Me.txtVING_CANTIDAD.A_Valor = drDATO("VING_CANTIDAD")

        If Not pEditar Then
            Me.cboVING_PRO_ID.Enabled = False
            Me.cboVING_VOU_ID.Enabled = False
            Me.txtVING_IMPORTE.ReadOnly = True
            Me.txtVING_CANTIDAD.ReadOnly = True
            Me.txtVING_FECHA.ReadOnly = True
            Me.txtVING_OBSERVACIONES.ReadOnly = True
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

            drDATO("VING_VOU_ID") = Me.cboVING_VOU_ID.A_Valor(DBNull.Value)
            drDATO("VING_FECHA") = Me.txtVING_FECHA.A_Valor(DBNull.Value)
            drDATO("VING_IMPORTE") = Me.txtVING_IMPORTE.A_Valor(DBNull.Value)
            drDATO("VING_CANTIDAD") = Me.txtVING_CANTIDAD.A_Valor(DBNull.Value)
            drDATO("VING_OBSERVACIONES") = Me.txtVING_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("VING_ID") = oDATO.abmREPLACE(drDATO)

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

        If Me.txtVING_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtVING_FECHA.Focus()
            Return False
        End If

        If Me.cboVING_PRO_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el proveedor", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboVING_PRO_ID.Focus()
            Return False
        End If

        If Me.cboVING_VOU_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el servicio", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboVING_VOU_ID.Focus()
            Return False
        End If

        If Me.txtVING_CANTIDAD.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la cantidad", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtVING_CANTIDAD.Focus()
            Return False
        End If

        If Me.txtVING_IMPORTE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el importe", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtVING_IMPORTE.Focus()
            Return False
        End If

        Return True

    End Function

    Private Sub cboVING_PRO_ID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboVING_PRO_ID.SelectedIndexChanged
        If Me.cboVING_PRO_ID.A_Valor Is Nothing Then
            Me.cboVING_VOU_ID.A_CargarDatos(Nothing, "(Seleccione el Proveedor)")
        Else
            Me.cboVING_VOU_ID.A_CargarDatos(libViajes.VOUCHERS.SelCBO(Me.cboVING_PRO_ID.A_Valor))
        End If
    End Sub

End Class