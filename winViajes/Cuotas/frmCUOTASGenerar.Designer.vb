<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCUOTASGenerar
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.grpCuotasFijas = New System.Windows.Forms.GroupBox
        Me.cmdAgregar = New System.Windows.Forms.Button
        Me.cmdEliminar = New System.Windows.Forms.Button
        Me.dgCuotas = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column9 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column10 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column11 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cboALU_TIPO = New ABMControles.ComboBoxBase
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtCUO_SUMA = New ABMControles.TextBoxDouble
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtCUO_SALDO = New ABMControles.TextBoxDouble
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCUO_TOTAL = New ABMControles.TextBoxDouble
        Me.lblCuotas = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtCUO_SENA = New ABMControles.TextBoxDouble
        Me.cboCUO_CON_ID = New ABMControles.ComboBoxBase
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.grpALU = New System.Windows.Forms.GroupBox
        Me.cmdNinguno = New System.Windows.Forms.PictureBox
        Me.cmdTodos = New System.Windows.Forms.PictureBox
        Me.dgALU = New System.Windows.Forms.DataGridView
        Me.cALU_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cALU_NUMERO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cboCUO_COL_ID = New ABMControles.ComboBoxBase
        Me.grpCuotasFlexibles = New System.Windows.Forms.GroupBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtCUO_DESDE = New ABMControles.TextBoxMMYYYY
        Me.txtCUO_CANTIDAD = New ABMControles.TextBoxLong
        Me.Label12 = New System.Windows.Forms.Label
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        Me.grpCuotasFijas.SuspendLayout()
        CType(Me.dgCuotas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpALU.SuspendLayout()
        CType(Me.cmdNinguno, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmdTodos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgALU, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpCuotasFlexibles.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 555)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(942, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(724, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(830, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(942, 555)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(942, 555)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.cboALU_TIPO)
        Me.pagDatos.Controls.Add(Me.Label8)
        Me.pagDatos.Controls.Add(Me.txtCUO_SUMA)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Controls.Add(Me.txtCUO_SALDO)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtCUO_TOTAL)
        Me.pagDatos.Controls.Add(Me.lblCuotas)
        Me.pagDatos.Controls.Add(Me.Label7)
        Me.pagDatos.Controls.Add(Me.txtCUO_SENA)
        Me.pagDatos.Controls.Add(Me.cboCUO_CON_ID)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.grpALU)
        Me.pagDatos.Controls.Add(Me.cboCUO_COL_ID)
        Me.pagDatos.Controls.Add(Me.grpCuotasFlexibles)
        Me.pagDatos.Controls.Add(Me.grpCuotasFijas)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(934, 527)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Generar Cuotas"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'grpCuotasFijas
        '
        Me.grpCuotasFijas.Controls.Add(Me.cmdAgregar)
        Me.grpCuotasFijas.Controls.Add(Me.cmdEliminar)
        Me.grpCuotasFijas.Controls.Add(Me.dgCuotas)
        Me.grpCuotasFijas.Location = New System.Drawing.Point(7, 79)
        Me.grpCuotasFijas.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.grpCuotasFijas.Name = "grpCuotasFijas"
        Me.grpCuotasFijas.Size = New System.Drawing.Size(919, 117)
        Me.grpCuotasFijas.TabIndex = 135
        Me.grpCuotasFijas.TabStop = False
        Me.grpCuotasFijas.Visible = False
        '
        'cmdAgregar
        '
        Me.cmdAgregar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAgregar.Image = Global.winViajes.My.Resources.Resources.Agregar16_2
        Me.cmdAgregar.Location = New System.Drawing.Point(883, 13)
        Me.cmdAgregar.Name = "cmdAgregar"
        Me.cmdAgregar.Size = New System.Drawing.Size(30, 29)
        Me.cmdAgregar.TabIndex = 9
        Me.cmdAgregar.UseVisualStyleBackColor = True
        '
        'cmdEliminar
        '
        Me.cmdEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdEliminar.Image = Global.winViajes.My.Resources.Resources.Eliminar16_2
        Me.cmdEliminar.Location = New System.Drawing.Point(883, 82)
        Me.cmdEliminar.Name = "cmdEliminar"
        Me.cmdEliminar.Size = New System.Drawing.Size(30, 29)
        Me.cmdEliminar.TabIndex = 8
        Me.cmdEliminar.UseVisualStyleBackColor = True
        '
        'dgCuotas
        '
        Me.dgCuotas.AllowUserToAddRows = False
        Me.dgCuotas.AllowUserToDeleteRows = False
        Me.dgCuotas.AllowUserToResizeRows = False
        Me.dgCuotas.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgCuotas.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgCuotas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgCuotas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn4, Me.Column6, Me.Column5, Me.Column4, Me.Column7, Me.Column8, Me.Column9, Me.Column10, Me.Column11})
        Me.dgCuotas.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dgCuotas.Location = New System.Drawing.Point(5, 14)
        Me.dgCuotas.Margin = New System.Windows.Forms.Padding(0)
        Me.dgCuotas.MultiSelect = False
        Me.dgCuotas.Name = "dgCuotas"
        Me.dgCuotas.RowHeadersVisible = False
        Me.dgCuotas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgCuotas.Size = New System.Drawing.Size(868, 97)
        Me.dgCuotas.TabIndex = 2
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "CUO_DESDE"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "MMM / yyyy"
        Me.DataGridViewTextBoxColumn4.DefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridViewTextBoxColumn4.HeaderText = "MES INICIO"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'Column6
        '
        Me.Column6.DataPropertyName = "CUO_CANTIDAD"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.Format = "00"
        Me.Column6.DefaultCellStyle = DataGridViewCellStyle5
        Me.Column6.HeaderText = "CUOTAS"
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        Me.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column6.Width = 60
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "CUO_VENC1"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle6.Format = "00"
        Me.Column5.DefaultCellStyle = DataGridViewCellStyle6
        Me.Column5.HeaderText = "1º VEN"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column5.Width = 60
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "CUO_IMPORTE1"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N2"
        Me.Column4.DefaultCellStyle = DataGridViewCellStyle7
        Me.Column4.HeaderText = "$"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column4.Width = 50
        '
        'Column7
        '
        Me.Column7.DataPropertyName = "CUO_VENC2"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle8.Format = "00"
        Me.Column7.DefaultCellStyle = DataGridViewCellStyle8
        Me.Column7.HeaderText = "2º VEN"
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        Me.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column7.Width = 60
        '
        'Column8
        '
        Me.Column8.DataPropertyName = "CUO_IMPORTE2"
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle9.Format = "N2"
        Me.Column8.DefaultCellStyle = DataGridViewCellStyle9
        Me.Column8.HeaderText = "$"
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        Me.Column8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column8.Width = 50
        '
        'Column9
        '
        Me.Column9.DataPropertyName = "CUO_VENC3"
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle10.Format = "00"
        Me.Column9.DefaultCellStyle = DataGridViewCellStyle10
        Me.Column9.HeaderText = "3º VEN"
        Me.Column9.Name = "Column9"
        Me.Column9.ReadOnly = True
        Me.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column9.Width = 60
        '
        'Column10
        '
        Me.Column10.DataPropertyName = "CUO_IMPORTE3"
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle11.Format = "N2"
        Me.Column10.DefaultCellStyle = DataGridViewCellStyle11
        Me.Column10.HeaderText = "$"
        Me.Column10.Name = "Column10"
        Me.Column10.ReadOnly = True
        Me.Column10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column10.Width = 50
        '
        'Column11
        '
        Me.Column11.DataPropertyName = "CUO_TOTAL"
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle12.Format = "N2"
        Me.Column11.DefaultCellStyle = DataGridViewCellStyle12
        Me.Column11.HeaderText = "TOTAL FINANCIADO"
        Me.Column11.Name = "Column11"
        Me.Column11.ReadOnly = True
        Me.Column11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column11.Width = 200
        '
        'cboALU_TIPO
        '
        Me.cboALU_TIPO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboALU_TIPO.A_CambiarColor = True
        Me.cboALU_TIPO.A_CampoMostrar = ""
        Me.cboALU_TIPO.A_CampoValor = ""
        Me.cboALU_TIPO.A_ComprobarExistencia = True
        Me.cboALU_TIPO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboALU_TIPO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboALU_TIPO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboALU_TIPO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboALU_TIPO.A_ForeColor = System.Drawing.Color.Black
        Me.cboALU_TIPO.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboALU_TIPO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboALU_TIPO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboALU_TIPO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboALU_TIPO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboALU_TIPO.FormattingEnabled = True
        Me.cboALU_TIPO.Items.AddRange(New Object() {"(Seleccionar)", "MONTO FIJO", "MONTO LIBRE", "INDETERMINADA"})
        Me.cboALU_TIPO.Location = New System.Drawing.Point(531, 31)
        Me.cboALU_TIPO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboALU_TIPO.Name = "cboALU_TIPO"
        Me.cboALU_TIPO.Size = New System.Drawing.Size(140, 23)
        Me.cboALU_TIPO.TabIndex = 155
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(528, 13)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(62, 15)
        Me.Label8.TabIndex = 154
        Me.Label8.Text = "Tipo Cuota"
        '
        'txtCUO_SUMA
        '
        Me.txtCUO_SUMA.A_AutoCompleteTextos = Nothing
        Me.txtCUO_SUMA.A_AutoCompleteValores = Nothing
        Me.txtCUO_SUMA.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_SUMA.A_CambiarColor = True
        Me.txtCUO_SUMA.A_DisabledBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtCUO_SUMA.A_DisabledForeColor = System.Drawing.Color.Red
        Me.txtCUO_SUMA.A_FocusBackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtCUO_SUMA.A_FocusForeColor = System.Drawing.Color.Red
        Me.txtCUO_SUMA.A_ForeColor = System.Drawing.Color.Black
        Me.txtCUO_SUMA.A_Formato = "#,##0.00"
        Me.txtCUO_SUMA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_SUMA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_SUMA.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCUO_SUMA.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_SUMA.Location = New System.Drawing.Point(851, 57)
        Me.txtCUO_SUMA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_SUMA.MaxLength = 8
        Me.txtCUO_SUMA.Name = "txtCUO_SUMA"
        Me.txtCUO_SUMA.ReadOnly = True
        Me.txtCUO_SUMA.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_SUMA.TabIndex = 152
        Me.txtCUO_SUMA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(848, 13)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 15)
        Me.Label5.TabIndex = 151
        Me.Label5.Text = "Saldo a Finan."
        '
        'txtCUO_SALDO
        '
        Me.txtCUO_SALDO.A_AutoCompleteTextos = Nothing
        Me.txtCUO_SALDO.A_AutoCompleteValores = Nothing
        Me.txtCUO_SALDO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_SALDO.A_CambiarColor = True
        Me.txtCUO_SALDO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_SALDO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_SALDO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_SALDO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_SALDO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_SALDO.A_Formato = "#,##0.00"
        Me.txtCUO_SALDO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_SALDO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_SALDO.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCUO_SALDO.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_SALDO.Location = New System.Drawing.Point(851, 31)
        Me.txtCUO_SALDO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_SALDO.MaxLength = 8
        Me.txtCUO_SALDO.Name = "txtCUO_SALDO"
        Me.txtCUO_SALDO.ReadOnly = True
        Me.txtCUO_SALDO.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_SALDO.TabIndex = 150
        Me.txtCUO_SALDO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(678, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 15)
        Me.Label2.TabIndex = 149
        Me.Label2.Text = "Imp. Total"
        '
        'txtCUO_TOTAL
        '
        Me.txtCUO_TOTAL.A_AutoCompleteTextos = Nothing
        Me.txtCUO_TOTAL.A_AutoCompleteValores = Nothing
        Me.txtCUO_TOTAL.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_TOTAL.A_CambiarColor = True
        Me.txtCUO_TOTAL.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_TOTAL.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_TOTAL.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_TOTAL.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_TOTAL.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_TOTAL.A_Formato = "#,##0.00"
        Me.txtCUO_TOTAL.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_TOTAL.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_TOTAL.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_TOTAL.Location = New System.Drawing.Point(681, 31)
        Me.txtCUO_TOTAL.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_TOTAL.MaxLength = 8
        Me.txtCUO_TOTAL.Name = "txtCUO_TOTAL"
        Me.txtCUO_TOTAL.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_TOTAL.TabIndex = 148
        Me.txtCUO_TOTAL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblCuotas
        '
        Me.lblCuotas.AutoSize = True
        Me.lblCuotas.Location = New System.Drawing.Point(4, 69)
        Me.lblCuotas.Name = "lblCuotas"
        Me.lblCuotas.Size = New System.Drawing.Size(41, 15)
        Me.lblCuotas.TabIndex = 136
        Me.lblCuotas.Text = "Cuotas"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(763, 13)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(81, 15)
        Me.Label7.TabIndex = 116
        Me.Label7.Text = "Seña Recibida"
        '
        'txtCUO_SENA
        '
        Me.txtCUO_SENA.A_AutoCompleteTextos = Nothing
        Me.txtCUO_SENA.A_AutoCompleteValores = Nothing
        Me.txtCUO_SENA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_SENA.A_CambiarColor = True
        Me.txtCUO_SENA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_SENA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_SENA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_SENA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_SENA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_SENA.A_Formato = "#,##0.00"
        Me.txtCUO_SENA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_SENA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_SENA.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_SENA.Location = New System.Drawing.Point(766, 31)
        Me.txtCUO_SENA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_SENA.MaxLength = 8
        Me.txtCUO_SENA.Name = "txtCUO_SENA"
        Me.txtCUO_SENA.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_SENA.TabIndex = 3
        Me.txtCUO_SENA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cboCUO_CON_ID
        '
        Me.cboCUO_CON_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCUO_CON_ID.A_CambiarColor = True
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
        Me.cboCUO_CON_ID.Location = New System.Drawing.Point(305, 32)
        Me.cboCUO_CON_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCUO_CON_ID.Name = "cboCUO_CON_ID"
        Me.cboCUO_CON_ID.Size = New System.Drawing.Size(216, 23)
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
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(302, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(51, 15)
        Me.Label4.TabIndex = 104
        Me.Label4.Text = "Contrato"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(4, 211)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(49, 15)
        Me.Label3.TabIndex = 102
        Me.Label3.Text = "Alumnos"
        '
        'grpALU
        '
        Me.grpALU.Controls.Add(Me.cmdNinguno)
        Me.grpALU.Controls.Add(Me.cmdTodos)
        Me.grpALU.Controls.Add(Me.dgALU)
        Me.grpALU.Location = New System.Drawing.Point(7, 221)
        Me.grpALU.Margin = New System.Windows.Forms.Padding(7, 3, 3, 3)
        Me.grpALU.Name = "grpALU"
        Me.grpALU.Size = New System.Drawing.Size(921, 300)
        Me.grpALU.TabIndex = 14
        Me.grpALU.TabStop = False
        '
        'cmdNinguno
        '
        Me.cmdNinguno.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cmdNinguno.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdNinguno.Image = Global.winViajes.My.Resources.Resources.Ninguno16
        Me.cmdNinguno.Location = New System.Drawing.Point(29, 278)
        Me.cmdNinguno.Name = "cmdNinguno"
        Me.cmdNinguno.Size = New System.Drawing.Size(16, 16)
        Me.cmdNinguno.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.cmdNinguno.TabIndex = 4
        Me.cmdNinguno.TabStop = False
        '
        'cmdTodos
        '
        Me.cmdTodos.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cmdTodos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdTodos.Image = Global.winViajes.My.Resources.Resources.Todos16
        Me.cmdTodos.Location = New System.Drawing.Point(5, 278)
        Me.cmdTodos.Name = "cmdTodos"
        Me.cmdTodos.Size = New System.Drawing.Size(16, 16)
        Me.cmdTodos.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.cmdTodos.TabIndex = 3
        Me.cmdTodos.TabStop = False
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
        Me.dgALU.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cALU_ID, Me.Column2, Me.Column1, Me.cALU_NUMERO, Me.Column3})
        Me.dgALU.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dgALU.Location = New System.Drawing.Point(5, 14)
        Me.dgALU.Margin = New System.Windows.Forms.Padding(0)
        Me.dgALU.MultiSelect = False
        Me.dgALU.Name = "dgALU"
        Me.dgALU.RowHeadersVisible = False
        Me.dgALU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgALU.Size = New System.Drawing.Size(910, 259)
        Me.dgALU.TabIndex = 2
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
        Me.cALU_NUMERO.Width = 640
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
        'cboCUO_COL_ID
        '
        Me.cboCUO_COL_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCUO_COL_ID.A_CambiarColor = True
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
        Me.cboCUO_COL_ID.Size = New System.Drawing.Size(288, 23)
        Me.cboCUO_COL_ID.TabIndex = 0
        Me.cboCUO_COL_ID.ValueMember = "COL_ID"
        '
        'grpCuotasFlexibles
        '
        Me.grpCuotasFlexibles.Controls.Add(Me.Label6)
        Me.grpCuotasFlexibles.Controls.Add(Me.txtCUO_DESDE)
        Me.grpCuotasFlexibles.Controls.Add(Me.txtCUO_CANTIDAD)
        Me.grpCuotasFlexibles.Controls.Add(Me.Label12)
        Me.grpCuotasFlexibles.Location = New System.Drawing.Point(7, 79)
        Me.grpCuotasFlexibles.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.grpCuotasFlexibles.Name = "grpCuotasFlexibles"
        Me.grpCuotasFlexibles.Size = New System.Drawing.Size(921, 75)
        Me.grpCuotasFlexibles.TabIndex = 136
        Me.grpCuotasFlexibles.TabStop = False
        Me.grpCuotasFlexibles.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(54, 19)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 15)
        Me.Label6.TabIndex = 152
        Me.Label6.Text = "Mes de Incio"
        '
        'txtCUO_DESDE
        '
        Me.txtCUO_DESDE.A_AutoCompleteTextos = Nothing
        Me.txtCUO_DESDE.A_AutoCompleteValores = Nothing
        Me.txtCUO_DESDE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_DESDE.A_CambiarColor = True
        Me.txtCUO_DESDE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_DESDE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_DESDE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_DESDE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_DESDE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_DESDE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_DESDE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_DESDE.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_DESDE.Location = New System.Drawing.Point(57, 37)
        Me.txtCUO_DESDE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_DESDE.MaxLength = 7
        Me.txtCUO_DESDE.Name = "txtCUO_DESDE"
        Me.txtCUO_DESDE.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_DESDE.TabIndex = 150
        Me.txtCUO_DESDE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCUO_CANTIDAD
        '
        Me.txtCUO_CANTIDAD.A_AutoCompleteTextos = Nothing
        Me.txtCUO_CANTIDAD.A_AutoCompleteValores = Nothing
        Me.txtCUO_CANTIDAD.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_CANTIDAD.A_CambiarColor = True
        Me.txtCUO_CANTIDAD.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_CANTIDAD.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_CANTIDAD.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_CANTIDAD.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_CANTIDAD.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_CANTIDAD.A_Formato = "#,##0"
        Me.txtCUO_CANTIDAD.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_CANTIDAD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_CANTIDAD.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_CANTIDAD.Location = New System.Drawing.Point(9, 37)
        Me.txtCUO_CANTIDAD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_CANTIDAD.MaxLength = 4
        Me.txtCUO_CANTIDAD.Name = "txtCUO_CANTIDAD"
        Me.txtCUO_CANTIDAD.Size = New System.Drawing.Size(38, 23)
        Me.txtCUO_CANTIDAD.TabIndex = 149
        Me.txtCUO_CANTIDAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(6, 19)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(41, 15)
        Me.Label12.TabIndex = 151
        Me.Label12.Text = "Cuotas"
        '
        'TabPage1
        '
        Me.TabPage1.Location = New System.Drawing.Point(4, 24)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(934, 527)
        Me.TabPage1.TabIndex = 1
        Me.TabPage1.Text = "TabPage1"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'frmCUOTASGenerar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(942, 601)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCUOTASGenerar"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Generar Cuotas"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        Me.grpCuotasFijas.ResumeLayout(False)
        CType(Me.dgCuotas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpALU.ResumeLayout(False)
        Me.grpALU.PerformLayout()
        CType(Me.cmdNinguno, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmdTodos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgALU, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpCuotasFlexibles.ResumeLayout(False)
        Me.grpCuotasFlexibles.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents cboCUO_COL_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents grpALU As System.Windows.Forms.GroupBox
    Friend WithEvents dgALU As System.Windows.Forms.DataGridView
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cboCUO_CON_ID As ABMControles.ComboBoxBase
    Friend WithEvents cmdTodos As System.Windows.Forms.PictureBox
    Friend WithEvents cmdNinguno As System.Windows.Forms.PictureBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_SENA As ABMControles.TextBoxDouble
    Friend WithEvents lblCuotas As System.Windows.Forms.Label
    Friend WithEvents grpCuotasFijas As System.Windows.Forms.GroupBox
    Friend WithEvents dgCuotas As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_TOTAL As ABMControles.TextBoxDouble
    Friend WithEvents cmdAgregar As System.Windows.Forms.Button
    Friend WithEvents cmdEliminar As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_SALDO As ABMControles.TextBoxDouble
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtCUO_SUMA As ABMControles.TextBoxDouble
    Friend WithEvents grpCuotasFlexibles As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_DESDE As ABMControles.TextBoxMMYYYY
    Friend WithEvents txtCUO_CANTIDAD As ABMControles.TextBoxLong
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents cALU_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cALU_NUMERO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cboALU_TIPO As ABMControles.ComboBoxBase
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
End Class
