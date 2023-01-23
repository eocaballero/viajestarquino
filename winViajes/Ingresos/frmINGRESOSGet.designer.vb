<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmINGRESOSGet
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
        Me.txtING_CONCEPTO = New ABMControles.TextBoxBase
        Me.txtING_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtING_FECHA = New ABMControles.TextBoxDate
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtING_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.cboING_MPG_ID = New ABMControles.ComboBoxBase
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.cboING_EMPRESA = New ABMControles.ComboBoxBase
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
        Me.Panel1.Location = New System.Drawing.Point(0, 244)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(756, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAceptar.Location = New System.Drawing.Point(538, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(644, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(756, 244)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(756, 244)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label17)
        Me.pagDatos.Controls.Add(Me.cboING_EMPRESA)
        Me.pagDatos.Controls.Add(Me.txtING_CONCEPTO)
        Me.pagDatos.Controls.Add(Me.txtING_OBSERVACIONES)
        Me.pagDatos.Controls.Add(Me.Label16)
        Me.pagDatos.Controls.Add(Me.txtING_FECHA)
        Me.pagDatos.Controls.Add(Me.Label11)
        Me.pagDatos.Controls.Add(Me.txtING_IMPORTE)
        Me.pagDatos.Controls.Add(Me.Label13)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.cboING_MPG_ID)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(748, 218)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Ingreso"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'txtING_CONCEPTO
        '
        Me.txtING_CONCEPTO.A_AutoCompleteTextos = Nothing
        Me.txtING_CONCEPTO.A_AutoCompleteValores = Nothing
        Me.txtING_CONCEPTO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtING_CONCEPTO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtING_CONCEPTO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtING_CONCEPTO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtING_CONCEPTO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtING_CONCEPTO.A_ForeColor = System.Drawing.Color.Black
        Me.txtING_CONCEPTO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtING_CONCEPTO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtING_CONCEPTO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtING_CONCEPTO.Location = New System.Drawing.Point(235, 30)
        Me.txtING_CONCEPTO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtING_CONCEPTO.MaxLength = 250
        Me.txtING_CONCEPTO.Name = "txtING_CONCEPTO"
        Me.txtING_CONCEPTO.Size = New System.Drawing.Size(360, 21)
        Me.txtING_CONCEPTO.TabIndex = 1
        '
        'txtING_OBSERVACIONES
        '
        Me.txtING_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtING_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtING_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtING_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtING_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtING_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtING_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtING_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtING_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtING_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtING_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtING_OBSERVACIONES.Location = New System.Drawing.Point(7, 136)
        Me.txtING_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtING_OBSERVACIONES.MaxLength = 32000
        Me.txtING_OBSERVACIONES.Multiline = True
        Me.txtING_OBSERVACIONES.Name = "txtING_OBSERVACIONES"
        Me.txtING_OBSERVACIONES.Size = New System.Drawing.Size(733, 74)
        Me.txtING_OBSERVACIONES.TabIndex = 4
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(4, 118)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(91, 13)
        Me.Label16.TabIndex = 139
        Me.Label16.Text = "Observaciones"
        '
        'txtING_FECHA
        '
        Me.txtING_FECHA.A_AutoCompleteTextos = Nothing
        Me.txtING_FECHA.A_AutoCompleteValores = Nothing
        Me.txtING_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtING_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtING_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtING_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtING_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtING_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtING_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtING_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtING_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtING_FECHA.Location = New System.Drawing.Point(605, 30)
        Me.txtING_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtING_FECHA.MaxLength = 10
        Me.txtING_FECHA.Name = "txtING_FECHA"
        Me.txtING_FECHA.Size = New System.Drawing.Size(75, 21)
        Me.txtING_FECHA.TabIndex = 2
        Me.txtING_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(602, 12)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(40, 13)
        Me.Label11.TabIndex = 137
        Me.Label11.Text = "Fecha"
        '
        'txtING_IMPORTE
        '
        Me.txtING_IMPORTE.A_AutoCompleteTextos = Nothing
        Me.txtING_IMPORTE.A_AutoCompleteValores = Nothing
        Me.txtING_IMPORTE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtING_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtING_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtING_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtING_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtING_IMPORTE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtING_IMPORTE.A_Formato = "#,##0.00"
        Me.txtING_IMPORTE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtING_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtING_IMPORTE.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtING_IMPORTE.ForeColor = System.Drawing.Color.Black
        Me.txtING_IMPORTE.Location = New System.Drawing.Point(690, 30)
        Me.txtING_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtING_IMPORTE.MaxLength = 8
        Me.txtING_IMPORTE.Name = "txtING_IMPORTE"
        Me.txtING_IMPORTE.Size = New System.Drawing.Size(50, 21)
        Me.txtING_IMPORTE.TabIndex = 3
        Me.txtING_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(687, 14)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(53, 13)
        Me.Label13.TabIndex = 136
        Me.Label13.Text = "Importe"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(4, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(90, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Medio de Pago"
        '
        'cboING_MPG_ID
        '
        Me.cboING_MPG_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboING_MPG_ID.A_CampoMostrar = "MPG_NOMBRE"
        Me.cboING_MPG_ID.A_CampoValor = "MPG_ID"
        Me.cboING_MPG_ID.A_ComprobarExistencia = True
        Me.cboING_MPG_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboING_MPG_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboING_MPG_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboING_MPG_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboING_MPG_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboING_MPG_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboING_MPG_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboING_MPG_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboING_MPG_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboING_MPG_ID.DisplayMember = "MPG_NOMBRE"
        Me.cboING_MPG_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboING_MPG_ID.FormattingEnabled = True
        Me.cboING_MPG_ID.Location = New System.Drawing.Point(7, 30)
        Me.cboING_MPG_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboING_MPG_ID.Name = "cboING_MPG_ID"
        Me.cboING_MPG_ID.Size = New System.Drawing.Size(218, 21)
        Me.cboING_MPG_ID.TabIndex = 0
        Me.cboING_MPG_ID.ValueMember = "MPG_ID"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(232, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Concepto"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(4, 65)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(57, 13)
        Me.Label17.TabIndex = 141
        Me.Label17.Text = "Empresa"
        '
        'cboING_EMPRESA
        '
        Me.cboING_EMPRESA.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboING_EMPRESA.A_CampoMostrar = ""
        Me.cboING_EMPRESA.A_CampoValor = ""
        Me.cboING_EMPRESA.A_ComprobarExistencia = True
        Me.cboING_EMPRESA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboING_EMPRESA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboING_EMPRESA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboING_EMPRESA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboING_EMPRESA.A_ForeColor = System.Drawing.Color.Black
        Me.cboING_EMPRESA.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboING_EMPRESA.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboING_EMPRESA.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboING_EMPRESA.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboING_EMPRESA.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboING_EMPRESA.FormattingEnabled = True
        Me.cboING_EMPRESA.Items.AddRange(New Object() {"(Seleccionar)", "CLAUDIO TARQUINO", "SRL"})
        Me.cboING_EMPRESA.Location = New System.Drawing.Point(7, 83)
        Me.cboING_EMPRESA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboING_EMPRESA.Name = "cboING_EMPRESA"
        Me.cboING_EMPRESA.Size = New System.Drawing.Size(218, 21)
        Me.cboING_EMPRESA.TabIndex = 140
        '
        'frmINGRESOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(756, 290)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmINGRESOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ingreso"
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
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cboING_MPG_ID As ABMControles.ComboBoxBase
    Friend WithEvents txtING_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtING_FECHA As ABMControles.TextBoxDate
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtING_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtING_CONCEPTO As ABMControles.TextBoxBase
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents cboING_EMPRESA As ABMControles.ComboBoxBase
End Class
