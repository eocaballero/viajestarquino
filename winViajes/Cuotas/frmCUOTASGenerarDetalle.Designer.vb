<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCUOTASGenerarDetalle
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.V = New System.Windows.Forms.TabPage
        Me.dgDatos = New System.Windows.Forms.DataGridView
        Me.chkEscalonadas = New System.Windows.Forms.CheckBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtTotal = New ABMControles.TextBoxDouble
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtAjuste = New ABMControles.TextBoxDouble
        Me.rbSaldo = New System.Windows.Forms.RadioButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtSaldo = New ABMControles.TextBoxDouble
        Me.rbCuota = New System.Windows.Forms.RadioButton
        Me.rbTotal = New System.Windows.Forms.RadioButton
        Me.txtCUO_VENC3 = New ABMControles.TextBoxLong
        Me.txtCUO_VENC2 = New ABMControles.TextBoxLong
        Me.txtCUO_VENC1 = New ABMControles.TextBoxLong
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtCUO_IMPORTE3 = New ABMControles.TextBoxDouble
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtCUO_IMPORTE2 = New ABMControles.TextBoxDouble
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtCUO_IMPORTE1 = New ABMControles.TextBoxDouble
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtCUO_DESDE = New ABMControles.TextBoxMMYYYY
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCUO_TOTAL = New ABMControles.TextBoxDouble
        Me.txtCUO_CANTIDAD = New ABMControles.TextBoxLong
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtCUO_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label12 = New System.Windows.Forms.Label
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cCUO_SALDO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.V.SuspendLayout()
        CType(Me.dgDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 605)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(501, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(283, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(389, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(501, 605)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.V)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(501, 605)
        Me.TabControl1.TabIndex = 0
        '
        'V
        '
        Me.V.Controls.Add(Me.dgDatos)
        Me.V.Controls.Add(Me.chkEscalonadas)
        Me.V.Controls.Add(Me.Label3)
        Me.V.Controls.Add(Me.txtTotal)
        Me.V.Controls.Add(Me.Label4)
        Me.V.Controls.Add(Me.txtAjuste)
        Me.V.Controls.Add(Me.rbSaldo)
        Me.V.Controls.Add(Me.Label1)
        Me.V.Controls.Add(Me.txtSaldo)
        Me.V.Controls.Add(Me.rbCuota)
        Me.V.Controls.Add(Me.rbTotal)
        Me.V.Controls.Add(Me.txtCUO_VENC3)
        Me.V.Controls.Add(Me.txtCUO_VENC2)
        Me.V.Controls.Add(Me.txtCUO_VENC1)
        Me.V.Controls.Add(Me.Label9)
        Me.V.Controls.Add(Me.Label10)
        Me.V.Controls.Add(Me.txtCUO_IMPORTE3)
        Me.V.Controls.Add(Me.Label11)
        Me.V.Controls.Add(Me.Label13)
        Me.V.Controls.Add(Me.txtCUO_IMPORTE2)
        Me.V.Controls.Add(Me.Label14)
        Me.V.Controls.Add(Me.Label15)
        Me.V.Controls.Add(Me.txtCUO_IMPORTE1)
        Me.V.Controls.Add(Me.Label6)
        Me.V.Controls.Add(Me.txtCUO_DESDE)
        Me.V.Controls.Add(Me.Label2)
        Me.V.Controls.Add(Me.txtCUO_TOTAL)
        Me.V.Controls.Add(Me.txtCUO_CANTIDAD)
        Me.V.Controls.Add(Me.Label5)
        Me.V.Controls.Add(Me.txtCUO_IMPORTE)
        Me.V.Controls.Add(Me.Label12)
        Me.V.Location = New System.Drawing.Point(4, 24)
        Me.V.Name = "V"
        Me.V.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.V.Size = New System.Drawing.Size(493, 577)
        Me.V.TabIndex = 0
        Me.V.Text = "Cuotas a Generar"
        Me.V.UseVisualStyleBackColor = True
        '
        'dgDatos
        '
        Me.dgDatos.AllowUserToAddRows = False
        Me.dgDatos.AllowUserToDeleteRows = False
        Me.dgDatos.AllowUserToResizeRows = False
        Me.dgDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgDatos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column5, Me.cCUO_SALDO})
        Me.dgDatos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgDatos.Location = New System.Drawing.Point(285, 300)
        Me.dgDatos.Margin = New System.Windows.Forms.Padding(0)
        Me.dgDatos.Name = "dgDatos"
        Me.dgDatos.ReadOnly = True
        Me.dgDatos.RowHeadersVisible = False
        Me.dgDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDatos.Size = New System.Drawing.Size(200, 260)
        Me.dgDatos.TabIndex = 165
        '
        'chkEscalonadas
        '
        Me.chkEscalonadas.AutoSize = True
        Me.chkEscalonadas.Location = New System.Drawing.Point(107, 265)
        Me.chkEscalonadas.Name = "chkEscalonadas"
        Me.chkEscalonadas.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkEscalonadas.Size = New System.Drawing.Size(168, 19)
        Me.chkEscalonadas.TabIndex = 164
        Me.chkEscalonadas.Text = "Generar cuotas escalonadas"
        Me.chkEscalonadas.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(372, 245)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(116, 15)
        Me.Label3.TabIndex = 163
        Me.Label3.Text = "Importe total del plan"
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
        Me.txtTotal.ForeColor = System.Drawing.Color.Black
        Me.txtTotal.Location = New System.Drawing.Point(375, 263)
        Me.txtTotal.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtTotal.MaxLength = 8
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(110, 23)
        Me.txtTotal.TabIndex = 162
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(282, 245)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 15)
        Me.Label4.TabIndex = 161
        Me.Label4.Text = "Ajuste mensual"
        '
        'txtAjuste
        '
        Me.txtAjuste.A_AutoCompleteTextos = Nothing
        Me.txtAjuste.A_AutoCompleteValores = Nothing
        Me.txtAjuste.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtAjuste.A_CambiarColor = True
        Me.txtAjuste.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtAjuste.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtAjuste.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtAjuste.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtAjuste.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtAjuste.A_Formato = "#,##0.00"
        Me.txtAjuste.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtAjuste.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtAjuste.ForeColor = System.Drawing.Color.Black
        Me.txtAjuste.Location = New System.Drawing.Point(285, 263)
        Me.txtAjuste.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtAjuste.MaxLength = 8
        Me.txtAjuste.Name = "txtAjuste"
        Me.txtAjuste.Size = New System.Drawing.Size(75, 23)
        Me.txtAjuste.TabIndex = 160
        Me.txtAjuste.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'rbSaldo
        '
        Me.rbSaldo.AutoSize = True
        Me.rbSaldo.Location = New System.Drawing.Point(382, 37)
        Me.rbSaldo.Name = "rbSaldo"
        Me.rbSaldo.Size = New System.Drawing.Size(14, 13)
        Me.rbSaldo.TabIndex = 159
        Me.rbSaldo.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(394, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(36, 15)
        Me.Label1.TabIndex = 158
        Me.Label1.Text = "Saldo"
        '
        'txtSaldo
        '
        Me.txtSaldo.A_AutoCompleteTextos = Nothing
        Me.txtSaldo.A_AutoCompleteValores = Nothing
        Me.txtSaldo.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtSaldo.A_CambiarColor = True
        Me.txtSaldo.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtSaldo.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtSaldo.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtSaldo.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtSaldo.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtSaldo.A_Formato = "#,##0.00"
        Me.txtSaldo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtSaldo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtSaldo.ForeColor = System.Drawing.Color.Black
        Me.txtSaldo.Location = New System.Drawing.Point(397, 32)
        Me.txtSaldo.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtSaldo.MaxLength = 8
        Me.txtSaldo.Name = "txtSaldo"
        Me.txtSaldo.ReadOnly = True
        Me.txtSaldo.Size = New System.Drawing.Size(88, 23)
        Me.txtSaldo.TabIndex = 12
        Me.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'rbCuota
        '
        Me.rbCuota.AutoSize = True
        Me.rbCuota.Location = New System.Drawing.Point(70, 147)
        Me.rbCuota.Name = "rbCuota"
        Me.rbCuota.Size = New System.Drawing.Size(14, 13)
        Me.rbCuota.TabIndex = 4
        Me.rbCuota.UseVisualStyleBackColor = True
        '
        'rbTotal
        '
        Me.rbTotal.AutoSize = True
        Me.rbTotal.Checked = True
        Me.rbTotal.Location = New System.Drawing.Point(99, 37)
        Me.rbTotal.Name = "rbTotal"
        Me.rbTotal.Size = New System.Drawing.Size(14, 13)
        Me.rbTotal.TabIndex = 1
        Me.rbTotal.TabStop = True
        Me.rbTotal.UseVisualStyleBackColor = True
        '
        'txtCUO_VENC3
        '
        Me.txtCUO_VENC3.A_AutoCompleteTextos = Nothing
        Me.txtCUO_VENC3.A_AutoCompleteValores = Nothing
        Me.txtCUO_VENC3.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_VENC3.A_CambiarColor = True
        Me.txtCUO_VENC3.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_VENC3.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_VENC3.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_VENC3.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_VENC3.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_VENC3.A_Formato = "#,##0"
        Me.txtCUO_VENC3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_VENC3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_VENC3.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_VENC3.Location = New System.Drawing.Point(360, 197)
        Me.txtCUO_VENC3.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_VENC3.MaxLength = 4
        Me.txtCUO_VENC3.Name = "txtCUO_VENC3"
        Me.txtCUO_VENC3.Size = New System.Drawing.Size(38, 23)
        Me.txtCUO_VENC3.TabIndex = 10
        Me.txtCUO_VENC3.Text = "28"
        Me.txtCUO_VENC3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCUO_VENC2
        '
        Me.txtCUO_VENC2.A_AutoCompleteTextos = Nothing
        Me.txtCUO_VENC2.A_AutoCompleteValores = Nothing
        Me.txtCUO_VENC2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_VENC2.A_CambiarColor = True
        Me.txtCUO_VENC2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_VENC2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_VENC2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_VENC2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_VENC2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_VENC2.A_Formato = "#,##0"
        Me.txtCUO_VENC2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_VENC2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_VENC2.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_VENC2.Location = New System.Drawing.Point(227, 197)
        Me.txtCUO_VENC2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_VENC2.MaxLength = 4
        Me.txtCUO_VENC2.Name = "txtCUO_VENC2"
        Me.txtCUO_VENC2.Size = New System.Drawing.Size(38, 23)
        Me.txtCUO_VENC2.TabIndex = 8
        Me.txtCUO_VENC2.Text = "20"
        Me.txtCUO_VENC2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCUO_VENC1
        '
        Me.txtCUO_VENC1.A_AutoCompleteTextos = Nothing
        Me.txtCUO_VENC1.A_AutoCompleteValores = Nothing
        Me.txtCUO_VENC1.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_VENC1.A_CambiarColor = True
        Me.txtCUO_VENC1.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_VENC1.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_VENC1.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_VENC1.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_VENC1.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_VENC1.A_Formato = "00"
        Me.txtCUO_VENC1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_VENC1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_VENC1.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_VENC1.Location = New System.Drawing.Point(94, 197)
        Me.txtCUO_VENC1.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_VENC1.MaxLength = 4
        Me.txtCUO_VENC1.Name = "txtCUO_VENC1"
        Me.txtCUO_VENC1.Size = New System.Drawing.Size(38, 23)
        Me.txtCUO_VENC1.TabIndex = 6
        Me.txtCUO_VENC1.Text = "10"
        Me.txtCUO_VENC1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(357, 179)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(50, 15)
        Me.Label9.TabIndex = 154
        Me.Label9.Text = "3º Venc."
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(405, 179)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(45, 15)
        Me.Label10.TabIndex = 153
        Me.Label10.Text = "3º Imp."
        '
        'txtCUO_IMPORTE3
        '
        Me.txtCUO_IMPORTE3.A_AutoCompleteTextos = Nothing
        Me.txtCUO_IMPORTE3.A_AutoCompleteValores = Nothing
        Me.txtCUO_IMPORTE3.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_IMPORTE3.A_CambiarColor = True
        Me.txtCUO_IMPORTE3.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_IMPORTE3.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_IMPORTE3.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_IMPORTE3.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_IMPORTE3.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_IMPORTE3.A_Formato = "#,##0.00"
        Me.txtCUO_IMPORTE3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_IMPORTE3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_IMPORTE3.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_IMPORTE3.Location = New System.Drawing.Point(408, 197)
        Me.txtCUO_IMPORTE3.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_IMPORTE3.MaxLength = 8
        Me.txtCUO_IMPORTE3.Name = "txtCUO_IMPORTE3"
        Me.txtCUO_IMPORTE3.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_IMPORTE3.TabIndex = 11
        Me.txtCUO_IMPORTE3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(224, 179)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(50, 15)
        Me.Label11.TabIndex = 152
        Me.Label11.Text = "2º Venc."
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(272, 179)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(45, 15)
        Me.Label13.TabIndex = 151
        Me.Label13.Text = "2º Imp."
        '
        'txtCUO_IMPORTE2
        '
        Me.txtCUO_IMPORTE2.A_AutoCompleteTextos = Nothing
        Me.txtCUO_IMPORTE2.A_AutoCompleteValores = Nothing
        Me.txtCUO_IMPORTE2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_IMPORTE2.A_CambiarColor = True
        Me.txtCUO_IMPORTE2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_IMPORTE2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_IMPORTE2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_IMPORTE2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_IMPORTE2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_IMPORTE2.A_Formato = "#,##0.00"
        Me.txtCUO_IMPORTE2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_IMPORTE2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_IMPORTE2.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_IMPORTE2.Location = New System.Drawing.Point(275, 197)
        Me.txtCUO_IMPORTE2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_IMPORTE2.MaxLength = 8
        Me.txtCUO_IMPORTE2.Name = "txtCUO_IMPORTE2"
        Me.txtCUO_IMPORTE2.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_IMPORTE2.TabIndex = 9
        Me.txtCUO_IMPORTE2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(91, 179)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(48, 15)
        Me.Label14.TabIndex = 150
        Me.Label14.Text = "1º Venc."
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(139, 179)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(43, 15)
        Me.Label15.TabIndex = 149
        Me.Label15.Text = "1º Imp."
        '
        'txtCUO_IMPORTE1
        '
        Me.txtCUO_IMPORTE1.A_AutoCompleteTextos = Nothing
        Me.txtCUO_IMPORTE1.A_AutoCompleteValores = Nothing
        Me.txtCUO_IMPORTE1.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_IMPORTE1.A_CambiarColor = True
        Me.txtCUO_IMPORTE1.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_IMPORTE1.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_IMPORTE1.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_IMPORTE1.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_IMPORTE1.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_IMPORTE1.A_Formato = "#,##0.00"
        Me.txtCUO_IMPORTE1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_IMPORTE1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_IMPORTE1.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_IMPORTE1.Location = New System.Drawing.Point(142, 197)
        Me.txtCUO_IMPORTE1.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_IMPORTE1.MaxLength = 8
        Me.txtCUO_IMPORTE1.Name = "txtCUO_IMPORTE1"
        Me.txtCUO_IMPORTE1.ReadOnly = True
        Me.txtCUO_IMPORTE1.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_IMPORTE1.TabIndex = 7
        Me.txtCUO_IMPORTE1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 179)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 15)
        Me.Label6.TabIndex = 148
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
        Me.txtCUO_DESDE.Location = New System.Drawing.Point(9, 197)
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
        Me.Label2.Location = New System.Drawing.Point(6, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(91, 15)
        Me.Label2.TabIndex = 147
        Me.Label2.Text = "Imp. a Financiar"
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
        Me.txtCUO_TOTAL.Location = New System.Drawing.Point(9, 32)
        Me.txtCUO_TOTAL.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_TOTAL.MaxLength = 8
        Me.txtCUO_TOTAL.Name = "txtCUO_TOTAL"
        Me.txtCUO_TOTAL.Size = New System.Drawing.Size(88, 23)
        Me.txtCUO_TOTAL.TabIndex = 0
        Me.txtCUO_TOTAL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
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
        Me.txtCUO_CANTIDAD.Location = New System.Drawing.Point(9, 87)
        Me.txtCUO_CANTIDAD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_CANTIDAD.MaxLength = 4
        Me.txtCUO_CANTIDAD.Name = "txtCUO_CANTIDAD"
        Me.txtCUO_CANTIDAD.Size = New System.Drawing.Size(38, 23)
        Me.txtCUO_CANTIDAD.TabIndex = 2
        Me.txtCUO_CANTIDAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 124)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(62, 15)
        Me.Label5.TabIndex = 146
        Me.Label5.Text = "Imp. Cuota"
        '
        'txtCUO_IMPORTE
        '
        Me.txtCUO_IMPORTE.A_AutoCompleteTextos = Nothing
        Me.txtCUO_IMPORTE.A_AutoCompleteValores = Nothing
        Me.txtCUO_IMPORTE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_IMPORTE.A_CambiarColor = True
        Me.txtCUO_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_IMPORTE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_IMPORTE.A_Formato = "#,##0.00"
        Me.txtCUO_IMPORTE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_IMPORTE.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_IMPORTE.Location = New System.Drawing.Point(9, 142)
        Me.txtCUO_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_IMPORTE.MaxLength = 8
        Me.txtCUO_IMPORTE.Name = "txtCUO_IMPORTE"
        Me.txtCUO_IMPORTE.ReadOnly = True
        Me.txtCUO_IMPORTE.Size = New System.Drawing.Size(59, 23)
        Me.txtCUO_IMPORTE.TabIndex = 3
        Me.txtCUO_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(6, 69)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(41, 15)
        Me.Label12.TabIndex = 145
        Me.Label12.Text = "Cuotas"
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "CUOTA"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N0"
        DataGridViewCellStyle1.NullValue = "- - -"
        Me.Column5.DefaultCellStyle = DataGridViewCellStyle1
        Me.Column5.HeaderText = "CUOTA"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 75
        '
        'cCUO_SALDO
        '
        Me.cCUO_SALDO.DataPropertyName = "IMPORTE"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        Me.cCUO_SALDO.DefaultCellStyle = DataGridViewCellStyle2
        Me.cCUO_SALDO.HeaderText = "IMPORTE"
        Me.cCUO_SALDO.Name = "cCUO_SALDO"
        Me.cCUO_SALDO.ReadOnly = True
        '
        'frmCUOTASGenerarDetalle
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(501, 651)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCUOTASGenerarDetalle"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cuotas a Generar"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.V.ResumeLayout(False)
        Me.V.PerformLayout()
        CType(Me.dgDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents V As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents txtCUO_VENC3 As ABMControles.TextBoxLong
    Friend WithEvents txtCUO_VENC2 As ABMControles.TextBoxLong
    Friend WithEvents txtCUO_VENC1 As ABMControles.TextBoxLong
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_IMPORTE3 As ABMControles.TextBoxDouble
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_IMPORTE2 As ABMControles.TextBoxDouble
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_IMPORTE1 As ABMControles.TextBoxDouble
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_DESDE As ABMControles.TextBoxMMYYYY
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_TOTAL As ABMControles.TextBoxDouble
    Friend WithEvents txtCUO_CANTIDAD As ABMControles.TextBoxLong
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSaldo As ABMControles.TextBoxDouble
    Friend WithEvents rbCuota As System.Windows.Forms.RadioButton
    Friend WithEvents rbTotal As System.Windows.Forms.RadioButton
    Friend WithEvents rbSaldo As System.Windows.Forms.RadioButton
    Friend WithEvents chkEscalonadas As System.Windows.Forms.CheckBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtTotal As ABMControles.TextBoxDouble
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtAjuste As ABMControles.TextBoxDouble
    Friend WithEvents dgDatos As System.Windows.Forms.DataGridView
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cCUO_SALDO As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
