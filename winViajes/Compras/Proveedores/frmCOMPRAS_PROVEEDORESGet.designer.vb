<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOMPRAS_PROVEEDORESGet
    Inherits FormGeneralGet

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
        Me.txtPRO_FAX = New ABMControles.TextBoxBase
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtPRO_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtPRO_TELEFONO = New ABMControles.TextBoxBase
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtPRO_MAIL = New ABMControles.TextBoxBase
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtPRO_DOMICILIO = New ABMControles.TextBoxBase
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtPRO_NOMBRE = New ABMControles.TextBoxBase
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
        Me.Panel1.Location = New System.Drawing.Point(0, 425)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(794, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(576, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(682, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(794, 425)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(794, 425)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.txtPRO_FAX)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtPRO_OBSERVACIONES)
        Me.pagDatos.Controls.Add(Me.Label7)
        Me.pagDatos.Controls.Add(Me.txtPRO_TELEFONO)
        Me.pagDatos.Controls.Add(Me.Label6)
        Me.pagDatos.Controls.Add(Me.txtPRO_MAIL)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.txtPRO_DOMICILIO)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtPRO_NOMBRE)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(786, 397)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Proveedor"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'txtPRO_FAX
        '
        Me.txtPRO_FAX.A_BackColor = System.Drawing.Color.White
        Me.txtPRO_FAX.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRO_FAX.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRO_FAX.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRO_FAX.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRO_FAX.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRO_FAX.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPRO_FAX.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRO_FAX.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPRO_FAX.Location = New System.Drawing.Point(204, 142)
        Me.txtPRO_FAX.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRO_FAX.MaxLength = 100
        Me.txtPRO_FAX.Name = "txtPRO_FAX"
        Me.txtPRO_FAX.Size = New System.Drawing.Size(184, 23)
        Me.txtPRO_FAX.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(201, 124)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(29, 15)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "FAX"
        '
        'txtPRO_OBSERVACIONES
        '
        Me.txtPRO_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtPRO_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRO_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRO_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRO_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRO_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRO_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPRO_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRO_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPRO_OBSERVACIONES.Location = New System.Drawing.Point(11, 197)
        Me.txtPRO_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRO_OBSERVACIONES.MaxLength = 32000
        Me.txtPRO_OBSERVACIONES.Multiline = True
        Me.txtPRO_OBSERVACIONES.Name = "txtPRO_OBSERVACIONES"
        Me.txtPRO_OBSERVACIONES.Size = New System.Drawing.Size(764, 190)
        Me.txtPRO_OBSERVACIONES.TabIndex = 5
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 179)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(83, 15)
        Me.Label7.TabIndex = 43
        Me.Label7.Text = "Observaciones"
        '
        'txtPRO_TELEFONO
        '
        Me.txtPRO_TELEFONO.A_BackColor = System.Drawing.Color.White
        Me.txtPRO_TELEFONO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRO_TELEFONO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRO_TELEFONO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRO_TELEFONO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRO_TELEFONO.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRO_TELEFONO.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPRO_TELEFONO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRO_TELEFONO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPRO_TELEFONO.Location = New System.Drawing.Point(11, 142)
        Me.txtPRO_TELEFONO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRO_TELEFONO.MaxLength = 100
        Me.txtPRO_TELEFONO.Name = "txtPRO_TELEFONO"
        Me.txtPRO_TELEFONO.Size = New System.Drawing.Size(183, 23)
        Me.txtPRO_TELEFONO.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(8, 124)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(53, 15)
        Me.Label6.TabIndex = 41
        Me.Label6.Text = "Teléfono"
        '
        'txtPRO_MAIL
        '
        Me.txtPRO_MAIL.A_BackColor = System.Drawing.Color.White
        Me.txtPRO_MAIL.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRO_MAIL.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRO_MAIL.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRO_MAIL.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRO_MAIL.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRO_MAIL.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPRO_MAIL.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRO_MAIL.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPRO_MAIL.Location = New System.Drawing.Point(11, 87)
        Me.txtPRO_MAIL.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRO_MAIL.MaxLength = 100
        Me.txtPRO_MAIL.Name = "txtPRO_MAIL"
        Me.txtPRO_MAIL.Size = New System.Drawing.Size(377, 23)
        Me.txtPRO_MAIL.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 69)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(30, 15)
        Me.Label4.TabIndex = 39
        Me.Label4.Text = "Mail"
        '
        'txtPRO_DOMICILIO
        '
        Me.txtPRO_DOMICILIO.A_BackColor = System.Drawing.Color.White
        Me.txtPRO_DOMICILIO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRO_DOMICILIO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRO_DOMICILIO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRO_DOMICILIO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRO_DOMICILIO.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRO_DOMICILIO.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPRO_DOMICILIO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRO_DOMICILIO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPRO_DOMICILIO.Location = New System.Drawing.Point(398, 32)
        Me.txtPRO_DOMICILIO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRO_DOMICILIO.MaxLength = 255
        Me.txtPRO_DOMICILIO.Multiline = True
        Me.txtPRO_DOMICILIO.Name = "txtPRO_DOMICILIO"
        Me.txtPRO_DOMICILIO.Size = New System.Drawing.Size(377, 133)
        Me.txtPRO_DOMICILIO.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(395, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(56, 15)
        Me.Label1.TabIndex = 33
        Me.Label1.Text = "Domicilio"
        '
        'txtPRO_NOMBRE
        '
        Me.txtPRO_NOMBRE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPRO_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRO_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRO_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRO_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRO_NOMBRE.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRO_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPRO_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRO_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPRO_NOMBRE.Location = New System.Drawing.Point(11, 32)
        Me.txtPRO_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRO_NOMBRE.MaxLength = 100
        Me.txtPRO_NOMBRE.Name = "txtPRO_NOMBRE"
        Me.txtPRO_NOMBRE.Size = New System.Drawing.Size(377, 23)
        Me.txtPRO_NOMBRE.TabIndex = 0
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 14)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(47, 15)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "Nombre"
        '
        'frmCOMPRAS_PROVEEDORESGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(794, 471)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCOMPRAS_PROVEEDORESGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Proveedor"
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
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents txtPRO_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtPRO_TELEFONO As ABMControles.TextBoxBase
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtPRO_MAIL As ABMControles.TextBoxBase
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPRO_DOMICILIO As ABMControles.TextBoxBase
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtPRO_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtPRO_FAX As ABMControles.TextBoxBase
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
