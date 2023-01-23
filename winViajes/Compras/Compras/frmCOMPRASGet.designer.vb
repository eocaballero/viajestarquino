<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOMPRASGet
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
        Me.txtCOM_COMPROBANTE = New ABMControles.TextBoxBase
        Me.Label4 = New System.Windows.Forms.Label
        Me.cboCOM_PRO_ID = New ABMControles.ComboBoxBase
        Me.txtCOM_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCOM_FECHA = New ABMControles.TextBoxDate
        Me.txtCOM_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label3 = New System.Windows.Forms.Label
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
        Me.Panel1.Location = New System.Drawing.Point(0, 240)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(730, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(512, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(618, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(730, 240)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(730, 240)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.txtCOM_COMPROBANTE)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.cboCOM_PRO_ID)
        Me.pagDatos.Controls.Add(Me.txtCOM_OBSERVACIONES)
        Me.pagDatos.Controls.Add(Me.Label7)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtCOM_FECHA)
        Me.pagDatos.Controls.Add(Me.txtCOM_IMPORTE)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(722, 212)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Compra"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'txtCOM_COMPROBANTE
        '
        Me.txtCOM_COMPROBANTE.A_BackColor = System.Drawing.Color.White
        Me.txtCOM_COMPROBANTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOM_COMPROBANTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOM_COMPROBANTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOM_COMPROBANTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOM_COMPROBANTE.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOM_COMPROBANTE.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCOM_COMPROBANTE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCOM_COMPROBANTE.Location = New System.Drawing.Point(439, 32)
        Me.txtCOM_COMPROBANTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOM_COMPROBANTE.MaxLength = 10
        Me.txtCOM_COMPROBANTE.Name = "txtCOM_COMPROBANTE"
        Me.txtCOM_COMPROBANTE.Size = New System.Drawing.Size(104, 23)
        Me.txtCOM_COMPROBANTE.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(436, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(90, 15)
        Me.Label4.TabIndex = 48
        Me.Label4.Text = "Nº Comprobante"
        '
        'cboCOM_PRO_ID
        '
        Me.cboCOM_PRO_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCOM_PRO_ID.A_CampoMostrar = "PRO_NOMBRE"
        Me.cboCOM_PRO_ID.A_CampoValor = "PRO_ID"
        Me.cboCOM_PRO_ID.A_ComprobarExistencia = True
        Me.cboCOM_PRO_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCOM_PRO_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCOM_PRO_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCOM_PRO_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCOM_PRO_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboCOM_PRO_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCOM_PRO_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCOM_PRO_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCOM_PRO_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCOM_PRO_ID.DisplayMember = "PRO_NOMBRE"
        Me.cboCOM_PRO_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCOM_PRO_ID.FormattingEnabled = True
        Me.cboCOM_PRO_ID.Location = New System.Drawing.Point(11, 32)
        Me.cboCOM_PRO_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCOM_PRO_ID.Name = "cboCOM_PRO_ID"
        Me.cboCOM_PRO_ID.Size = New System.Drawing.Size(418, 23)
        Me.cboCOM_PRO_ID.TabIndex = 0
        Me.cboCOM_PRO_ID.ValueMember = "PRO_ID"
        '
        'txtCOM_OBSERVACIONES
        '
        Me.txtCOM_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtCOM_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOM_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOM_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOM_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOM_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOM_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCOM_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOM_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCOM_OBSERVACIONES.Location = New System.Drawing.Point(11, 87)
        Me.txtCOM_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOM_OBSERVACIONES.MaxLength = 32000
        Me.txtCOM_OBSERVACIONES.Multiline = True
        Me.txtCOM_OBSERVACIONES.Name = "txtCOM_OBSERVACIONES"
        Me.txtCOM_OBSERVACIONES.Size = New System.Drawing.Size(702, 117)
        Me.txtCOM_OBSERVACIONES.TabIndex = 4
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 69)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(83, 15)
        Me.Label7.TabIndex = 43
        Me.Label7.Text = "Observaciones"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(550, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(37, 15)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Fecha"
        '
        'txtCOM_FECHA
        '
        Me.txtCOM_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOM_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOM_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOM_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOM_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOM_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOM_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOM_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOM_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtCOM_FECHA.Location = New System.Drawing.Point(553, 32)
        Me.txtCOM_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOM_FECHA.MaxLength = 10
        Me.txtCOM_FECHA.Name = "txtCOM_FECHA"
        Me.txtCOM_FECHA.Size = New System.Drawing.Size(75, 23)
        Me.txtCOM_FECHA.TabIndex = 2
        Me.txtCOM_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCOM_IMPORTE
        '
        Me.txtCOM_IMPORTE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOM_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOM_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOM_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOM_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOM_IMPORTE.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOM_IMPORTE.A_Formato = "#,##0.00"
        Me.txtCOM_IMPORTE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOM_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOM_IMPORTE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOM_IMPORTE.Location = New System.Drawing.Point(638, 32)
        Me.txtCOM_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOM_IMPORTE.MaxLength = 100
        Me.txtCOM_IMPORTE.Name = "txtCOM_IMPORTE"
        Me.txtCOM_IMPORTE.Size = New System.Drawing.Size(75, 23)
        Me.txtCOM_IMPORTE.TabIndex = 3
        Me.txtCOM_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(635, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 15)
        Me.Label3.TabIndex = 35
        Me.Label3.Text = "Imp. Total"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 14)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 15)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "Proveedor"
        '
        'frmCOMPRASGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(730, 286)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCOMPRASGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Compra"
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
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtCOM_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtCOM_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCOM_FECHA As ABMControles.TextBoxDate
    Friend WithEvents cboCOM_PRO_ID As ABMControles.ComboBoxBase
    Friend WithEvents txtCOM_COMPROBANTE As ABMControles.TextBoxBase
    Friend WithEvents Label4 As System.Windows.Forms.Label
End Class
