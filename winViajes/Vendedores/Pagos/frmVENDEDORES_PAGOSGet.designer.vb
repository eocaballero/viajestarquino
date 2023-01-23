<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVENDEDORES_PAGOSGet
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
        Me.txtPAGV_ANO = New ABMControles.TextBoxLong
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtPAGV_FECHA = New ABMControles.TextBoxDate
        Me.Label11 = New System.Windows.Forms.Label
        Me.cboPAGV_VEN_ID = New ABMControles.ComboBoxBase
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtPAGV_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtPAGV_OBSERVACIONES = New ABMControles.TextBoxBase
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
        Me.Panel1.Location = New System.Drawing.Point(0, 251)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(601, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAceptar.Location = New System.Drawing.Point(383, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(489, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(601, 251)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(601, 251)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.txtPAGV_ANO)
        Me.pagDatos.Controls.Add(Me.Label15)
        Me.pagDatos.Controls.Add(Me.txtPAGV_FECHA)
        Me.pagDatos.Controls.Add(Me.Label11)
        Me.pagDatos.Controls.Add(Me.cboPAGV_VEN_ID)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.Label10)
        Me.pagDatos.Controls.Add(Me.txtPAGV_IMPORTE)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtPAGV_OBSERVACIONES)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(593, 225)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Pago de Comisiones a Vendedor"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'txtPAGV_ANO
        '
        Me.txtPAGV_ANO.A_AutoCompleteTextos = Nothing
        Me.txtPAGV_ANO.A_AutoCompleteValores = Nothing
        Me.txtPAGV_ANO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPAGV_ANO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAGV_ANO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAGV_ANO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAGV_ANO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAGV_ANO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPAGV_ANO.A_Formato = "#,##0"
        Me.txtPAGV_ANO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPAGV_ANO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAGV_ANO.ForeColor = System.Drawing.Color.Black
        Me.txtPAGV_ANO.Location = New System.Drawing.Point(11, 194)
        Me.txtPAGV_ANO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAGV_ANO.MaxLength = 4
        Me.txtPAGV_ANO.Name = "txtPAGV_ANO"
        Me.txtPAGV_ANO.Size = New System.Drawing.Size(50, 21)
        Me.txtPAGV_ANO.TabIndex = 4
        Me.txtPAGV_ANO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(8, 178)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(255, 13)
        Me.Label15.TabIndex = 141
        Me.Label15.Text = "Pago de comisiones correspondiente al año"
        '
        'txtPAGV_FECHA
        '
        Me.txtPAGV_FECHA.A_AutoCompleteTextos = Nothing
        Me.txtPAGV_FECHA.A_AutoCompleteValores = Nothing
        Me.txtPAGV_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPAGV_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAGV_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAGV_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAGV_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAGV_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPAGV_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPAGV_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAGV_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtPAGV_FECHA.Location = New System.Drawing.Point(10, 32)
        Me.txtPAGV_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAGV_FECHA.MaxLength = 10
        Me.txtPAGV_FECHA.Name = "txtPAGV_FECHA"
        Me.txtPAGV_FECHA.Size = New System.Drawing.Size(75, 21)
        Me.txtPAGV_FECHA.TabIndex = 0
        Me.txtPAGV_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(7, 14)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(40, 13)
        Me.Label11.TabIndex = 139
        Me.Label11.Text = "Fecha"
        '
        'cboPAGV_VEN_ID
        '
        Me.cboPAGV_VEN_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboPAGV_VEN_ID.A_CampoMostrar = "VEN_NOMBRE"
        Me.cboPAGV_VEN_ID.A_CampoValor = "VEN_ID"
        Me.cboPAGV_VEN_ID.A_ComprobarExistencia = True
        Me.cboPAGV_VEN_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboPAGV_VEN_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboPAGV_VEN_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboPAGV_VEN_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboPAGV_VEN_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboPAGV_VEN_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboPAGV_VEN_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPAGV_VEN_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPAGV_VEN_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboPAGV_VEN_ID.DisplayMember = "VEN_NOMBRE"
        Me.cboPAGV_VEN_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboPAGV_VEN_ID.FormattingEnabled = True
        Me.cboPAGV_VEN_ID.Location = New System.Drawing.Point(95, 32)
        Me.cboPAGV_VEN_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboPAGV_VEN_ID.Name = "cboPAGV_VEN_ID"
        Me.cboPAGV_VEN_ID.Size = New System.Drawing.Size(405, 21)
        Me.cboPAGV_VEN_ID.TabIndex = 1
        Me.cboPAGV_VEN_ID.ValueMember = "VEN_ID"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(92, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 127
        Me.Label1.Text = "Vendedor"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(507, 14)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(53, 13)
        Me.Label10.TabIndex = 125
        Me.Label10.Text = "Importe"
        '
        'txtPAGV_IMPORTE
        '
        Me.txtPAGV_IMPORTE.A_AutoCompleteTextos = Nothing
        Me.txtPAGV_IMPORTE.A_AutoCompleteValores = Nothing
        Me.txtPAGV_IMPORTE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPAGV_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAGV_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAGV_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAGV_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAGV_IMPORTE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPAGV_IMPORTE.A_Formato = "#,##0.00"
        Me.txtPAGV_IMPORTE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPAGV_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAGV_IMPORTE.ForeColor = System.Drawing.Color.Black
        Me.txtPAGV_IMPORTE.Location = New System.Drawing.Point(510, 32)
        Me.txtPAGV_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAGV_IMPORTE.MaxLength = 8
        Me.txtPAGV_IMPORTE.Name = "txtPAGV_IMPORTE"
        Me.txtPAGV_IMPORTE.Size = New System.Drawing.Size(75, 21)
        Me.txtPAGV_IMPORTE.TabIndex = 2
        Me.txtPAGV_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(7, 67)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(91, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Observaciones"
        '
        'txtPAGV_OBSERVACIONES
        '
        Me.txtPAGV_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtPAGV_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtPAGV_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtPAGV_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAGV_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAGV_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAGV_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAGV_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtPAGV_OBSERVACIONES.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPAGV_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPAGV_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAGV_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPAGV_OBSERVACIONES.Location = New System.Drawing.Point(11, 85)
        Me.txtPAGV_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAGV_OBSERVACIONES.MaxLength = 0
        Me.txtPAGV_OBSERVACIONES.Multiline = True
        Me.txtPAGV_OBSERVACIONES.Name = "txtPAGV_OBSERVACIONES"
        Me.txtPAGV_OBSERVACIONES.Size = New System.Drawing.Size(574, 79)
        Me.txtPAGV_OBSERVACIONES.TabIndex = 3
        '
        'frmVENDEDORES_PAGOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(601, 297)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmVENDEDORES_PAGOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pago de Comisiones a Vendedor"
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
    Friend WithEvents txtPAGV_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtPAGV_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cboPAGV_VEN_ID As ABMControles.ComboBoxBase
    Friend WithEvents txtPAGV_FECHA As ABMControles.TextBoxDate
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtPAGV_ANO As ABMControles.TextBoxLong
    Friend WithEvents Label15 As System.Windows.Forms.Label
End Class
