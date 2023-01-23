<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOLEGIOSGet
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
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtCOL_TELEFONO = New ABMControles.TextBoxBase
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtCOL_POBLACION = New ABMControles.TextBoxBase
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtCOL_MAIL = New ABMControles.TextBoxBase
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCOL_NOMBRE = New ABMControles.TextBoxBase
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtCOL_CODIGO = New ABMControles.TextBoxBase
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtCOL_CODIGO_LOCALIDAD = New ABMControles.TextBoxBase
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
        Me.Panel1.Location = New System.Drawing.Point(0, 188)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(515, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAceptar.Location = New System.Drawing.Point(297, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(403, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(515, 188)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(515, 188)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.txtCOL_CODIGO_LOCALIDAD)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtCOL_CODIGO)
        Me.pagDatos.Controls.Add(Me.Label7)
        Me.pagDatos.Controls.Add(Me.txtCOL_TELEFONO)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Controls.Add(Me.txtCOL_POBLACION)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.txtCOL_MAIL)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtCOL_NOMBRE)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(507, 162)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Colegio"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label7.Location = New System.Drawing.Point(344, 65)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 13)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Teléfono"
        '
        'txtCOL_TELEFONO
        '
        Me.txtCOL_TELEFONO.A_BackColor = System.Drawing.Color.White
        Me.txtCOL_TELEFONO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOL_TELEFONO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOL_TELEFONO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOL_TELEFONO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOL_TELEFONO.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOL_TELEFONO.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCOL_TELEFONO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOL_TELEFONO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCOL_TELEFONO.Location = New System.Drawing.Point(347, 81)
        Me.txtCOL_TELEFONO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOL_TELEFONO.MaxLength = 20
        Me.txtCOL_TELEFONO.Name = "txtCOL_TELEFONO"
        Me.txtCOL_TELEFONO.Size = New System.Drawing.Size(152, 21)
        Me.txtCOL_TELEFONO.TabIndex = 3
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label5.Location = New System.Drawing.Point(4, 116)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(61, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Población"
        '
        'txtCOL_POBLACION
        '
        Me.txtCOL_POBLACION.A_BackColor = System.Drawing.Color.White
        Me.txtCOL_POBLACION.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOL_POBLACION.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOL_POBLACION.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOL_POBLACION.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOL_POBLACION.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOL_POBLACION.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCOL_POBLACION.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOL_POBLACION.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCOL_POBLACION.Location = New System.Drawing.Point(7, 132)
        Me.txtCOL_POBLACION.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOL_POBLACION.MaxLength = 100
        Me.txtCOL_POBLACION.Name = "txtCOL_POBLACION"
        Me.txtCOL_POBLACION.Size = New System.Drawing.Size(429, 21)
        Me.txtCOL_POBLACION.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(4, 65)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(29, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Mail"
        '
        'txtCOL_MAIL
        '
        Me.txtCOL_MAIL.A_BackColor = System.Drawing.Color.White
        Me.txtCOL_MAIL.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOL_MAIL.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOL_MAIL.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOL_MAIL.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOL_MAIL.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOL_MAIL.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCOL_MAIL.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOL_MAIL.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCOL_MAIL.Location = New System.Drawing.Point(7, 81)
        Me.txtCOL_MAIL.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOL_MAIL.MaxLength = 100
        Me.txtCOL_MAIL.Name = "txtCOL_MAIL"
        Me.txtCOL_MAIL.Size = New System.Drawing.Size(330, 21)
        Me.txtCOL_MAIL.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(4, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Nombre"
        '
        'txtCOL_NOMBRE
        '
        Me.txtCOL_NOMBRE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOL_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOL_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOL_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOL_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOL_NOMBRE.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOL_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOL_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOL_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOL_NOMBRE.Location = New System.Drawing.Point(7, 30)
        Me.txtCOL_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOL_NOMBRE.MaxLength = 100
        Me.txtCOL_NOMBRE.Name = "txtCOL_NOMBRE"
        Me.txtCOL_NOMBRE.Size = New System.Drawing.Size(429, 21)
        Me.txtCOL_NOMBRE.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(443, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Código"
        '
        'txtCOL_CODIGO
        '
        Me.txtCOL_CODIGO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOL_CODIGO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOL_CODIGO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOL_CODIGO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOL_CODIGO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOL_CODIGO.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOL_CODIGO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOL_CODIGO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOL_CODIGO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOL_CODIGO.Location = New System.Drawing.Point(446, 30)
        Me.txtCOL_CODIGO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOL_CODIGO.MaxLength = 4
        Me.txtCOL_CODIGO.Name = "txtCOL_CODIGO"
        Me.txtCOL_CODIGO.Size = New System.Drawing.Size(53, 21)
        Me.txtCOL_CODIGO.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label4.Location = New System.Drawing.Point(443, 116)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 13)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "Cód. Pob."
        '
        'txtCOL_CODIGO_LOCALIDAD
        '
        Me.txtCOL_CODIGO_LOCALIDAD.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOL_CODIGO_LOCALIDAD.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOL_CODIGO_LOCALIDAD.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOL_CODIGO_LOCALIDAD.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOL_CODIGO_LOCALIDAD.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOL_CODIGO_LOCALIDAD.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOL_CODIGO_LOCALIDAD.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOL_CODIGO_LOCALIDAD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOL_CODIGO_LOCALIDAD.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOL_CODIGO_LOCALIDAD.Location = New System.Drawing.Point(446, 132)
        Me.txtCOL_CODIGO_LOCALIDAD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOL_CODIGO_LOCALIDAD.MaxLength = 4
        Me.txtCOL_CODIGO_LOCALIDAD.Name = "txtCOL_CODIGO_LOCALIDAD"
        Me.txtCOL_CODIGO_LOCALIDAD.Size = New System.Drawing.Size(53, 21)
        Me.txtCOL_CODIGO_LOCALIDAD.TabIndex = 5
        '
        'frmCOLEGIOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(515, 234)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCOLEGIOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Colegio"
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
    Friend WithEvents txtCOL_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtCOL_MAIL As ABMControles.TextBoxBase
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtCOL_POBLACION As ABMControles.TextBoxBase
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtCOL_TELEFONO As ABMControles.TextBoxBase
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtCOL_CODIGO_LOCALIDAD As ABMControles.TextBoxBase
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCOL_CODIGO As ABMControles.TextBoxBase
End Class
