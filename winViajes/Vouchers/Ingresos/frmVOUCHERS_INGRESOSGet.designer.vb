<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVOUCHERS_INGRESOSGet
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
        Me.cboVING_PRO_ID = New ABMControles.ComboBoxBase
        Me.txtVING_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtVING_FECHA = New ABMControles.TextBoxDate
        Me.txtVING_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtVING_CANTIDAD = New ABMControles.TextBoxLong
        Me.cboVING_VOU_ID = New ABMControles.ComboBoxBase
        Me.Label4 = New System.Windows.Forms.Label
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
        Me.Panel1.Size = New System.Drawing.Size(830, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(612, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(718, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(830, 240)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(830, 240)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.cboVING_VOU_ID)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtVING_CANTIDAD)
        Me.pagDatos.Controls.Add(Me.cboVING_PRO_ID)
        Me.pagDatos.Controls.Add(Me.txtVING_OBSERVACIONES)
        Me.pagDatos.Controls.Add(Me.Label7)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtVING_FECHA)
        Me.pagDatos.Controls.Add(Me.txtVING_IMPORTE)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(822, 212)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Compra"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'cboVING_PRO_ID
        '
        Me.cboVING_PRO_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboVING_PRO_ID.A_CampoMostrar = "PRO_NOMBRE"
        Me.cboVING_PRO_ID.A_CampoValor = "PRO_ID"
        Me.cboVING_PRO_ID.A_ComprobarExistencia = True
        Me.cboVING_PRO_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboVING_PRO_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboVING_PRO_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboVING_PRO_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboVING_PRO_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboVING_PRO_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboVING_PRO_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboVING_PRO_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboVING_PRO_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboVING_PRO_ID.DisplayMember = "PRO_NOMBRE"
        Me.cboVING_PRO_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboVING_PRO_ID.FormattingEnabled = True
        Me.cboVING_PRO_ID.Location = New System.Drawing.Point(96, 32)
        Me.cboVING_PRO_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboVING_PRO_ID.Name = "cboVING_PRO_ID"
        Me.cboVING_PRO_ID.Size = New System.Drawing.Size(261, 23)
        Me.cboVING_PRO_ID.TabIndex = 1
        Me.cboVING_PRO_ID.ValueMember = "PRO_ID"
        '
        'txtVING_OBSERVACIONES
        '
        Me.txtVING_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtVING_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtVING_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtVING_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVING_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVING_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVING_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVING_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtVING_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtVING_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVING_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtVING_OBSERVACIONES.Location = New System.Drawing.Point(11, 87)
        Me.txtVING_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVING_OBSERVACIONES.MaxLength = 32000
        Me.txtVING_OBSERVACIONES.Multiline = True
        Me.txtVING_OBSERVACIONES.Name = "txtVING_OBSERVACIONES"
        Me.txtVING_OBSERVACIONES.Size = New System.Drawing.Size(803, 117)
        Me.txtVING_OBSERVACIONES.TabIndex = 5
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
        Me.Label2.Location = New System.Drawing.Point(8, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(37, 15)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Fecha"
        '
        'txtVING_FECHA
        '
        Me.txtVING_FECHA.A_AutoCompleteTextos = Nothing
        Me.txtVING_FECHA.A_AutoCompleteValores = Nothing
        Me.txtVING_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtVING_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVING_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVING_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVING_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVING_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtVING_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtVING_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVING_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtVING_FECHA.Location = New System.Drawing.Point(11, 32)
        Me.txtVING_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVING_FECHA.MaxLength = 10
        Me.txtVING_FECHA.Name = "txtVING_FECHA"
        Me.txtVING_FECHA.Size = New System.Drawing.Size(75, 23)
        Me.txtVING_FECHA.TabIndex = 0
        Me.txtVING_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtVING_IMPORTE
        '
        Me.txtVING_IMPORTE.A_AutoCompleteTextos = Nothing
        Me.txtVING_IMPORTE.A_AutoCompleteValores = Nothing
        Me.txtVING_IMPORTE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtVING_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVING_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVING_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVING_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVING_IMPORTE.A_ForeColor = System.Drawing.Color.Black
        Me.txtVING_IMPORTE.A_Formato = "#,##0.00"
        Me.txtVING_IMPORTE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtVING_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVING_IMPORTE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtVING_IMPORTE.Location = New System.Drawing.Point(739, 32)
        Me.txtVING_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVING_IMPORTE.MaxLength = 100
        Me.txtVING_IMPORTE.Name = "txtVING_IMPORTE"
        Me.txtVING_IMPORTE.Size = New System.Drawing.Size(75, 23)
        Me.txtVING_IMPORTE.TabIndex = 4
        Me.txtVING_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(736, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 15)
        Me.Label3.TabIndex = 35
        Me.Label3.Text = "Importe"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(93, 14)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 15)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "Proveedor"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(651, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 15)
        Me.Label1.TabIndex = 111
        Me.Label1.Text = "Cantidad"
        '
        'txtVING_CANTIDAD
        '
        Me.txtVING_CANTIDAD.A_AutoCompleteTextos = Nothing
        Me.txtVING_CANTIDAD.A_AutoCompleteValores = Nothing
        Me.txtVING_CANTIDAD.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtVING_CANTIDAD.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVING_CANTIDAD.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVING_CANTIDAD.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVING_CANTIDAD.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVING_CANTIDAD.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtVING_CANTIDAD.A_Formato = "#,##0"
        Me.txtVING_CANTIDAD.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtVING_CANTIDAD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVING_CANTIDAD.ForeColor = System.Drawing.Color.Black
        Me.txtVING_CANTIDAD.Location = New System.Drawing.Point(654, 32)
        Me.txtVING_CANTIDAD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVING_CANTIDAD.MaxLength = 4
        Me.txtVING_CANTIDAD.Name = "txtVING_CANTIDAD"
        Me.txtVING_CANTIDAD.Size = New System.Drawing.Size(75, 23)
        Me.txtVING_CANTIDAD.TabIndex = 3
        Me.txtVING_CANTIDAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cboVING_VOU_ID
        '
        Me.cboVING_VOU_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboVING_VOU_ID.A_CampoMostrar = "VOU_NOMBRE"
        Me.cboVING_VOU_ID.A_CampoValor = "VOU_ID"
        Me.cboVING_VOU_ID.A_ComprobarExistencia = True
        Me.cboVING_VOU_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboVING_VOU_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboVING_VOU_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboVING_VOU_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboVING_VOU_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboVING_VOU_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboVING_VOU_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboVING_VOU_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboVING_VOU_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboVING_VOU_ID.DisplayMember = "VOU_NOMBRE"
        Me.cboVING_VOU_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboVING_VOU_ID.FormattingEnabled = True
        Me.cboVING_VOU_ID.Location = New System.Drawing.Point(367, 32)
        Me.cboVING_VOU_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboVING_VOU_ID.Name = "cboVING_VOU_ID"
        Me.cboVING_VOU_ID.Size = New System.Drawing.Size(277, 23)
        Me.cboVING_VOU_ID.TabIndex = 2
        Me.cboVING_VOU_ID.ValueMember = "VOU_ID"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(364, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 15)
        Me.Label4.TabIndex = 113
        Me.Label4.Text = "Servicio"
        '
        'frmVOUCHERS_INGRESOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(830, 286)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmVOUCHERS_INGRESOSGet"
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
    Friend WithEvents txtVING_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtVING_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtVING_FECHA As ABMControles.TextBoxDate
    Friend WithEvents cboVING_PRO_ID As ABMControles.ComboBoxBase
    Friend WithEvents cboVING_VOU_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtVING_CANTIDAD As ABMControles.TextBoxLong
End Class
