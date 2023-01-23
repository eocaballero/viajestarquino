Imports System.Windows.Forms

Public Class frmPrincipal

#Region "FONDO"

    Private WithEvents m_MdiClient As MdiClient
    Private Sub GetMDI()
        Try
            For Each ctl As Control In Me.Controls
                If TypeOf ctl Is MdiClient Then
                    m_MdiClient = DirectCast(ctl, MdiClient)
                    Exit For
                End If
            Next ctl
        Catch ex As Exception
            'MessageBox.Show(ex.Message, "Form1_Load", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private frmFDO As New frmFondo
    Private Sub DibujarFondo()

        If frmFDO.Top = m_MdiClient.Height - (frmFDO.Height + 70) Then
            If frmFDO.Left = m_MdiClient.Width - (frmFDO.Width + 70) Then
                frmFDO.SendToBack()
                Exit Sub
            End If
        End If

        frmFDO.Top = m_MdiClient.Height - (frmFDO.Height + 35)
        frmFDO.Left = m_MdiClient.Width - (frmFDO.Width + 35)
        frmFDO.MdiParent = Me
        frmFDO.Show()
        frmFDO.SendToBack()

    End Sub

    Private Sub m_MdiClient_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles m_MdiClient.Paint
        DibujarFondo()
    End Sub

    Private Sub m_MdiClient_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles m_MdiClient.Resize
        DibujarFondo()
    End Sub


#End Region

#Region "LOGIN"

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        'Obtiene el area MDI y establece el color de fondo
        GetMDI()
        Me.m_MdiClient.BackColor = Color.White

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        Me.Text += " - Versión " & Application.ProductVersion

    End Sub

    Private bIniciar As Boolean = True
    Private Sub frmPrincipal_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        If MessageBox.Show("Desea salir de la aplicación?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
            e.Cancel = True
            Exit Sub
        End If

        End

    End Sub

    Private Sub frmPrincipal_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If bIniciar Then
            bIniciar = False
            Me.mnuPrincipal.Visible = ArmarMenu(Me.mnuPrincipal.Items)
            Me.mnuSecundario.Visible = ArmarMenu(Me.mnuSecundario.Items)
        End If
        
    End Sub

#End Region

#Region "SEGURIDAD"

    Private Sub mnuSeguridad_Grupos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem4.Click
        frmSEGURIDAD_GRUPOS.Cargar(Me)
    End Sub

    Private Sub mnuSeguridad_Usuarios_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem3.Click
        frmSEGURIDAD_USUARIOS.Cargar(Me)
    End Sub

    Private Sub mnuSeguridad_Cambiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem5.Click
        Dim frmAux As New frmSEGURIDAD_CAMBIARCLAVE
        frmAux.ShowDialog()
    End Sub

#End Region

    Private Sub ClientesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClientesToolStripMenuItem.Click
        frmCOLEGIOS.Cargar(Me)
    End Sub

    Private Sub FacturasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FacturasToolStripMenuItem.Click
        frmCONTRATOS.Cargar(Me)
    End Sub

    Private Sub CuotasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CuotasToolStripMenuItem.Click
        frmCUOTAS.Cargar(Me)
    End Sub

    Private Sub CobrosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CobrosToolStripMenuItem.Click
        frmCOBROS.Cargar(Me)
    End Sub

    Private Sub AlumnosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AlumnosToolStripMenuItem.Click
        frmALUMNOS.Cargar(Me)
    End Sub

    Private Sub ConfiguracionesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConfiguracionesToolStripMenuItem.Click
        frmCONFIGURACIONESGet.Mostrar()
    End Sub

    Private Sub CobrosVariosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CobrosVariosToolStripMenuItem.Click
        frmCOBROSGet_Cupones.Mostrar()
    End Sub

    Private Sub InformeAFIPToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InformeAFIPToolStripMenuItem.Click

        Dim frmAux As New frmAFIP
        If frmAux.ShowDialog = Windows.Forms.DialogResult.OK Then
            Reportes.rptCobrosAFIP(frmAux.txtDesde.A_Valor, frmAux.txtHasta.A_Valor, frmAux.cboEMPRESA.A_Valor)
        End If

    End Sub

    Private Sub mnuSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSalir.Click
        Me.Close()
    End Sub

    Private Sub IngresosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IngresosToolStripMenuItem.Click
        frmINGRESOS.Cargar(Me)
    End Sub

    Private Sub MediosDePagoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MediosDePagoToolStripMenuItem.Click
        frmMEDIOS_PAGOS.Cargar(Me)
    End Sub

    Private Sub VendedoresToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem18.Click
        frmVENDEDORES.Cargar(Me)
    End Sub

    Private Sub ProveedoresToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProveedoresToolStripMenuItem.Click
        frmCOMPRAS_PROVEEDORES.Cargar(Me)
    End Sub

    Private Sub ComprasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComprasToolStripMenuItem.Click
        frmCOMPRAS.Cargar(Me)
    End Sub

    Private Sub PagosToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PagosToolStripMenuItem1.Click
        frmCOMPRAS_PAGOS.Cargar(Me)
    End Sub

    Private Sub ProductosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProductosToolStripMenuItem.Click
        frmPRODUCTOS.Cargar(Me)
    End Sub

    Private Sub IngresosToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IngresosToolStripMenuItem1.Click
        frmPRODUCTOS_INGRESOS.Cargar(Me)
    End Sub

    Private Sub VouchersToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VouchersToolStripMenuItem1.Click
        frmVOUCHERS.Cargar(Me)
    End Sub

    Private Sub IngresosToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IngresosToolStripMenuItem2.Click
        frmVOUCHERS_INGRESOS.Cargar(Me)
    End Sub

    Private Sub EgresosEmisionesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EgresosEmisionesToolStripMenuItem.Click
        frmVOUCHERS_EGRESOS.Cargar(Me)
    End Sub

    Private Sub EgresosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EgresosToolStripMenuItem.Click
        frmPRODUCTOS_EGRESOS.Cargar(Me)
    End Sub

    Private Sub ToolStripMenuItem20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem20.Click
        frmVENDEDORES_COMISIONES.Cargar(Me)
    End Sub

    Private Sub ToolStripMenuItem19_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem19.Click
        frmVENDEDORES_PAGOS.Cargar(Me)
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        frmCONTRATOS_TIPOS.Cargar(Me)
    End Sub

    Private Sub ToolStripMenuItem7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem7.Click
        frmCOMISIONABLES.Cargar(Me)
    End Sub

    Private Sub RevisarCuotasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RevisarCuotasToolStripMenuItem.Click
        frmCUOTASRevisar.Cargar(Me)
    End Sub

End Class
