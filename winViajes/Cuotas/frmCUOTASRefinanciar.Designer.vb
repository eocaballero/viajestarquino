<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCUOTASRefinanciar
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtCUO_DESDE = New ABMControles.TextBoxMMYYYY
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCUO_TOTAL = New ABMControles.TextBoxDouble
        Me.cboCUO_CON_ID = New ABMControles.ComboBoxBase
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtCUO_CANTIDAD = New ABMControles.TextBoxLong
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.grpALU = New System.Windows.Forms.GroupBox
        Me.dgALU = New System.Windows.Forms.DataGridView
        Me.txtCUO_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.cboCUO_COL_ID = New ABMControles.ComboBoxBase
        Me.cALU_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cALU_NUMERO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cALU_DEUDA = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        Me.grpALU.SuspendLayout()
        CType(Me.dgALU, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 555)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(792, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(574, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(680, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(792, 555)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(792, 555)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label6)
        Me.pagDatos.Controls.Add(Me.txtCUO_DESDE)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtCUO_TOTAL)
        Me.pagDatos.Controls.Add(Me.cboCUO_CON_ID)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtCUO_CANTIDAD)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.grpALU)
        Me.pagDatos.Controls.Add(Me.txtCUO_OBSERVACIONES)
        Me.pagDatos.Controls.Add(Me.Label8)
        Me.pagDatos.Controls.Add(Me.Label12)
        Me.pagDatos.Controls.Add(Me.cboCUO_COL_ID)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(784, 527)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Refinanciar Deuda"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(698, 14)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(41, 15)
        Me.Label6.TabIndex = 114
        Me.Label6.Text = "1º Mes"
        '
        'txtCUO_DESDE
        '
        Me.txtCUO_DESDE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_DESDE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_DESDE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_DESDE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_DESDE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_DESDE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_DESDE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_DESDE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_DESDE.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_DESDE.Location = New System.Drawing.Point(701, 32)
        Me.txtCUO_DESDE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_DESDE.MaxLength = 7
        Me.txtCUO_DESDE.Name = "txtCUO_DESDE"
        Me.txtCUO_DESDE.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_DESDE.TabIndex = 5
        Me.txtCUO_DESDE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(613, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 15)
        Me.Label2.TabIndex = 112
        Me.Label2.Text = "Imp. Total"
        '
        'txtCUO_TOTAL
        '
        Me.txtCUO_TOTAL.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_TOTAL.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_TOTAL.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_TOTAL.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_TOTAL.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_TOTAL.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_TOTAL.A_Formato = "#,##0.00"
        Me.txtCUO_TOTAL.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_TOTAL.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_TOTAL.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_TOTAL.Location = New System.Drawing.Point(616, 32)
        Me.txtCUO_TOTAL.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_TOTAL.MaxLength = 8
        Me.txtCUO_TOTAL.Name = "txtCUO_TOTAL"
        Me.txtCUO_TOTAL.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_TOTAL.TabIndex = 4
        Me.txtCUO_TOTAL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cboCUO_CON_ID
        '
        Me.cboCUO_CON_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCUO_CON_ID.A_CampoMostrar = "CON_NOMBRE"
        Me.cboCUO_CON_ID.A_CampoValor = "CON_ID"
        Me.cboCUO_CON_ID.A_ComprobarExistencia = True
        Me.cboCUO_CON_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCUO_CON_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCUO_CON_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCUO_CON_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCUO_CON_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboCUO_CON_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCUO_CON_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCUO_CON_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCUO_CON_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCUO_CON_ID.DisplayMember = "CON_NOMBRE"
        Me.cboCUO_CON_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCUO_CON_ID.FormattingEnabled = True
        Me.cboCUO_CON_ID.Location = New System.Drawing.Point(276, 32)
        Me.cboCUO_CON_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCUO_CON_ID.Name = "cboCUO_CON_ID"
        Me.cboCUO_CON_ID.Size = New System.Drawing.Size(282, 23)
        Me.cboCUO_CON_ID.TabIndex = 1
        Me.cboCUO_CON_ID.ValueMember = "CON_ID"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(4, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 15)
        Me.Label1.TabIndex = 109
        Me.Label1.Text = "Colegio"
        '
        'txtCUO_CANTIDAD
        '
        Me.txtCUO_CANTIDAD.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_CANTIDAD.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_CANTIDAD.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_CANTIDAD.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_CANTIDAD.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_CANTIDAD.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_CANTIDAD.A_Formato = "#,##0"
        Me.txtCUO_CANTIDAD.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_CANTIDAD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_CANTIDAD.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_CANTIDAD.Location = New System.Drawing.Point(568, 32)
        Me.txtCUO_CANTIDAD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_CANTIDAD.MaxLength = 4
        Me.txtCUO_CANTIDAD.Name = "txtCUO_CANTIDAD"
        Me.txtCUO_CANTIDAD.Size = New System.Drawing.Size(38, 23)
        Me.txtCUO_CANTIDAD.TabIndex = 2
        Me.txtCUO_CANTIDAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(273, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(51, 15)
        Me.Label4.TabIndex = 104
        Me.Label4.Text = "Contrato"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(4, 179)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(49, 15)
        Me.Label3.TabIndex = 102
        Me.Label3.Text = "Alumnos"
        '
        'grpALU
        '
        Me.grpALU.Controls.Add(Me.dgALU)
        Me.grpALU.Location = New System.Drawing.Point(7, 189)
        Me.grpALU.Margin = New System.Windows.Forms.Padding(7, 3, 3, 3)
        Me.grpALU.Name = "grpALU"
        Me.grpALU.Size = New System.Drawing.Size(769, 330)
        Me.grpALU.TabIndex = 7
        Me.grpALU.TabStop = False
        '
        'dgALU
        '
        Me.dgALU.AllowUserToAddRows = False
        Me.dgALU.AllowUserToDeleteRows = False
        Me.dgALU.AllowUserToResizeRows = False
        Me.dgALU.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgALU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgALU.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cALU_ID, Me.Column2, Me.Column1, Me.cALU_NUMERO, Me.Column3, Me.Column5, Me.cALU_DEUDA, Me.Column4})
        Me.dgALU.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dgALU.Location = New System.Drawing.Point(5, 14)
        Me.dgALU.Margin = New System.Windows.Forms.Padding(0)
        Me.dgALU.MultiSelect = False
        Me.dgALU.Name = "dgALU"
        Me.dgALU.RowHeadersVisible = False
        Me.dgALU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgALU.Size = New System.Drawing.Size(758, 309)
        Me.dgALU.TabIndex = 2
        '
        'txtCUO_OBSERVACIONES
        '
        Me.txtCUO_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtCUO_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtCUO_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCUO_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCUO_OBSERVACIONES.Location = New System.Drawing.Point(7, 87)
        Me.txtCUO_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_OBSERVACIONES.MaxLength = 32000
        Me.txtCUO_OBSERVACIONES.Multiline = True
        Me.txtCUO_OBSERVACIONES.Name = "txtCUO_OBSERVACIONES"
        Me.txtCUO_OBSERVACIONES.Size = New System.Drawing.Size(769, 78)
        Me.txtCUO_OBSERVACIONES.TabIndex = 6
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(4, 69)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(83, 15)
        Me.Label8.TabIndex = 99
        Me.Label8.Text = "Observaciones"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(565, 14)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(41, 15)
        Me.Label12.TabIndex = 84
        Me.Label12.Text = "Cuotas"
        '
        'cboCUO_COL_ID
        '
        Me.cboCUO_COL_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCUO_COL_ID.A_CampoMostrar = "COL_NOMBRE"
        Me.cboCUO_COL_ID.A_CampoValor = "COL_ID"
        Me.cboCUO_COL_ID.A_ComprobarExistencia = True
        Me.cboCUO_COL_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCUO_COL_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCUO_COL_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCUO_COL_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCUO_COL_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboCUO_COL_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCUO_COL_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCUO_COL_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCUO_COL_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCUO_COL_ID.DisplayMember = "COL_NOMBRE"
        Me.cboCUO_COL_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCUO_COL_ID.FormattingEnabled = True
        Me.cboCUO_COL_ID.Location = New System.Drawing.Point(7, 32)
        Me.cboCUO_COL_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCUO_COL_ID.Name = "cboCUO_COL_ID"
        Me.cboCUO_COL_ID.Size = New System.Drawing.Size(259, 23)
        Me.cboCUO_COL_ID.TabIndex = 0
        Me.cboCUO_COL_ID.ValueMember = "COL_ID"
        '
        'cALU_ID
        '
        Me.cALU_ID.DataPropertyName = "ALU_ID"
        Me.cALU_ID.HeaderText = "ID"
        Me.cALU_ID.Name = "cALU_ID"
        Me.cALU_ID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cALU_ID.Visible = False
        Me.cALU_ID.Width = 5
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "SELECCIONADA"
        Me.Column2.FalseValue = "N"
        Me.Column2.HeaderText = ""
        Me.Column2.Name = "Column2"
        Me.Column2.TrueValue = "S"
        Me.Column2.Width = 35
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "ALU_DNI"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N0"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle1
        Me.Column1.HeaderText = "DNI"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'cALU_NUMERO
        '
        Me.cALU_NUMERO.DataPropertyName = "ALU_NOMBRE"
        Me.cALU_NUMERO.HeaderText = "NOMBRE"
        Me.cALU_NUMERO.Name = "cALU_NUMERO"
        Me.cALU_NUMERO.ReadOnly = True
        Me.cALU_NUMERO.Width = 265
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "ALU_FECHA_NACIMIENTO"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "d"
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle2
        Me.Column3.HeaderText = "FEC. NAC."
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "ALU_IMPORTE"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        Me.Column5.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column5.HeaderText = "IMPORTE"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 75
        '
        'cALU_DEUDA
        '
        Me.cALU_DEUDA.DataPropertyName = "ALU_DEUDA"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        Me.cALU_DEUDA.DefaultCellStyle = DataGridViewCellStyle4
        Me.cALU_DEUDA.HeaderText = "DEUDA"
        Me.cALU_DEUDA.Name = "cALU_DEUDA"
        Me.cALU_DEUDA.ReadOnly = True
        Me.cALU_DEUDA.Width = 75
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "ALU_CUOTA"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N2"
        Me.Column4.DefaultCellStyle = DataGridViewCellStyle5
        Me.Column4.HeaderText = "CUOTA"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 75
        '
        'frmCUOTASRefinanciar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(792, 601)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCUOTASRefinanciar"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Refinanciar Deuda"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        Me.grpALU.ResumeLayout(False)
        CType(Me.dgALU, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents cboCUO_COL_ID As ABMControles.ComboBoxBase
    Friend WithEvents txtCUO_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents grpALU As System.Windows.Forms.GroupBox
    Friend WithEvents dgALU As System.Windows.Forms.DataGridView
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cboCUO_CON_ID As ABMControles.ComboBoxBase
    Friend WithEvents txtCUO_CANTIDAD As ABMControles.TextBoxLong
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_TOTAL As ABMControles.TextBoxDouble
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_DESDE As ABMControles.TextBoxMMYYYY
    Friend WithEvents cALU_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cALU_NUMERO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cALU_DEUDA As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
