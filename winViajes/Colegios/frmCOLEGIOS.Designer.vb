<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOLEGIOS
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
        Me.components = New System.ComponentModel.Container
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.tmrFiltros = New System.Windows.Forms.Timer(Me.components)
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel
        Me.cmdAgregar = New System.Windows.Forms.Button
        Me.cmdModificar = New System.Windows.Forms.Button
        Me.cmdEliminar = New System.Windows.Forms.Button
        Me.cmdSalir = New System.Windows.Forms.Button
        Me.dgDatos = New System.Windows.Forms.DataGridView
        Me.cCOL_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cCOL_NOMBRE = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtFiltroPoblacion = New ABMControles.TextBoxBase
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtFiltroNombre = New ABMControles.TextBoxBase
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.dgDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'tmrFiltros
        '
        Me.tmrFiltros.Interval = 500
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.TableLayoutPanel1.ColumnCount = 7
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 73.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.cmdAgregar, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.cmdModificar, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.cmdEliminar, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.cmdSalir, 6, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle)
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(979, 62)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'cmdAgregar
        '
        Me.cmdAgregar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAgregar.Image = Global.winViajes.My.Resources.Resources.Agregar32
        Me.cmdAgregar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdAgregar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAgregar.Location = New System.Drawing.Point(3, 3)
        Me.cmdAgregar.Name = "cmdAgregar"
        Me.cmdAgregar.Size = New System.Drawing.Size(66, 56)
        Me.cmdAgregar.TabIndex = 0
        Me.cmdAgregar.Text = "Agregar"
        Me.cmdAgregar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdAgregar.UseVisualStyleBackColor = True
        '
        'cmdModificar
        '
        Me.cmdModificar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdModificar.Image = Global.winViajes.My.Resources.Resources.Editar32
        Me.cmdModificar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdModificar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdModificar.Location = New System.Drawing.Point(75, 3)
        Me.cmdModificar.Name = "cmdModificar"
        Me.cmdModificar.Size = New System.Drawing.Size(66, 56)
        Me.cmdModificar.TabIndex = 1
        Me.cmdModificar.Text = "Editar"
        Me.cmdModificar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdModificar.UseVisualStyleBackColor = True
        '
        'cmdEliminar
        '
        Me.cmdEliminar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdEliminar.Image = Global.winViajes.My.Resources.Resources.Eliminar32
        Me.cmdEliminar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdEliminar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdEliminar.Location = New System.Drawing.Point(147, 3)
        Me.cmdEliminar.Name = "cmdEliminar"
        Me.cmdEliminar.Size = New System.Drawing.Size(66, 56)
        Me.cmdEliminar.TabIndex = 2
        Me.cmdEliminar.Text = "Eliminar"
        Me.cmdEliminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdEliminar.UseVisualStyleBackColor = True
        '
        'cmdSalir
        '
        Me.cmdSalir.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdSalir.Image = Global.winViajes.My.Resources.Resources.Salir32
        Me.cmdSalir.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdSalir.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdSalir.Location = New System.Drawing.Point(909, 3)
        Me.cmdSalir.Name = "cmdSalir"
        Me.cmdSalir.Size = New System.Drawing.Size(67, 56)
        Me.cmdSalir.TabIndex = 3
        Me.cmdSalir.Text = "Salir"
        Me.cmdSalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdSalir.UseVisualStyleBackColor = True
        '
        'dgDatos
        '
        Me.dgDatos.AllowUserToAddRows = False
        Me.dgDatos.AllowUserToDeleteRows = False
        Me.dgDatos.AllowUserToResizeRows = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgDatos.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgDatos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cCOL_ID, Me.cCOL_NOMBRE, Me.Column5, Me.Column1, Me.Column2})
        Me.dgDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgDatos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgDatos.Location = New System.Drawing.Point(3, 65)
        Me.dgDatos.Margin = New System.Windows.Forms.Padding(0)
        Me.dgDatos.MultiSelect = False
        Me.dgDatos.Name = "dgDatos"
        Me.dgDatos.ReadOnly = True
        Me.dgDatos.RowHeadersVisible = False
        Me.dgDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDatos.Size = New System.Drawing.Size(979, 332)
        Me.dgDatos.TabIndex = 1
        '
        'cCOL_ID
        '
        Me.cCOL_ID.DataPropertyName = "COL_ID"
        Me.cCOL_ID.HeaderText = "COL_ID"
        Me.cCOL_ID.Name = "cCOL_ID"
        Me.cCOL_ID.ReadOnly = True
        Me.cCOL_ID.Visible = False
        '
        'cCOL_NOMBRE
        '
        Me.cCOL_NOMBRE.DataPropertyName = "COL_NOMBRE"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.cCOL_NOMBRE.DefaultCellStyle = DataGridViewCellStyle2
        Me.cCOL_NOMBRE.HeaderText = "NOMBRE"
        Me.cCOL_NOMBRE.Name = "cCOL_NOMBRE"
        Me.cCOL_NOMBRE.ReadOnly = True
        Me.cCOL_NOMBRE.Width = 300
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "COL_POBLACION"
        Me.Column5.HeaderText = "POBLACION"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 250
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "COL_MAIL"
        Me.Column1.HeaderText = "MAIL"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 250
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "COL_TELEFONO"
        Me.Column2.HeaderText = "TELEFONO"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 150
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle)
        Me.TableLayoutPanel2.Controls.Add(Me.dgDatos, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TableLayoutPanel1, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.GroupBox1, 0, 2)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel2.Margin = New System.Windows.Forms.Padding(0)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.Padding = New System.Windows.Forms.Padding(3)
        Me.TableLayoutPanel2.RowCount = 3
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(985, 475)
        Me.TableLayoutPanel2.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtFiltroPoblacion)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtFiltroNombre)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(6, 400)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(973, 69)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(388, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Población"
        '
        'txtFiltroPoblacion
        '
        Me.txtFiltroPoblacion.A_BackColor = System.Drawing.Color.White
        Me.txtFiltroPoblacion.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtFiltroPoblacion.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtFiltroPoblacion.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtFiltroPoblacion.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtFiltroPoblacion.A_ForeColor = System.Drawing.Color.Black
        Me.txtFiltroPoblacion.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtFiltroPoblacion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtFiltroPoblacion.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtFiltroPoblacion.Location = New System.Drawing.Point(391, 33)
        Me.txtFiltroPoblacion.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtFiltroPoblacion.MaxLength = 100
        Me.txtFiltroPoblacion.Name = "txtFiltroPoblacion"
        Me.txtFiltroPoblacion.Size = New System.Drawing.Size(274, 21)
        Me.txtFiltroPoblacion.TabIndex = 11
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(7, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Nombre"
        '
        'txtFiltroNombre
        '
        Me.txtFiltroNombre.A_BackColor = System.Drawing.Color.White
        Me.txtFiltroNombre.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtFiltroNombre.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtFiltroNombre.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtFiltroNombre.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtFiltroNombre.A_ForeColor = System.Drawing.Color.Black
        Me.txtFiltroNombre.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtFiltroNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtFiltroNombre.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtFiltroNombre.Location = New System.Drawing.Point(10, 33)
        Me.txtFiltroNombre.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtFiltroNombre.MaxLength = 100
        Me.txtFiltroNombre.Name = "txtFiltroNombre"
        Me.txtFiltroNombre.Size = New System.Drawing.Size(371, 21)
        Me.txtFiltroNombre.TabIndex = 0
        '
        'frmCOLEGIOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(985, 475)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmCOLEGIOS"
        Me.Text = "Colegios"
        Me.TableLayoutPanel1.ResumeLayout(False)
        CType(Me.dgDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents tmrFiltros As System.Windows.Forms.Timer
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents cmdAgregar As System.Windows.Forms.Button
    Friend WithEvents cmdModificar As System.Windows.Forms.Button
    Friend WithEvents cmdEliminar As System.Windows.Forms.Button
    Friend WithEvents cmdSalir As System.Windows.Forms.Button
    Friend WithEvents dgDatos As System.Windows.Forms.DataGridView
    Friend WithEvents TableLayoutPanel2 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtFiltroNombre As ABMControles.TextBoxBase
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtFiltroPoblacion As ABMControles.TextBoxBase
    Friend WithEvents cCOL_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cCOL_NOMBRE As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
