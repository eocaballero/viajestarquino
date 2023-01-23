<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCONFIGURACIONESGet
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
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.txtCOMISIONABLES_IVA = New ABMControles.TextBoxDouble
        Me.Label5 = New System.Windows.Forms.Label
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.txtPAGOFACIL_RECARGO = New ABMControles.TextBoxDouble
        Me.Label3 = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.txtPAGOFACIL_EMPRESA = New ABMControles.TextBoxLong
        Me.Label4 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.txtRECARGO3 = New ABMControles.TextBoxDouble
        Me.txtRECARGO2 = New ABMControles.TextBoxDouble
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.txtBANCO_CUENTA = New ABMControles.TextBoxLong
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtBANCO_NUMERO = New ABMControles.TextBoxLong
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtBANCO_TIPO = New ABMControles.TextBoxLong
        Me.GroupBox6 = New System.Windows.Forms.GroupBox
        Me.txtBANCO_CUENTA2 = New ABMControles.TextBoxLong
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtBANCO_NUMERO2 = New ABMControles.TextBoxLong
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtBANCO_TIPO2 = New ABMControles.TextBoxLong
        Me.GroupBox7 = New System.Windows.Forms.GroupBox
        Me.txtPAGOFACIL_EMPRESA2 = New ABMControles.TextBoxLong
        Me.Label8 = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.V.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 276)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(673, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(455, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(561, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(673, 276)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.V)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(673, 276)
        Me.TabControl1.TabIndex = 0
        '
        'V
        '
        Me.V.Controls.Add(Me.GroupBox7)
        Me.V.Controls.Add(Me.GroupBox6)
        Me.V.Controls.Add(Me.GroupBox5)
        Me.V.Controls.Add(Me.GroupBox4)
        Me.V.Controls.Add(Me.GroupBox3)
        Me.V.Controls.Add(Me.GroupBox2)
        Me.V.Controls.Add(Me.GroupBox1)
        Me.V.Location = New System.Drawing.Point(4, 24)
        Me.V.Name = "V"
        Me.V.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.V.Size = New System.Drawing.Size(665, 248)
        Me.V.TabIndex = 0
        Me.V.Text = "Configuraciones"
        Me.V.UseVisualStyleBackColor = True
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.txtCOMISIONABLES_IVA)
        Me.GroupBox5.Controls.Add(Me.Label5)
        Me.GroupBox5.Location = New System.Drawing.Point(8, 169)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(284, 69)
        Me.GroupBox5.TabIndex = 134
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Importes Comisionables"
        '
        'txtCOMISIONABLES_IVA
        '
        Me.txtCOMISIONABLES_IVA.A_AutoCompleteTextos = Nothing
        Me.txtCOMISIONABLES_IVA.A_AutoCompleteValores = Nothing
        Me.txtCOMISIONABLES_IVA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOMISIONABLES_IVA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOMISIONABLES_IVA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOMISIONABLES_IVA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOMISIONABLES_IVA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOMISIONABLES_IVA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOMISIONABLES_IVA.A_Formato = "#,##0.00"
        Me.txtCOMISIONABLES_IVA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOMISIONABLES_IVA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOMISIONABLES_IVA.ForeColor = System.Drawing.Color.Black
        Me.txtCOMISIONABLES_IVA.Location = New System.Drawing.Point(9, 37)
        Me.txtCOMISIONABLES_IVA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOMISIONABLES_IVA.MaxLength = 5
        Me.txtCOMISIONABLES_IVA.Name = "txtCOMISIONABLES_IVA"
        Me.txtCOMISIONABLES_IVA.Size = New System.Drawing.Size(47, 23)
        Me.txtCOMISIONABLES_IVA.TabIndex = 130
        Me.txtCOMISIONABLES_IVA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 19)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(40, 15)
        Me.Label5.TabIndex = 129
        Me.Label5.Text = "% IVA"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txtPAGOFACIL_RECARGO)
        Me.GroupBox4.Controls.Add(Me.Label3)
        Me.GroupBox4.Location = New System.Drawing.Point(520, 92)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(136, 69)
        Me.GroupBox4.TabIndex = 132
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Recargo Vencimientos"
        '
        'txtPAGOFACIL_RECARGO
        '
        Me.txtPAGOFACIL_RECARGO.A_AutoCompleteTextos = Nothing
        Me.txtPAGOFACIL_RECARGO.A_AutoCompleteValores = Nothing
        Me.txtPAGOFACIL_RECARGO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPAGOFACIL_RECARGO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAGOFACIL_RECARGO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAGOFACIL_RECARGO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAGOFACIL_RECARGO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAGOFACIL_RECARGO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPAGOFACIL_RECARGO.A_Formato = "#,##0.00"
        Me.txtPAGOFACIL_RECARGO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPAGOFACIL_RECARGO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAGOFACIL_RECARGO.ForeColor = System.Drawing.Color.Black
        Me.txtPAGOFACIL_RECARGO.Location = New System.Drawing.Point(9, 37)
        Me.txtPAGOFACIL_RECARGO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAGOFACIL_RECARGO.MaxLength = 5
        Me.txtPAGOFACIL_RECARGO.Name = "txtPAGOFACIL_RECARGO"
        Me.txtPAGOFACIL_RECARGO.Size = New System.Drawing.Size(47, 23)
        Me.txtPAGOFACIL_RECARGO.TabIndex = 6
        Me.txtPAGOFACIL_RECARGO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 19)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 15)
        Me.Label3.TabIndex = 129
        Me.Label3.Text = "2º Venc."
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtPAGOFACIL_EMPRESA)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Location = New System.Drawing.Point(8, 92)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(250, 69)
        Me.GroupBox3.TabIndex = 133
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Convenio PAGO FACIL (Claudio)"
        '
        'txtPAGOFACIL_EMPRESA
        '
        Me.txtPAGOFACIL_EMPRESA.A_AutoCompleteTextos = Nothing
        Me.txtPAGOFACIL_EMPRESA.A_AutoCompleteValores = Nothing
        Me.txtPAGOFACIL_EMPRESA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPAGOFACIL_EMPRESA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAGOFACIL_EMPRESA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAGOFACIL_EMPRESA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAGOFACIL_EMPRESA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAGOFACIL_EMPRESA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPAGOFACIL_EMPRESA.A_Formato = "0"
        Me.txtPAGOFACIL_EMPRESA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPAGOFACIL_EMPRESA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAGOFACIL_EMPRESA.ForeColor = System.Drawing.Color.Black
        Me.txtPAGOFACIL_EMPRESA.Location = New System.Drawing.Point(10, 37)
        Me.txtPAGOFACIL_EMPRESA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAGOFACIL_EMPRESA.MaxLength = 5
        Me.txtPAGOFACIL_EMPRESA.Name = "txtPAGOFACIL_EMPRESA"
        Me.txtPAGOFACIL_EMPRESA.Size = New System.Drawing.Size(126, 23)
        Me.txtPAGOFACIL_EMPRESA.TabIndex = 130
        Me.txtPAGOFACIL_EMPRESA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(7, 19)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 15)
        Me.Label4.TabIndex = 127
        Me.Label4.Text = "Codigo Empresa"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtRECARGO3)
        Me.GroupBox2.Controls.Add(Me.txtRECARGO2)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Location = New System.Drawing.Point(520, 17)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(136, 69)
        Me.GroupBox2.TabIndex = 131
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Recargo Vencimientos"
        '
        'txtRECARGO3
        '
        Me.txtRECARGO3.A_AutoCompleteTextos = Nothing
        Me.txtRECARGO3.A_AutoCompleteValores = Nothing
        Me.txtRECARGO3.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtRECARGO3.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtRECARGO3.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtRECARGO3.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtRECARGO3.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtRECARGO3.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtRECARGO3.A_Formato = "#,##0.00"
        Me.txtRECARGO3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtRECARGO3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtRECARGO3.ForeColor = System.Drawing.Color.Black
        Me.txtRECARGO3.Location = New System.Drawing.Point(66, 37)
        Me.txtRECARGO3.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtRECARGO3.MaxLength = 5
        Me.txtRECARGO3.Name = "txtRECARGO3"
        Me.txtRECARGO3.Size = New System.Drawing.Size(47, 23)
        Me.txtRECARGO3.TabIndex = 130
        Me.txtRECARGO3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtRECARGO2
        '
        Me.txtRECARGO2.A_AutoCompleteTextos = Nothing
        Me.txtRECARGO2.A_AutoCompleteValores = Nothing
        Me.txtRECARGO2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtRECARGO2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtRECARGO2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtRECARGO2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtRECARGO2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtRECARGO2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtRECARGO2.A_Formato = "#,##0.00"
        Me.txtRECARGO2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtRECARGO2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtRECARGO2.ForeColor = System.Drawing.Color.Black
        Me.txtRECARGO2.Location = New System.Drawing.Point(9, 37)
        Me.txtRECARGO2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtRECARGO2.MaxLength = 5
        Me.txtRECARGO2.Name = "txtRECARGO2"
        Me.txtRECARGO2.Size = New System.Drawing.Size(47, 23)
        Me.txtRECARGO2.TabIndex = 6
        Me.txtRECARGO2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(63, 19)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(50, 15)
        Me.Label16.TabIndex = 127
        Me.Label16.Text = "3º Venc."
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(6, 19)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(50, 15)
        Me.Label14.TabIndex = 129
        Me.Label14.Text = "2º Venc."
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtBANCO_CUENTA)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtBANCO_NUMERO)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.txtBANCO_TIPO)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 17)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(250, 69)
        Me.GroupBox1.TabIndex = 130
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Convenio Banco (Claudio)"
        '
        'txtBANCO_CUENTA
        '
        Me.txtBANCO_CUENTA.A_AutoCompleteTextos = Nothing
        Me.txtBANCO_CUENTA.A_AutoCompleteValores = Nothing
        Me.txtBANCO_CUENTA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtBANCO_CUENTA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtBANCO_CUENTA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtBANCO_CUENTA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtBANCO_CUENTA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtBANCO_CUENTA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtBANCO_CUENTA.A_Formato = "0"
        Me.txtBANCO_CUENTA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtBANCO_CUENTA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBANCO_CUENTA.ForeColor = System.Drawing.Color.Black
        Me.txtBANCO_CUENTA.Location = New System.Drawing.Point(154, 37)
        Me.txtBANCO_CUENTA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtBANCO_CUENTA.MaxLength = 8
        Me.txtBANCO_CUENTA.Name = "txtBANCO_CUENTA"
        Me.txtBANCO_CUENTA.Size = New System.Drawing.Size(90, 23)
        Me.txtBANCO_CUENTA.TabIndex = 132
        Me.txtBANCO_CUENTA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(151, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 15)
        Me.Label1.TabIndex = 131
        Me.Label1.Text = "Nº Cuenta"
        '
        'txtBANCO_NUMERO
        '
        Me.txtBANCO_NUMERO.A_AutoCompleteTextos = Nothing
        Me.txtBANCO_NUMERO.A_AutoCompleteValores = Nothing
        Me.txtBANCO_NUMERO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtBANCO_NUMERO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtBANCO_NUMERO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtBANCO_NUMERO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtBANCO_NUMERO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtBANCO_NUMERO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtBANCO_NUMERO.A_Formato = "0"
        Me.txtBANCO_NUMERO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtBANCO_NUMERO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBANCO_NUMERO.ForeColor = System.Drawing.Color.Black
        Me.txtBANCO_NUMERO.Location = New System.Drawing.Point(44, 37)
        Me.txtBANCO_NUMERO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtBANCO_NUMERO.MaxLength = 6
        Me.txtBANCO_NUMERO.Name = "txtBANCO_NUMERO"
        Me.txtBANCO_NUMERO.Size = New System.Drawing.Size(100, 23)
        Me.txtBANCO_NUMERO.TabIndex = 130
        Me.txtBANCO_NUMERO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(6, 19)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(38, 15)
        Me.Label11.TabIndex = 129
        Me.Label11.Text = "Grupo"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(41, 19)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(42, 15)
        Me.Label13.TabIndex = 127
        Me.Label13.Text = "Codigo"
        '
        'txtBANCO_TIPO
        '
        Me.txtBANCO_TIPO.A_AutoCompleteTextos = Nothing
        Me.txtBANCO_TIPO.A_AutoCompleteValores = Nothing
        Me.txtBANCO_TIPO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtBANCO_TIPO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtBANCO_TIPO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtBANCO_TIPO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtBANCO_TIPO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtBANCO_TIPO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtBANCO_TIPO.A_Formato = "0"
        Me.txtBANCO_TIPO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtBANCO_TIPO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBANCO_TIPO.ForeColor = System.Drawing.Color.Black
        Me.txtBANCO_TIPO.Location = New System.Drawing.Point(9, 37)
        Me.txtBANCO_TIPO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtBANCO_TIPO.MaxLength = 2
        Me.txtBANCO_TIPO.Name = "txtBANCO_TIPO"
        Me.txtBANCO_TIPO.Size = New System.Drawing.Size(25, 23)
        Me.txtBANCO_TIPO.TabIndex = 0
        Me.txtBANCO_TIPO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.txtBANCO_CUENTA2)
        Me.GroupBox6.Controls.Add(Me.Label2)
        Me.GroupBox6.Controls.Add(Me.txtBANCO_NUMERO2)
        Me.GroupBox6.Controls.Add(Me.Label6)
        Me.GroupBox6.Controls.Add(Me.Label7)
        Me.GroupBox6.Controls.Add(Me.txtBANCO_TIPO2)
        Me.GroupBox6.Location = New System.Drawing.Point(264, 17)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(250, 69)
        Me.GroupBox6.TabIndex = 135
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Convenio Banco (SRL)"
        '
        'txtBANCO_CUENTA2
        '
        Me.txtBANCO_CUENTA2.A_AutoCompleteTextos = Nothing
        Me.txtBANCO_CUENTA2.A_AutoCompleteValores = Nothing
        Me.txtBANCO_CUENTA2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtBANCO_CUENTA2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtBANCO_CUENTA2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtBANCO_CUENTA2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtBANCO_CUENTA2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtBANCO_CUENTA2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtBANCO_CUENTA2.A_Formato = "0"
        Me.txtBANCO_CUENTA2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtBANCO_CUENTA2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBANCO_CUENTA2.ForeColor = System.Drawing.Color.Black
        Me.txtBANCO_CUENTA2.Location = New System.Drawing.Point(154, 37)
        Me.txtBANCO_CUENTA2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtBANCO_CUENTA2.MaxLength = 8
        Me.txtBANCO_CUENTA2.Name = "txtBANCO_CUENTA2"
        Me.txtBANCO_CUENTA2.Size = New System.Drawing.Size(90, 23)
        Me.txtBANCO_CUENTA2.TabIndex = 132
        Me.txtBANCO_CUENTA2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(151, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 15)
        Me.Label2.TabIndex = 131
        Me.Label2.Text = "Nº Cuenta"
        '
        'txtBANCO_NUMERO2
        '
        Me.txtBANCO_NUMERO2.A_AutoCompleteTextos = Nothing
        Me.txtBANCO_NUMERO2.A_AutoCompleteValores = Nothing
        Me.txtBANCO_NUMERO2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtBANCO_NUMERO2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtBANCO_NUMERO2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtBANCO_NUMERO2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtBANCO_NUMERO2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtBANCO_NUMERO2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtBANCO_NUMERO2.A_Formato = "0"
        Me.txtBANCO_NUMERO2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtBANCO_NUMERO2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBANCO_NUMERO2.ForeColor = System.Drawing.Color.Black
        Me.txtBANCO_NUMERO2.Location = New System.Drawing.Point(44, 37)
        Me.txtBANCO_NUMERO2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtBANCO_NUMERO2.MaxLength = 6
        Me.txtBANCO_NUMERO2.Name = "txtBANCO_NUMERO2"
        Me.txtBANCO_NUMERO2.Size = New System.Drawing.Size(100, 23)
        Me.txtBANCO_NUMERO2.TabIndex = 130
        Me.txtBANCO_NUMERO2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 19)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(38, 15)
        Me.Label6.TabIndex = 129
        Me.Label6.Text = "Grupo"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(41, 19)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(42, 15)
        Me.Label7.TabIndex = 127
        Me.Label7.Text = "Codigo"
        '
        'txtBANCO_TIPO2
        '
        Me.txtBANCO_TIPO2.A_AutoCompleteTextos = Nothing
        Me.txtBANCO_TIPO2.A_AutoCompleteValores = Nothing
        Me.txtBANCO_TIPO2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtBANCO_TIPO2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtBANCO_TIPO2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtBANCO_TIPO2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtBANCO_TIPO2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtBANCO_TIPO2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtBANCO_TIPO2.A_Formato = "0"
        Me.txtBANCO_TIPO2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtBANCO_TIPO2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBANCO_TIPO2.ForeColor = System.Drawing.Color.Black
        Me.txtBANCO_TIPO2.Location = New System.Drawing.Point(9, 37)
        Me.txtBANCO_TIPO2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtBANCO_TIPO2.MaxLength = 2
        Me.txtBANCO_TIPO2.Name = "txtBANCO_TIPO2"
        Me.txtBANCO_TIPO2.Size = New System.Drawing.Size(25, 23)
        Me.txtBANCO_TIPO2.TabIndex = 0
        Me.txtBANCO_TIPO2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.txtPAGOFACIL_EMPRESA2)
        Me.GroupBox7.Controls.Add(Me.Label8)
        Me.GroupBox7.Location = New System.Drawing.Point(264, 92)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(250, 69)
        Me.GroupBox7.TabIndex = 136
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Convenio PAGO FACIL (SRL)"
        '
        'txtPAGOFACIL_EMPRESA2
        '
        Me.txtPAGOFACIL_EMPRESA2.A_AutoCompleteTextos = Nothing
        Me.txtPAGOFACIL_EMPRESA2.A_AutoCompleteValores = Nothing
        Me.txtPAGOFACIL_EMPRESA2.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtPAGOFACIL_EMPRESA2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtPAGOFACIL_EMPRESA2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtPAGOFACIL_EMPRESA2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtPAGOFACIL_EMPRESA2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtPAGOFACIL_EMPRESA2.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtPAGOFACIL_EMPRESA2.A_Formato = "0"
        Me.txtPAGOFACIL_EMPRESA2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPAGOFACIL_EMPRESA2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPAGOFACIL_EMPRESA2.ForeColor = System.Drawing.Color.Black
        Me.txtPAGOFACIL_EMPRESA2.Location = New System.Drawing.Point(10, 37)
        Me.txtPAGOFACIL_EMPRESA2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtPAGOFACIL_EMPRESA2.MaxLength = 5
        Me.txtPAGOFACIL_EMPRESA2.Name = "txtPAGOFACIL_EMPRESA2"
        Me.txtPAGOFACIL_EMPRESA2.Size = New System.Drawing.Size(126, 23)
        Me.txtPAGOFACIL_EMPRESA2.TabIndex = 130
        Me.txtPAGOFACIL_EMPRESA2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(7, 19)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(88, 15)
        Me.Label8.TabIndex = 127
        Me.Label8.Text = "Codigo Empresa"
        '
        'frmCONFIGURACIONESGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(673, 322)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCONFIGURACIONESGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configuraciones"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.V.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents V As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents txtRECARGO2 As ABMControles.TextBoxDouble
    Friend WithEvents txtBANCO_TIPO As ABMControles.TextBoxLong
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtRECARGO3 As ABMControles.TextBoxDouble
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtBANCO_NUMERO As ABMControles.TextBoxLong
    Friend WithEvents txtBANCO_CUENTA As ABMControles.TextBoxLong
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents txtPAGOFACIL_EMPRESA As ABMControles.TextBoxLong
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents txtPAGOFACIL_RECARGO As ABMControles.TextBoxDouble
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents txtCOMISIONABLES_IVA As ABMControles.TextBoxDouble
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents txtPAGOFACIL_EMPRESA2 As ABMControles.TextBoxLong
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents txtBANCO_CUENTA2 As ABMControles.TextBoxLong
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtBANCO_NUMERO2 As ABMControles.TextBoxLong
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtBANCO_TIPO2 As ABMControles.TextBoxLong
End Class
