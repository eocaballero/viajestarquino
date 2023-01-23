<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVOUCHERS_EGRESOSGet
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
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.txtVEGR_DESCRIPCION = New ABMControles.TextBoxBase
        Me.Label8 = New System.Windows.Forms.Label
        Me.cboVEGR_CON_ID = New ABMControles.ComboBoxBase
        Me.Label3 = New System.Windows.Forms.Label
        Me.cboVEGR_COL_ID = New ABMControles.ComboBoxBase
        Me.Label6 = New System.Windows.Forms.Label
        Me.cboVEGR_VOU_ID = New ABMControles.ComboBoxBase
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtVEGR_CANTIDAD = New ABMControles.TextBoxLong
        Me.cboVEGR_PRO_ID = New ABMControles.ComboBoxBase
        Me.txtVEGR_OBSERVACIONES = New ABMControles.TextBoxBase
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtVEGR_FECHA = New ABMControles.TextBoxDate
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtVEGR_CANTIDAD_DETALLE = New ABMControles.TextBoxBase
        Me.Label9 = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 378)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(830, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(612, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(718, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(830, 378)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(830, 378)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.txtVEGR_CANTIDAD_DETALLE)
        Me.pagDatos.Controls.Add(Me.Label9)
        Me.pagDatos.Controls.Add(Me.txtVEGR_DESCRIPCION)
        Me.pagDatos.Controls.Add(Me.Label8)
        Me.pagDatos.Controls.Add(Me.cboVEGR_CON_ID)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.cboVEGR_COL_ID)
        Me.pagDatos.Controls.Add(Me.Label6)
        Me.pagDatos.Controls.Add(Me.cboVEGR_VOU_ID)
        Me.pagDatos.Controls.Add(Me.Label4)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtVEGR_CANTIDAD)
        Me.pagDatos.Controls.Add(Me.cboVEGR_PRO_ID)
        Me.pagDatos.Controls.Add(Me.Label7)
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.txtVEGR_FECHA)
        Me.pagDatos.Controls.Add(Me.Label5)
        Me.pagDatos.Controls.Add(Me.txtVEGR_OBSERVACIONES)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(822, 350)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Egreso/Emisión de Vouchers"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'txtVEGR_DESCRIPCION
        '
        Me.txtVEGR_DESCRIPCION.A_AutoCompleteTextos = Nothing
        Me.txtVEGR_DESCRIPCION.A_AutoCompleteValores = Nothing
        Me.txtVEGR_DESCRIPCION.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtVEGR_DESCRIPCION.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVEGR_DESCRIPCION.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVEGR_DESCRIPCION.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVEGR_DESCRIPCION.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVEGR_DESCRIPCION.A_ForeColor = System.Drawing.Color.Black
        Me.txtVEGR_DESCRIPCION.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtVEGR_DESCRIPCION.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVEGR_DESCRIPCION.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtVEGR_DESCRIPCION.Location = New System.Drawing.Point(11, 197)
        Me.txtVEGR_DESCRIPCION.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVEGR_DESCRIPCION.MaxLength = 100
        Me.txtVEGR_DESCRIPCION.Name = "txtVEGR_DESCRIPCION"
        Me.txtVEGR_DESCRIPCION.Size = New System.Drawing.Size(803, 23)
        Me.txtVEGR_DESCRIPCION.TabIndex = 7
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(8, 179)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(69, 15)
        Me.Label8.TabIndex = 119
        Me.Label8.Text = "Descripción"
        '
        'cboVEGR_CON_ID
        '
        Me.cboVEGR_CON_ID.A_BackColor = System.Drawing.Color.White
        Me.cboVEGR_CON_ID.A_CampoMostrar = "CON_NOMBRE"
        Me.cboVEGR_CON_ID.A_CampoValor = "CON_ID"
        Me.cboVEGR_CON_ID.A_ComprobarExistencia = True
        Me.cboVEGR_CON_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboVEGR_CON_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboVEGR_CON_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboVEGR_CON_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboVEGR_CON_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboVEGR_CON_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboVEGR_CON_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboVEGR_CON_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboVEGR_CON_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.cboVEGR_CON_ID.DisplayMember = "CON_NOMBRE"
        Me.cboVEGR_CON_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.cboVEGR_CON_ID.FormattingEnabled = True
        Me.cboVEGR_CON_ID.Location = New System.Drawing.Point(367, 87)
        Me.cboVEGR_CON_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboVEGR_CON_ID.Name = "cboVEGR_CON_ID"
        Me.cboVEGR_CON_ID.Size = New System.Drawing.Size(447, 23)
        Me.cboVEGR_CON_ID.TabIndex = 4
        Me.cboVEGR_CON_ID.ValueMember = "CON_ID"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(364, 69)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 15)
        Me.Label3.TabIndex = 117
        Me.Label3.Text = "Contrato"
        '
        'cboVEGR_COL_ID
        '
        Me.cboVEGR_COL_ID.A_BackColor = System.Drawing.Color.White
        Me.cboVEGR_COL_ID.A_CampoMostrar = "COL_NOMBRE"
        Me.cboVEGR_COL_ID.A_CampoValor = "COL_ID"
        Me.cboVEGR_COL_ID.A_ComprobarExistencia = True
        Me.cboVEGR_COL_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboVEGR_COL_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboVEGR_COL_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboVEGR_COL_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboVEGR_COL_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboVEGR_COL_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboVEGR_COL_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboVEGR_COL_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboVEGR_COL_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.cboVEGR_COL_ID.DisplayMember = "COL_NOMBRE"
        Me.cboVEGR_COL_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.cboVEGR_COL_ID.FormattingEnabled = True
        Me.cboVEGR_COL_ID.Location = New System.Drawing.Point(11, 87)
        Me.cboVEGR_COL_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboVEGR_COL_ID.Name = "cboVEGR_COL_ID"
        Me.cboVEGR_COL_ID.Size = New System.Drawing.Size(346, 23)
        Me.cboVEGR_COL_ID.TabIndex = 3
        Me.cboVEGR_COL_ID.ValueMember = "COL_ID"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(8, 69)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(45, 15)
        Me.Label6.TabIndex = 116
        Me.Label6.Text = "Colegio"
        '
        'cboVEGR_VOU_ID
        '
        Me.cboVEGR_VOU_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboVEGR_VOU_ID.A_CampoMostrar = "VOU_NOMBRE"
        Me.cboVEGR_VOU_ID.A_CampoValor = "VOU_ID"
        Me.cboVEGR_VOU_ID.A_ComprobarExistencia = True
        Me.cboVEGR_VOU_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboVEGR_VOU_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboVEGR_VOU_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboVEGR_VOU_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboVEGR_VOU_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboVEGR_VOU_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboVEGR_VOU_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboVEGR_VOU_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboVEGR_VOU_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboVEGR_VOU_ID.DisplayMember = "VOU_NOMBRE"
        Me.cboVEGR_VOU_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboVEGR_VOU_ID.FormattingEnabled = True
        Me.cboVEGR_VOU_ID.Location = New System.Drawing.Point(367, 32)
        Me.cboVEGR_VOU_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboVEGR_VOU_ID.Name = "cboVEGR_VOU_ID"
        Me.cboVEGR_VOU_ID.Size = New System.Drawing.Size(447, 23)
        Me.cboVEGR_VOU_ID.TabIndex = 2
        Me.cboVEGR_VOU_ID.ValueMember = "VOU_ID"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(364, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 15)
        Me.Label4.TabIndex = 113
        Me.Label4.Text = "Servicio"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 124)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 15)
        Me.Label1.TabIndex = 111
        Me.Label1.Text = "Cantidad"
        '
        'txtVEGR_CANTIDAD
        '
        Me.txtVEGR_CANTIDAD.A_AutoCompleteTextos = Nothing
        Me.txtVEGR_CANTIDAD.A_AutoCompleteValores = Nothing
        Me.txtVEGR_CANTIDAD.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtVEGR_CANTIDAD.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVEGR_CANTIDAD.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVEGR_CANTIDAD.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVEGR_CANTIDAD.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVEGR_CANTIDAD.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtVEGR_CANTIDAD.A_Formato = "#,##0"
        Me.txtVEGR_CANTIDAD.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtVEGR_CANTIDAD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVEGR_CANTIDAD.ForeColor = System.Drawing.Color.Black
        Me.txtVEGR_CANTIDAD.Location = New System.Drawing.Point(11, 142)
        Me.txtVEGR_CANTIDAD.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVEGR_CANTIDAD.MaxLength = 4
        Me.txtVEGR_CANTIDAD.Name = "txtVEGR_CANTIDAD"
        Me.txtVEGR_CANTIDAD.Size = New System.Drawing.Size(75, 23)
        Me.txtVEGR_CANTIDAD.TabIndex = 5
        Me.txtVEGR_CANTIDAD.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cboVEGR_PRO_ID
        '
        Me.cboVEGR_PRO_ID.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cboVEGR_PRO_ID.A_CampoMostrar = "PRO_NOMBRE"
        Me.cboVEGR_PRO_ID.A_CampoValor = "PRO_ID"
        Me.cboVEGR_PRO_ID.A_ComprobarExistencia = True
        Me.cboVEGR_PRO_ID.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboVEGR_PRO_ID.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboVEGR_PRO_ID.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboVEGR_PRO_ID.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboVEGR_PRO_ID.A_ForeColor = System.Drawing.Color.Black
        Me.cboVEGR_PRO_ID.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboVEGR_PRO_ID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboVEGR_PRO_ID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboVEGR_PRO_ID.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.cboVEGR_PRO_ID.DisplayMember = "PRO_NOMBRE"
        Me.cboVEGR_PRO_ID.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.cboVEGR_PRO_ID.FormattingEnabled = True
        Me.cboVEGR_PRO_ID.Location = New System.Drawing.Point(96, 32)
        Me.cboVEGR_PRO_ID.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.cboVEGR_PRO_ID.Name = "cboVEGR_PRO_ID"
        Me.cboVEGR_PRO_ID.Size = New System.Drawing.Size(261, 23)
        Me.cboVEGR_PRO_ID.TabIndex = 1
        Me.cboVEGR_PRO_ID.ValueMember = "PRO_ID"
        '
        'txtVEGR_OBSERVACIONES
        '
        Me.txtVEGR_OBSERVACIONES.A_AutoCompleteTextos = Nothing
        Me.txtVEGR_OBSERVACIONES.A_AutoCompleteValores = Nothing
        Me.txtVEGR_OBSERVACIONES.A_BackColor = System.Drawing.Color.White
        Me.txtVEGR_OBSERVACIONES.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVEGR_OBSERVACIONES.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVEGR_OBSERVACIONES.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVEGR_OBSERVACIONES.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVEGR_OBSERVACIONES.A_ForeColor = System.Drawing.Color.Black
        Me.txtVEGR_OBSERVACIONES.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtVEGR_OBSERVACIONES.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVEGR_OBSERVACIONES.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtVEGR_OBSERVACIONES.Location = New System.Drawing.Point(11, 252)
        Me.txtVEGR_OBSERVACIONES.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVEGR_OBSERVACIONES.MaxLength = 32000
        Me.txtVEGR_OBSERVACIONES.Multiline = True
        Me.txtVEGR_OBSERVACIONES.Name = "txtVEGR_OBSERVACIONES"
        Me.txtVEGR_OBSERVACIONES.Size = New System.Drawing.Size(803, 90)
        Me.txtVEGR_OBSERVACIONES.TabIndex = 8
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 234)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(83, 15)
        Me.Label7.TabIndex = 43
        Me.Label7.Text = "Observaciones"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(37, 15)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Fecha"
        '
        'txtVEGR_FECHA
        '
        Me.txtVEGR_FECHA.A_AutoCompleteTextos = Nothing
        Me.txtVEGR_FECHA.A_AutoCompleteValores = Nothing
        Me.txtVEGR_FECHA.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtVEGR_FECHA.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVEGR_FECHA.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVEGR_FECHA.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVEGR_FECHA.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVEGR_FECHA.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtVEGR_FECHA.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtVEGR_FECHA.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVEGR_FECHA.ForeColor = System.Drawing.Color.Black
        Me.txtVEGR_FECHA.Location = New System.Drawing.Point(11, 32)
        Me.txtVEGR_FECHA.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVEGR_FECHA.MaxLength = 10
        Me.txtVEGR_FECHA.Name = "txtVEGR_FECHA"
        Me.txtVEGR_FECHA.Size = New System.Drawing.Size(75, 23)
        Me.txtVEGR_FECHA.TabIndex = 0
        Me.txtVEGR_FECHA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(93, 14)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 15)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "Proveedor"
        '
        'txtVEGR_CANTIDAD_DETALLE
        '
        Me.txtVEGR_CANTIDAD_DETALLE.A_AutoCompleteTextos = Nothing
        Me.txtVEGR_CANTIDAD_DETALLE.A_AutoCompleteValores = Nothing
        Me.txtVEGR_CANTIDAD_DETALLE.A_BackColor = System.Drawing.Color.White
        Me.txtVEGR_CANTIDAD_DETALLE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtVEGR_CANTIDAD_DETALLE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtVEGR_CANTIDAD_DETALLE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtVEGR_CANTIDAD_DETALLE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtVEGR_CANTIDAD_DETALLE.A_ForeColor = System.Drawing.Color.Black
        Me.txtVEGR_CANTIDAD_DETALLE.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtVEGR_CANTIDAD_DETALLE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtVEGR_CANTIDAD_DETALLE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtVEGR_CANTIDAD_DETALLE.Location = New System.Drawing.Point(96, 142)
        Me.txtVEGR_CANTIDAD_DETALLE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtVEGR_CANTIDAD_DETALLE.MaxLength = 100
        Me.txtVEGR_CANTIDAD_DETALLE.Name = "txtVEGR_CANTIDAD_DETALLE"
        Me.txtVEGR_CANTIDAD_DETALLE.Size = New System.Drawing.Size(718, 23)
        Me.txtVEGR_CANTIDAD_DETALLE.TabIndex = 6
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(93, 124)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(97, 15)
        Me.Label9.TabIndex = 121
        Me.Label9.Text = "Cantidad (detalle)"
        '
        'frmVOUCHERS_EGRESOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(830, 424)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Comic Sans MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmVOUCHERS_EGRESOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Egreso/Emisión de Vouchers"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtVEGR_OBSERVACIONES As ABMControles.TextBoxBase
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtVEGR_FECHA As ABMControles.TextBoxDate
    Friend WithEvents cboVEGR_PRO_ID As ABMControles.ComboBoxBase
    Friend WithEvents cboVEGR_VOU_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtVEGR_CANTIDAD As ABMControles.TextBoxLong
    Friend WithEvents cboVEGR_CON_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cboVEGR_COL_ID As ABMControles.ComboBoxBase
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtVEGR_DESCRIPCION As ABMControles.TextBoxBase
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtVEGR_CANTIDAD_DETALLE As ABMControles.TextBoxBase
    Friend WithEvents Label9 As System.Windows.Forms.Label
End Class
