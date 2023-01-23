Public Class frmCONTRATOS_TIPOS
    Private oOPCION As String = "CONTRATOS_TIPOS"
    Private oDATO As New libViajes.CONTRATOS_TIPOS

    Public Shared Sub Cargar(ByVal pMDI As Form)

        Dim oControl As Control
        Dim oControl2 As Control
        Dim bExiste As Boolean = False
        Dim frmAux As frmCONTRATOS_TIPOS

        For Each oControl In pMDI.Controls
            For Each oControl2 In oControl.Controls
                If TypeOf oControl2 Is frmCONTRATOS_TIPOS Then
                    bExiste = True
                    Exit For
                End If
            Next
        Next

        If Not bExiste Then
            frmAux = New frmCONTRATOS_TIPOS
        Else
            frmAux = oControl2
        End If

        frmAux.MdiParent = pMDI
        frmAux.Show()
        frmAux.Activate()

    End Sub

    Private Sub frmForm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        PermisosAMEV(oOPCION, cmdAgregar, cmdModificar, cmdEliminar, Nothing)
        CargarGrilla()

    End Sub

    Private Sub CargarGrilla(Optional ByVal pRow As Long = -1)
        Me.dgDatos.AutoGenerateColumns = False
        Me.dgDatos.DataSource = oDATO.SelGRILLA()
        If pRow > 0 And pRow < Me.dgDatos.Rows.Count Then
            Me.dgDatos.Rows(pRow).Selected = True
        End If
    End Sub

    Private Sub cmdAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAgregar.Click
        If frmCONTRATOS_TIPOSGet.Nuevo() = Windows.Forms.DialogResult.OK Then CargarGrilla()
    End Sub

    Private Sub dgDatos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgDatos.CellDoubleClick
        cmdModificar_Click(Nothing, Nothing)
    End Sub
    Private Sub cmdModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdModificar.Click
        If Me.dgDatos.SelectedRows.Count > 0 Then
            If frmCONTRATOS_TIPOSGet.Mostrar(Me.dgDatos.SelectedRows(0).Cells(0).Value, libViajes.SEGURIDAD_SESION.Actual.Permiso(Me.oOPCION, "MODIFICAR")) = Windows.Forms.DialogResult.OK Then CargarGrilla(Me.dgDatos.SelectedRows(0).Index)
        End If
    End Sub

    Private Sub cmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEliminar.Click

        Try
            If Me.dgDatos.SelectedRows.Count > 0 Then
                If MessageBox.Show("Desea eliminar el registro seleccionado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                    oDATO.abmDELETE(Me.dgDatos.SelectedRows(0).Cells(0).Value)
                    CargarGrilla(Me.dgDatos.SelectedRows(0).Index - 1)
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("La eliminación del registro ha fallado.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub cmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSalir.Click
        Me.Close()
    End Sub

End Class