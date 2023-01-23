<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOMPRAS_PAGOSGet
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.cmdProveedor = New System.Windows.Forms.Button
        Me.Label4 = New System.Windows.Forms.Label
        Me.grpPago = New System.Windows.Forms.GroupBox
        Me.txtPAG_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtPAG_SALDO = New ABMControles.TextBoxDouble
        Me.lblSaldo = New System.Windows.Forms.Label
        Me.txtPAG_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtPRO_DEUDA = New ABMControles.TextBoxDouble
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtPAG_FECHA = New ABMControles.TextBoxDate
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.cmdSubir = New System.Windows.Forms.Button
        Me.cmdBajar = New System.Windows.Forms.Button
        Me.dgDetalle = New System.Windows.Forms.DataGridView
        Me.cboPAG_PRO_ID = New ABMControles.ComboBoxBase
        Me.Label5 = New System.Windows.Forms.Label
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cPAGD_TOTAL = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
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
        Me.Panel1.Size = New System.Drawing.Size(522, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(304, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(410, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(522, 649)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(522, 649)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.cmdProveedor)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.grpPago)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.GroupBox1)
        Me.pagDatos.Controls.Add(Me.cboPAG_PRO_ID)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(514, 621)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Pago"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'cmdProveedor
        '
        Me.cmdProveedor.Image = Global.winViajes.My.Resources.Resources.Ver16
        Me.cmdProveedor.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdProveedor.Location = New System.Drawing.Point(479, 32)
        Me.cmdProveedor.Name = "cmdProveedor"
        Me.cmdProveedor.Size = New System.Drawing.Size(27, 23)
        Me.cmdProveedor.TabIndex = 4
        Me.cmdProveedor.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 423)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 15)
        Me.Label4.TabIndex = 48
        Me.Label4.Text = "Detalle del Pago"
        '
        'grpPago
        '
        Me.grpPago.Controls.Add(Me.txtPAG_OBSERVACIONES)
        Me.grpPago.Controls.Add(Me.Label9)
        Me.grpPago.Controls.Add(Me.txtPAG_SALDO)
        Me.grpPago.Controls.Add(Me.lblSaldo)
        Me.grpPago.Controls.Add(Me.txtPAG_IMPORTE)
        Me.grpPago.Controls.Add(Me.Label6)
        Me.grpPago.Controls.Add(Me.txtPRO_DEUDA)
        Me.grpPago.Controls.Add(Me.Label3)
        Me.grpPago.Controls.Add(Me.txtPAG_FECHA)
        Me.grpPago.Controls.Add(Me.Label2)
        Me.grpPago.Location = New System.Drawing.Point(11, 433)
        Me.grpPago.Margin = New System.Windows.Forms.Padding(3, 0, 3, 14)
        Me.grpPago.Name = "grpPago"
        Me.grpPago.Padding = New System.Windows.Forms.Padding(7, 0, 7, 3)
        Me.grpPago.Size = New System.Drawing.Size(495, 179)
        Me.grpPago.TabIndex = 47
        Me.grpPago.TabStop = False
        '
        'txtPAG_OBSERVACIONES
        '
        Me.txtPAG_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtPAG_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAG_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAG_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAG_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAG_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtPAG_OBSERVACIONES.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPAG_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPAG_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAG_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPAG_OBSERVACIONES.Location = New System.Drawing.Point(7, 89)
        Me.txtPAG_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAG_OBSERVACIONES.MaxLength = 32000
        Me.txtPAG_OBSERVACIONES.Multiline = True
        Me.txtPAG_OBSERVACIONES.Name = "txtPAG_OBSERVACIONES"
        Me.txtPAG_OBSERVACIONES.Size = New System.Drawing.Size(478, 79)
        Me.txtPAG_OBSERVACIONES.TabIndex = 8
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
        'txtPAG_SALDO
        '
        Me.txtPAG_SALDO.A_BackColor = System.Drawing.Color.White
        Me.txtPAG_SALDO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAG_SALDO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAG_SALDO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAG_SALDO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAG_SALDO.A_ForeColor = System.Drawing.Color.Black
        Me.txtPAG_SALDO.A_Formato = "#,##0.00"
        Me.txtPAG_SALDO.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPAG_SALDO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAG_SALDO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPAG_SALDO.Location = New System.Drawing.Point(410, 34)
        Me.txtPAG_SALDO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAG_SALDO.MaxLength = 100
        Me.txtPAG_SALDO.Name = "txtPAG_SALDO"
        Me.txtPAG_SALDO.ReadOnly = True
        Me.txtPAG_SALDO.Size = New System.Drawing.Size(75, 23)
        Me.txtPAG_SALDO.TabIndex = 7
        Me.txtPAG_SALDO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblSaldo
        '
        Me.lblSaldo.AutoSize = True
        Me.lblSaldo.Location = New System.Drawing.Point(407, 16)
        Me.lblSaldo.Name = "lblSaldo"
        Me.lblSaldo.Size = New System.Drawing.Size(36, 15)
        Me.lblSaldo.TabIndex = 39
        Me.lblSaldo.Text = "Saldo"
        '
        'txtPAG_IMPORTE
        '
        Me.txtPAG_IMPORTE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPAG_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAG_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAG_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAG_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAG_IMPORTE.A_ForeColor = System.Drawing.Color.Black
        Me.txtPAG_IMPORTE.A_Formato = "#,##0.00"
        Me.txtPAG_IMPORTE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPAG_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAG_IMPORTE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPAG_IMPORTE.Location = New System.Drawing.Point(92, 34)
        Me.txtPAG_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAG_IMPORTE.MaxLength = 100
        Me.txtPAG_IMPORTE.Name = "txtPAG_IMPORTE"
        Me.txtPAG_IMPORTE.Size = New System.Drawing.Size(75, 23)
        Me.txtPAG_IMPORTE.TabIndex = 6
        Me.txtPAG_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(89, 16)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(43, 15)
        Me.Label6.TabIndex = 37
        Me.Label6.Text = "Pagado"
        '
        'txtPRO_DEUDA
        '
        Me.txtPRO_DEUDA.A_BackColor = System.Drawing.Color.White
        Me.txtPRO_DEUDA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPRO_DEUDA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPRO_DEUDA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPRO_DEUDA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPRO_DEUDA.A_ForeColor = System.Drawing.Color.Black
        Me.txtPRO_DEUDA.A_Formato = "#,##0.00"
        Me.txtPRO_DEUDA.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtPRO_DEUDA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPRO_DEUDA.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtPRO_DEUDA.Location = New System.Drawing.Point(325, 34)
        Me.txtPRO_DEUDA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPRO_DEUDA.MaxLength = 100
        Me.txtPRO_DEUDA.Name = "txtPRO_DEUDA"
        Me.txtPRO_DEUDA.ReadOnly = True
        Me.txtPRO_DEUDA.Size = New System.Drawing.Size(75, 23)
        Me.txtPRO_DEUDA.TabIndex = 5
        Me.txtPRO_DEUDA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(322, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(68, 15)
        Me.Label3.TabIndex = 35
        Me.Label3.Text = "Deuda Total"
        '
        'txtPAG_FECHA
        '
        Me.txtPAG_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPAG_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAG_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAG_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAG_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAG_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPAG_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPAG_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAG_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtPAG_FECHA.Location = New System.Drawing.Point(7, 34)
        Me.txtPAG_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAG_FECHA.MaxLength = 10
        Me.txtPAG_FECHA.Name = "txtPAG_FECHA"
        Me.txtPAG_FECHA.ReadOnly = True
        Me.txtPAG_FECHA.Size = New System.Drawing.Size(75, 23)
        Me.txtPAG_FECHA.TabIndex = 2
        Me.txtPAG_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(4, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(37, 15)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Fecha"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 15)
        Me.Label1.TabIndex = 46
        Me.Label1.Text = "Detalle de la deuda"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdSubir)
        Me.GroupBox1.Controls.Add(Me.cmdBajar)
        Me.GroupBox1.Controls.Add(Me.dgDetalle)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 79)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 0, 3, 14)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 0, 7, 3)
        Me.GroupBox1.Size = New System.Drawing.Size(495, 330)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        '
        'cmdSubir
        '
        Me.cmdSubir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cmdSubir.Image = Global.winViajes.My.Resources.Resources.Subir2_16
        Me.cmdSubir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdSubir.Location = New System.Drawing.Point(7, 295)
        Me.cmdSubir.Name = "cmdSubir"
        Me.cmdSubir.Size = New System.Drawing.Size(27, 29)
        Me.cmdSubir.TabIndex = 4
        Me.cmdSubir.UseVisualStyleBackColor = True
        '
        'cmdBajar
        '
        Me.cmdBajar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cmdBajar.Image = Global.winViajes.My.Resources.Resources.Bajar2_16
        Me.cmdBajar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdBajar.Location = New System.Drawing.Point(40, 295)
        Me.cmdBajar.Name = "cmdBajar"
        Me.cmdBajar.Size = New System.Drawing.Size(27, 29)
        Me.cmdBajar.TabIndex = 5
        Me.cmdBajar.UseVisualStyleBackColor = True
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
        Me.dgDetalle.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column5, Me.Column1, Me.cPAGD_TOTAL, Me.Column2, Me.Column3})
        Me.dgDetalle.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgDetalle.Location = New System.Drawing.Point(7, 16)
        Me.dgDetalle.Margin = New System.Windows.Forms.Padding(0)
        Me.dgDetalle.MultiSelect = False
        Me.dgDetalle.Name = "dgDetalle"
        Me.dgDetalle.ReadOnly = True
        Me.dgDetalle.RowHeadersVisible = False
        Me.dgDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDetalle.Size = New System.Drawing.Size(481, 276)
        Me.dgDetalle.TabIndex = 0
        '
        'cboPAG_PRO_ID
        '
        Me.cboPAG_PRO_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboPAG_PRO_ID.A_CampoMostrar = "PRO_NOMBRE"
        Me.cboPAG_PRO_ID.A_CampoValor = "PRO_ID"
        Me.cboPAG_PRO_ID.A_ComprobarExistencia = True
        Me.cboPAG_PRO_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboPAG_PRO_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboPAG_PRO_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboPAG_PRO_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboPAG_PRO_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboPAG_PRO_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboPAG_PRO_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPAG_PRO_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPAG_PRO_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboPAG_PRO_ID.DisplayMember = "PRO_NOMBRE"
        Me.cboPAG_PRO_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboPAG_PRO_ID.FormattingEnabled = True
        Me.cboPAG_PRO_ID.Location = New System.Drawing.Point(11, 32)
        Me.cboPAG_PRO_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboPAG_PRO_ID.Name = "cboPAG_PRO_ID"
        Me.cboPAG_PRO_ID.Size = New System.Drawing.Size(462, 23)
        Me.cboPAG_PRO_ID.TabIndex = 0
        Me.cboPAG_PRO_ID.ValueMember = "PRO_ID"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 14)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 15)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "Proveedor"
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "COM_FECHA"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "d"
        Me.Column5.DefaultCellStyle = DataGridViewCellStyle1
        Me.Column5.HeaderText = "F.COM."
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 75
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "COM_COMPROBANTE"
        Me.Column1.HeaderText = "COMPROBANTE"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column1.Width = 150
        '
        'cPAGD_TOTAL
        '
        Me.cPAGD_TOTAL.DataPropertyName = "COM_IMPORTE"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        Me.cPAGD_TOTAL.DefaultCellStyle = DataGridViewCellStyle2
        Me.cPAGD_TOTAL.HeaderText = "IMPORTE"
        Me.cPAGD_TOTAL.Name = "cPAGD_TOTAL"
        Me.cPAGD_TOTAL.ReadOnly = True
        Me.cPAGD_TOTAL.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cPAGD_TOTAL.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.cPAGD_TOTAL.Width = 75
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "COM_SALDO"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column2.HeaderText = "SALDO"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column2.Width = 75
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "PAGD_IMPORTE"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle4
        Me.Column3.HeaderText = "PAGADO"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Width = 75
        '
        'frmCOMPRAS_PAGOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(522, 695)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCOMPRAS_PAGOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pago"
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
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtPRO_DEUDA As ABMControles.TextBoxDouble
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtPAG_FECHA As ABMControles.TextBoxDate
    Friend WithEvents cboPAG_PRO_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgDetalle As System.Windows.Forms.DataGridView
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents grpPago As System.Windows.Forms.GroupBox
    Friend WithEvents txtPAG_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtPAG_SALDO As ABMControles.TextBoxDouble
    Friend WithEvents lblSaldo As System.Windows.Forms.Label
    Friend WithEvents txtPAG_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cmdProveedor As System.Windows.Forms.Button
    Friend WithEvents cmdSubir As System.Windows.Forms.Button
    Friend WithEvents cmdBajar As System.Windows.Forms.Button
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cPAGD_TOTAL As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
