<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPRODUCTOS_INGRESOSGet_PIND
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
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtPIND_TOTAL = New ABMControles.TextBoxDouble
        Me.txtPIND_CANTIDAD = New ABMControles.TextBoxDouble
        Me.Label10 = New System.Windows.Forms.Label
        Me.cboPIND_PRD_ID = New ABMControles.ComboBoxBase
        Me.txtPIND_PRECIO = New ABMControles.TextBoxDouble
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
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
        Me.Panel1.Location = New System.Drawing.Point(0, 147)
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
        Me.Panel2.Size = New System.Drawing.Size(521, 147)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(521, 147)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label6)
        Me.pagDatos.Controls.Add(Me.txtPIND_TOTAL)
        Me.pagDatos.Controls.Add(Me.txtPIND_CANTIDAD)
        Me.pagDatos.Controls.Add(Me.Label10)
        Me.pagDatos.Controls.Add(Me.cboPIND_PRD_ID)
        Me.pagDatos.Controls.Add(Me.txtPIND_PRECIO)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(513, 119)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Detalle"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(432, 69)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(33, 15)
        Me.Label6.TabIndex = 30
        Me.Label6.Text = "Total"
        '
        'txtPIND_TOTAL
        '
        Me.txtPIND_TOTAL.A_AutoCompleteTextos = Nothing
        Me.txtPIND_TOTAL.A_AutoCompleteValores = Nothing
        Me.txtPIND_TOTAL.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPIND_TOTAL.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPIND_TOTAL.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPIND_TOTAL.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPIND_TOTAL.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPIND_TOTAL.A_ForeColor = System.Drawing.Color.Black
        Me.txtPIND_TOTAL.A_Formato = "#,##0.00"
        Me.txtPIND_TOTAL.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPIND_TOTAL.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPIND_TOTAL.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPIND_TOTAL.Location = New System.Drawing.Point(435, 87)
        Me.txtPIND_TOTAL.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPIND_TOTAL.MaxLength = 100
        Me.txtPIND_TOTAL.Name = "txtPIND_TOTAL"
        Me.txtPIND_TOTAL.ReadOnly = True
        Me.txtPIND_TOTAL.Size = New System.Drawing.Size(70, 23)
        Me.txtPIND_TOTAL.TabIndex = 4
        Me.txtPIND_TOTAL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPIND_CANTIDAD
        '
        Me.txtPIND_CANTIDAD.A_AutoCompleteTextos = Nothing
        Me.txtPIND_CANTIDAD.A_AutoCompleteValores = Nothing
        Me.txtPIND_CANTIDAD.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPIND_CANTIDAD.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPIND_CANTIDAD.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPIND_CANTIDAD.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPIND_CANTIDAD.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPIND_CANTIDAD.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPIND_CANTIDAD.A_Formato = "#,##0.00"
        Me.txtPIND_CANTIDAD.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPIND_CANTIDAD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPIND_CANTIDAD.ForeColor = System.Drawing.Color.Black
        Me.txtPIND_CANTIDAD.Location = New System.Drawing.Point(91, 87)
        Me.txtPIND_CANTIDAD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPIND_CANTIDAD.MaxLength = 8
        Me.txtPIND_CANTIDAD.Name = "txtPIND_CANTIDAD"
        Me.txtPIND_CANTIDAD.Size = New System.Drawing.Size(72, 23)
        Me.txtPIND_CANTIDAD.TabIndex = 3
        Me.txtPIND_CANTIDAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(88, 69)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(52, 15)
        Me.Label10.TabIndex = 22
        Me.Label10.Text = "Cantidad"
        '
        'cboPIND_PRD_ID
        '
        Me.cboPIND_PRD_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboPIND_PRD_ID.A_CampoMostrar = "PRD_NOMBRE"
        Me.cboPIND_PRD_ID.A_CampoValor = "PRD_ID"
        Me.cboPIND_PRD_ID.A_ComprobarExistencia = True
        Me.cboPIND_PRD_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboPIND_PRD_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboPIND_PRD_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboPIND_PRD_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboPIND_PRD_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboPIND_PRD_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboPIND_PRD_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPIND_PRD_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPIND_PRD_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboPIND_PRD_ID.DisplayMember = "PRD_NOMBRE"
        Me.cboPIND_PRD_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboPIND_PRD_ID.FormattingEnabled = True
        Me.cboPIND_PRD_ID.Location = New System.Drawing.Point(10, 32)
        Me.cboPIND_PRD_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboPIND_PRD_ID.Name = "cboPIND_PRD_ID"
        Me.cboPIND_PRD_ID.Size = New System.Drawing.Size(495, 23)
        Me.cboPIND_PRD_ID.TabIndex = 0
        Me.cboPIND_PRD_ID.ValueMember = "PRD_ID"
        '
        'txtPIND_PRECIO
        '
        Me.txtPIND_PRECIO.A_AutoCompleteTextos = Nothing
        Me.txtPIND_PRECIO.A_AutoCompleteValores = Nothing
        Me.txtPIND_PRECIO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPIND_PRECIO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPIND_PRECIO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPIND_PRECIO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPIND_PRECIO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPIND_PRECIO.A_ForeColor = System.Drawing.Color.Black
        Me.txtPIND_PRECIO.A_Formato = "#,##0.00"
        Me.txtPIND_PRECIO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPIND_PRECIO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPIND_PRECIO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPIND_PRECIO.Location = New System.Drawing.Point(11, 87)
        Me.txtPIND_PRECIO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPIND_PRECIO.MaxLength = 100
        Me.txtPIND_PRECIO.Name = "txtPIND_PRECIO"
        Me.txtPIND_PRECIO.Size = New System.Drawing.Size(70, 23)
        Me.txtPIND_PRECIO.TabIndex = 2
        Me.txtPIND_PRECIO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 69)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 15)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Precio"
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
        'frmPRODUCTOS_INGRESOSGet_PIND
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(521, 193)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPRODUCTOS_INGRESOSGet_PIND"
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
    Friend WithEvents txtPIND_PRECIO As ABMControles.TextBoxDouble
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cboPIND_PRD_ID As ABMControles.ComboBoxBase
    Friend WithEvents txtPIND_CANTIDAD As ABMControles.TextBoxDouble
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtPIND_TOTAL As ABMControles.TextBoxDouble
    Friend WithEvents Label6 As System.Windows.Forms.Label
End Class
