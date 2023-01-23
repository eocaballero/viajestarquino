<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAFIP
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
        Me.V = New System.Windows.Forms.TabPage
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtHasta = New ABMControles.TextBoxDate
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtDesde = New ABMControles.TextBoxDate
        Me.Label17 = New System.Windows.Forms.Label
        Me.cboEMPRESA = New ABMControles.ComboBoxBase
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.V.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 91)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(419, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(201, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(307, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(419, 91)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.V)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(419, 91)
        Me.TabControl1.TabIndex = 0
        '
        'V
        '
        Me.V.Controls.Add(Me.Label17)
        Me.V.Controls.Add(Me.cboEMPRESA)
        Me.V.Controls.Add(Me.Label1)
        Me.V.Controls.Add(Me.txtHasta)
        Me.V.Controls.Add(Me.Label3)
        Me.V.Controls.Add(Me.txtDesde)
        Me.V.Location = New System.Drawing.Point(4, 24)
        Me.V.Name = "V"
        Me.V.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.V.Size = New System.Drawing.Size(411, 63)
        Me.V.TabIndex = 0
        Me.V.Text = "Informe AFIP"
        Me.V.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(93, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(36, 15)
        Me.Label1.TabIndex = 121
        Me.Label1.Text = "Hasta"
        '
        'txtHasta
        '
        Me.txtHasta.A_AutoCompleteTextos = Nothing
        Me.txtHasta.A_AutoCompleteValores = Nothing
        Me.txtHasta.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtHasta.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtHasta.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtHasta.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtHasta.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtHasta.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtHasta.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtHasta.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtHasta.ForeColor = System.Drawing.Color.Black
        Me.txtHasta.Location = New System.Drawing.Point(96, 32)
        Me.txtHasta.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtHasta.MaxLength = 10
        Me.txtHasta.Name = "txtHasta"
        Me.txtHasta.Size = New System.Drawing.Size(75, 23)
        Me.txtHasta.TabIndex = 120
        Me.txtHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 15)
        Me.Label3.TabIndex = 119
        Me.Label3.Text = "Desde"
        '
        'txtDesde
        '
        Me.txtDesde.A_AutoCompleteTextos = Nothing
        Me.txtDesde.A_AutoCompleteValores = Nothing
        Me.txtDesde.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtDesde.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtDesde.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtDesde.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtDesde.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtDesde.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtDesde.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtDesde.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtDesde.ForeColor = System.Drawing.Color.Black
        Me.txtDesde.Location = New System.Drawing.Point(11, 32)
        Me.txtDesde.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtDesde.MaxLength = 10
        Me.txtDesde.Name = "txtDesde"
        Me.txtDesde.Size = New System.Drawing.Size(75, 23)
        Me.txtDesde.TabIndex = 118
        Me.txtDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(178, 14)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(50, 15)
        Me.Label17.TabIndex = 139
        Me.Label17.Text = "Empresa"
        '
        'cboEMPRESA
        '
        Me.cboEMPRESA.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboEMPRESA.A_CampoMostrar = ""
        Me.cboEMPRESA.A_CampoValor = ""
        Me.cboEMPRESA.A_ComprobarExistencia = True
        Me.cboEMPRESA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboEMPRESA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboEMPRESA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboEMPRESA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboEMPRESA.A_ForeColor = System.Drawing.Color.Black
        Me.cboEMPRESA.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboEMPRESA.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboEMPRESA.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboEMPRESA.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboEMPRESA.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboEMPRESA.FormattingEnabled = True
        Me.cboEMPRESA.Items.AddRange(New Object() {"(Seleccionar)", "CLAUDIO TARQUINO", "SRL"})
        Me.cboEMPRESA.Location = New System.Drawing.Point(181, 32)
        Me.cboEMPRESA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboEMPRESA.Name = "cboEMPRESA"
        Me.cboEMPRESA.Size = New System.Drawing.Size(224, 23)
        Me.cboEMPRESA.TabIndex = 138
        '
        'frmAFIP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(419, 137)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAFIP"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Informe AFIP"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.V.ResumeLayout(False)
        Me.V.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents V As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtHasta As ABMControles.TextBoxDate
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtDesde As ABMControles.TextBoxDate
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents cboEMPRESA As ABMControles.ComboBoxBase
End Class
