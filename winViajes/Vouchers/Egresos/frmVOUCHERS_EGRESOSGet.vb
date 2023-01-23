Public Class frmVOUCHERS_EGRESOSGet
    Private oDATO As New libViajes.VOUCHERS_EGRESOS
    Private drDATO As DataRow

    Public Shared Function Nuevo() As DataRow

        Dim frmAux As New frmVOUCHERS_EGRESOSGet
        If frmAux.ShowDialog = Windows.Forms.DialogResult.OK Then
            Return frmAux.drDATO
        End If
        Return Nothing

    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult
        Dim frmAux As New frmVOUCHERS_EGRESOSGet(pID, pEditar)
        Return frmAux.ShowDialog()
    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        cboVEGR_PRO_ID.A_CargarDatos(libViajes.COMPRAS_PROVEEDORES.SelCBO())
        cboVEGR_VOU_ID.A_CargarDatos(Nothing, "(Seleccione el Proveedor)")
        cboVEGR_COL_ID.A_CargarDatos(libViajes.COLEGIOS.SelCBO())
        cboVEGR_CON_ID.A_CargarDatos(Nothing, "(Seleccione el Colegio)")

        drDATO = oDATO.SelID(pID).Rows(0)

        'Carga los datos
        Me.cboVEGR_PRO_ID.A_Valor = drDATO("VOU_PRO_ID")
        Me.cboVEGR_VOU_ID.A_Valor = drDATO("VEGR_VOU_ID")
        Me.cboVEGR_COL_ID.A_Valor = drDATO("CON_COL_ID")
        Me.cboVEGR_CON_ID.A_Valor = drDATO("VEGR_CON_ID")
        Me.txtVEGR_FECHA.A_Valor = drDATO("VEGR_FECHA")
        Me.txtVEGR_OBSERVACIONES.A_Valor = drDATO("VEGR_OBSERVACIONES")
        Me.txtVEGR_DESCRIPCION.A_Valor = drDATO("VEGR_DESCRIPCION")
        Me.txtVEGR_CANTIDAD.A_Valor = drDATO("VEGR_CANTIDAD")
        Me.txtVEGR_CANTIDAD_DETALLE.A_Valor = drDATO("VEGR_CANTIDAD_DETALLE")

        If Not pEditar Then
            Me.cboVEGR_PRO_ID.Enabled = False
            Me.cboVEGR_VOU_ID.Enabled = False
            Me.cboVEGR_COL_ID.Enabled = False
            Me.cboVEGR_CON_ID.Enabled = False
            Me.txtVEGR_CANTIDAD.ReadOnly = True
            Me.txtVEGR_CANTIDAD_DETALLE.ReadOnly = True
            Me.txtVEGR_DESCRIPCION.ReadOnly = True
            Me.txtVEGR_FECHA.ReadOnly = True
            Me.txtVEGR_OBSERVACIONES.ReadOnly = True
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

            drDATO("VEGR_VOU_ID") = Me.cboVEGR_VOU_ID.A_Valor(DBNull.Value)
            drDATO("VEGR_CON_ID") = Me.cboVEGR_CON_ID.A_Valor(DBNull.Value)
            drDATO("VEGR_FECHA") = Me.txtVEGR_FECHA.A_Valor(DBNull.Value)            
            drDATO("VEGR_CANTIDAD") = Me.txtVEGR_CANTIDAD.A_Valor(DBNull.Value)
            drDATO("VEGR_CANTIDAD_DETALLE") = Me.txtVEGR_CANTIDAD_DETALLE.A_Valor(DBNull.Value)
            drDATO("VEGR_OBSERVACIONES") = Me.txtVEGR_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("VEGR_DESCRIPCION") = Me.txtVEGR_DESCRIPCION.A_Valor(DBNull.Value)
            drDATO("VEGR_ID") = oDATO.abmREPLACE(drDATO)

            oDatos.TerminarTransaccion(True, bTra)

            Reportes.rptVouchersEgresosFicha(oDATO.SelID(drDATO("VEGR_ID")))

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

        If Me.txtVEGR_FECHA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la fecha", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtVEGR_FECHA.Focus()
            Return False
        End If

        If Me.cboVEGR_PRO_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el proveedor", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboVEGR_PRO_ID.Focus()
            Return False
        End If

        If Me.cboVEGR_VOU_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el servicio", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboVEGR_VOU_ID.Focus()
            Return False
        End If

        If Me.txtVEGR_CANTIDAD.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la cantidad", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtVEGR_CANTIDAD.Focus()
            Return False
        End If

        If Me.cboVEGR_COL_ID.A_Valor IsNot Nothing Then
            If Me.cboVEGR_CON_ID.A_Valor Is Nothing Then
                MessageBox.Show("Debe seleccionar el contrato", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.cboVEGR_CON_ID.Focus()
                Return False
            End If
        End If

        If Me.txtVEGR_DESCRIPCION.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar la descripción", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtVEGR_DESCRIPCION.Focus()
            Return False
        End If

        Return True

    End Function

    Private Sub cboVEGR_PRO_ID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboVEGR_PRO_ID.SelectedIndexChanged
        If Me.cboVEGR_PRO_ID.A_Valor Is Nothing Then
            Me.cboVEGR_VOU_ID.A_CargarDatos(Nothing, "(Seleccione el Proveedor)")
        Else
            Me.cboVEGR_VOU_ID.A_CargarDatos(libViajes.VOUCHERS.SelCBO(Me.cboVEGR_PRO_ID.A_Valor))
        End If
    End Sub

    Private Sub cboVEGR_COL_ID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboVEGR_COL_ID.SelectedIndexChanged
        If Me.cboVEGR_COL_ID.A_Valor Is Nothing Then
            Me.cboVEGR_CON_ID.A_CargarDatos(Nothing, "(Seleccione el Colegio)")
        Else
            Me.cboVEGR_CON_ID.A_CargarDatos(libViajes.CONTRATOS.SelCBO(Me.cboVEGR_COL_ID.A_Valor))
        End If
    End Sub

End Class