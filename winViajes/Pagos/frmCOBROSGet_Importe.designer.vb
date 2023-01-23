<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOBROSGet_Importe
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
        Me.chkCOBRADA = New ABMControles.CheckBoxBase
        Me.txtCUO_SALDO = New ABMControles.TextBoxDouble
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtCOBD_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label13 = New System.Windows.Forms.Label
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
        Me.Panel1.Location = New System.Drawing.Point(0, 90)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(429, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAceptar.Location = New System.Drawing.Point(211, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(317, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(429, 90)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(429, 90)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.chkCOBRADA)
        Me.pagDatos.Controls.Add(Me.txtCUO_SALDO)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.txtCOBD_IMPORTE)
        Me.pagDatos.Controls.Add(Me.Label13)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(421, 64)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Cobro"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'chkCOBRADA
        '
        Me.chkCOBRADA.A_FocusBackColor = System.Drawing.SystemColors.Control
        Me.chkCOBRADA.A_FocusForeColor = System.Drawing.SystemColors.ControlText
        Me.chkCOBRADA.A_ValorFalso = "N"
        Me.chkCOBRADA.A_ValorVerdadero = "S"
        Me.chkCOBRADA.AutoSize = True
        Me.chkCOBRADA.CheckAlign = System.Drawing.ContentAlignment.TopLeft
        Me.chkCOBRADA.Location = New System.Drawing.Point(178, 34)
        Me.chkCOBRADA.Name = "chkCOBRADA"
        Me.chkCOBRADA.Size = New System.Drawing.Size(239, 17)
        Me.chkCOBRADA.TabIndex = 142
        Me.chkCOBRADA.Text = "Marcar cuota como COBRADA TOTAL"
        Me.chkCOBRADA.UseVisualStyleBackColor = True
        '
        'txtCUO_SALDO
        '
        Me.txtCUO_SALDO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_SALDO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_SALDO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_SALDO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_SALDO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_SALDO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_SALDO.A_Formato = "#,##0.00"
        Me.txtCUO_SALDO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_SALDO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_SALDO.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_SALDO.Location = New System.Drawing.Point(9, 32)
        Me.txtCUO_SALDO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_SALDO.MaxLength = 8
        Me.txtCUO_SALDO.Name = "txtCUO_SALDO"
        Me.txtCUO_SALDO.ReadOnly = True
        Me.txtCUO_SALDO.Size = New System.Drawing.Size(75, 21)
        Me.txtCUO_SALDO.TabIndex = 140
        Me.txtCUO_SALDO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(39, 13)
        Me.Label4.TabIndex = 141
        Me.Label4.Text = "Saldo"
        '
        'txtCOBD_IMPORTE
        '
        Me.txtCOBD_IMPORTE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOBD_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOBD_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOBD_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOBD_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOBD_IMPORTE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOBD_IMPORTE.A_Formato = "#,##0.00"
        Me.txtCOBD_IMPORTE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOBD_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOBD_IMPORTE.ForeColor = System.Drawing.Color.Black
        Me.txtCOBD_IMPORTE.Location = New System.Drawing.Point(94, 32)
        Me.txtCOBD_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOBD_IMPORTE.MaxLength = 8
        Me.txtCOBD_IMPORTE.Name = "txtCOBD_IMPORTE"
        Me.txtCOBD_IMPORTE.Size = New System.Drawing.Size(75, 21)
        Me.txtCOBD_IMPORTE.TabIndex = 135
        Me.txtCOBD_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(91, 14)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(42, 13)
        Me.Label13.TabIndex = 136
        Me.Label13.Text = "Cobro"
        '
        'frmCOBROSGet_Importe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(429, 136)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCOBROSGet_Importe"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cobro"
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
    Friend WithEvents txtCOBD_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_SALDO As ABMControles.TextBoxDouble
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents chkCOBRADA As ABMControles.CheckBoxBase
End Class
