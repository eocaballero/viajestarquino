<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVOUCHERS_INGRESOS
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
        Me.tblDatos = New System.Windows.Forms.TableLayoutPanel
        Me.dgDatos = New System.Windows.Forms.DataGridView
        Me.tblBotones1 = New System.Windows.Forms.TableLayoutPanel
        Me.cmdAgregar = New System.Windows.Forms.Button
        Me.cmdModificar = New System.Windows.Forms.Button
        Me.cmdEliminar = New System.Windows.Forms.Button
        Me.cmdSalir = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.txtFiltroFechaH = New ABMControles.TextBoxDate
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtFiltroFechaD = New ABMControles.TextBoxDate
        Me.cboFiltroProveedor = New ABMControles.ComboBoxBase
        Me.LabelBase1 = New ABMControles.LabelBase
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel
        Me.Button3 = New System.Windows.Forms.Button
        Me.Button4 = New System.Windows.Forms.Button
        Me.tblBotones2 = New System.Windows.Forms.TableLayoutPanel
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.txtFiltroServicio = New ABMControles.TextBoxBase
        Me.Label4 = New System.Windows.Forms.Label
        Me.cVING_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cVING_FECHA = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cPRO_NOMBRE = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cVING_IMPORTE = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.tblDatos.SuspendLayout()
        CType(Me.dgDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tblBotones1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.TableLayoutPanel4.SuspendLayout()
        Me.tblBotones2.SuspendLayout()
        Me.SuspendLayout()
        '
        'tmrFiltros
        '
        Me.tmrFiltros.Interval = 1000
        '
        'tblDatos
        '
        Me.tblDatos.ColumnCount = 1
        Me.tblDatos.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle)
        Me.tblDatos.Controls.Add(Me.dgDatos, 0, 1)
        Me.tblDatos.Controls.Add(Me.tblBotones1, 0, 0)
        Me.tblDatos.Controls.Add(Me.GroupBox1, 0, 2)
        Me.tblDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblDatos.Location = New System.Drawing.Point(0, 0)
        Me.tblDatos.Margin = New System.Windows.Forms.Padding(1)
        Me.tblDatos.Name = "tblDatos"
        Me.tblDatos.Padding = New System.Windows.Forms.Padding(3)
        Me.tblDatos.RowCount = 3
        Me.tblDatos.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62.0!))
        Me.tblDatos.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblDatos.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.tblDatos.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblDatos.Size = New System.Drawing.Size(946, 565)
        Me.tblDatos.TabIndex = 0
        '
        'dgDatos
        '
        Me.dgDatos.AllowUserToAddRows = False
        Me.dgDatos.AllowUserToDeleteRows = False
        Me.dgDatos.AllowUserToResizeRows = False
        Me.dgDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgDatos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cVING_ID, Me.cVING_FECHA, Me.cPRO_NOMBRE, Me.Column1, Me.Column2, Me.cVING_IMPORTE})
        Me.dgDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgDatos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgDatos.Location = New System.Drawing.Point(3, 65)
        Me.dgDatos.Margin = New System.Windows.Forms.Padding(0)
        Me.dgDatos.MultiSelect = False
        Me.dgDatos.Name = "dgDatos"
        Me.dgDatos.ReadOnly = True
        Me.dgDatos.RowHeadersVisible = False
        Me.dgDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDatos.Size = New System.Drawing.Size(940, 422)
        Me.dgDatos.TabIndex = 1
        '
        'tblBotones1
        '
        Me.tblBotones1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.tblBotones1.ColumnCount = 7
        Me.tblBotones1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblBotones1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones1.Controls.Add(Me.cmdAgregar, 0, 0)
        Me.tblBotones1.Controls.Add(Me.cmdModificar, 1, 0)
        Me.tblBotones1.Controls.Add(Me.cmdEliminar, 2, 0)
        Me.tblBotones1.Controls.Add(Me.cmdSalir, 6, 0)
        Me.tblBotones1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblBotones1.Location = New System.Drawing.Point(3, 3)
        Me.tblBotones1.Margin = New System.Windows.Forms.Padding(0)
        Me.tblBotones1.Name = "tblBotones1"
        Me.tblBotones1.RowCount = 1
        Me.tblBotones1.RowStyles.Add(New System.Windows.Forms.RowStyle)
        Me.tblBotones1.Size = New System.Drawing.Size(940, 62)
        Me.tblBotones1.TabIndex = 0
        '
        'cmdAgregar
        '
        Me.cmdAgregar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAgregar.Image = Global.winViajes.My.Resources.Resources.Agregar32
        Me.cmdAgregar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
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
        Me.cmdSalir.Location = New System.Drawing.Point(871, 3)
        Me.cmdSalir.Name = "cmdSalir"
        Me.cmdSalir.Size = New System.Drawing.Size(66, 56)
        Me.cmdSalir.TabIndex = 4
        Me.cmdSalir.Text = "Salir"
        Me.cmdSalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdSalir.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtFiltroServicio)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtFiltroFechaH)
        Me.GroupBox1.Controls.Add(Me.txtFiltroFechaD)
        Me.GroupBox1.Controls.Add(Me.cboFiltroProveedor)
        Me.GroupBox1.Controls.Add(Me.LabelBase1)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(6, 490)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(934, 69)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Filtros"
        '
        'txtFiltroFechaH
        '
        Me.txtFiltroFechaH.A_AutoCompleteTextos = Nothing
        Me.txtFiltroFechaH.A_AutoCompleteValores = Nothing
        Me.txtFiltroFechaH.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtFiltroFechaH.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtFiltroFechaH.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtFiltroFechaH.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtFiltroFechaH.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtFiltroFechaH.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtFiltroFechaH.BackColor = System.Drawing.Color.White
        Me.txtFiltroFechaH.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtFiltroFechaH.ForeColor = System.Drawing.Color.Black
        Me.txtFiltroFechaH.Location = New System.Drawing.Point(88, 37)
        Me.txtFiltroFechaH.Margin = New System.Windows.Forms.Padding(7, 3, 7, 14)
        Me.txtFiltroFechaH.MaxLength = 10
        Me.txtFiltroFechaH.Name = "txtFiltroFechaH"
        Me.txtFiltroFechaH.Size = New System.Drawing.Size(75, 23)
        Me.txtFiltroFechaH.TabIndex = 5
        Me.txtFiltroFechaH.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(120, 15)
        Me.Label1.TabIndex = 26
        Me.Label1.Text = "Fecha (Desde / Hasta)"
        '
        'txtFiltroFechaD
        '
        Me.txtFiltroFechaD.A_AutoCompleteTextos = Nothing
        Me.txtFiltroFechaD.A_AutoCompleteValores = Nothing
        Me.txtFiltroFechaD.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtFiltroFechaD.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtFiltroFechaD.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtFiltroFechaD.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtFiltroFechaD.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtFiltroFechaD.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtFiltroFechaD.BackColor = System.Drawing.Color.White
        Me.txtFiltroFechaD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtFiltroFechaD.ForeColor = System.Drawing.Color.Black
        Me.txtFiltroFechaD.Location = New System.Drawing.Point(10, 37)
        Me.txtFiltroFechaD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtFiltroFechaD.MaxLength = 10
        Me.txtFiltroFechaD.Name = "txtFiltroFechaD"
        Me.txtFiltroFechaD.Size = New System.Drawing.Size(75, 23)
        Me.txtFiltroFechaD.TabIndex = 4
        Me.txtFiltroFechaD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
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
        Me.cboFiltroProveedor.Location = New System.Drawing.Point(177, 37)
        Me.cboFiltroProveedor.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboFiltroProveedor.Name = "cboFiltroProveedor"
        Me.cboFiltroProveedor.Size = New System.Drawing.Size(374, 23)
        Me.cboFiltroProveedor.TabIndex = 0
        Me.cboFiltroProveedor.ValueMember = "PRO_ID"
        '
        'LabelBase1
        '
        Me.LabelBase1.A_Formato = ""
        Me.LabelBase1.A_NullText = "(Sin asignar)"
        Me.LabelBase1.A_Valor = Nothing
        Me.LabelBase1.AutoSize = True
        Me.LabelBase1.Location = New System.Drawing.Point(174, 19)
        Me.LabelBase1.Name = "LabelBase1"
        Me.LabelBase1.Size = New System.Drawing.Size(59, 15)
        Me.LabelBase1.TabIndex = 7
        Me.LabelBase1.Text = "Proveedor"
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.BackColor = System.Drawing.SystemColors.ControlDark
        Me.TableLayoutPanel4.ColumnCount = 4
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel4.Controls.Add(Me.Button3, 3, 0)
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel4.Margin = New System.Windows.Forms.Padding(0)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 1
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(200, 100)
        Me.TableLayoutPanel4.TabIndex = 0
        '
        'Button3
        '
        Me.Button3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button3.Image = Global.winViajes.My.Resources.Resources.Cancelar32
        Me.Button3.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Button3.Location = New System.Drawing.Point(131, 3)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(66, 94)
        Me.Button3.TabIndex = 1
        Me.Button3.Text = "Cancelar"
        Me.Button3.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button4.Image = Global.winViajes.My.Resources.Resources.Aceptar32
        Me.Button4.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Button4.Location = New System.Drawing.Point(583, 3)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(66, 56)
        Me.Button4.TabIndex = 0
        Me.Button4.Text = "Aceptar"
        Me.Button4.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button4.UseVisualStyleBackColor = True
        '
        'tblBotones2
        '
        Me.tblBotones2.BackColor = System.Drawing.SystemColors.ControlDark
        Me.tblBotones2.ColumnCount = 4
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblBotones2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblBotones2.Controls.Add(Me.cmdCancelar, 3, 0)
        Me.tblBotones2.Controls.Add(Me.cmdAceptar, 2, 0)
        Me.tblBotones2.Location = New System.Drawing.Point(3, 251)
        Me.tblBotones2.Margin = New System.Windows.Forms.Padding(0)
        Me.tblBotones2.Name = "tblBotones2"
        Me.tblBotones2.RowCount = 1
        Me.tblBotones2.RowStyles.Add(New System.Windows.Forms.RowStyle)
        Me.tblBotones2.Size = New System.Drawing.Size(940, 62)
        Me.tblBotones2.TabIndex = 4
        Me.tblBotones2.Visible = False
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCancelar.Image = Global.winViajes.My.Resources.Resources.Cancelar32
        Me.cmdCancelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdCancelar.Location = New System.Drawing.Point(871, 3)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(66, 56)
        Me.cmdCancelar.TabIndex = 1
        Me.cmdCancelar.Text = "Cancelar"
        Me.cmdCancelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdCancelar.UseVisualStyleBackColor = True
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar32
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdAceptar.Location = New System.Drawing.Point(799, 3)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(66, 56)
        Me.cmdAceptar.TabIndex = 0
        Me.cmdAceptar.Text = "Aceptar"
        Me.cmdAceptar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdAceptar.UseVisualStyleBackColor = True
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
        Me.txtFiltroServicio.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtFiltroServicio.Location = New System.Drawing.Point(561, 37)
        Me.txtFiltroServicio.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtFiltroServicio.MaxLength = 10
        Me.txtFiltroServicio.Name = "txtFiltroServicio"
        Me.txtFiltroServicio.Size = New System.Drawing.Size(365, 23)
        Me.txtFiltroServicio.TabIndex = 49
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(558, 21)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 15)
        Me.Label4.TabIndex = 50
        Me.Label4.Text = "Servicio"
        '
        'cVING_ID
        '
        Me.cVING_ID.DataPropertyName = "VING_ID"
        Me.cVING_ID.HeaderText = "ID"
        Me.cVING_ID.Name = "cVING_ID"
        Me.cVING_ID.ReadOnly = True
        Me.cVING_ID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cVING_ID.Visible = False
        Me.cVING_ID.Width = 5
        '
        'cVING_FECHA
        '
        Me.cVING_FECHA.DataPropertyName = "VING_FECHA"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "d"
        Me.cVING_FECHA.DefaultCellStyle = DataGridViewCellStyle1
        Me.cVING_FECHA.HeaderText = "FECHA"
        Me.cVING_FECHA.Name = "cVING_FECHA"
        Me.cVING_FECHA.ReadOnly = True
        Me.cVING_FECHA.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cVING_FECHA.Width = 75
        '
        'cPRO_NOMBRE
        '
        Me.cPRO_NOMBRE.DataPropertyName = "PRO_NOMBRE"
        Me.cPRO_NOMBRE.HeaderText = "PROVEEDOR"
        Me.cPRO_NOMBRE.Name = "cPRO_NOMBRE"
        Me.cPRO_NOMBRE.ReadOnly = True
        Me.cPRO_NOMBRE.Width = 290
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "VOU_SERVICIO"
        Me.Column1.HeaderText = "SERVICIO"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 400
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "VING_CANTIDAD"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N0"
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle2
        Me.Column2.HeaderText = "CANTIDAD"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 75
        '
        'cVING_IMPORTE
        '
        Me.cVING_IMPORTE.DataPropertyName = "VING_IMPORTE"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        Me.cVING_IMPORTE.DefaultCellStyle = DataGridViewCellStyle3
        Me.cVING_IMPORTE.HeaderText = "IMPORTE"
        Me.cVING_IMPORTE.Name = "cVING_IMPORTE"
        Me.cVING_IMPORTE.ReadOnly = True
        Me.cVING_IMPORTE.Width = 75
        '
        'frmVOUCHERS_INGRESOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(946, 565)
        Me.Controls.Add(Me.tblBotones2)
        Me.Controls.Add(Me.tblDatos)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimumSize = New System.Drawing.Size(6, 457)
        Me.Name = "frmVOUCHERS_INGRESOS"
        Me.Text = "Ingresos de Vouchers"
        Me.tblDatos.ResumeLayout(False)
        CType(Me.dgDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tblBotones1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.tblBotones2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents tblBotones1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents cmdAgregar As System.Windows.Forms.Button
    Friend WithEvents cmdModificar As System.Windows.Forms.Button
    Friend WithEvents tblDatos As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents cmdSalir As System.Windows.Forms.Button
    Friend WithEvents cmdEliminar As System.Windows.Forms.Button
    Friend WithEvents dgDatos As System.Windows.Forms.DataGridView
    Friend WithEvents tmrFiltros As System.Windows.Forms.Timer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cboFiltroProveedor As ABMControles.ComboBoxBase
    Friend WithEvents LabelBase1 As ABMControles.LabelBase
    Friend WithEvents TableLayoutPanel4 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents tblBotones2 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents txtFiltroFechaH As ABMControles.TextBoxDate
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtFiltroFechaD As ABMControles.TextBoxDate
    Friend WithEvents cVING_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cVING_FECHA As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cPRO_NOMBRE As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cVING_IMPORTE As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtFiltroServicio As ABMControles.TextBoxBase
    Friend WithEvents Label4 As System.Windows.Forms.Label
End Class
