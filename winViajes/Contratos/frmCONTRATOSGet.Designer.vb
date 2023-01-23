<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCONTRATOSGet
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.Label18 = New System.Windows.Forms.Label
        Me.txtCON_IMPORTE_COMISIONABLE = New ABMControles.TextBoxDouble
        Me.Label17 = New System.Windows.Forms.Label
        Me.cboCON_EMPRESA = New ABMControles.ComboBoxBase
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtCON_SALIDA = New ABMControles.TextBoxBase
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtCON_PAX = New ABMControles.TextBoxLong
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtCON_NTS = New ABMControles.TextBoxLong
        Me.Label11 = New System.Windows.Forms.Label
        Me.cboCON_CONT_ID = New ABMControles.ComboBoxBase
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtCON_COMISION = New ABMControles.TextBoxDouble
        Me.Label9 = New System.Windows.Forms.Label
        Me.cboCON_VEN_ID = New ABMControles.ComboBoxBase
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtCON_ANO_CONTRATO = New ABMControles.TextBoxLong
        Me.Label6 = New System.Windows.Forms.Label
        Me.cboCON_TIPO = New ABMControles.ComboBoxBase
        Me.Label2 = New System.Windows.Forms.Label
        Me.cmdCON_ARCHIVO_CARGAR = New System.Windows.Forms.Button
        Me.cmdCON_ARCHIVO_VER = New System.Windows.Forms.Button
        Me.cmdCON_ARCHIVO_ELIMINAR = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtCON_ANO = New ABMControles.TextBoxLong
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtCON_IMPORTE = New ABMControles.TextBoxDouble
        Me.txtCON_NUMERO = New ABMControles.TextBoxBase
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtCON_NOMBRE = New ABMControles.TextBoxBase
        Me.Label3 = New System.Windows.Forms.Label
        Me.grpALU = New System.Windows.Forms.GroupBox
        Me.cmdALU_Agregar = New System.Windows.Forms.Button
        Me.cmdALU_Modificar = New System.Windows.Forms.Button
        Me.dgALU = New System.Windows.Forms.DataGridView
        Me.cALU_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cALU_NUMERO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column5 = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.Column6 = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.cmdALU_Eliminar = New System.Windows.Forms.Button
        Me.txtCON_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.cboCON_COL_ID = New ABMControles.ComboBoxBase
        Me.Label15 = New System.Windows.Forms.Label
        Me.dlgCargar = New System.Windows.Forms.OpenFileDialog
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
        Me.Panel1.Size = New System.Drawing.Size(962, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(744, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(850, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(962, 555)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(962, 555)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label18)
        Me.pagDatos.Controls.Add(Me.txtCON_IMPORTE_COMISIONABLE)
        Me.pagDatos.Controls.Add(Me.Label17)
        Me.pagDatos.Controls.Add(Me.cboCON_EMPRESA)
        Me.pagDatos.Controls.Add(Me.Label16)
        Me.pagDatos.Controls.Add(Me.txtCON_SALIDA)
        Me.pagDatos.Controls.Add(Me.Label14)
        Me.pagDatos.Controls.Add(Me.txtCON_PAX)
        Me.pagDatos.Controls.Add(Me.Label13)
        Me.pagDatos.Controls.Add(Me.txtCON_NTS)
        Me.pagDatos.Controls.Add(Me.Label11)
        Me.pagDatos.Controls.Add(Me.cboCON_CONT_ID)
        Me.pagDatos.Controls.Add(Me.Label10)
        Me.pagDatos.Controls.Add(Me.txtCON_COMISION)
        Me.pagDatos.Controls.Add(Me.Label9)
        Me.pagDatos.Controls.Add(Me.cboCON_VEN_ID)
        Me.pagDatos.Controls.Add(Me.Label7)
        Me.pagDatos.Controls.Add(Me.txtCON_ANO_CONTRATO)
        Me.pagDatos.Controls.Add(Me.Label6)
        Me.pagDatos.Controls.Add(Me.cboCON_TIPO)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.cmdCON_ARCHIVO_CARGAR)
        Me.pagDatos.Controls.Add(Me.cmdCON_ARCHIVO_VER)
        Me.pagDatos.Controls.Add(Me.cmdCON_ARCHIVO_ELIMINAR)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtCON_ANO)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Controls.Add(Me.txtCON_IMPORTE)
        Me.pagDatos.Controls.Add(Me.txtCON_NUMERO)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.txtCON_NOMBRE)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.grpALU)
        Me.pagDatos.Controls.Add(Me.txtCON_OBSERVACIONES)
        Me.pagDatos.Controls.Add(Me.Label8)
        Me.pagDatos.Controls.Add(Me.Label12)
        Me.pagDatos.Controls.Add(Me.cboCON_COL_ID)
        Me.pagDatos.Controls.Add(Me.Label15)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(954, 527)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Contrato"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(783, 179)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(66, 15)
        Me.Label18.TabIndex = 139
        Me.Label18.Text = "Imp. Comis."
        '
        'txtCON_IMPORTE_COMISIONABLE
        '
        Me.txtCON_IMPORTE_COMISIONABLE.A_AutoCompleteTextos = Nothing
        Me.txtCON_IMPORTE_COMISIONABLE.A_AutoCompleteValores = Nothing
        Me.txtCON_IMPORTE_COMISIONABLE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_IMPORTE_COMISIONABLE.A_CambiarColor = True
        Me.txtCON_IMPORTE_COMISIONABLE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_IMPORTE_COMISIONABLE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_IMPORTE_COMISIONABLE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_IMPORTE_COMISIONABLE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_IMPORTE_COMISIONABLE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_IMPORTE_COMISIONABLE.A_Formato = "#,##0.00"
        Me.txtCON_IMPORTE_COMISIONABLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_IMPORTE_COMISIONABLE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_IMPORTE_COMISIONABLE.ForeColor = System.Drawing.Color.Black
        Me.txtCON_IMPORTE_COMISIONABLE.Location = New System.Drawing.Point(786, 197)
        Me.txtCON_IMPORTE_COMISIONABLE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_IMPORTE_COMISIONABLE.MaxLength = 8
        Me.txtCON_IMPORTE_COMISIONABLE.Name = "txtCON_IMPORTE_COMISIONABLE"
        Me.txtCON_IMPORTE_COMISIONABLE.Size = New System.Drawing.Size(75, 23)
        Me.txtCON_IMPORTE_COMISIONABLE.TabIndex = 19
        Me.txtCON_IMPORTE_COMISIONABLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(240, 179)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(50, 15)
        Me.Label17.TabIndex = 137
        Me.Label17.Text = "Empresa"
        '
        'cboCON_EMPRESA
        '
        Me.cboCON_EMPRESA.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCON_EMPRESA.A_CambiarColor = True
        Me.cboCON_EMPRESA.A_CampoMostrar = ""
        Me.cboCON_EMPRESA.A_CampoValor = ""
        Me.cboCON_EMPRESA.A_ComprobarExistencia = True
        Me.cboCON_EMPRESA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCON_EMPRESA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCON_EMPRESA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCON_EMPRESA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCON_EMPRESA.A_ForeColor = System.Drawing.Color.Black
        Me.cboCON_EMPRESA.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCON_EMPRESA.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCON_EMPRESA.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCON_EMPRESA.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCON_EMPRESA.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCON_EMPRESA.FormattingEnabled = True
        Me.cboCON_EMPRESA.Items.AddRange(New Object() {"(Seleccionar)", "CLAUDIO TARQUINO", "SRL"})
        Me.cboCON_EMPRESA.Location = New System.Drawing.Point(243, 197)
        Me.cboCON_EMPRESA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCON_EMPRESA.Name = "cboCON_EMPRESA"
        Me.cboCON_EMPRESA.Size = New System.Drawing.Size(224, 23)
        Me.cboCON_EMPRESA.TabIndex = 17
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(815, 124)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(73, 15)
        Me.Label16.TabIndex = 135
        Me.Label16.Text = "Fecha Salida"
        '
        'txtCON_SALIDA
        '
        Me.txtCON_SALIDA.A_AutoCompleteTextos = Nothing
        Me.txtCON_SALIDA.A_AutoCompleteValores = Nothing
        Me.txtCON_SALIDA.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_SALIDA.A_CambiarColor = True
        Me.txtCON_SALIDA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_SALIDA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_SALIDA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_SALIDA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_SALIDA.A_ForeColor = System.Drawing.Color.Black
        Me.txtCON_SALIDA.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_SALIDA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_SALIDA.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_SALIDA.Location = New System.Drawing.Point(818, 142)
        Me.txtCON_SALIDA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_SALIDA.MaxLength = 100
        Me.txtCON_SALIDA.Name = "txtCON_SALIDA"
        Me.txtCON_SALIDA.Size = New System.Drawing.Size(128, 23)
        Me.txtCON_SALIDA.TabIndex = 11
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(759, 124)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(49, 15)
        Me.Label14.TabIndex = 133
        Me.Label14.Text = "Pax Pos."
        '
        'txtCON_PAX
        '
        Me.txtCON_PAX.A_AutoCompleteTextos = Nothing
        Me.txtCON_PAX.A_AutoCompleteValores = Nothing
        Me.txtCON_PAX.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_PAX.A_CambiarColor = True
        Me.txtCON_PAX.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_PAX.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_PAX.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_PAX.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_PAX.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_PAX.A_Formato = "#,##0"
        Me.txtCON_PAX.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_PAX.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_PAX.ForeColor = System.Drawing.Color.Black
        Me.txtCON_PAX.Location = New System.Drawing.Point(762, 142)
        Me.txtCON_PAX.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_PAX.MaxLength = 4
        Me.txtCON_PAX.Name = "txtCON_PAX"
        Me.txtCON_PAX.Size = New System.Drawing.Size(46, 23)
        Me.txtCON_PAX.TabIndex = 10
        Me.txtCON_PAX.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(719, 124)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(31, 15)
        Me.Label13.TabIndex = 131
        Me.Label13.Text = "NTS"
        '
        'txtCON_NTS
        '
        Me.txtCON_NTS.A_AutoCompleteTextos = Nothing
        Me.txtCON_NTS.A_AutoCompleteValores = Nothing
        Me.txtCON_NTS.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_NTS.A_CambiarColor = True
        Me.txtCON_NTS.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_NTS.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_NTS.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_NTS.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_NTS.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_NTS.A_Formato = "#,##0"
        Me.txtCON_NTS.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_NTS.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_NTS.ForeColor = System.Drawing.Color.Black
        Me.txtCON_NTS.Location = New System.Drawing.Point(722, 142)
        Me.txtCON_NTS.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_NTS.MaxLength = 4
        Me.txtCON_NTS.Name = "txtCON_NTS"
        Me.txtCON_NTS.Size = New System.Drawing.Size(30, 23)
        Me.txtCON_NTS.TabIndex = 9
        Me.txtCON_NTS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(719, 14)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(77, 15)
        Me.Label11.TabIndex = 129
        Me.Label11.Text = "Tipo Contrato"
        '
        'cboCON_CONT_ID
        '
        Me.cboCON_CONT_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCON_CONT_ID.A_CambiarColor = True
        Me.cboCON_CONT_ID.A_CampoMostrar = "CONT_NOMBRE"
        Me.cboCON_CONT_ID.A_CampoValor = "CONT_ID"
        Me.cboCON_CONT_ID.A_ComprobarExistencia = True
        Me.cboCON_CONT_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCON_CONT_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCON_CONT_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCON_CONT_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCON_CONT_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboCON_CONT_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCON_CONT_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCON_CONT_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCON_CONT_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCON_CONT_ID.DisplayMember = "CONT_NOMBRE"
        Me.cboCON_CONT_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCON_CONT_ID.FormattingEnabled = True
        Me.cboCON_CONT_ID.Location = New System.Drawing.Point(722, 32)
        Me.cboCON_CONT_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCON_CONT_ID.Name = "cboCON_CONT_ID"
        Me.cboCON_CONT_ID.Size = New System.Drawing.Size(224, 23)
        Me.cboCON_CONT_ID.TabIndex = 5
        Me.cboCON_CONT_ID.ValueMember = "CONT_ID"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(868, 179)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(65, 15)
        Me.Label10.TabIndex = 127
        Me.Label10.Text = "% Comisión"
        '
        'txtCON_COMISION
        '
        Me.txtCON_COMISION.A_AutoCompleteTextos = Nothing
        Me.txtCON_COMISION.A_AutoCompleteValores = Nothing
        Me.txtCON_COMISION.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_COMISION.A_CambiarColor = True
        Me.txtCON_COMISION.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_COMISION.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_COMISION.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_COMISION.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_COMISION.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_COMISION.A_Formato = "#,##0.00"
        Me.txtCON_COMISION.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_COMISION.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_COMISION.ForeColor = System.Drawing.Color.Black
        Me.txtCON_COMISION.Location = New System.Drawing.Point(871, 197)
        Me.txtCON_COMISION.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_COMISION.MaxLength = 8
        Me.txtCON_COMISION.Name = "txtCON_COMISION"
        Me.txtCON_COMISION.Size = New System.Drawing.Size(75, 23)
        Me.txtCON_COMISION.TabIndex = 20
        Me.txtCON_COMISION.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(474, 179)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(55, 15)
        Me.Label9.TabIndex = 120
        Me.Label9.Text = "Vendedor"
        '
        'cboCON_VEN_ID
        '
        Me.cboCON_VEN_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCON_VEN_ID.A_CambiarColor = True
        Me.cboCON_VEN_ID.A_CampoMostrar = "VEN_NOMBRE"
        Me.cboCON_VEN_ID.A_CampoValor = "VEN_ID"
        Me.cboCON_VEN_ID.A_ComprobarExistencia = True
        Me.cboCON_VEN_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCON_VEN_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCON_VEN_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCON_VEN_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCON_VEN_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboCON_VEN_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCON_VEN_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCON_VEN_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCON_VEN_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCON_VEN_ID.DisplayMember = "VEN_NOMBRE"
        Me.cboCON_VEN_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCON_VEN_ID.FormattingEnabled = True
        Me.cboCON_VEN_ID.Location = New System.Drawing.Point(477, 197)
        Me.cboCON_VEN_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCON_VEN_ID.Name = "cboCON_VEN_ID"
        Me.cboCON_VEN_ID.Size = New System.Drawing.Size(299, 23)
        Me.cboCON_VEN_ID.TabIndex = 18
        Me.cboCON_VEN_ID.ValueMember = "VEN_ID"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(4, 14)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(74, 15)
        Me.Label7.TabIndex = 118
        Me.Label7.Text = "Año Contrato"
        '
        'txtCON_ANO_CONTRATO
        '
        Me.txtCON_ANO_CONTRATO.A_AutoCompleteTextos = Nothing
        Me.txtCON_ANO_CONTRATO.A_AutoCompleteValores = Nothing
        Me.txtCON_ANO_CONTRATO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_ANO_CONTRATO.A_CambiarColor = True
        Me.txtCON_ANO_CONTRATO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_ANO_CONTRATO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_ANO_CONTRATO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_ANO_CONTRATO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_ANO_CONTRATO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_ANO_CONTRATO.A_Formato = "#,##0"
        Me.txtCON_ANO_CONTRATO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_ANO_CONTRATO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_ANO_CONTRATO.ForeColor = System.Drawing.Color.Black
        Me.txtCON_ANO_CONTRATO.Location = New System.Drawing.Point(7, 32)
        Me.txtCON_ANO_CONTRATO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_ANO_CONTRATO.MaxLength = 4
        Me.txtCON_ANO_CONTRATO.Name = "txtCON_ANO_CONTRATO"
        Me.txtCON_ANO_CONTRATO.Size = New System.Drawing.Size(75, 23)
        Me.txtCON_ANO_CONTRATO.TabIndex = 0
        Me.txtCON_ANO_CONTRATO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(804, 69)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(62, 15)
        Me.Label6.TabIndex = 116
        Me.Label6.Text = "Tipo Cuota"
        '
        'cboCON_TIPO
        '
        Me.cboCON_TIPO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCON_TIPO.A_CambiarColor = True
        Me.cboCON_TIPO.A_CampoMostrar = ""
        Me.cboCON_TIPO.A_CampoValor = ""
        Me.cboCON_TIPO.A_ComprobarExistencia = True
        Me.cboCON_TIPO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCON_TIPO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCON_TIPO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCON_TIPO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCON_TIPO.A_ForeColor = System.Drawing.Color.Black
        Me.cboCON_TIPO.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCON_TIPO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCON_TIPO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCON_TIPO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCON_TIPO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCON_TIPO.FormattingEnabled = True
        Me.cboCON_TIPO.Items.AddRange(New Object() {"(Seleccionar)", "MONTO FIJO", "MONTO LIBRE", "INDETERMINADA"})
        Me.cboCON_TIPO.Location = New System.Drawing.Point(807, 87)
        Me.cboCON_TIPO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCON_TIPO.Name = "cboCON_TIPO"
        Me.cboCON_TIPO.Size = New System.Drawing.Size(139, 23)
        Me.cboCON_TIPO.TabIndex = 8
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(4, 179)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 15)
        Me.Label2.TabIndex = 114
        Me.Label2.Text = "Archivo"
        '
        'cmdCON_ARCHIVO_CARGAR
        '
        Me.cmdCON_ARCHIVO_CARGAR.Image = Global.winViajes.My.Resources.Resources.Abrir16
        Me.cmdCON_ARCHIVO_CARGAR.Location = New System.Drawing.Point(7, 197)
        Me.cmdCON_ARCHIVO_CARGAR.Margin = New System.Windows.Forms.Padding(3, 3, 3, 14)
        Me.cmdCON_ARCHIVO_CARGAR.Name = "cmdCON_ARCHIVO_CARGAR"
        Me.cmdCON_ARCHIVO_CARGAR.Size = New System.Drawing.Size(30, 29)
        Me.cmdCON_ARCHIVO_CARGAR.TabIndex = 14
        Me.cmdCON_ARCHIVO_CARGAR.UseVisualStyleBackColor = True
        '
        'cmdCON_ARCHIVO_VER
        '
        Me.cmdCON_ARCHIVO_VER.Image = Global.winViajes.My.Resources.Resources.Ver16
        Me.cmdCON_ARCHIVO_VER.Location = New System.Drawing.Point(43, 197)
        Me.cmdCON_ARCHIVO_VER.Name = "cmdCON_ARCHIVO_VER"
        Me.cmdCON_ARCHIVO_VER.Size = New System.Drawing.Size(30, 29)
        Me.cmdCON_ARCHIVO_VER.TabIndex = 15
        Me.cmdCON_ARCHIVO_VER.UseVisualStyleBackColor = True
        '
        'cmdCON_ARCHIVO_ELIMINAR
        '
        Me.cmdCON_ARCHIVO_ELIMINAR.Image = Global.winViajes.My.Resources.Resources.Eliminar16_2
        Me.cmdCON_ARCHIVO_ELIMINAR.Location = New System.Drawing.Point(79, 197)
        Me.cmdCON_ARCHIVO_ELIMINAR.Name = "cmdCON_ARCHIVO_ELIMINAR"
        Me.cmdCON_ARCHIVO_ELIMINAR.Size = New System.Drawing.Size(30, 29)
        Me.cmdCON_ARCHIVO_ELIMINAR.TabIndex = 16
        Me.cmdCON_ARCHIVO_ELIMINAR.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(174, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 15)
        Me.Label1.TabIndex = 109
        Me.Label1.Text = "Año Viaje"
        '
        'txtCON_ANO
        '
        Me.txtCON_ANO.A_AutoCompleteTextos = Nothing
        Me.txtCON_ANO.A_AutoCompleteValores = Nothing
        Me.txtCON_ANO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_ANO.A_CambiarColor = True
        Me.txtCON_ANO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_ANO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_ANO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_ANO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_ANO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_ANO.A_Formato = "#,##0"
        Me.txtCON_ANO.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_ANO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_ANO.ForeColor = System.Drawing.Color.Black
        Me.txtCON_ANO.Location = New System.Drawing.Point(177, 32)
        Me.txtCON_ANO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_ANO.MaxLength = 4
        Me.txtCON_ANO.Name = "txtCON_ANO"
        Me.txtCON_ANO.Size = New System.Drawing.Size(75, 23)
        Me.txtCON_ANO.TabIndex = 2
        Me.txtCON_ANO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(719, 69)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(80, 15)
        Me.Label5.TabIndex = 107
        Me.Label5.Text = "Imp. x Alumno"
        '
        'txtCON_IMPORTE
        '
        Me.txtCON_IMPORTE.A_AutoCompleteTextos = Nothing
        Me.txtCON_IMPORTE.A_AutoCompleteValores = Nothing
        Me.txtCON_IMPORTE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_IMPORTE.A_CambiarColor = True
        Me.txtCON_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_IMPORTE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_IMPORTE.A_Formato = "#,##0.00"
        Me.txtCON_IMPORTE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_IMPORTE.ForeColor = System.Drawing.Color.Black
        Me.txtCON_IMPORTE.Location = New System.Drawing.Point(722, 87)
        Me.txtCON_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_IMPORTE.MaxLength = 8
        Me.txtCON_IMPORTE.Name = "txtCON_IMPORTE"
        Me.txtCON_IMPORTE.Size = New System.Drawing.Size(75, 23)
        Me.txtCON_IMPORTE.TabIndex = 7
        Me.txtCON_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCON_NUMERO
        '
        Me.txtCON_NUMERO.A_AutoCompleteTextos = Nothing
        Me.txtCON_NUMERO.A_AutoCompleteValores = Nothing
        Me.txtCON_NUMERO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_NUMERO.A_CambiarColor = True
        Me.txtCON_NUMERO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_NUMERO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_NUMERO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_NUMERO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_NUMERO.A_ForeColor = System.Drawing.Color.Black
        Me.txtCON_NUMERO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_NUMERO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_NUMERO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_NUMERO.Location = New System.Drawing.Point(92, 32)
        Me.txtCON_NUMERO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_NUMERO.MaxLength = 10
        Me.txtCON_NUMERO.Name = "txtCON_NUMERO"
        Me.txtCON_NUMERO.Size = New System.Drawing.Size(75, 23)
        Me.txtCON_NUMERO.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(259, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(46, 15)
        Me.Label4.TabIndex = 104
        Me.Label4.Text = "Destino"
        '
        'txtCON_NOMBRE
        '
        Me.txtCON_NOMBRE.A_AutoCompleteTextos = Nothing
        Me.txtCON_NOMBRE.A_AutoCompleteValores = Nothing
        Me.txtCON_NOMBRE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCON_NOMBRE.A_CambiarColor = True
        Me.txtCON_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_NOMBRE.A_ForeColor = System.Drawing.Color.Black
        Me.txtCON_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCON_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCON_NOMBRE.Location = New System.Drawing.Point(262, 32)
        Me.txtCON_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_NOMBRE.MaxLength = 100
        Me.txtCON_NOMBRE.Name = "txtCON_NOMBRE"
        Me.txtCON_NOMBRE.Size = New System.Drawing.Size(205, 23)
        Me.txtCON_NOMBRE.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(4, 240)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(49, 15)
        Me.Label3.TabIndex = 102
        Me.Label3.Text = "Alumnos"
        '
        'grpALU
        '
        Me.grpALU.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpALU.Controls.Add(Me.cmdALU_Agregar)
        Me.grpALU.Controls.Add(Me.cmdALU_Modificar)
        Me.grpALU.Controls.Add(Me.dgALU)
        Me.grpALU.Controls.Add(Me.cmdALU_Eliminar)
        Me.grpALU.Location = New System.Drawing.Point(7, 250)
        Me.grpALU.Margin = New System.Windows.Forms.Padding(7, 3, 3, 3)
        Me.grpALU.Name = "grpALU"
        Me.grpALU.Size = New System.Drawing.Size(939, 271)
        Me.grpALU.TabIndex = 21
        Me.grpALU.TabStop = False
        '
        'cmdALU_Agregar
        '
        Me.cmdALU_Agregar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdALU_Agregar.Image = Global.winViajes.My.Resources.Resources.Agregar16_2
        Me.cmdALU_Agregar.Location = New System.Drawing.Point(831, 236)
        Me.cmdALU_Agregar.Name = "cmdALU_Agregar"
        Me.cmdALU_Agregar.Size = New System.Drawing.Size(30, 29)
        Me.cmdALU_Agregar.TabIndex = 6
        Me.cmdALU_Agregar.UseVisualStyleBackColor = True
        '
        'cmdALU_Modificar
        '
        Me.cmdALU_Modificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdALU_Modificar.Image = Global.winViajes.My.Resources.Resources.Editar16_2
        Me.cmdALU_Modificar.Location = New System.Drawing.Point(867, 236)
        Me.cmdALU_Modificar.Name = "cmdALU_Modificar"
        Me.cmdALU_Modificar.Size = New System.Drawing.Size(30, 29)
        Me.cmdALU_Modificar.TabIndex = 4
        Me.cmdALU_Modificar.UseVisualStyleBackColor = True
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
        Me.dgALU.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cALU_ID, Me.Column2, Me.Column1, Me.cALU_NUMERO, Me.Column3, Me.Column4, Me.Column5, Me.Column6})
        Me.dgALU.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgALU.Location = New System.Drawing.Point(5, 14)
        Me.dgALU.Margin = New System.Windows.Forms.Padding(0)
        Me.dgALU.MultiSelect = False
        Me.dgALU.Name = "dgALU"
        Me.dgALU.ReadOnly = True
        Me.dgALU.RowHeadersVisible = False
        Me.dgALU.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgALU.Size = New System.Drawing.Size(928, 219)
        Me.dgALU.TabIndex = 2
        '
        'cALU_ID
        '
        Me.cALU_ID.DataPropertyName = "ALU_ID"
        Me.cALU_ID.HeaderText = "ID"
        Me.cALU_ID.Name = "cALU_ID"
        Me.cALU_ID.ReadOnly = True
        Me.cALU_ID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cALU_ID.Visible = False
        Me.cALU_ID.Width = 5
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "ALU_ORDEN"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle1
        Me.Column2.HeaderText = "ORDEN"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 50
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "ALU_DNI"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N0"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle2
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
        Me.cALU_NUMERO.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cALU_NUMERO.Width = 350
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "ALU_FECHA_NACIMIENTO"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "d"
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column3.HeaderText = "FEC. NAC."
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "CUPON"
        Me.Column4.HeaderText = "CODIGO CUPON"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 200
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "ALU_BAJA"
        Me.Column5.FalseValue = "N"
        Me.Column5.HeaderText = "BAJA"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.TrueValue = "S"
        Me.Column5.Width = 50
        '
        'Column6
        '
        Me.Column6.DataPropertyName = "ALU_LIBRE"
        Me.Column6.FalseValue = "N"
        Me.Column6.HeaderText = "LIB/MOJ"
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        Me.Column6.TrueValue = "S"
        Me.Column6.Width = 50
        '
        'cmdALU_Eliminar
        '
        Me.cmdALU_Eliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdALU_Eliminar.Image = Global.winViajes.My.Resources.Resources.Eliminar16_2
        Me.cmdALU_Eliminar.Location = New System.Drawing.Point(903, 236)
        Me.cmdALU_Eliminar.Name = "cmdALU_Eliminar"
        Me.cmdALU_Eliminar.Size = New System.Drawing.Size(30, 29)
        Me.cmdALU_Eliminar.TabIndex = 5
        Me.cmdALU_Eliminar.UseVisualStyleBackColor = True
        '
        'txtCON_OBSERVACIONES
        '
        Me.txtCON_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtCON_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtCON_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtCON_OBSERVACIONES.A_CambiarColor = True
        Me.txtCON_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCON_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCON_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCON_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCON_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtCON_OBSERVACIONES.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCON_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtCON_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCON_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtCON_OBSERVACIONES.Location = New System.Drawing.Point(7, 87)
        Me.txtCON_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCON_OBSERVACIONES.MaxLength = 32000
        Me.txtCON_OBSERVACIONES.Multiline = True
        Me.txtCON_OBSERVACIONES.Name = "txtCON_OBSERVACIONES"
        Me.txtCON_OBSERVACIONES.Size = New System.Drawing.Size(705, 78)
        Me.txtCON_OBSERVACIONES.TabIndex = 6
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
        Me.Label12.Location = New System.Drawing.Point(474, 14)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(45, 15)
        Me.Label12.TabIndex = 84
        Me.Label12.Text = "Colegio"
        '
        'cboCON_COL_ID
        '
        Me.cboCON_COL_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboCON_COL_ID.A_CambiarColor = True
        Me.cboCON_COL_ID.A_CampoMostrar = "COL_NOMBRE"
        Me.cboCON_COL_ID.A_CampoValor = "COL_ID"
        Me.cboCON_COL_ID.A_ComprobarExistencia = True
        Me.cboCON_COL_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboCON_COL_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboCON_COL_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboCON_COL_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboCON_COL_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboCON_COL_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboCON_COL_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCON_COL_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCON_COL_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboCON_COL_ID.DisplayMember = "COL_NOMBRE"
        Me.cboCON_COL_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboCON_COL_ID.FormattingEnabled = True
        Me.cboCON_COL_ID.Location = New System.Drawing.Point(477, 32)
        Me.cboCON_COL_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboCON_COL_ID.Name = "cboCON_COL_ID"
        Me.cboCON_COL_ID.Size = New System.Drawing.Size(235, 23)
        Me.cboCON_COL_ID.TabIndex = 4
        Me.cboCON_COL_ID.ValueMember = "COL_ID"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(89, 14)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(68, 15)
        Me.Label15.TabIndex = 38
        Me.Label15.Text = "Nº Contrato"
        '
        'dlgCargar
        '
        Me.dlgCargar.Filter = "Archivo PDF|*.pdf"
        Me.dlgCargar.RestoreDirectory = True
        Me.dlgCargar.Title = "Seleccione el Contrato"
        '
        'frmCONTRATOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(962, 601)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCONTRATOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Contrato"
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
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents cboCON_COL_ID As ABMControles.ComboBoxBase
    Friend WithEvents txtCON_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents grpALU As System.Windows.Forms.GroupBox
    Friend WithEvents cmdALU_Agregar As System.Windows.Forms.Button
    Friend WithEvents cmdALU_Modificar As System.Windows.Forms.Button
    Friend WithEvents dgALU As System.Windows.Forms.DataGridView
    Friend WithEvents cmdALU_Eliminar As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtCON_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents txtCON_NUMERO As ABMControles.TextBoxBase
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtCON_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCON_ANO As ABMControles.TextBoxLong
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmdCON_ARCHIVO_CARGAR As System.Windows.Forms.Button
    Friend WithEvents cmdCON_ARCHIVO_VER As System.Windows.Forms.Button
    Friend WithEvents cmdCON_ARCHIVO_ELIMINAR As System.Windows.Forms.Button
    Friend WithEvents dlgCargar As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cboCON_TIPO As ABMControles.ComboBoxBase
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtCON_ANO_CONTRATO As ABMControles.TextBoxLong
    Friend WithEvents cALU_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cALU_NUMERO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents cboCON_VEN_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtCON_COMISION As ABMControles.TextBoxDouble
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents cboCON_CONT_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtCON_SALIDA As ABMControles.TextBoxBase
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtCON_PAX As ABMControles.TextBoxLong
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtCON_NTS As ABMControles.TextBoxLong
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents cboCON_EMPRESA As ABMControles.ComboBoxBase
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents txtCON_IMPORTE_COMISIONABLE As ABMControles.TextBoxDouble
End Class
