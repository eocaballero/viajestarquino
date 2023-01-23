<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPRODUCTOSGet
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
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtPRD_STOCK_MINIMO = New ABMControles.TextBoxLong
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtPRD_STOCK = New ABMControles.TextBoxLong
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtPRD_NOMBRE = New ABMControles.TextBoxBase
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
        Me.Panel1.Location = New System.Drawing.Point(0, 91)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(634, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAceptar.Location = New System.Drawing.Point(416, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(522, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(634, 91)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(634, 91)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.txtPRD_STOCK_MINIMO)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.txtPRD_STOCK)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtPRD_NOMBRE)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(626, 65)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Producto"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label4.Location = New System.Drawing.Point(499, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(62, 13)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "Stock Mín"
        '
        'txtPRD_STOCK_MINIMO
        '
        Me.txtPRD_STOCK_MINIMO.A_AutoCompleteTextos = Nothing
        Me.txtPRD_STOCK_MINIMO.A_AutoCompleteValores = Nothing
        Me.txtPRD_STOCK_MINIMO.A_BackColor = System.Drawing.Color.White
        Me.txtPRD_STOCK_MINIMO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRD_STOCK_MINIMO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRD_STOCK_MINIMO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRD_STOCK_MINIMO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRD_STOCK_MINIMO.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRD_STOCK_MINIMO.A_Formato = "#,##0"
        Me.txtPRD_STOCK_MINIMO.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPRD_STOCK_MINIMO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRD_STOCK_MINIMO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPRD_STOCK_MINIMO.Location = New System.Drawing.Point(502, 30)
        Me.txtPRD_STOCK_MINIMO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRD_STOCK_MINIMO.MaxLength = 100
        Me.txtPRD_STOCK_MINIMO.Name = "txtPRD_STOCK_MINIMO"
        Me.txtPRD_STOCK_MINIMO.Size = New System.Drawing.Size(50, 21)
        Me.txtPRD_STOCK_MINIMO.TabIndex = 2
        Me.txtPRD_STOCK_MINIMO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(559, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(39, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Stock"
        '
        'txtPRD_STOCK
        '
        Me.txtPRD_STOCK.A_AutoCompleteTextos = Nothing
        Me.txtPRD_STOCK.A_AutoCompleteValores = Nothing
        Me.txtPRD_STOCK.A_BackColor = System.Drawing.Color.White
        Me.txtPRD_STOCK.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRD_STOCK.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRD_STOCK.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRD_STOCK.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRD_STOCK.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRD_STOCK.A_Formato = "#,##0"
        Me.txtPRD_STOCK.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPRD_STOCK.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRD_STOCK.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPRD_STOCK.Location = New System.Drawing.Point(562, 30)
        Me.txtPRD_STOCK.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRD_STOCK.MaxLength = 100
        Me.txtPRD_STOCK.Name = "txtPRD_STOCK"
        Me.txtPRD_STOCK.Size = New System.Drawing.Size(50, 21)
        Me.txtPRD_STOCK.TabIndex = 3
        Me.txtPRD_STOCK.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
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
        'txtPRD_NOMBRE
        '
        Me.txtPRD_NOMBRE.A_AutoCompleteTextos = Nothing
        Me.txtPRD_NOMBRE.A_AutoCompleteValores = Nothing
        Me.txtPRD_NOMBRE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPRD_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRD_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRD_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRD_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRD_NOMBRE.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRD_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPRD_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRD_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPRD_NOMBRE.Location = New System.Drawing.Point(7, 30)
        Me.txtPRD_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRD_NOMBRE.MaxLength = 100
        Me.txtPRD_NOMBRE.Name = "txtPRD_NOMBRE"
        Me.txtPRD_NOMBRE.Size = New System.Drawing.Size(485, 21)
        Me.txtPRD_NOMBRE.TabIndex = 0
        '
        'frmPRODUCTOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(634, 137)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPRODUCTOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Producto"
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
    Friend WithEvents txtPRD_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtPRD_STOCK As ABMControles.TextBoxLong
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPRD_STOCK_MINIMO As ABMControles.TextBoxLong
End Class
