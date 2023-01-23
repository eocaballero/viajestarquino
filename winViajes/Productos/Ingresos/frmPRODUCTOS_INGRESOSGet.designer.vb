<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPRODUCTOS_INGRESOSGet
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.Label4 = New System.Windows.Forms.Label
        Me.grpPago = New System.Windows.Forms.GroupBox
        Me.txtPIN_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtPIN_FECHA = New ABMControles.TextBoxDate
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.cmdPIND_Agregar = New System.Windows.Forms.Button
        Me.cmdPIND_Eliminar = New System.Windows.Forms.Button
        Me.cmdPIND_Editar = New System.Windows.Forms.Button
        Me.dgDetalle = New System.Windows.Forms.DataGridView
        Me.cART_NOMBRE = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cPIND_PRECIO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cPIND_CANTIDAD = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cPIND_TOTAL = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        Me.grpPago.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 649)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(756, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        Me.Panel2.Size = New System.Drawing.Size(756, 649)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(756, 649)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.grpPago)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.GroupBox1)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(748, 621)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Ingreso de Productos"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 423)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 15)
        Me.Label4.TabIndex = 48
        Me.Label4.Text = "Datos del Ingreso"
        '
        'grpPago
        '
        Me.grpPago.Controls.Add(Me.txtPIN_OBSERVACIONES)
        Me.grpPago.Controls.Add(Me.Label9)
        Me.grpPago.Controls.Add(Me.txtPIN_FECHA)
        Me.grpPago.Controls.Add(Me.Label2)
        Me.grpPago.Location = New System.Drawing.Point(11, 433)
        Me.grpPago.Margin = New System.Windows.Forms.Padding(3, 0, 3, 14)
        Me.grpPago.Name = "grpPago"
        Me.grpPago.Padding = New System.Windows.Forms.Padding(7, 0, 7, 3)
        Me.grpPago.Size = New System.Drawing.Size(728, 179)
        Me.grpPago.TabIndex = 47
        Me.grpPago.TabStop = False
        '
        'txtPIN_OBSERVACIONES
        '
        Me.txtPIN_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtPIN_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtPIN_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtPIN_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPIN_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPIN_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPIN_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPIN_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtPIN_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPIN_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPIN_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPIN_OBSERVACIONES.Location = New System.Drawing.Point(7, 89)
        Me.txtPIN_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPIN_OBSERVACIONES.MaxLength = 32000
        Me.txtPIN_OBSERVACIONES.Multiline = True
        Me.txtPIN_OBSERVACIONES.Name = "txtPIN_OBSERVACIONES"
        Me.txtPIN_OBSERVACIONES.Size = New System.Drawing.Size(714, 79)
        Me.txtPIN_OBSERVACIONES.TabIndex = 2
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(4, 71)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(83, 15)
        Me.Label9.TabIndex = 45
        Me.Label9.Text = "Observaciones"
        '
        'txtPIN_FECHA
        '
        Me.txtPIN_FECHA.A_AutoCompleteTextos = Nothing
        Me.txtPIN_FECHA.A_AutoCompleteValores = Nothing
        Me.txtPIN_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPIN_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPIN_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPIN_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPIN_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPIN_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPIN_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPIN_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPIN_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtPIN_FECHA.Location = New System.Drawing.Point(7, 34)
        Me.txtPIN_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPIN_FECHA.MaxLength = 10
        Me.txtPIN_FECHA.Name = "txtPIN_FECHA"
        Me.txtPIN_FECHA.Size = New System.Drawing.Size(75, 23)
        Me.txtPIN_FECHA.TabIndex = 0
        Me.txtPIN_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(4, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(37, 15)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Fecha"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(104, 15)
        Me.Label1.TabIndex = 46
        Me.Label1.Text = "Detalle del Ingreso"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdPIND_Agregar)
        Me.GroupBox1.Controls.Add(Me.cmdPIND_Eliminar)
        Me.GroupBox1.Controls.Add(Me.cmdPIND_Editar)
        Me.GroupBox1.Controls.Add(Me.dgDetalle)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 24)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 0, 3, 14)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 0, 7, 3)
        Me.GroupBox1.Size = New System.Drawing.Size(728, 385)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        '
        'cmdPIND_Agregar
        '
        Me.cmdPIND_Agregar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdPIND_Agregar.Image = Global.winViajes.My.Resources.Resources.Agregar16_2
        Me.cmdPIND_Agregar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdPIND_Agregar.Location = New System.Drawing.Point(629, 350)
        Me.cmdPIND_Agregar.Name = "cmdPIND_Agregar"
        Me.cmdPIND_Agregar.Size = New System.Drawing.Size(27, 29)
        Me.cmdPIND_Agregar.TabIndex = 8
        Me.cmdPIND_Agregar.UseVisualStyleBackColor = True
        '
        'cmdPIND_Eliminar
        '
        Me.cmdPIND_Eliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdPIND_Eliminar.Image = Global.winViajes.My.Resources.Resources.Eliminar16_2
        Me.cmdPIND_Eliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdPIND_Eliminar.Location = New System.Drawing.Point(694, 350)
        Me.cmdPIND_Eliminar.Name = "cmdPIND_Eliminar"
        Me.cmdPIND_Eliminar.Size = New System.Drawing.Size(27, 29)
        Me.cmdPIND_Eliminar.TabIndex = 7
        Me.cmdPIND_Eliminar.UseVisualStyleBackColor = True
        '
        'cmdPIND_Editar
        '
        Me.cmdPIND_Editar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdPIND_Editar.Image = Global.winViajes.My.Resources.Resources.Editar16_2
        Me.cmdPIND_Editar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdPIND_Editar.Location = New System.Drawing.Point(661, 350)
        Me.cmdPIND_Editar.Name = "cmdPIND_Editar"
        Me.cmdPIND_Editar.Size = New System.Drawing.Size(27, 29)
        Me.cmdPIND_Editar.TabIndex = 6
        Me.cmdPIND_Editar.UseVisualStyleBackColor = True
        '
        'dgDetalle
        '
        Me.dgDetalle.AllowUserToAddRows = False
        Me.dgDetalle.AllowUserToDeleteRows = False
        Me.dgDetalle.AllowUserToResizeRows = False
        Me.dgDetalle.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgDetalle.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cART_NOMBRE, Me.cPIND_PRECIO, Me.cPIND_CANTIDAD, Me.cPIND_TOTAL})
        Me.dgDetalle.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgDetalle.Location = New System.Drawing.Point(7, 16)
        Me.dgDetalle.Margin = New System.Windows.Forms.Padding(0)
        Me.dgDetalle.MultiSelect = False
        Me.dgDetalle.Name = "dgDetalle"
        Me.dgDetalle.ReadOnly = True
        Me.dgDetalle.RowHeadersVisible = False
        Me.dgDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDetalle.Size = New System.Drawing.Size(714, 331)
        Me.dgDetalle.TabIndex = 0
        '
        'cART_NOMBRE
        '
        Me.cART_NOMBRE.DataPropertyName = "PRD_NOMBRE"
        Me.cART_NOMBRE.HeaderText = "NOMBRE"
        Me.cART_NOMBRE.Name = "cART_NOMBRE"
        Me.cART_NOMBRE.ReadOnly = True
        Me.cART_NOMBRE.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cART_NOMBRE.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.cART_NOMBRE.Width = 460
        '
        'cPIND_PRECIO
        '
        Me.cPIND_PRECIO.DataPropertyName = "PIND_PRECIO"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N2"
        DataGridViewCellStyle1.NullValue = "- - -"
        Me.cPIND_PRECIO.DefaultCellStyle = DataGridViewCellStyle1
        Me.cPIND_PRECIO.HeaderText = "P.U."
        Me.cPIND_PRECIO.Name = "cPIND_PRECIO"
        Me.cPIND_PRECIO.ReadOnly = True
        Me.cPIND_PRECIO.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cPIND_PRECIO.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.cPIND_PRECIO.Width = 75
        '
        'cPIND_CANTIDAD
        '
        Me.cPIND_CANTIDAD.DataPropertyName = "PIND_CANTIDAD"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "- - -"
        Me.cPIND_CANTIDAD.DefaultCellStyle = DataGridViewCellStyle2
        Me.cPIND_CANTIDAD.HeaderText = "CANT."
        Me.cPIND_CANTIDAD.Name = "cPIND_CANTIDAD"
        Me.cPIND_CANTIDAD.ReadOnly = True
        Me.cPIND_CANTIDAD.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cPIND_CANTIDAD.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.cPIND_CANTIDAD.Width = 75
        '
        'cPIND_TOTAL
        '
        Me.cPIND_TOTAL.DataPropertyName = "PIND_TOTAL"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = "- - -"
        Me.cPIND_TOTAL.DefaultCellStyle = DataGridViewCellStyle3
        Me.cPIND_TOTAL.HeaderText = "TOTAL"
        Me.cPIND_TOTAL.Name = "cPIND_TOTAL"
        Me.cPIND_TOTAL.ReadOnly = True
        Me.cPIND_TOTAL.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cPIND_TOTAL.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.cPIND_TOTAL.Width = 75
        '
        'frmPRODUCTOS_INGRESOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(756, 695)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPRODUCTOS_INGRESOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ingreso de Productos"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        Me.grpPago.ResumeLayout(False)
        Me.grpPago.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtPIN_FECHA As ABMControles.TextBoxDate
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgDetalle As System.Windows.Forms.DataGridView
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents grpPago As System.Windows.Forms.GroupBox
    Friend WithEvents txtPIN_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents cmdPIND_Editar As System.Windows.Forms.Button
    Friend WithEvents cmdPIND_Agregar As System.Windows.Forms.Button
    Friend WithEvents cmdPIND_Eliminar As System.Windows.Forms.Button
    Friend WithEvents cART_NOMBRE As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cPIND_PRECIO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cPIND_CANTIDAD As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cPIND_TOTAL As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
