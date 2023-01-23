<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVOUCHERS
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.tmrFiltros = New System.Windows.Forms.Timer(Me.components)
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel
        Me.cmdAgregar = New System.Windows.Forms.Button
        Me.cmdModificar = New System.Windows.Forms.Button
        Me.cmdEliminar = New System.Windows.Forms.Button
        Me.cmdSalir = New System.Windows.Forms.Button
        Me.dgDatos = New System.Windows.Forms.DataGridView
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chkFiltroStock = New ABMControles.CheckBoxBase
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtFiltroServicio = New ABMControles.TextBoxBase
        Me.cVOU_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cVOU_SERVICIO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cboFiltroProveedor = New ABMControles.ComboBoxBase
        Me.Label5 = New System.Windows.Forms.Label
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
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 74.0!))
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
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(678, 62)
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
        Me.cmdSalir.Location = New System.Drawing.Point(607, 3)
        Me.cmdSalir.Name = "cmdSalir"
        Me.cmdSalir.Size = New System.Drawing.Size(68, 56)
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
        Me.dgDatos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cVOU_ID, Me.cVOU_SERVICIO, Me.Column5, Me.Column1})
        Me.dgDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgDatos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgDatos.Location = New System.Drawing.Point(3, 65)
        Me.dgDatos.Margin = New System.Windows.Forms.Padding(0)
        Me.dgDatos.MultiSelect = False
        Me.dgDatos.Name = "dgDatos"
        Me.dgDatos.ReadOnly = True
        Me.dgDatos.RowHeadersVisible = False
        Me.dgDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDatos.Size = New System.Drawing.Size(678, 332)
        Me.dgDatos.TabIndex = 1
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
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(684, 475)
        Me.TableLayoutPanel2.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cboFiltroProveedor)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.chkFiltroStock)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtFiltroServicio)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(6, 400)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(672, 69)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'chkFiltroStock
        '
        Me.chkFiltroStock.A_FocusBackColor = System.Drawing.SystemColors.Control
        Me.chkFiltroStock.A_FocusForeColor = System.Drawing.SystemColors.ControlText
        Me.chkFiltroStock.A_ValorFalso = "N"
        Me.chkFiltroStock.A_ValorVerdadero = "S"
        Me.chkFiltroStock.AutoSize = True
        Me.chkFiltroStock.CheckAlign = System.Drawing.ContentAlignment.TopLeft
        Me.chkFiltroStock.Location = New System.Drawing.Point(263, 35)
        Me.chkFiltroStock.Name = "chkFiltroStock"
        Me.chkFiltroStock.Size = New System.Drawing.Size(15, 14)
        Me.chkFiltroStock.TabIndex = 10
        Me.chkFiltroStock.UseVisualStyleBackColor = True
        Me.chkFiltroStock.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(200, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(141, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Solo con Stock Faltante"
        Me.Label1.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(7, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(53, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Servicio"
        '
        'txtFiltroServicio
        '
        Me.txtFiltroServicio.A_AutoCompleteTextos = Nothing
        Me.txtFiltroServicio.A_AutoCompleteValores = Nothing
        Me.txtFiltroServicio.A_BackColor = System.Drawing.Color.White
        Me.txtFiltroServicio.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtFiltroServicio.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtFiltroServicio.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtFiltroServicio.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtFiltroServicio.A_ForeColor = System.Drawing.Color.Black
        Me.txtFiltroServicio.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtFiltroServicio.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtFiltroServicio.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtFiltroServicio.Location = New System.Drawing.Point(10, 33)
        Me.txtFiltroServicio.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtFiltroServicio.MaxLength = 100
        Me.txtFiltroServicio.Name = "txtFiltroServicio"
        Me.txtFiltroServicio.Size = New System.Drawing.Size(331, 21)
        Me.txtFiltroServicio.TabIndex = 0
        '
        'cVOU_ID
        '
        Me.cVOU_ID.DataPropertyName = "VOU_ID"
        Me.cVOU_ID.HeaderText = "VOU_ID"
        Me.cVOU_ID.Name = "cVOU_ID"
        Me.cVOU_ID.ReadOnly = True
        Me.cVOU_ID.Visible = False
        '
        'cVOU_SERVICIO
        '
        Me.cVOU_SERVICIO.DataPropertyName = "VOU_SERVICIO"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.cVOU_SERVICIO.DefaultCellStyle = DataGridViewCellStyle2
        Me.cVOU_SERVICIO.HeaderText = "SERVICIO"
        Me.cVOU_SERVICIO.Name = "cVOU_SERVICIO"
        Me.cVOU_SERVICIO.ReadOnly = True
        Me.cVOU_SERVICIO.Width = 300
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "PRO_NOMBRE"
        Me.Column5.HeaderText = "PROVEEDOR"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 250
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "VOU_STOCK"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N0"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column1.HeaderText = "STOCK"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'cboFiltroProveedor
        '
        Me.cboFiltroProveedor.A_BackColor = System.Drawing.Color.White
        Me.cboFiltroProveedor.A_CampoMostrar = "PRO_NOMBRE"
        Me.cboFiltroProveedor.A_CampoValor = "PRO_ID"
        Me.cboFiltroProveedor.A_ComprobarExistencia = True
        Me.cboFiltroProveedor.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboFiltroProveedor.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboFiltroProveedor.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboFiltroProveedor.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboFiltroProveedor.A_ForeColor = System.Drawing.Color.Black
        Me.cboFiltroProveedor.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboFiltroProveedor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboFiltroProveedor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboFiltroProveedor.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.cboFiltroProveedor.DisplayMember = "PRO_NOMBRE"
        Me.cboFiltroProveedor.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.cboFiltroProveedor.FormattingEnabled = True
        Me.cboFiltroProveedor.Location = New System.Drawing.Point(351, 33)
        Me.cboFiltroProveedor.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboFiltroProveedor.Name = "cboFiltroProveedor"
        Me.cboFiltroProveedor.Size = New System.Drawing.Size(313, 21)
        Me.cboFiltroProveedor.TabIndex = 32
        Me.cboFiltroProveedor.ValueMember = "PRO_ID"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(348, 15)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(66, 13)
        Me.Label5.TabIndex = 33
        Me.Label5.Text = "Proveedor"
        '
        'frmVOUCHERS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(684, 475)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmVOUCHERS"
        Me.Text = "Vouchers"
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
    Friend WithEvents txtFiltroServicio As ABMControles.TextBoxBase
    Friend WithEvents chkFiltroStock As ABMControles.CheckBoxBase
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cVOU_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cVOU_SERVICIO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cboFiltroProveedor As ABMControles.ComboBoxBase
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
