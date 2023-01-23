<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCadenaConexion
    Inherits ABMControles.FormBase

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
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.txtPuerto = New ABMControles.TextBoxBase
        Me.txtBase = New ABMControles.TextBoxBase
        Me.txtServidor = New ABMControles.TextBoxBase
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtUsuario = New ABMControles.TextBoxBase
        Me.txtClave = New ABMControles.TextBoxBase
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(37, 122)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(86, 27)
        Me.cmdAceptar.TabIndex = 5
        Me.cmdAceptar.Text = "Aceptar"
        Me.cmdAceptar.UseVisualStyleBackColor = True
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Image = Global.winViajes.My.Resources.Resources.Cancelar16
        Me.cmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdCancelar.Location = New System.Drawing.Point(128, 122)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(86, 27)
        Me.cmdCancelar.TabIndex = 6
        Me.cmdCancelar.Text = "Cancelar"
        Me.cmdCancelar.UseVisualStyleBackColor = True
        '
        'txtPuerto
        '
        Me.txtPuerto.A_BackColor = System.Drawing.SystemColors.Window
        Me.txtPuerto.A_DisabledBackColor = System.Drawing.SystemColors.Window
        Me.txtPuerto.A_DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.txtPuerto.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPuerto.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPuerto.A_ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtPuerto.BackColor = System.Drawing.SystemColors.Window
        Me.txtPuerto.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPuerto.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtPuerto.Location = New System.Drawing.Point(56, 30)
        Me.txtPuerto.MaxLength = 50
        Me.txtPuerto.Name = "txtPuerto"
        Me.txtPuerto.Size = New System.Drawing.Size(185, 20)
        Me.txtPuerto.TabIndex = 1
        '
        'txtBase
        '
        Me.txtBase.A_BackColor = System.Drawing.SystemColors.Window
        Me.txtBase.A_DisabledBackColor = System.Drawing.SystemColors.Window
        Me.txtBase.A_DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.txtBase.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtBase.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtBase.A_ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtBase.BackColor = System.Drawing.SystemColors.Window
        Me.txtBase.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBase.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtBase.Location = New System.Drawing.Point(56, 53)
        Me.txtBase.MaxLength = 50
        Me.txtBase.Name = "txtBase"
        Me.txtBase.Size = New System.Drawing.Size(185, 20)
        Me.txtBase.TabIndex = 2
        '
        'txtServidor
        '
        Me.txtServidor.A_BackColor = System.Drawing.SystemColors.Window
        Me.txtServidor.A_DisabledBackColor = System.Drawing.SystemColors.Window
        Me.txtServidor.A_DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.txtServidor.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtServidor.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtServidor.A_ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtServidor.BackColor = System.Drawing.SystemColors.Window
        Me.txtServidor.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtServidor.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtServidor.Location = New System.Drawing.Point(56, 8)
        Me.txtServidor.MaxLength = 50
        Me.txtServidor.Name = "txtServidor"
        Me.txtServidor.Size = New System.Drawing.Size(185, 20)
        Me.txtServidor.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(18, 33)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 13)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Puerto"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(31, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Base"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(11, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Servidor"
        '
        'txtUsuario
        '
        Me.txtUsuario.A_BackColor = System.Drawing.SystemColors.Window
        Me.txtUsuario.A_DisabledBackColor = System.Drawing.SystemColors.Window
        Me.txtUsuario.A_DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.txtUsuario.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtUsuario.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtUsuario.A_ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtUsuario.BackColor = System.Drawing.SystemColors.Window
        Me.txtUsuario.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtUsuario.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtUsuario.Location = New System.Drawing.Point(56, 75)
        Me.txtUsuario.MaxLength = 50
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(185, 20)
        Me.txtUsuario.TabIndex = 3
        '
        'txtClave
        '
        Me.txtClave.A_BackColor = System.Drawing.SystemColors.Window
        Me.txtClave.A_DisabledBackColor = System.Drawing.SystemColors.Window
        Me.txtClave.A_DisabledForeColor = System.Drawing.SystemColors.WindowText
        Me.txtClave.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtClave.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtClave.A_ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtClave.BackColor = System.Drawing.SystemColors.Window
        Me.txtClave.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtClave.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtClave.Location = New System.Drawing.Point(56, 98)
        Me.txtClave.MaxLength = 50
        Me.txtClave.Name = "txtClave"
        Me.txtClave.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtClave.Size = New System.Drawing.Size(185, 20)
        Me.txtClave.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(14, 78)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(43, 13)
        Me.Label4.TabIndex = 15
        Me.Label4.Text = "Usuario"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(21, 101)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(34, 13)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "Clave"
        '
        'frmCadenaConexion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(250, 152)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtClave)
        Me.Controls.Add(Me.txtUsuario)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.cmdCancelar)
        Me.Controls.Add(Me.txtPuerto)
        Me.Controls.Add(Me.txtBase)
        Me.Controls.Add(Me.txtServidor)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "frmCadenaConexion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Conexion"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents txtPuerto As ABMControles.TextBoxBase
    Friend WithEvents txtBase As ABMControles.TextBoxBase
    Friend WithEvents txtServidor As ABMControles.TextBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtUsuario As ABMControles.TextBoxBase
    Friend WithEvents txtClave As ABMControles.TextBoxBase
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
