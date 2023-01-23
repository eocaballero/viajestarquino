<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPRODUCTOS_EGRESOSGet_PEGD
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
        Me.cboPEGD_CON_ID = New ABMControles.ComboBoxBase
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtPEGD_CANTIDAD = New ABMControles.TextBoxDouble
        Me.Label10 = New System.Windows.Forms.Label
        Me.cboPEGD_PRD_ID = New ABMControles.ComboBoxBase
        Me.Label1 = New System.Windows.Forms.Label
        Me.cboPEGD_COL_ID = New ABMControles.ComboBoxBase
        Me.Label6 = New System.Windows.Forms.Label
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
        Me.Panel1.Location = New System.Drawing.Point(0, 205)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(521, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(303, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(409, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(521, 205)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(521, 205)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.cboPEGD_COL_ID)
        Me.pagDatos.Controls.Add(Me.Label6)
        Me.pagDatos.Controls.Add(Me.cboPEGD_CON_ID)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtPEGD_CANTIDAD)
        Me.pagDatos.Controls.Add(Me.Label10)
        Me.pagDatos.Controls.Add(Me.cboPEGD_PRD_ID)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(513, 177)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Detalle"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'cboPEGD_CON_ID
        '
        Me.cboPEGD_CON_ID.A_BackColor = System.Drawing.Color.White
        Me.cboPEGD_CON_ID.A_CampoMostrar = "CON_NOMBRE"
        Me.cboPEGD_CON_ID.A_CampoValor = "CON_ID"
        Me.cboPEGD_CON_ID.A_ComprobarExistencia = True
        Me.cboPEGD_CON_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboPEGD_CON_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboPEGD_CON_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboPEGD_CON_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboPEGD_CON_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboPEGD_CON_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboPEGD_CON_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPEGD_CON_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPEGD_CON_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.cboPEGD_CON_ID.DisplayMember = "CON_NOMBRE"
        Me.cboPEGD_CON_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.cboPEGD_CON_ID.FormattingEnabled = True
        Me.cboPEGD_CON_ID.Location = New System.Drawing.Point(10, 142)
        Me.cboPEGD_CON_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboPEGD_CON_ID.Name = "cboPEGD_CON_ID"
        Me.cboPEGD_CON_ID.Size = New System.Drawing.Size(495, 23)
        Me.cboPEGD_CON_ID.TabIndex = 24
        Me.cboPEGD_CON_ID.ValueMember = "CON_ID"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 124)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 15)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "Contrato"
        '
        'txtPEGD_CANTIDAD
        '
        Me.txtPEGD_CANTIDAD.A_AutoCompleteTextos = Nothing
        Me.txtPEGD_CANTIDAD.A_AutoCompleteValores = Nothing
        Me.txtPEGD_CANTIDAD.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPEGD_CANTIDAD.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPEGD_CANTIDAD.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPEGD_CANTIDAD.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPEGD_CANTIDAD.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPEGD_CANTIDAD.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPEGD_CANTIDAD.A_Formato = "#,##0.00"
        Me.txtPEGD_CANTIDAD.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPEGD_CANTIDAD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPEGD_CANTIDAD.ForeColor = System.Drawing.Color.Black
        Me.txtPEGD_CANTIDAD.Location = New System.Drawing.Point(433, 32)
        Me.txtPEGD_CANTIDAD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPEGD_CANTIDAD.MaxLength = 8
        Me.txtPEGD_CANTIDAD.Name = "txtPEGD_CANTIDAD"
        Me.txtPEGD_CANTIDAD.Size = New System.Drawing.Size(72, 23)
        Me.txtPEGD_CANTIDAD.TabIndex = 3
        Me.txtPEGD_CANTIDAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(430, 14)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(52, 15)
        Me.Label10.TabIndex = 22
        Me.Label10.Text = "Cantidad"
        '
        'cboPEGD_PRD_ID
        '
        Me.cboPEGD_PRD_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboPEGD_PRD_ID.A_CampoMostrar = "PRD_NOMBRE"
        Me.cboPEGD_PRD_ID.A_CampoValor = "PRD_ID"
        Me.cboPEGD_PRD_ID.A_ComprobarExistencia = True
        Me.cboPEGD_PRD_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboPEGD_PRD_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboPEGD_PRD_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboPEGD_PRD_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboPEGD_PRD_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboPEGD_PRD_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboPEGD_PRD_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPEGD_PRD_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPEGD_PRD_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboPEGD_PRD_ID.DisplayMember = "PRD_NOMBRE"
        Me.cboPEGD_PRD_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboPEGD_PRD_ID.FormattingEnabled = True
        Me.cboPEGD_PRD_ID.Location = New System.Drawing.Point(10, 32)
        Me.cboPEGD_PRD_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboPEGD_PRD_ID.Name = "cboPEGD_PRD_ID"
        Me.cboPEGD_PRD_ID.Size = New System.Drawing.Size(413, 23)
        Me.cboPEGD_PRD_ID.TabIndex = 0
        Me.cboPEGD_PRD_ID.ValueMember = "PRD_ID"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Producto"
        '
        'cboPEGD_COL_ID
        '
        Me.cboPEGD_COL_ID.A_BackColor = System.Drawing.Color.White
        Me.cboPEGD_COL_ID.A_CampoMostrar = "COL_NOMBRE"
        Me.cboPEGD_COL_ID.A_CampoValor = "COL_ID"
        Me.cboPEGD_COL_ID.A_ComprobarExistencia = True
        Me.cboPEGD_COL_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboPEGD_COL_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboPEGD_COL_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboPEGD_COL_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboPEGD_COL_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboPEGD_COL_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboPEGD_COL_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPEGD_COL_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPEGD_COL_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.cboPEGD_COL_ID.DisplayMember = "COL_NOMBRE"
        Me.cboPEGD_COL_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.cboPEGD_COL_ID.FormattingEnabled = True
        Me.cboPEGD_COL_ID.Location = New System.Drawing.Point(11, 87)
        Me.cboPEGD_COL_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboPEGD_COL_ID.Name = "cboPEGD_COL_ID"
        Me.cboPEGD_COL_ID.Size = New System.Drawing.Size(494, 23)
        Me.cboPEGD_COL_ID.TabIndex = 117
        Me.cboPEGD_COL_ID.ValueMember = "COL_ID"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(8, 69)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(45, 15)
        Me.Label6.TabIndex = 118
        Me.Label6.Text = "Colegio"
        '
        'frmPRODUCTOS_EGRESOSGet_PEGD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(521, 251)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPRODUCTOS_EGRESOSGet_PEGD"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Detalle"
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
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents cboPEGD_PRD_ID As ABMControles.ComboBoxBase
    Friend WithEvents txtPEGD_CANTIDAD As ABMControles.TextBoxDouble
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents cboPEGD_CON_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cboPEGD_COL_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label6 As System.Windows.Forms.Label
End Class
