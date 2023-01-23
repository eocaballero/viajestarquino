<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVOUCHERSGet
    Inherits FormGeneral

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtVOU_STOCK = New ABMControles.TextBoxLong
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtVOU_SERVICIO = New ABMControles.TextBoxBase
        Me.cboVOU_PRO_ID = New ABMControles.ComboBoxBase
        Me.Label5 = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 91)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(760, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAceptar.Location = New System.Drawing.Point(542, 9)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(100, 29)
        Me.cmdAceptar.TabIndex = 0
        Me.cmdAceptar.Text = "Aceptar"
        Me.cmdAceptar.UseVisualStyleBackColor = True
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCancelar.Image = Global.winViajes.My.Resources.Resources.Cancelar16
        Me.cmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdCancelar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdCancelar.Location = New System.Drawing.Point(648, 9)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(100, 29)
        Me.cmdCancelar.TabIndex = 1
        Me.cmdCancelar.Text = "Cancelar"
        Me.cmdCancelar.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.TabControl1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(760, 91)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(760, 91)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.cboVOU_PRO_ID)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.txtVOU_STOCK)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtVOU_SERVICIO)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(752, 65)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Voucher"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(691, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(39, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Stock"
        '
        'txtVOU_STOCK
        '
        Me.txtVOU_STOCK.A_AutoCompleteTextos = Nothing
        Me.txtVOU_STOCK.A_AutoCompleteValores = Nothing
        Me.txtVOU_STOCK.A_BackColor = System.Drawing.Color.White
        Me.txtVOU_STOCK.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVOU_STOCK.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVOU_STOCK.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVOU_STOCK.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVOU_STOCK.A_ForeColor = System.Drawing.Color.Black
        Me.txtVOU_STOCK.A_Formato = "#,##0"
        Me.txtVOU_STOCK.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtVOU_STOCK.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVOU_STOCK.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtVOU_STOCK.Location = New System.Drawing.Point(694, 30)
        Me.txtVOU_STOCK.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVOU_STOCK.MaxLength = 100
        Me.txtVOU_STOCK.Name = "txtVOU_STOCK"
        Me.txtVOU_STOCK.Size = New System.Drawing.Size(50, 21)
        Me.txtVOU_STOCK.TabIndex = 2
        Me.txtVOU_STOCK.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(4, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Servicio"
        '
        'txtVOU_SERVICIO
        '
        Me.txtVOU_SERVICIO.A_AutoCompleteTextos = Nothing
        Me.txtVOU_SERVICIO.A_AutoCompleteValores = Nothing
        Me.txtVOU_SERVICIO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtVOU_SERVICIO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVOU_SERVICIO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVOU_SERVICIO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVOU_SERVICIO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVOU_SERVICIO.A_ForeColor = System.Drawing.Color.Black
        Me.txtVOU_SERVICIO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtVOU_SERVICIO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVOU_SERVICIO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtVOU_SERVICIO.Location = New System.Drawing.Point(7, 30)
        Me.txtVOU_SERVICIO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVOU_SERVICIO.MaxLength = 100
        Me.txtVOU_SERVICIO.Name = "txtVOU_SERVICIO"
        Me.txtVOU_SERVICIO.Size = New System.Drawing.Size(327, 21)
        Me.txtVOU_SERVICIO.TabIndex = 0
        '
        'cboVOU_PRO_ID
        '
        Me.cboVOU_PRO_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboVOU_PRO_ID.A_CampoMostrar = "PRO_NOMBRE"
        Me.cboVOU_PRO_ID.A_CampoValor = "PRO_ID"
        Me.cboVOU_PRO_ID.A_ComprobarExistencia = True
        Me.cboVOU_PRO_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboVOU_PRO_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboVOU_PRO_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboVOU_PRO_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboVOU_PRO_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboVOU_PRO_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboVOU_PRO_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboVOU_PRO_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboVOU_PRO_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboVOU_PRO_ID.DisplayMember = "PRO_NOMBRE"
        Me.cboVOU_PRO_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboVOU_PRO_ID.FormattingEnabled = True
        Me.cboVOU_PRO_ID.Location = New System.Drawing.Point(344, 30)
        Me.cboVOU_PRO_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboVOU_PRO_ID.Name = "cboVOU_PRO_ID"
        Me.cboVOU_PRO_ID.Size = New System.Drawing.Size(340, 21)
        Me.cboVOU_PRO_ID.TabIndex = 1
        Me.cboVOU_PRO_ID.ValueMember = "PRO_ID"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(341, 12)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(66, 13)
        Me.Label5.TabIndex = 33
        Me.Label5.Text = "Proveedor"
        '
        'frmVOUCHERSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 137)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmVOUCHERSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Voucher"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtVOU_SERVICIO As ABMControles.TextBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtVOU_STOCK As ABMControles.TextBoxLong
    Friend WithEvents cboVOU_PRO_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
