Public Class frmCONTRATOSGet
    Private oDATO As New libViajes.CONTRATOS
    Private drDATO As DataRow

    Private oALU As New libViajes.ALUMNOS
    Private dtALU As DataTable

    Public Shared Function Nuevo() As DialogResult

        Dim frmAux As New frmCONTRATOSGet
        Return frmAux.ShowDialog()

    End Function

    Public Shared Function Mostrar(ByVal pID As Long, ByVal pEditar As Boolean) As DialogResult

        Dim frmAux As New frmCONTRATOSGet(pID, pEditar)

        If libViajes.CUOTAS.SelGRILLA(Nothing, Nothing, pID, Nothing, Nothing, Nothing, Nothing).Rows.Count > 0 Then
            frmAux.cboCON_TIPO.Enabled = False
        End If

        Return frmAux.ShowDialog()

    End Function

    Public Sub New(Optional ByVal pID As Long = 0, Optional ByVal pEditar As Boolean = True)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drDATO = oDATO.SelID(pID).Rows(0)
        Me.cboCON_COL_ID.A_CargarDatos(libViajes.COLEGIOS.SelCBO)
        Me.cboCON_VEN_ID.A_CargarDatos(libViajes.VENDEDORES.SelCBO)
        Me.cboCON_CONT_ID.A_CargarDatos(libViajes.CONTRATOS_TIPOS.SelCBO)

        'Carga los datos
        Me.cboCON_EMPRESA.A_Valor = drDATO("CON_EMPRESA")
        Me.cboCON_COL_ID.A_Valor = drDATO("CON_COL_ID")
        Me.cboCON_TIPO.A_Valor = drDATO("CON_TIPO")
        Me.cboCON_VEN_ID.A_Valor = drDATO("CON_VEN_ID")
        Me.cboCON_CONT_ID.A_Valor = drDATO("CON_CONT_ID")
        Me.txtCON_OBSERVACIONES.A_Valor = drDATO("CON_OBSERVACIONES")
        Me.txtCON_NOMBRE.A_Valor = drDATO("CON_NOMBRE")
        Me.txtCON_NUMERO.A_Valor = drDATO("CON_NUMERO")
        Me.txtCON_IMPORTE.A_Valor = drDATO("CON_IMPORTE")
        Me.txtCON_IMPORTE_COMISIONABLE.A_Valor = drDATO("CON_IMPORTE_COMISIONABLE")
        Me.txtCON_ANO.A_Valor = XLong(drDATO("CON_ANO"), Date.Now.Year)
        Me.txtCON_ANO_CONTRATO.A_Valor = XLong(drDATO("CON_ANO_CONTRATO"), Date.Now.Year)
        Me.txtCON_COMISION.A_Valor = drDATO("CON_COMISION")
        Me.txtCON_NTS.A_Valor = drDATO("CON_NTS")
        Me.txtCON_PAX.A_Valor = drDATO("CON_PAX")
        Me.txtCON_SALIDA.A_Valor = drDATO("CON_SALIDA")


        dtALU = oALU.SelGRILLA(Nothing, pID, Nothing, Nothing, Nothing, Nothing)
        GenerarCodigos()

        Me.dgALU.AutoGenerateColumns = False
        Me.dgALU.DataSource = dtALU

        If Not pEditar Then
            Me.cboCON_EMPRESA.Enabled = False
            Me.cboCON_COL_ID.Enabled = False
            Me.cboCON_VEN_ID.Enabled = False
            Me.cboCON_TIPO.Enabled = False
            Me.cboCON_CONT_ID.Enabled = False
            Me.txtCON_OBSERVACIONES.ReadOnly = True
            Me.txtCON_IMPORTE.ReadOnly = True
            Me.txtCON_IMPORTE_COMISIONABLE.ReadOnly = True
            Me.txtCON_NOMBRE.ReadOnly = True
            Me.txtCON_NUMERO.ReadOnly = True
            Me.txtCON_ANO.ReadOnly = True
            Me.txtCON_ANO_CONTRATO.ReadOnly = True
            Me.txtCON_COMISION.ReadOnly = True
            Me.txtCON_NTS.ReadOnly = True
            Me.txtCON_PAX.ReadOnly = True
            Me.txtCON_SALIDA.ReadOnly = True
            Me.cmdAceptar.Enabled = False
            Me.cmdALU_Agregar.Enabled = False
            Me.cmdALU_Modificar.Enabled = False
            Me.cmdALU_Eliminar.Enabled = False
        End If

    End Sub

    Private Sub GenerarCodigos()

        If Not dtALU.Columns.Contains("CUPON") Then
            dtALU.Columns.Add("CUPON", GetType(String))
        End If

        Dim drAux As DataRow
        For Each drAux In dtALU.Select("", "", DataViewRowState.CurrentRows)
            drAux("CUPON") = Me.txtCON_NUMERO.A_Valor & "-" & Mid(Me.txtCON_ANO_CONTRATO.A_Valor("##"), CStr(Me.txtCON_ANO_CONTRATO.A_Valor("##")).Length - 1) & "-" & XLong(drAux("ALU_ORDEN"), "##", "00") & "-" & XString(Me.cboCON_COL_ID.A_Valor2("COL_CODIGO"), "####") & "-" & XString(Me.cboCON_COL_ID.A_Valor2("COL_CODIGO_LOCALIDAD"), "####") & "-" & Mid(Me.txtCON_ANO.A_Valor("##"), CStr(Me.txtCON_ANO.A_Valor("##")).Length - 1)
        Next

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread(Nothing)
        Dim bTra As Boolean

        If Not Validar() Then
            Exit Sub
        End If

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            drDATO("CON_EMPRESA") = Me.cboCON_EMPRESA.A_Valor(DBNull.Value)
            drDATO("CON_COL_ID") = Me.cboCON_COL_ID.A_Valor(DBNull.Value)
            drDATO("CON_VEN_ID") = Me.cboCON_VEN_ID.A_Valor(DBNull.Value)
            drDATO("CON_TIPO") = Me.cboCON_TIPO.A_Valor(DBNull.Value)
            drDATO("CON_CONT_ID") = Me.cboCON_CONT_ID.A_Valor(DBNull.Value)
            drDATO("CON_OBSERVACIONES") = Me.txtCON_OBSERVACIONES.A_Valor(DBNull.Value)
            drDATO("CON_NOMBRE") = Me.txtCON_NOMBRE.A_Valor(DBNull.Value)
            drDATO("CON_NUMERO") = Me.txtCON_NUMERO.A_Valor(DBNull.Value)
            drDATO("CON_IMPORTE") = Me.txtCON_IMPORTE.A_Valor(DBNull.Value)
            drDATO("CON_IMPORTE_COMISIONABLE") = Me.txtCON_IMPORTE_COMISIONABLE.A_Valor(DBNull.Value)
            drDATO("CON_ANO") = Me.txtCON_ANO.A_Valor(DBNull.Value)
            drDATO("CON_ANO_CONTRATO") = Me.txtCON_ANO.A_Valor(DBNull.Value)
            drDATO("CON_COMISION") = Me.txtCON_COMISION.A_Valor(DBNull.Value)
            drDATO("CON_NTS") = Me.txtCON_NTS.A_Valor(DBNull.Value)
            drDATO("CON_PAX") = Me.txtCON_PAX.A_Valor(DBNull.Value)
            drDATO("CON_SALIDA") = Me.txtCON_SALIDA.A_Valor(DBNull.Value)
            Math.Abs(oDATO.abmREPLACE(drDATO))

            GrabarALU()

            GrabarArchivo()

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

        If Me.txtCON_ANO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el año del contrato", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCON_ANO.Focus()
            Return False
        End If

        If Me.txtCON_NUMERO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el número", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCON_NUMERO.Focus()
            Return False
        End If

        If Me.txtCON_NOMBRE.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el destino", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCON_NOMBRE.Focus()
            Return False
        End If

        If Me.cboCON_COL_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el colegio", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCON_COL_ID.Focus()
            Return False
        End If

        If Me.cboCON_TIPO.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el tipo de cuotas", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCON_TIPO.Focus()
            Return False
        End If

        If Me.cboCON_EMPRESA.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar la empresa", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCON_EMPRESA.Focus()
            Return False
        End If

        If Me.cboCON_VEN_ID.A_Valor Is Nothing Then
            MessageBox.Show("Debe seleccionar el vendedor", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cboCON_VEN_ID.Focus()
            Return False
        End If

        If Me.txtCON_COMISION.A_Valor(-1) < 0 Then
            MessageBox.Show("Debe ingresar el porcentaje de comisión", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCON_COMISION.Focus()
            Return False
        End If

        Return True

    End Function

#Region "ALU"

    Private Sub GrabarALU()

        Dim drAux As DataRow

        For Each drAux In dtALU.Select("", "", DataViewRowState.Deleted)
            drAux.RejectChanges()
            oALU.abmDELETE(drAux("ALU_ID"))
            drAux.Delete()
        Next

        For Each drAux In dtALU.Select("", "", DataViewRowState.ModifiedCurrent)
            oALU.abmUPDATE(drAux)
        Next

        For Each drAux In dtALU.Select("", "", DataViewRowState.Added)
            drAux("ALU_CON_ID") = drDATO("CON_ID")
            oALU.abmINSERT(drAux)
        Next

    End Sub

    Private Sub cmdALU_Agregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdALU_Agregar.Click
        frmCONTRATOSGet_ALUMNOS.Nuevo(dtALU, XLong(drDATO("CON_ID"), 0), Me.txtCON_IMPORTE_COMISIONABLE.A_Valor, Me.cboCON_TIPO.A_Valor)
        GenerarCodigos()
    End Sub

    Private Sub cmdALU_Modificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdALU_Modificar.Click
        If Me.dgALU.CurrentRow IsNot Nothing Then
            frmCONTRATOSGet_ALUMNOS.Mostrar(dtALU, Me.dgALU.CurrentRow.Cells("cALU_ID").Value)
            GenerarCodigos()
        Else
            MessageBox.Show("Debe seleccionar el registro que desea modificar.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub cmdALU_Eliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdALU_Eliminar.Click
        If Me.dgALU.CurrentRow IsNot Nothing Then

            If libViajes.VENDEDORES_COMISIONES.SelComisionable(drDATO("CON_ID")).Select("ALU_ID = " & Me.dgALU.CurrentRow.Cells("cALU_ID").Value).Length > 0 Then
                MessageBox.Show("El alumno no puede ser eliminado porque ha generado comisiones.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            If MessageBox.Show("Está seguro que desea eliminar el registro seleccionado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                dtALU.Select("ALU_ID = " & Me.dgALU.CurrentRow.Cells("cALU_ID").Value)(0).Delete()
                GenerarCodigos()
            End If

        Else
            MessageBox.Show("Debe seleccionar el registro que desea eliminar.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

#End Region

#Region "ARCHIVO"

    Private oArchivoCargar As Object
    Private oArchivoVer As Object
    Private oArchivoEliminar As Boolean = False
    Private Sub cmdCON_ARCHIVO_CARGAR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCON_ARCHIVO_CARGAR.Click
        If Me.dlgCargar.ShowDialog = Windows.Forms.DialogResult.OK Then
            oArchivoCargar = IO.File.ReadAllBytes(Me.dlgCargar.FileName)
            oArchivoVer = IO.File.ReadAllBytes(Me.dlgCargar.FileName)
            oArchivoEliminar = False
        End If
    End Sub

    Private Sub cmdCON_ARCHIVO_ELIMINAR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCON_ARCHIVO_ELIMINAR.Click
        oArchivoEliminar = True
        oArchivoCargar = Nothing
        oArchivoVer = Nothing
        MessageBox.Show("Archivo eliminado.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub cmdCON_ARCHIVO_VER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCON_ARCHIVO_VER.Click

        Dim sFile As String = IO.Path.GetTempFileName.Replace(".tmp", ".pdf")

        If oArchivoVer Is Nothing Then
            oArchivoVer = libViajes.CONTRATOS.SelARCHIVO(drDATO("CON_ID"))
        End If

        If oArchivoVer Is Nothing Or oArchivoVer Is DBNull.Value Then
            MessageBox.Show("El archivo no ha sido cargado.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            IO.File.WriteAllBytes(sFile, oArchivoVer)
            DBUtilidades.Utilidades.Archivos.Ejecutar(sFile)
        End If

    End Sub

    Private Sub GrabarArchivo()

        If oArchivoEliminar Then
            libViajes.CONTRATOS.DelARCHIVO(drDATO("CON_ID"))
        ElseIf oArchivoCargar IsNot Nothing Then
            libViajes.CONTRATOS.InsARCHIVO(drDATO("CON_ID"), oArchivoCargar)
        End If

    End Sub

#End Region

    Private Sub frmGet_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            If MessageBox.Show("Desea salir sin grabar y perder los datos que ha modificado?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub txtCON_ANO_CONTRATO_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCON_ANO_CONTRATO.A_ValorCambiado

        If Me.txtCON_ANO_CONTRATO.A_Valor(0) > 0 Then
            If XLong(drDATO("CON_ID"), 0) = 0 Then
                Me.txtCON_NUMERO.A_Valor = oDATO.SelSiguienteNumero(Me.txtCON_ANO_CONTRATO.A_Valor)
            End If
        End If

    End Sub

    Private Sub cboCON_VEN_ID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCON_VEN_ID.SelectedIndexChanged
        Me.txtCON_COMISION.A_Valor = Me.cboCON_VEN_ID.A_Valor2("VEN_COMISION")
    End Sub

    Private Sub txtCON_IMPORTE_A_ValorCambiado(ByVal sender As ABMControles.TextBoxBase, ByVal pValorAnterior As String, ByVal pValorNuevo As String) Handles txtCON_IMPORTE.A_ValorCambiado

        If XDouble(pValorAnterior, 0) <> XDouble(pValorNuevo, 0) Then
            Dim nDef As Double = 1 + XDouble(libViajes.CONFIGURACIONES.Valor("COMISIONABLES_IVA"), 0) / 100
            If Me.txtCON_IMPORTE_COMISIONABLE.A_Valor(XDouble(pValorAnterior, 0) / nDef) <> XDouble(pValorAnterior, 0) / nDef Then
                Me.txtCON_IMPORTE_COMISIONABLE.A_Valor = Me.txtCON_IMPORTE.A_Valor(0) / nDef
            End If
        End If

    End Sub

    

End Class