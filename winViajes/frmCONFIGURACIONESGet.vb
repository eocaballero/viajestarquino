Public Class frmCONFIGURACIONESGet
    Private oDATO As New libViajes.CONFIGURACIONES
    
    Public Shared Function Mostrar() As DialogResult
        Dim frmAux As New frmCONFIGURACIONESGet()
        Return frmAux.ShowDialog()
    End Function

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .

        'Carga los datos
        Me.txtBANCO_TIPO.A_Valor = oDATO.Valor("BANCO_TIPO")
        Me.txtBANCO_NUMERO.A_Valor = oDATO.Valor("BANCO_NUMERO")
        Me.txtBANCO_CUENTA.A_Valor = oDATO.Valor("BANCO_CUENTA")
        Me.txtPAGOFACIL_EMPRESA.A_Valor = oDATO.Valor("PAGOFACIL_EMPRESA")
        Me.txtBANCO_TIPO2.A_Valor = oDATO.Valor("BANCO_TIPO2")
        Me.txtBANCO_NUMERO2.A_Valor = oDATO.Valor("BANCO_NUMERO2")
        Me.txtBANCO_CUENTA2.A_Valor = oDATO.Valor("BANCO_CUENTA2")
        Me.txtPAGOFACIL_EMPRESA2.A_Valor = oDATO.Valor("PAGOFACIL_EMPRESA2")
        Me.txtRECARGO2.A_Valor = oDATO.Valor("RECARGO2")
        Me.txtRECARGO3.A_Valor = oDATO.Valor("RECARGO3")
        Me.txtPAGOFACIL_RECARGO.A_Valor = oDATO.Valor("PAGOFACIL_RECARGO")
        Me.txtCOMISIONABLES_IVA.A_Valor = oDATO.Valor("COMISIONABLES_IVA")

    End Sub

    Private Sub cmdAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAceptar.Click

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread(Nothing)
        
        If Not Validar() Then
            Exit Sub
        End If

        oDATO.Grabar("BANCO_TIPO", Me.txtBANCO_TIPO.A_Valor)
        oDATO.Grabar("BANCO_NUMERO", Me.txtBANCO_NUMERO.A_Valor)
        oDATO.Grabar("BANCO_CUENTA", Me.txtBANCO_CUENTA.A_Valor)
        oDATO.Grabar("PAGOFACIL_EMPRESA", Me.txtPAGOFACIL_EMPRESA.A_Valor)
        oDATO.Grabar("BANCO_TIPO2", Me.txtBANCO_TIPO2.A_Valor)
        oDATO.Grabar("BANCO_NUMERO2", Me.txtBANCO_NUMERO2.A_Valor)
        oDATO.Grabar("BANCO_CUENTA2", Me.txtBANCO_CUENTA2.A_Valor)
        oDATO.Grabar("PAGOFACIL_EMPRESA2", Me.txtPAGOFACIL_EMPRESA2.A_Valor)
        oDATO.Grabar("RECARGO2", Me.txtRECARGO2.A_Valor)
        oDATO.Grabar("RECARGO3", Me.txtRECARGO3.A_Valor)
        oDATO.Grabar("PAGOFACIL_RECARGO", Me.txtPAGOFACIL_RECARGO.A_Valor)
        oDATO.Grabar("COMISIONABLES_IVA", Me.txtCOMISIONABLES_IVA.A_Valor)

        Me.DialogResult = Windows.Forms.DialogResult.OK

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Function Validar() As Boolean

        If Me.txtBANCO_TIPO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el tipo de convenio con el banco", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtBANCO_TIPO.Focus()
            Return False
        End If

        If Me.txtBANCO_NUMERO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el número de convenio con el banco", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtBANCO_NUMERO.Focus()
            Return False
        End If

        If Me.txtBANCO_CUENTA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el número de cuenta con el banco", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtBANCO_CUENTA.Focus()
            Return False
        End If

        If Me.txtRECARGO2.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el recargo cobrado en el 2º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtRECARGO2.Focus()
            Return False
        End If

        If Me.txtRECARGO3.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el recargo cobrado en el 3º vencimiento", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtRECARGO3.Focus()
            Return False
        End If

        If Me.txtPAGOFACIL_EMPRESA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el número de convenio con PAGOFACIL", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPAGOFACIL_EMPRESA.Focus()
            Return False
        End If

        If Me.txtPAGOFACIL_RECARGO.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el recargo cobrado en el 2º vencimiento de PAGOFACIL", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPAGOFACIL_RECARGO.Focus()
            Return False
        End If

        If Me.txtCOMISIONABLES_IVA.A_Valor Is Nothing Then
            MessageBox.Show("Debe ingresar el % de IVA a descontar de los importes comisionables", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCOMISIONABLES_IVA.Focus()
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