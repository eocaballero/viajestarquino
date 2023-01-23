<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOBROSGet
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
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.txtCOB_AJUSTE = New ABMControles.TextBoxDouble
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtCOB_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtCOB_FECHA = New ABMControles.TextBoxDate
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtTotal = New ABMControles.TextBoxDouble
        Me.Label13 = New System.Windows.Forms.Label
        Me.lblCuotas = New System.Windows.Forms.Label
        Me.grpCuotas = New System.Windows.Forms.GroupBox
        Me.lblCOB_IMPORTE = New System.Windows.Forms.Label
        Me.dgCUO = New System.Windows.Forms.DataGridView
        Me.cCUO_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cALU_NUMERO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cCUO_SALDO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cCOBD_IMPORTE = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Label3 = New System.Windows.Forms.Label
        Me.cboColegio = New ABMControles.ComboBoxBase
        Me.Label2 = New System.Windows.Forms.Label
        Me.cboCOB_ALU_ID = New ABMControles.ComboBoxCompuesto
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        Me.grpCuotas.SuspendLayout()
        CType(Me.dgCUO, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 428)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(756, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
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
        Me.cmdCancelar.ImeMode = System.Windows.Forms.ImeMode.NoControl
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
        Me.Panel2.Size = New System.Drawing.Size(756, 428)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(756, 428)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.txtCOB_AJUSTE)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.txtCOB_OBSERVACIONES)
        Me.pagDatos.Controls.Add(Me.Label16)
        Me.pagDatos.Controls.Add(Me.txtCOB_FECHA)
        Me.pagDatos.Controls.Add(Me.Label11)
        Me.pagDatos.Controls.Add(Me.txtTotal)
        Me.pagDatos.Controls.Add(Me.Label13)
        Me.pagDatos.Controls.Add(Me.lblCuotas)
        Me.pagDatos.Controls.Add(Me.grpCuotas)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.cboColegio)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.cboCOB_ALU_ID)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(748, 402)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Registrar Cobro"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'txtCOB_AJUSTE
        '
        Me.txtCOB_AJUSTE.A_AutoCompleteTextos = Nothing
        Me.txtCOB_AJUSTE.A_AutoCompleteValores = Nothing
        Me.txtCOB_AJUSTE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOB_AJUSTE.A_CambiarColor = True
        Me.txtCOB_AJUSTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOB_AJUSTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOB_AJUSTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOB_AJUSTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOB_AJUSTE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOB_AJUSTE.A_Formato = "#,##0.00"
        Me.txtCOB_AJUSTE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOB_AJUSTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOB_AJUSTE.ForeColor = System.Drawing.Color.Black
        Me.txtCOB_AJUSTE.Location = New System.Drawing.Point(7, 374)
        Me.txtCOB_AJUSTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOB_AJUSTE.MaxLength = 8
        Me.txtCOB_AJUSTE.Name = "txtCOB_AJUSTE"
        Me.txtCOB_AJUSTE.Size = New System.Drawing.Size(75, 21)
        Me.txtCOB_AJUSTE.TabIndex = 140
        Me.txtCOB_AJUSTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(4, 356)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(43, 13)
        Me.Label4.TabIndex = 141
        Me.Label4.Text = "Ajuste"
        '
        'txtCOB_OBSERVACIONES
        '
        Me.txtCOB_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtCOB_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtCOB_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtCOB_OBSERVACIONES.A_CambiarColor = True
        Me.txtCOB_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOB_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOB_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOB_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOB_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOB_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCOB_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOB_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCOB_OBSERVACIONES.Location = New System.Drawing.Point(218, 321)
        Me.txtCOB_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOB_OBSERVACIONES.MaxLength = 32000
        Me.txtCOB_OBSERVACIONES.Multiline = True
        Me.txtCOB_OBSERVACIONES.Name = "txtCOB_OBSERVACIONES"
        Me.txtCOB_OBSERVACIONES.Size = New System.Drawing.Size(522, 74)
        Me.txtCOB_OBSERVACIONES.TabIndex = 138
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(215, 303)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(91, 13)
        Me.Label16.TabIndex = 139
        Me.Label16.Text = "Observaciones"
        '
        'txtCOB_FECHA
        '
        Me.txtCOB_FECHA.A_AutoCompleteTextos = Nothing
        Me.txtCOB_FECHA.A_AutoCompleteValores = Nothing
        Me.txtCOB_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOB_FECHA.A_CambiarColor = True
        Me.txtCOB_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOB_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOB_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOB_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOB_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOB_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOB_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOB_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtCOB_FECHA.Location = New System.Drawing.Point(7, 321)
        Me.txtCOB_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOB_FECHA.MaxLength = 10
        Me.txtCOB_FECHA.Name = "txtCOB_FECHA"
        Me.txtCOB_FECHA.Size = New System.Drawing.Size(75, 21)
        Me.txtCOB_FECHA.TabIndex = 134
        Me.txtCOB_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(4, 303)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(79, 13)
        Me.Label11.TabIndex = 137
        Me.Label11.Text = "Fecha Cobro"
        '
        'txtTotal
        '
        Me.txtTotal.A_AutoCompleteTextos = Nothing
        Me.txtTotal.A_AutoCompleteValores = Nothing
        Me.txtTotal.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtTotal.A_CambiarColor = True
        Me.txtTotal.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtTotal.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtTotal.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtTotal.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtTotal.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtTotal.A_Formato = "#,##0.00"
        Me.txtTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtTotal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtTotal.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.ForeColor = System.Drawing.Color.Black
        Me.txtTotal.Location = New System.Drawing.Point(92, 365)
        Me.txtTotal.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtTotal.MaxLength = 8
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(116, 30)
        Me.txtTotal.TabIndex = 135
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(89, 349)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(87, 13)
        Me.Label13.TabIndex = 136
        Me.Label13.Text = "Imp. Cobrado"
        '
        'lblCuotas
        '
        Me.lblCuotas.AutoSize = True
        Me.lblCuotas.Location = New System.Drawing.Point(4, 65)
        Me.lblCuotas.Name = "lblCuotas"
        Me.lblCuotas.Size = New System.Drawing.Size(47, 13)
        Me.lblCuotas.TabIndex = 104
        Me.lblCuotas.Text = "Cuotas"
        '
        'grpCuotas
        '
        Me.grpCuotas.Controls.Add(Me.lblCOB_IMPORTE)
        Me.grpCuotas.Controls.Add(Me.dgCUO)
        Me.grpCuotas.Location = New System.Drawing.Point(7, 74)
        Me.grpCuotas.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.grpCuotas.Name = "grpCuotas"
        Me.grpCuotas.Size = New System.Drawing.Size(733, 215)
        Me.grpCuotas.TabIndex = 103
        Me.grpCuotas.TabStop = False
        '
        'lblCOB_IMPORTE
        '
        Me.lblCOB_IMPORTE.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCOB_IMPORTE.Location = New System.Drawing.Point(621, 191)
        Me.lblCOB_IMPORTE.Name = "lblCOB_IMPORTE"
        Me.lblCOB_IMPORTE.Size = New System.Drawing.Size(106, 21)
        Me.lblCOB_IMPORTE.TabIndex = 138
        Me.lblCOB_IMPORTE.Text = "0,00"
        Me.lblCOB_IMPORTE.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'dgCUO
        '
        Me.dgCUO.AllowUserToAddRows = False
        Me.dgCUO.AllowUserToDeleteRows = False
        Me.dgCUO.AllowUserToResizeRows = False
        Me.dgCUO.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgCUO.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.dgCUO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgCUO.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cCUO_ID, Me.Column1, Me.Column3, Me.cALU_NUMERO, Me.Column4, Me.Column5, Me.Column6, Me.Column7, Me.cCUO_SALDO, Me.cCOBD_IMPORTE})
        Me.dgCUO.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgCUO.Location = New System.Drawing.Point(5, 14)
        Me.dgCUO.Margin = New System.Windows.Forms.Padding(0)
        Me.dgCUO.MultiSelect = False
        Me.dgCUO.Name = "dgCUO"
        Me.dgCUO.RowHeadersVisible = False
        Me.dgCUO.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgCUO.Size = New System.Drawing.Size(722, 173)
        Me.dgCUO.TabIndex = 2
        '
        'cCUO_ID
        '
        Me.cCUO_ID.DataPropertyName = "CUO_ID"
        Me.cCUO_ID.HeaderText = "ID"
        Me.cCUO_ID.Name = "cCUO_ID"
        Me.cCUO_ID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cCUO_ID.Visible = False
        Me.cCUO_ID.Width = 5
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "CUO_NUMERO"
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle12.Format = "N0"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle12
        Me.Column1.HeaderText = "CUOTA"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "CUO_VENCIMIENTO1"
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle13.Format = "d"
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle13
        Me.Column3.HeaderText = "1º VENC"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Width = 75
        '
        'cALU_NUMERO
        '
        Me.cALU_NUMERO.DataPropertyName = "CUO_IMPORTE1"
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle14.Format = "N2"
        Me.cALU_NUMERO.DefaultCellStyle = DataGridViewCellStyle14
        Me.cALU_NUMERO.HeaderText = ""
        Me.cALU_NUMERO.Name = "cALU_NUMERO"
        Me.cALU_NUMERO.ReadOnly = True
        Me.cALU_NUMERO.Width = 75
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "CUO_VENCIMIENTO2"
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle15.Format = "d"
        Me.Column4.DefaultCellStyle = DataGridViewCellStyle15
        Me.Column4.HeaderText = "2º VENC"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 75
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "CUO_IMPORTE2"
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle16.Format = "N2"
        Me.Column5.DefaultCellStyle = DataGridViewCellStyle16
        Me.Column5.HeaderText = ""
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 75
        '
        'Column6
        '
        Me.Column6.DataPropertyName = "CUO_VENCIMIENTO3"
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle17.Format = "d"
        Me.Column6.DefaultCellStyle = DataGridViewCellStyle17
        Me.Column6.HeaderText = "3º VENC"
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        Me.Column6.Width = 75
        '
        'Column7
        '
        Me.Column7.DataPropertyName = "CUO_IMPORTE3"
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle18.Format = "N2"
        Me.Column7.DefaultCellStyle = DataGridViewCellStyle18
        Me.Column7.HeaderText = ""
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        Me.Column7.Width = 75
        '
        'cCUO_SALDO
        '
        Me.cCUO_SALDO.DataPropertyName = "CUO_SALDO"
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle19.Format = "N2"
        Me.cCUO_SALDO.DefaultCellStyle = DataGridViewCellStyle19
        Me.cCUO_SALDO.HeaderText = "SALDO"
        Me.cCUO_SALDO.Name = "cCUO_SALDO"
        Me.cCUO_SALDO.ReadOnly = True
        Me.cCUO_SALDO.Width = 75
        '
        'cCOBD_IMPORTE
        '
        Me.cCOBD_IMPORTE.DataPropertyName = "COBD_IMPORTE"
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle20.Format = "N2"
        Me.cCOBD_IMPORTE.DefaultCellStyle = DataGridViewCellStyle20
        Me.cCOBD_IMPORTE.HeaderText = "COBRO"
        Me.cCOBD_IMPORTE.Name = "cCOBD_IMPORTE"
        Me.cCOBD_IMPORTE.Width = 75
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label3.Location = New System.Drawing.Point(4, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Colegio"
        '
        'cboColegio
        '
        Me.cboColegio.A_BackColor = System.Drawing.Color.White
        Me.cboColegio.A_CambiarColor = True
        Me.cboColegio.A_CampoMostrar = "COL_NOMBRE"
        Me.cboColegio.A_CampoValor = "COL_ID"
        Me.cboColegio.A_ComprobarExistencia = True
        Me.cboColegio.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboColegio.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboColegio.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboColegio.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboColegio.A_ForeColor = System.Drawing.Color.Black
        Me.cboColegio.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboColegio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboColegio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboColegio.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.cboColegio.DisplayMember = "COL_NOMBRE"
        Me.cboColegio.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.cboColegio.FormattingEnabled = True
        Me.cboColegio.Location = New System.Drawing.Point(7, 30)
        Me.cboColegio.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboColegio.Name = "cboColegio"
        Me.cboColegio.Size = New System.Drawing.Size(218, 21)
        Me.cboColegio.TabIndex = 0
        Me.cboColegio.ValueMember = "COL_ID"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(232, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Alumno"
        '
        'cboCOB_ALU_ID
        '
        Me.cboCOB_ALU_ID.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCOB_ALU_ID.A_CampoMostrar = "ALU_NOMBRE"
        Me.cboCOB_ALU_ID.A_CampoTexto = "ALU_ID"
        Me.cboCOB_ALU_ID.A_CampoValor = "ALU_ID"
        Me.cboCOB_ALU_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCOB_ALU_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCOB_ALU_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCOB_ALU_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCOB_ALU_ID.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCOB_ALU_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCOB_ALU_ID.A_Texto_Numerico = True
        Me.cboCOB_ALU_ID.A_TextoAncho = 100
        Me.cboCOB_ALU_ID.A_TextoMaxLength = 8
        Me.cboCOB_ALU_ID.A_TextoVisible = False
        Me.cboCOB_ALU_ID.BackColor = System.Drawing.Color.Transparent
        Me.cboCOB_ALU_ID.Location = New System.Drawing.Point(235, 30)
        Me.cboCOB_ALU_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCOB_ALU_ID.Name = "cboCOB_ALU_ID"
        Me.cboCOB_ALU_ID.SelectedIndex = -1
        Me.cboCOB_ALU_ID.Size = New System.Drawing.Size(505, 23)
        Me.cboCOB_ALU_ID.TabIndex = 1
        '
        'frmCOBROSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(756, 474)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCOBROSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Registrar Cobro"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        Me.grpCuotas.ResumeLayout(False)
        CType(Me.dgCUO, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cboCOB_ALU_ID As ABMControles.ComboBoxCompuesto
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cboColegio As ABMControles.ComboBoxBase
    Friend WithEvents lblCuotas As System.Windows.Forms.Label
    Friend WithEvents grpCuotas As System.Windows.Forms.GroupBox
    Friend WithEvents dgCUO As System.Windows.Forms.DataGridView
    Friend WithEvents txtCOB_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtCOB_FECHA As ABMControles.TextBoxDate
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtTotal As ABMControles.TextBoxDouble
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents lblCOB_IMPORTE As System.Windows.Forms.Label
    Friend WithEvents txtCOB_AJUSTE As ABMControles.TextBoxDouble
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents cCUO_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cALU_NUMERO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cCUO_SALDO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cCOBD_IMPORTE As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
