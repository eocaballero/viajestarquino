<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOBROSGet_Cupones_Cuota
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
        Me.V = New System.Windows.Forms.TabPage
        Me.txtBarras = New System.Windows.Forms.TextBox
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtCOB_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtCOB_FECHA = New ABMControles.TextBoxDate
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.chk3 = New System.Windows.Forms.CheckBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtCUO_VENCIMIENTO3 = New ABMControles.TextBoxDate
        Me.txtCUO_IMPORTE3 = New ABMControles.TextBoxDouble
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.chk2 = New System.Windows.Forms.CheckBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtCUO_VENCIMIENTO2 = New ABMControles.TextBoxDate
        Me.txtCUO_IMPORTE2 = New ABMControles.TextBoxDouble
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chk1 = New System.Windows.Forms.CheckBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtCUO_IMPORTE1 = New ABMControles.TextBoxDouble
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtCUO_VENCIMIENTO1 = New ABMControles.TextBoxDate
        Me.txtALU_NOMBRE = New ABMControles.TextBoxBase
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCON_NOMBRE = New ABMControles.TextBoxBase
        Me.txtCUO_NUMERO = New ABMControles.TextBoxLong
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtALU_CUOTAS = New ABMControles.TextBoxLong
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtCOL_NOMBRE = New ABMControles.TextBoxBase
        Me.txtCOB_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtALU_CODIGO = New ABMControles.TextBoxBase
        Me.Label9 = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.V.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 379)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(574, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(356, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(462, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(574, 379)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.V)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(574, 379)
        Me.TabControl1.TabIndex = 0
        '
        'V
        '
        Me.V.Controls.Add(Me.Label9)
        Me.V.Controls.Add(Me.txtALU_CODIGO)
        Me.V.Controls.Add(Me.txtBarras)
        Me.V.Controls.Add(Me.GroupBox4)
        Me.V.Controls.Add(Me.GroupBox3)
        Me.V.Controls.Add(Me.GroupBox2)
        Me.V.Controls.Add(Me.GroupBox1)
        Me.V.Controls.Add(Me.txtALU_NOMBRE)
        Me.V.Controls.Add(Me.Label2)
        Me.V.Controls.Add(Me.txtCON_NOMBRE)
        Me.V.Controls.Add(Me.txtCUO_NUMERO)
        Me.V.Controls.Add(Me.Label1)
        Me.V.Controls.Add(Me.txtALU_CUOTAS)
        Me.V.Controls.Add(Me.Label4)
        Me.V.Controls.Add(Me.txtCOL_NOMBRE)
        Me.V.Controls.Add(Me.txtCOB_OBSERVACIONES)
        Me.V.Controls.Add(Me.Label8)
        Me.V.Controls.Add(Me.Label12)
        Me.V.Controls.Add(Me.Label15)
        Me.V.Location = New System.Drawing.Point(4, 24)
        Me.V.Name = "V"
        Me.V.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.V.Size = New System.Drawing.Size(566, 351)
        Me.V.TabIndex = 0
        Me.V.Text = "Cobro de Cuota"
        Me.V.UseVisualStyleBackColor = True
        '
        'txtBarras
        '
        Me.txtBarras.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarras.Location = New System.Drawing.Point(7, 309)
        Me.txtBarras.Name = "txtBarras"
        Me.txtBarras.ReadOnly = True
        Me.txtBarras.Size = New System.Drawing.Size(550, 26)
        Me.txtBarras.TabIndex = 129
        Me.txtBarras.Text = "143400023250133140078890001969700023250584"
        Me.txtBarras.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.Label6)
        Me.GroupBox4.Controls.Add(Me.txtCOB_IMPORTE)
        Me.GroupBox4.Controls.Add(Me.Label7)
        Me.GroupBox4.Controls.Add(Me.txtCOB_FECHA)
        Me.GroupBox4.Location = New System.Drawing.Point(379, 222)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 3, 3, 14)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(178, 70)
        Me.GroupBox4.TabIndex = 127
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Datos del Cobro"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 19)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(37, 15)
        Me.Label6.TabIndex = 117
        Me.Label6.Text = "Fecha"
        '
        'txtCOB_IMPORTE
        '
        Me.txtCOB_IMPORTE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOB_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOB_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOB_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOB_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOB_IMPORTE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOB_IMPORTE.A_Formato = "#,##0.00"
        Me.txtCOB_IMPORTE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOB_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOB_IMPORTE.ForeColor = System.Drawing.Color.Black
        Me.txtCOB_IMPORTE.Location = New System.Drawing.Point(94, 37)
        Me.txtCOB_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOB_IMPORTE.MaxLength = 8
        Me.txtCOB_IMPORTE.Name = "txtCOB_IMPORTE"
        Me.txtCOB_IMPORTE.ReadOnly = True
        Me.txtCOB_IMPORTE.Size = New System.Drawing.Size(75, 23)
        Me.txtCOB_IMPORTE.TabIndex = 6
        Me.txtCOB_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(91, 19)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(48, 15)
        Me.Label7.TabIndex = 107
        Me.Label7.Text = "Importe"
        '
        'txtCOB_FECHA
        '
        Me.txtCOB_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOB_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOB_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOB_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOB_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOB_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOB_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOB_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOB_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtCOB_FECHA.Location = New System.Drawing.Point(9, 37)
        Me.txtCOB_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOB_FECHA.MaxLength = 10
        Me.txtCOB_FECHA.Name = "txtCOB_FECHA"
        Me.txtCOB_FECHA.Size = New System.Drawing.Size(75, 23)
        Me.txtCOB_FECHA.TabIndex = 5
        Me.txtCOB_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chk3)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Controls.Add(Me.Label16)
        Me.GroupBox3.Controls.Add(Me.txtCUO_VENCIMIENTO3)
        Me.GroupBox3.Controls.Add(Me.txtCUO_IMPORTE3)
        Me.GroupBox3.Location = New System.Drawing.Point(379, 127)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(178, 70)
        Me.GroupBox3.TabIndex = 128
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "3º Vencimiento"
        '
        'chk3
        '
        Me.chk3.AutoSize = True
        Me.chk3.Location = New System.Drawing.Point(91, 2)
        Me.chk3.Name = "chk3"
        Me.chk3.Size = New System.Drawing.Size(15, 14)
        Me.chk3.TabIndex = 118
        Me.chk3.UseVisualStyleBackColor = True
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(6, 19)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(37, 15)
        Me.Label14.TabIndex = 117
        Me.Label14.Text = "Fecha"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(91, 19)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(48, 15)
        Me.Label16.TabIndex = 107
        Me.Label16.Text = "Importe"
        '
        'txtCUO_VENCIMIENTO3
        '
        Me.txtCUO_VENCIMIENTO3.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_VENCIMIENTO3.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_VENCIMIENTO3.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_VENCIMIENTO3.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_VENCIMIENTO3.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_VENCIMIENTO3.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_VENCIMIENTO3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_VENCIMIENTO3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_VENCIMIENTO3.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_VENCIMIENTO3.Location = New System.Drawing.Point(9, 37)
        Me.txtCUO_VENCIMIENTO3.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_VENCIMIENTO3.MaxLength = 10
        Me.txtCUO_VENCIMIENTO3.Name = "txtCUO_VENCIMIENTO3"
        Me.txtCUO_VENCIMIENTO3.ReadOnly = True
        Me.txtCUO_VENCIMIENTO3.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_VENCIMIENTO3.TabIndex = 9
        Me.txtCUO_VENCIMIENTO3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCUO_IMPORTE3
        '
        Me.txtCUO_IMPORTE3.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_IMPORTE3.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_IMPORTE3.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_IMPORTE3.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_IMPORTE3.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_IMPORTE3.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_IMPORTE3.A_Formato = "#,##0.00"
        Me.txtCUO_IMPORTE3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_IMPORTE3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_IMPORTE3.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_IMPORTE3.Location = New System.Drawing.Point(94, 37)
        Me.txtCUO_IMPORTE3.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_IMPORTE3.MaxLength = 8
        Me.txtCUO_IMPORTE3.Name = "txtCUO_IMPORTE3"
        Me.txtCUO_IMPORTE3.ReadOnly = True
        Me.txtCUO_IMPORTE3.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_IMPORTE3.TabIndex = 10
        Me.txtCUO_IMPORTE3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chk2)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.Label13)
        Me.GroupBox2.Controls.Add(Me.txtCUO_VENCIMIENTO2)
        Me.GroupBox2.Controls.Add(Me.txtCUO_IMPORTE2)
        Me.GroupBox2.Location = New System.Drawing.Point(195, 127)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(178, 70)
        Me.GroupBox2.TabIndex = 127
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "2º Vencimiento"
        '
        'chk2
        '
        Me.chk2.AutoSize = True
        Me.chk2.Location = New System.Drawing.Point(91, 2)
        Me.chk2.Name = "chk2"
        Me.chk2.Size = New System.Drawing.Size(15, 14)
        Me.chk2.TabIndex = 118
        Me.chk2.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(6, 19)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(37, 15)
        Me.Label11.TabIndex = 117
        Me.Label11.Text = "Fecha"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(91, 19)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(48, 15)
        Me.Label13.TabIndex = 107
        Me.Label13.Text = "Importe"
        '
        'txtCUO_VENCIMIENTO2
        '
        Me.txtCUO_VENCIMIENTO2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_VENCIMIENTO2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_VENCIMIENTO2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_VENCIMIENTO2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_VENCIMIENTO2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_VENCIMIENTO2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_VENCIMIENTO2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_VENCIMIENTO2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_VENCIMIENTO2.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_VENCIMIENTO2.Location = New System.Drawing.Point(9, 37)
        Me.txtCUO_VENCIMIENTO2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_VENCIMIENTO2.MaxLength = 10
        Me.txtCUO_VENCIMIENTO2.Name = "txtCUO_VENCIMIENTO2"
        Me.txtCUO_VENCIMIENTO2.ReadOnly = True
        Me.txtCUO_VENCIMIENTO2.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_VENCIMIENTO2.TabIndex = 7
        Me.txtCUO_VENCIMIENTO2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCUO_IMPORTE2
        '
        Me.txtCUO_IMPORTE2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_IMPORTE2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_IMPORTE2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_IMPORTE2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_IMPORTE2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_IMPORTE2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_IMPORTE2.A_Formato = "#,##0.00"
        Me.txtCUO_IMPORTE2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_IMPORTE2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_IMPORTE2.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_IMPORTE2.Location = New System.Drawing.Point(94, 37)
        Me.txtCUO_IMPORTE2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_IMPORTE2.MaxLength = 8
        Me.txtCUO_IMPORTE2.Name = "txtCUO_IMPORTE2"
        Me.txtCUO_IMPORTE2.ReadOnly = True
        Me.txtCUO_IMPORTE2.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_IMPORTE2.TabIndex = 8
        Me.txtCUO_IMPORTE2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chk1)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtCUO_IMPORTE1)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtCUO_VENCIMIENTO1)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 127)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 3, 3, 14)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(178, 70)
        Me.GroupBox1.TabIndex = 126
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "1º Vencimiento"
        '
        'chk1
        '
        Me.chk1.AutoSize = True
        Me.chk1.Location = New System.Drawing.Point(91, 2)
        Me.chk1.Name = "chk1"
        Me.chk1.Size = New System.Drawing.Size(15, 14)
        Me.chk1.TabIndex = 118
        Me.chk1.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 19)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(37, 15)
        Me.Label3.TabIndex = 117
        Me.Label3.Text = "Fecha"
        '
        'txtCUO_IMPORTE1
        '
        Me.txtCUO_IMPORTE1.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_IMPORTE1.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_IMPORTE1.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_IMPORTE1.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_IMPORTE1.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_IMPORTE1.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_IMPORTE1.A_Formato = "#,##0.00"
        Me.txtCUO_IMPORTE1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_IMPORTE1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_IMPORTE1.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_IMPORTE1.Location = New System.Drawing.Point(94, 37)
        Me.txtCUO_IMPORTE1.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_IMPORTE1.MaxLength = 8
        Me.txtCUO_IMPORTE1.Name = "txtCUO_IMPORTE1"
        Me.txtCUO_IMPORTE1.ReadOnly = True
        Me.txtCUO_IMPORTE1.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_IMPORTE1.TabIndex = 6
        Me.txtCUO_IMPORTE1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(91, 19)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(48, 15)
        Me.Label5.TabIndex = 107
        Me.Label5.Text = "Importe"
        '
        'txtCUO_VENCIMIENTO1
        '
        Me.txtCUO_VENCIMIENTO1.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_VENCIMIENTO1.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_VENCIMIENTO1.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_VENCIMIENTO1.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_VENCIMIENTO1.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_VENCIMIENTO1.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_VENCIMIENTO1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_VENCIMIENTO1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_VENCIMIENTO1.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_VENCIMIENTO1.Location = New System.Drawing.Point(9, 37)
        Me.txtCUO_VENCIMIENTO1.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_VENCIMIENTO1.MaxLength = 10
        Me.txtCUO_VENCIMIENTO1.Name = "txtCUO_VENCIMIENTO1"
        Me.txtCUO_VENCIMIENTO1.ReadOnly = True
        Me.txtCUO_VENCIMIENTO1.Size = New System.Drawing.Size(75, 23)
        Me.txtCUO_VENCIMIENTO1.TabIndex = 5
        Me.txtCUO_VENCIMIENTO1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtALU_NOMBRE
        '
        Me.txtALU_NOMBRE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_NOMBRE.A_ForeColor = System.Drawing.Color.Black
        Me.txtALU_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_NOMBRE.Location = New System.Drawing.Point(7, 87)
        Me.txtALU_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_NOMBRE.MaxLength = 100
        Me.txtALU_NOMBRE.Name = "txtALU_NOMBRE"
        Me.txtALU_NOMBRE.ReadOnly = True
        Me.txtALU_NOMBRE.Size = New System.Drawing.Size(320, 23)
        Me.txtALU_NOMBRE.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(4, 69)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 15)
        Me.Label2.TabIndex = 112
        Me.Label2.Text = "Alumno"
        '
        'txtCON_NOMBRE
        '
        Me.txtCON_NOMBRE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_NOMBRE.A_ForeColor = System.Drawing.Color.Black
        Me.txtCON_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_NOMBRE.Location = New System.Drawing.Point(337, 32)
        Me.txtCON_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_NOMBRE.MaxLength = 100
        Me.txtCON_NOMBRE.Name = "txtCON_NOMBRE"
        Me.txtCON_NOMBRE.ReadOnly = True
        Me.txtCON_NOMBRE.Size = New System.Drawing.Size(220, 23)
        Me.txtCON_NOMBRE.TabIndex = 3
        '
        'txtCUO_NUMERO
        '
        Me.txtCUO_NUMERO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCUO_NUMERO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCUO_NUMERO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCUO_NUMERO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCUO_NUMERO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCUO_NUMERO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCUO_NUMERO.A_Formato = "#,##0"
        Me.txtCUO_NUMERO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCUO_NUMERO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCUO_NUMERO.ForeColor = System.Drawing.Color.Black
        Me.txtCUO_NUMERO.Location = New System.Drawing.Point(67, 32)
        Me.txtCUO_NUMERO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCUO_NUMERO.MaxLength = 4
        Me.txtCUO_NUMERO.Name = "txtCUO_NUMERO"
        Me.txtCUO_NUMERO.ReadOnly = True
        Me.txtCUO_NUMERO.Size = New System.Drawing.Size(50, 23)
        Me.txtCUO_NUMERO.TabIndex = 1
        Me.txtCUO_NUMERO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(4, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(28, 15)
        Me.Label1.TabIndex = 109
        Me.Label1.Text = "Plan"
        '
        'txtALU_CUOTAS
        '
        Me.txtALU_CUOTAS.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_CUOTAS.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_CUOTAS.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_CUOTAS.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_CUOTAS.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_CUOTAS.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_CUOTAS.A_Formato = "#,##0"
        Me.txtALU_CUOTAS.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_CUOTAS.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_CUOTAS.ForeColor = System.Drawing.Color.Black
        Me.txtALU_CUOTAS.Location = New System.Drawing.Point(7, 32)
        Me.txtALU_CUOTAS.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_CUOTAS.MaxLength = 4
        Me.txtALU_CUOTAS.Name = "txtALU_CUOTAS"
        Me.txtALU_CUOTAS.ReadOnly = True
        Me.txtALU_CUOTAS.Size = New System.Drawing.Size(50, 23)
        Me.txtALU_CUOTAS.TabIndex = 0
        Me.txtALU_CUOTAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(124, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(45, 15)
        Me.Label4.TabIndex = 104
        Me.Label4.Text = "Colegio"
        '
        'txtCOL_NOMBRE
        '
        Me.txtCOL_NOMBRE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOL_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOL_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOL_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOL_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOL_NOMBRE.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOL_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOL_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOL_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOL_NOMBRE.Location = New System.Drawing.Point(127, 32)
        Me.txtCOL_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOL_NOMBRE.MaxLength = 100
        Me.txtCOL_NOMBRE.Name = "txtCOL_NOMBRE"
        Me.txtCOL_NOMBRE.ReadOnly = True
        Me.txtCOL_NOMBRE.Size = New System.Drawing.Size(200, 23)
        Me.txtCOL_NOMBRE.TabIndex = 2
        '
        'txtCOB_OBSERVACIONES
        '
        Me.txtCOB_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtCOB_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOB_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOB_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOB_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOB_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOB_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCOB_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOB_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCOB_OBSERVACIONES.Location = New System.Drawing.Point(7, 229)
        Me.txtCOB_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOB_OBSERVACIONES.MaxLength = 32000
        Me.txtCOB_OBSERVACIONES.Multiline = True
        Me.txtCOB_OBSERVACIONES.Name = "txtCOB_OBSERVACIONES"
        Me.txtCOB_OBSERVACIONES.Size = New System.Drawing.Size(366, 63)
        Me.txtCOB_OBSERVACIONES.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(4, 211)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(83, 15)
        Me.Label8.TabIndex = 99
        Me.Label8.Text = "Observaciones"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(334, 14)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(51, 15)
        Me.Label12.TabIndex = 84
        Me.Label12.Text = "Contrato"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(64, 14)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(36, 15)
        Me.Label15.TabIndex = 38
        Me.Label15.Text = "Cuota"
        '
        'txtALU_CODIGO
        '
        Me.txtALU_CODIGO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_CODIGO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_CODIGO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_CODIGO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_CODIGO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_CODIGO.A_ForeColor = System.Drawing.Color.Black
        Me.txtALU_CODIGO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_CODIGO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_CODIGO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_CODIGO.Location = New System.Drawing.Point(337, 87)
        Me.txtALU_CODIGO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_CODIGO.MaxLength = 100
        Me.txtALU_CODIGO.Name = "txtALU_CODIGO"
        Me.txtALU_CODIGO.ReadOnly = True
        Me.txtALU_CODIGO.Size = New System.Drawing.Size(220, 23)
        Me.txtALU_CODIGO.TabIndex = 130
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(334, 69)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(42, 15)
        Me.Label9.TabIndex = 131
        Me.Label9.Text = "Código"
        '
        'frmCOBROSGet_Cupones_Cuota
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(574, 425)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCOBROSGet_Cupones_Cuota"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cobro de Cuota"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.V.ResumeLayout(False)
        Me.V.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents V As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtCOB_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtCOL_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_IMPORTE1 As ABMControles.TextBoxDouble
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_NUMERO As ABMControles.TextBoxLong
    Friend WithEvents txtALU_CUOTAS As ABMControles.TextBoxLong
    Friend WithEvents txtALU_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCON_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtCUO_VENCIMIENTO1 As ABMControles.TextBoxDate
    Friend WithEvents txtCUO_VENCIMIENTO3 As ABMControles.TextBoxDate
    Friend WithEvents txtCUO_IMPORTE3 As ABMControles.TextBoxDouble
    Friend WithEvents txtCUO_VENCIMIENTO2 As ABMControles.TextBoxDate
    Friend WithEvents txtCUO_IMPORTE2 As ABMControles.TextBoxDouble
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents chk3 As System.Windows.Forms.CheckBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents chk2 As System.Windows.Forms.CheckBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents chk1 As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtCOB_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtCOB_FECHA As ABMControles.TextBoxDate
    Friend WithEvents txtBarras As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtALU_CODIGO As ABMControles.TextBoxBase
End Class
