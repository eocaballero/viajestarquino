<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCONTRATOSGet_ALUMNOS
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
        Me.chkALU_ACOMPANANTE = New ABMControles.CheckBoxBase
        Me.Label20 = New System.Windows.Forms.Label
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.Label19 = New System.Windows.Forms.Label
        Me.txtALU_IMPORTE = New ABMControles.TextBoxDouble
        Me.Label18 = New System.Windows.Forms.Label
        Me.txtALU_IMPORTE_COMISIONABLE = New ABMControles.TextBoxDouble
        Me.Label17 = New System.Windows.Forms.Label
        Me.cboALU_CONDICION = New ABMControles.ComboBoxBase
        Me.Label16 = New System.Windows.Forms.Label
        Me.cboALU_TIPO = New ABMControles.ComboBoxBase
        Me.chkALU_BAJA = New ABMControles.CheckBoxBase
        Me.Label11 = New System.Windows.Forms.Label
        Me.grpALU = New System.Windows.Forms.GroupBox
        Me.txtALU_BAJA_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtALU_BAJA_REINTEGRO = New ABMControles.TextBoxDouble
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtALU_BAJA_MOTIVO = New ABMControles.TextBoxBase
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtALU_BAJA_FECHA = New ABMControles.TextBoxDate
        Me.txtALU_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtALU_TELEFONO = New ABMControles.TextBoxBase
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtALU_MAIL = New ABMControles.TextBoxBase
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtALU_FECHA_NACIMIENTO = New ABMControles.TextBoxDate
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtALU_DNI = New ABMControles.TextBoxLong
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtALU_NOMBRE = New ABMControles.TextBoxBase
        Me.Label5 = New System.Windows.Forms.Label
        Me.TextBoxBase2 = New ABMControles.TextBoxBase
        Me.Label6 = New System.Windows.Forms.Label
        Me.TextBoxDate1 = New ABMControles.TextBoxDate
        Me.Label7 = New System.Windows.Forms.Label
        Me.TextBoxLong1 = New ABMControles.TextBoxLong
        Me.Label8 = New System.Windows.Forms.Label
        Me.TextBoxBase3 = New ABMControles.TextBoxBase
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        Me.grpALU.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.chkALU_ACOMPANANTE)
        Me.Panel1.Controls.Add(Me.Label20)
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 516)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(629, 46)
        Me.Panel1.TabIndex = 0
        '
        'chkALU_ACOMPANANTE
        '
        Me.chkALU_ACOMPANANTE.A_FocusBackColor = System.Drawing.SystemColors.Control
        Me.chkALU_ACOMPANANTE.A_FocusForeColor = System.Drawing.SystemColors.ControlText
        Me.chkALU_ACOMPANANTE.A_ValorFalso = "N"
        Me.chkALU_ACOMPANANTE.A_ValorVerdadero = "S"
        Me.chkALU_ACOMPANANTE.AutoSize = True
        Me.chkALU_ACOMPANANTE.CheckAlign = System.Drawing.ContentAlignment.TopLeft
        Me.chkALU_ACOMPANANTE.Location = New System.Drawing.Point(11, 18)
        Me.chkALU_ACOMPANANTE.Name = "chkALU_ACOMPANANTE"
        Me.chkALU_ACOMPANANTE.Size = New System.Drawing.Size(15, 14)
        Me.chkALU_ACOMPANANTE.TabIndex = 134
        Me.chkALU_ACOMPANANTE.UseVisualStyleBackColor = True
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(32, 18)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(75, 15)
        Me.Label20.TabIndex = 133
        Me.Label20.Text = "Acompañante"
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(411, 9)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(100, 29)
        Me.cmdAceptar.TabIndex = 2
        Me.cmdAceptar.Text = "Aceptar"
        Me.cmdAceptar.UseVisualStyleBackColor = True
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCancelar.Image = Global.winViajes.My.Resources.Resources.Cancelar16
        Me.cmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdCancelar.Location = New System.Drawing.Point(517, 9)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(100, 29)
        Me.cmdCancelar.TabIndex = 3
        Me.cmdCancelar.Text = "Cancelar"
        Me.cmdCancelar.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.TabControl1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(629, 516)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(629, 516)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label19)
        Me.pagDatos.Controls.Add(Me.txtALU_IMPORTE)
        Me.pagDatos.Controls.Add(Me.Label18)
        Me.pagDatos.Controls.Add(Me.txtALU_IMPORTE_COMISIONABLE)
        Me.pagDatos.Controls.Add(Me.Label17)
        Me.pagDatos.Controls.Add(Me.cboALU_CONDICION)
        Me.pagDatos.Controls.Add(Me.Label16)
        Me.pagDatos.Controls.Add(Me.cboALU_TIPO)
        Me.pagDatos.Controls.Add(Me.chkALU_BAJA)
        Me.pagDatos.Controls.Add(Me.Label11)
        Me.pagDatos.Controls.Add(Me.grpALU)
        Me.pagDatos.Controls.Add(Me.txtALU_OBSERVACIONES)
        Me.pagDatos.Controls.Add(Me.Label10)
        Me.pagDatos.Controls.Add(Me.Label9)
        Me.pagDatos.Controls.Add(Me.txtALU_TELEFONO)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.txtALU_MAIL)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtALU_FECHA_NACIMIENTO)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtALU_DNI)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.txtALU_NOMBRE)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(621, 488)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Alumno"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(449, 234)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(48, 15)
        Me.Label19.TabIndex = 132
        Me.Label19.Text = "Importe"
        '
        'txtALU_IMPORTE
        '
        Me.txtALU_IMPORTE.A_AutoCompleteTextos = Nothing
        Me.txtALU_IMPORTE.A_AutoCompleteValores = Nothing
        Me.txtALU_IMPORTE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_IMPORTE.A_CambiarColor = True
        Me.txtALU_IMPORTE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_IMPORTE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_IMPORTE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_IMPORTE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_IMPORTE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_IMPORTE.A_Formato = "#,##0.00"
        Me.txtALU_IMPORTE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_IMPORTE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_IMPORTE.ForeColor = System.Drawing.Color.Black
        Me.txtALU_IMPORTE.Location = New System.Drawing.Point(452, 252)
        Me.txtALU_IMPORTE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_IMPORTE.MaxLength = 8
        Me.txtALU_IMPORTE.Name = "txtALU_IMPORTE"
        Me.txtALU_IMPORTE.ReadOnly = True
        Me.txtALU_IMPORTE.Size = New System.Drawing.Size(75, 23)
        Me.txtALU_IMPORTE.TabIndex = 8
        Me.txtALU_IMPORTE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(534, 234)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(100, 15)
        Me.Label18.TabIndex = 130
        Me.Label18.Text = "Imp. Comisionable"
        '
        'txtALU_IMPORTE_COMISIONABLE
        '
        Me.txtALU_IMPORTE_COMISIONABLE.A_AutoCompleteTextos = Nothing
        Me.txtALU_IMPORTE_COMISIONABLE.A_AutoCompleteValores = Nothing
        Me.txtALU_IMPORTE_COMISIONABLE.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_IMPORTE_COMISIONABLE.A_CambiarColor = True
        Me.txtALU_IMPORTE_COMISIONABLE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_IMPORTE_COMISIONABLE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_IMPORTE_COMISIONABLE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_IMPORTE_COMISIONABLE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_IMPORTE_COMISIONABLE.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_IMPORTE_COMISIONABLE.A_Formato = "#,##0.00"
        Me.txtALU_IMPORTE_COMISIONABLE.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_IMPORTE_COMISIONABLE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_IMPORTE_COMISIONABLE.ForeColor = System.Drawing.Color.Black
        Me.txtALU_IMPORTE_COMISIONABLE.Location = New System.Drawing.Point(537, 252)
        Me.txtALU_IMPORTE_COMISIONABLE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_IMPORTE_COMISIONABLE.MaxLength = 8
        Me.txtALU_IMPORTE_COMISIONABLE.Name = "txtALU_IMPORTE_COMISIONABLE"
        Me.txtALU_IMPORTE_COMISIONABLE.Size = New System.Drawing.Size(75, 23)
        Me.txtALU_IMPORTE_COMISIONABLE.TabIndex = 9
        Me.txtALU_IMPORTE_COMISIONABLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(249, 234)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(58, 15)
        Me.Label17.TabIndex = 128
        Me.Label17.Text = "Condición"
        '
        'cboALU_CONDICION
        '
        Me.cboALU_CONDICION.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboALU_CONDICION.A_CambiarColor = True
        Me.cboALU_CONDICION.A_CampoMostrar = ""
        Me.cboALU_CONDICION.A_CampoValor = ""
        Me.cboALU_CONDICION.A_ComprobarExistencia = True
        Me.cboALU_CONDICION.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboALU_CONDICION.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboALU_CONDICION.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboALU_CONDICION.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboALU_CONDICION.A_ForeColor = System.Drawing.Color.Black
        Me.cboALU_CONDICION.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboALU_CONDICION.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboALU_CONDICION.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboALU_CONDICION.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboALU_CONDICION.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboALU_CONDICION.FormattingEnabled = True
        Me.cboALU_CONDICION.Items.AddRange(New Object() {"(Seleccionar)", "NORMAL", "LIBERADO", "MOJADO"})
        Me.cboALU_CONDICION.Location = New System.Drawing.Point(252, 252)
        Me.cboALU_CONDICION.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboALU_CONDICION.Name = "cboALU_CONDICION"
        Me.cboALU_CONDICION.Size = New System.Drawing.Size(190, 23)
        Me.cboALU_CONDICION.TabIndex = 7
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(4, 234)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(77, 15)
        Me.Label16.TabIndex = 126
        Me.Label16.Text = "Tipo de Cuota"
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
        Me.cboALU_TIPO.Location = New System.Drawing.Point(7, 252)
        Me.cboALU_TIPO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboALU_TIPO.Name = "cboALU_TIPO"
        Me.cboALU_TIPO.Size = New System.Drawing.Size(235, 23)
        Me.cboALU_TIPO.TabIndex = 6
        '
        'chkALU_BAJA
        '
        Me.chkALU_BAJA.A_FocusBackColor = System.Drawing.SystemColors.Control
        Me.chkALU_BAJA.A_FocusForeColor = System.Drawing.SystemColors.ControlText
        Me.chkALU_BAJA.A_ValorFalso = "N"
        Me.chkALU_BAJA.A_ValorVerdadero = "S"
        Me.chkALU_BAJA.AutoSize = True
        Me.chkALU_BAJA.CheckAlign = System.Drawing.ContentAlignment.TopLeft
        Me.chkALU_BAJA.Location = New System.Drawing.Point(36, 289)
        Me.chkALU_BAJA.Name = "chkALU_BAJA"
        Me.chkALU_BAJA.Size = New System.Drawing.Size(15, 14)
        Me.chkALU_BAJA.TabIndex = 124
        Me.chkALU_BAJA.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(4, 289)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(30, 15)
        Me.Label11.TabIndex = 123
        Me.Label11.Text = "Baja"
        '
        'grpALU
        '
        Me.grpALU.Controls.Add(Me.txtALU_BAJA_OBSERVACIONES)
        Me.grpALU.Controls.Add(Me.Label15)
        Me.grpALU.Controls.Add(Me.Label14)
        Me.grpALU.Controls.Add(Me.txtALU_BAJA_REINTEGRO)
        Me.grpALU.Controls.Add(Me.Label13)
        Me.grpALU.Controls.Add(Me.txtALU_BAJA_MOTIVO)
        Me.grpALU.Controls.Add(Me.Label12)
        Me.grpALU.Controls.Add(Me.txtALU_BAJA_FECHA)
        Me.grpALU.Location = New System.Drawing.Point(7, 299)
        Me.grpALU.Margin = New System.Windows.Forms.Padding(7, 3, 3, 3)
        Me.grpALU.Name = "grpALU"
        Me.grpALU.Size = New System.Drawing.Size(605, 180)
        Me.grpALU.TabIndex = 10
        Me.grpALU.TabStop = False
        '
        'txtALU_BAJA_OBSERVACIONES
        '
        Me.txtALU_BAJA_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtALU_BAJA_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtALU_BAJA_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtALU_BAJA_OBSERVACIONES.A_CambiarColor = True
        Me.txtALU_BAJA_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_BAJA_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_BAJA_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_BAJA_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_BAJA_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtALU_BAJA_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtALU_BAJA_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_BAJA_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtALU_BAJA_OBSERVACIONES.Location = New System.Drawing.Point(11, 92)
        Me.txtALU_BAJA_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_BAJA_OBSERVACIONES.MaxLength = 32000
        Me.txtALU_BAJA_OBSERVACIONES.Multiline = True
        Me.txtALU_BAJA_OBSERVACIONES.Name = "txtALU_BAJA_OBSERVACIONES"
        Me.txtALU_BAJA_OBSERVACIONES.ReadOnly = True
        Me.txtALU_BAJA_OBSERVACIONES.Size = New System.Drawing.Size(585, 78)
        Me.txtALU_BAJA_OBSERVACIONES.TabIndex = 3
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(8, 74)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(83, 15)
        Me.Label15.TabIndex = 123
        Me.Label15.Text = "Observaciones"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(516, 19)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(57, 15)
        Me.Label14.TabIndex = 121
        Me.Label14.Text = "Reintegro"
        '
        'txtALU_BAJA_REINTEGRO
        '
        Me.txtALU_BAJA_REINTEGRO.A_AutoCompleteTextos = Nothing
        Me.txtALU_BAJA_REINTEGRO.A_AutoCompleteValores = Nothing
        Me.txtALU_BAJA_REINTEGRO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtALU_BAJA_REINTEGRO.A_CambiarColor = True
        Me.txtALU_BAJA_REINTEGRO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_BAJA_REINTEGRO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_BAJA_REINTEGRO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_BAJA_REINTEGRO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_BAJA_REINTEGRO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtALU_BAJA_REINTEGRO.A_Formato = "#,##0.00"
        Me.txtALU_BAJA_REINTEGRO.BackColor = System.Drawing.Color.White
        Me.txtALU_BAJA_REINTEGRO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_BAJA_REINTEGRO.ForeColor = System.Drawing.Color.Black
        Me.txtALU_BAJA_REINTEGRO.Location = New System.Drawing.Point(519, 37)
        Me.txtALU_BAJA_REINTEGRO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_BAJA_REINTEGRO.MaxLength = 8
        Me.txtALU_BAJA_REINTEGRO.Name = "txtALU_BAJA_REINTEGRO"
        Me.txtALU_BAJA_REINTEGRO.ReadOnly = True
        Me.txtALU_BAJA_REINTEGRO.Size = New System.Drawing.Size(75, 23)
        Me.txtALU_BAJA_REINTEGRO.TabIndex = 2
        Me.txtALU_BAJA_REINTEGRO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(93, 19)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(43, 15)
        Me.Label13.TabIndex = 119
        Me.Label13.Text = "Motivo"
        '
        'txtALU_BAJA_MOTIVO
        '
        Me.txtALU_BAJA_MOTIVO.A_AutoCompleteTextos = Nothing
        Me.txtALU_BAJA_MOTIVO.A_AutoCompleteValores = Nothing
        Me.txtALU_BAJA_MOTIVO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_BAJA_MOTIVO.A_CambiarColor = True
        Me.txtALU_BAJA_MOTIVO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_BAJA_MOTIVO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_BAJA_MOTIVO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_BAJA_MOTIVO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_BAJA_MOTIVO.A_ForeColor = System.Drawing.Color.Black
        Me.txtALU_BAJA_MOTIVO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_BAJA_MOTIVO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_BAJA_MOTIVO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_BAJA_MOTIVO.Location = New System.Drawing.Point(96, 37)
        Me.txtALU_BAJA_MOTIVO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_BAJA_MOTIVO.MaxLength = 100
        Me.txtALU_BAJA_MOTIVO.Name = "txtALU_BAJA_MOTIVO"
        Me.txtALU_BAJA_MOTIVO.ReadOnly = True
        Me.txtALU_BAJA_MOTIVO.Size = New System.Drawing.Size(413, 23)
        Me.txtALU_BAJA_MOTIVO.TabIndex = 1
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(8, 19)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(37, 15)
        Me.Label12.TabIndex = 117
        Me.Label12.Text = "Fecha"
        '
        'txtALU_BAJA_FECHA
        '
        Me.txtALU_BAJA_FECHA.A_AutoCompleteTextos = Nothing
        Me.txtALU_BAJA_FECHA.A_AutoCompleteValores = Nothing
        Me.txtALU_BAJA_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_BAJA_FECHA.A_CambiarColor = True
        Me.txtALU_BAJA_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_BAJA_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_BAJA_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_BAJA_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_BAJA_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_BAJA_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_BAJA_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_BAJA_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtALU_BAJA_FECHA.Location = New System.Drawing.Point(11, 37)
        Me.txtALU_BAJA_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_BAJA_FECHA.MaxLength = 10
        Me.txtALU_BAJA_FECHA.Name = "txtALU_BAJA_FECHA"
        Me.txtALU_BAJA_FECHA.ReadOnly = True
        Me.txtALU_BAJA_FECHA.Size = New System.Drawing.Size(75, 23)
        Me.txtALU_BAJA_FECHA.TabIndex = 0
        Me.txtALU_BAJA_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtALU_OBSERVACIONES
        '
        Me.txtALU_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtALU_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtALU_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtALU_OBSERVACIONES.A_CambiarColor = True
        Me.txtALU_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtALU_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtALU_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtALU_OBSERVACIONES.Location = New System.Drawing.Point(7, 142)
        Me.txtALU_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_OBSERVACIONES.MaxLength = 32000
        Me.txtALU_OBSERVACIONES.Multiline = True
        Me.txtALU_OBSERVACIONES.Name = "txtALU_OBSERVACIONES"
        Me.txtALU_OBSERVACIONES.Size = New System.Drawing.Size(605, 78)
        Me.txtALU_OBSERVACIONES.TabIndex = 5
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(4, 124)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(83, 15)
        Me.Label10.TabIndex = 121
        Me.Label10.Text = "Observaciones"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(424, 69)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(53, 15)
        Me.Label9.TabIndex = 119
        Me.Label9.Text = "Teléfono"
        '
        'txtALU_TELEFONO
        '
        Me.txtALU_TELEFONO.A_AutoCompleteTextos = Nothing
        Me.txtALU_TELEFONO.A_AutoCompleteValores = Nothing
        Me.txtALU_TELEFONO.A_BackColor = System.Drawing.Color.White
        Me.txtALU_TELEFONO.A_CambiarColor = True
        Me.txtALU_TELEFONO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_TELEFONO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_TELEFONO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_TELEFONO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_TELEFONO.A_ForeColor = System.Drawing.Color.Black
        Me.txtALU_TELEFONO.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtALU_TELEFONO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_TELEFONO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtALU_TELEFONO.Location = New System.Drawing.Point(427, 87)
        Me.txtALU_TELEFONO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_TELEFONO.MaxLength = 20
        Me.txtALU_TELEFONO.Name = "txtALU_TELEFONO"
        Me.txtALU_TELEFONO.Size = New System.Drawing.Size(185, 23)
        Me.txtALU_TELEFONO.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(4, 69)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(30, 15)
        Me.Label3.TabIndex = 117
        Me.Label3.Text = "Mail"
        '
        'txtALU_MAIL
        '
        Me.txtALU_MAIL.A_AutoCompleteTextos = Nothing
        Me.txtALU_MAIL.A_AutoCompleteValores = Nothing
        Me.txtALU_MAIL.A_BackColor = System.Drawing.Color.White
        Me.txtALU_MAIL.A_CambiarColor = True
        Me.txtALU_MAIL.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_MAIL.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_MAIL.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_MAIL.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_MAIL.A_ForeColor = System.Drawing.Color.Black
        Me.txtALU_MAIL.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtALU_MAIL.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_MAIL.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtALU_MAIL.Location = New System.Drawing.Point(7, 87)
        Me.txtALU_MAIL.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_MAIL.MaxLength = 100
        Me.txtALU_MAIL.Name = "txtALU_MAIL"
        Me.txtALU_MAIL.Size = New System.Drawing.Size(410, 23)
        Me.txtALU_MAIL.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(534, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 15)
        Me.Label2.TabIndex = 115
        Me.Label2.Text = "Fec. Nac."
        '
        'txtALU_FECHA_NACIMIENTO
        '
        Me.txtALU_FECHA_NACIMIENTO.A_AutoCompleteTextos = Nothing
        Me.txtALU_FECHA_NACIMIENTO.A_AutoCompleteValores = Nothing
        Me.txtALU_FECHA_NACIMIENTO.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtALU_FECHA_NACIMIENTO.A_CambiarColor = True
        Me.txtALU_FECHA_NACIMIENTO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_FECHA_NACIMIENTO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_FECHA_NACIMIENTO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_FECHA_NACIMIENTO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_FECHA_NACIMIENTO.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtALU_FECHA_NACIMIENTO.BackColor = System.Drawing.Color.White
        Me.txtALU_FECHA_NACIMIENTO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_FECHA_NACIMIENTO.ForeColor = System.Drawing.Color.Black
        Me.txtALU_FECHA_NACIMIENTO.Location = New System.Drawing.Point(537, 32)
        Me.txtALU_FECHA_NACIMIENTO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_FECHA_NACIMIENTO.MaxLength = 10
        Me.txtALU_FECHA_NACIMIENTO.Name = "txtALU_FECHA_NACIMIENTO"
        Me.txtALU_FECHA_NACIMIENTO.Size = New System.Drawing.Size(75, 23)
        Me.txtALU_FECHA_NACIMIENTO.TabIndex = 2
        Me.txtALU_FECHA_NACIMIENTO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(4, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(30, 15)
        Me.Label1.TabIndex = 113
        Me.Label1.Text = "DNI"
        '
        'txtALU_DNI
        '
        Me.txtALU_DNI.A_AutoCompleteTextos = Nothing
        Me.txtALU_DNI.A_AutoCompleteValores = Nothing
        Me.txtALU_DNI.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_DNI.A_CambiarColor = True
        Me.txtALU_DNI.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_DNI.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_DNI.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_DNI.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_DNI.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_DNI.A_Formato = "#,##0"
        Me.txtALU_DNI.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_DNI.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_DNI.ForeColor = System.Drawing.Color.Black
        Me.txtALU_DNI.Location = New System.Drawing.Point(7, 32)
        Me.txtALU_DNI.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_DNI.MaxLength = 8
        Me.txtALU_DNI.Name = "txtALU_DNI"
        Me.txtALU_DNI.Size = New System.Drawing.Size(100, 23)
        Me.txtALU_DNI.TabIndex = 0
        Me.txtALU_DNI.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(114, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 15)
        Me.Label4.TabIndex = 112
        Me.Label4.Text = "Nombre"
        '
        'txtALU_NOMBRE
        '
        Me.txtALU_NOMBRE.A_AutoCompleteTextos = Nothing
        Me.txtALU_NOMBRE.A_AutoCompleteValores = Nothing
        Me.txtALU_NOMBRE.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtALU_NOMBRE.A_CambiarColor = True
        Me.txtALU_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtALU_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtALU_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtALU_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtALU_NOMBRE.A_ForeColor = System.Drawing.Color.Black
        Me.txtALU_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtALU_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtALU_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtALU_NOMBRE.Location = New System.Drawing.Point(117, 32)
        Me.txtALU_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtALU_NOMBRE.MaxLength = 100
        Me.txtALU_NOMBRE.Name = "txtALU_NOMBRE"
        Me.txtALU_NOMBRE.Size = New System.Drawing.Size(410, 23)
        Me.txtALU_NOMBRE.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(4, 69)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(26, 13)
        Me.Label5.TabIndex = 117
        Me.Label5.Text = "Mail"
        '
        'TextBoxBase2
        '
        Me.TextBoxBase2.A_AutoCompleteTextos = Nothing
        Me.TextBoxBase2.A_AutoCompleteValores = Nothing
        Me.TextBoxBase2.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxBase2.A_CambiarColor = True
        Me.TextBoxBase2.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.TextBoxBase2.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.TextBoxBase2.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.TextBoxBase2.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.TextBoxBase2.A_ForeColor = System.Drawing.Color.Black
        Me.TextBoxBase2.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.TextBoxBase2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxBase2.Enabled = False
        Me.TextBoxBase2.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.TextBoxBase2.Location = New System.Drawing.Point(7, 87)
        Me.TextBoxBase2.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.TextBoxBase2.MaxLength = 100
        Me.TextBoxBase2.Name = "TextBoxBase2"
        Me.TextBoxBase2.Size = New System.Drawing.Size(410, 20)
        Me.TextBoxBase2.TabIndex = 116
        Me.TextBoxBase2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(534, 14)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(54, 13)
        Me.Label6.TabIndex = 115
        Me.Label6.Text = "Fec. Nac."
        '
        'TextBoxDate1
        '
        Me.TextBoxDate1.A_AutoCompleteTextos = Nothing
        Me.TextBoxDate1.A_AutoCompleteValores = Nothing
        Me.TextBoxDate1.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.TextBoxDate1.A_CambiarColor = True
        Me.TextBoxDate1.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.TextBoxDate1.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.TextBoxDate1.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.TextBoxDate1.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.TextBoxDate1.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.TextBoxDate1.BackColor = System.Drawing.Color.White
        Me.TextBoxDate1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxDate1.ForeColor = System.Drawing.Color.Black
        Me.TextBoxDate1.Location = New System.Drawing.Point(537, 32)
        Me.TextBoxDate1.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.TextBoxDate1.MaxLength = 10
        Me.TextBoxDate1.Name = "TextBoxDate1"
        Me.TextBoxDate1.Size = New System.Drawing.Size(75, 20)
        Me.TextBoxDate1.TabIndex = 2
        Me.TextBoxDate1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(4, 14)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(26, 13)
        Me.Label7.TabIndex = 113
        Me.Label7.Text = "DNI"
        '
        'TextBoxLong1
        '
        Me.TextBoxLong1.A_AutoCompleteTextos = Nothing
        Me.TextBoxLong1.A_AutoCompleteValores = Nothing
        Me.TextBoxLong1.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.TextBoxLong1.A_CambiarColor = True
        Me.TextBoxLong1.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.TextBoxLong1.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.TextBoxLong1.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.TextBoxLong1.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.TextBoxLong1.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.TextBoxLong1.A_Formato = "#,##0"
        Me.TextBoxLong1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxLong1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxLong1.ForeColor = System.Drawing.Color.Black
        Me.TextBoxLong1.Location = New System.Drawing.Point(7, 32)
        Me.TextBoxLong1.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.TextBoxLong1.MaxLength = 8
        Me.TextBoxLong1.Name = "TextBoxLong1"
        Me.TextBoxLong1.Size = New System.Drawing.Size(100, 20)
        Me.TextBoxLong1.TabIndex = 0
        Me.TextBoxLong1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(114, 14)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(44, 13)
        Me.Label8.TabIndex = 112
        Me.Label8.Text = "Nombre"
        '
        'TextBoxBase3
        '
        Me.TextBoxBase3.A_AutoCompleteTextos = Nothing
        Me.TextBoxBase3.A_AutoCompleteValores = Nothing
        Me.TextBoxBase3.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBoxBase3.A_CambiarColor = True
        Me.TextBoxBase3.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.TextBoxBase3.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.TextBoxBase3.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.TextBoxBase3.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.TextBoxBase3.A_ForeColor = System.Drawing.Color.Black
        Me.TextBoxBase3.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.TextBoxBase3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxBase3.Enabled = False
        Me.TextBoxBase3.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.TextBoxBase3.Location = New System.Drawing.Point(117, 32)
        Me.TextBoxBase3.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.TextBoxBase3.MaxLength = 100
        Me.TextBoxBase3.Name = "TextBoxBase3"
        Me.TextBoxBase3.Size = New System.Drawing.Size(410, 20)
        Me.TextBoxBase3.TabIndex = 1
        Me.TextBoxBase3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'frmCONTRATOSGet_ALUMNOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(629, 562)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCONTRATOSGet_ALUMNOS"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Alumno"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        Me.grpALU.ResumeLayout(False)
        Me.grpALU.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtALU_DNI As ABMControles.TextBoxLong
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtALU_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtALU_FECHA_NACIMIENTO As ABMControles.TextBoxDate
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtALU_TELEFONO As ABMControles.TextBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtALU_MAIL As ABMControles.TextBoxBase
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TextBoxBase2 As ABMControles.TextBoxBase
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TextBoxDate1 As ABMControles.TextBoxDate
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TextBoxLong1 As ABMControles.TextBoxLong
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents TextBoxBase3 As ABMControles.TextBoxBase
    Friend WithEvents txtALU_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents chkALU_BAJA As ABMControles.CheckBoxBase
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents grpALU As System.Windows.Forms.GroupBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtALU_BAJA_MOTIVO As ABMControles.TextBoxBase
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtALU_BAJA_FECHA As ABMControles.TextBoxDate
    Friend WithEvents txtALU_BAJA_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtALU_BAJA_REINTEGRO As ABMControles.TextBoxDouble
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents txtALU_IMPORTE_COMISIONABLE As ABMControles.TextBoxDouble
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents cboALU_CONDICION As ABMControles.ComboBoxBase
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents cboALU_TIPO As ABMControles.ComboBoxBase
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtALU_IMPORTE As ABMControles.TextBoxDouble
    Friend WithEvents chkALU_ACOMPANANTE As ABMControles.CheckBoxBase
    Friend WithEvents Label20 As System.Windows.Forms.Label
End Class
