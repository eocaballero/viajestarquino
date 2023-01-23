<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSEGURIDAD_USUARIOS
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSEGURIDAD_USUARIOS))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel
        Me.cmdAgregar = New System.Windows.Forms.Button
        Me.cmdModificar = New System.Windows.Forms.Button
        Me.cmdReestablecer = New System.Windows.Forms.Button
        Me.cmdSalir = New System.Windows.Forms.Button
        Me.cmdEliminar = New System.Windows.Forms.Button
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel
        Me.dgDatos = New System.Windows.Forms.DataGridView
        Me.cUSR_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cUSR_LOGIN = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cUSR_NOMBRE = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.cboFiltroGrupo = New ABMControles.ComboBoxBase
        Me.txtFiltroNombre = New ABMControles.TextBoxBase
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtFiltroLogin = New ABMControles.TextBoxBase
        Me.tmrFiltros = New System.Windows.Forms.Timer(Me.components)
        Me.TableLayoutPanel1.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        CType(Me.dgDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.TableLayoutPanel1.ColumnCount = 7
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.cmdAgregar, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.cmdModificar, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.cmdReestablecer, 4, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.cmdSalir, 6, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.cmdEliminar, 2, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle)
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(687, 62)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'cmdAgregar
        '
        Me.cmdAgregar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAgregar.Image = Global.winViajes.My.Resources.Resources.Agregar32
        Me.cmdAgregar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdAgregar.Location = New System.Drawing.Point(3, 3)
        Me.cmdAgregar.Name = "cmdAgregar"
        Me.cmdAgregar.Size = New System.Drawing.Size(66, 56)
        Me.cmdAgregar.TabIndex = 0
        Me.cmdAgregar.Text = "Agregar"
        Me.cmdAgregar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdAgregar.UseVisualStyleBackColor = True
        '
        'cmdModificar
        '
        Me.cmdModificar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdModificar.Image = Global.winViajes.My.Resources.Resources.Editar32
        Me.cmdModificar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdModificar.Location = New System.Drawing.Point(75, 3)
        Me.cmdModificar.Name = "cmdModificar"
        Me.cmdModificar.Size = New System.Drawing.Size(66, 56)
        Me.cmdModificar.TabIndex = 1
        Me.cmdModificar.Text = "Editar"
        Me.cmdModificar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdModificar.UseVisualStyleBackColor = True
        '
        'cmdReestablecer
        '
        Me.cmdReestablecer.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdReestablecer.Image = CType(resources.GetObject("cmdReestablecer.Image"), System.Drawing.Image)
        Me.cmdReestablecer.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdReestablecer.Location = New System.Drawing.Point(291, 3)
        Me.cmdReestablecer.Name = "cmdReestablecer"
        Me.cmdReestablecer.Size = New System.Drawing.Size(66, 56)
        Me.cmdReestablecer.TabIndex = 3
        Me.cmdReestablecer.Text = "Clave"
        Me.cmdReestablecer.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdReestablecer.UseVisualStyleBackColor = True
        '
        'cmdSalir
        '
        Me.cmdSalir.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdSalir.Image = Global.winViajes.My.Resources.Resources.Salir32
        Me.cmdSalir.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdSalir.Location = New System.Drawing.Point(618, 3)
        Me.cmdSalir.Name = "cmdSalir"
        Me.cmdSalir.Size = New System.Drawing.Size(66, 56)
        Me.cmdSalir.TabIndex = 4
        Me.cmdSalir.Text = "Salir"
        Me.cmdSalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdSalir.UseVisualStyleBackColor = True
        '
        'cmdEliminar
        '
        Me.cmdEliminar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdEliminar.Image = Global.winViajes.My.Resources.Resources.Eliminar32
        Me.cmdEliminar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.cmdEliminar.Location = New System.Drawing.Point(147, 3)
        Me.cmdEliminar.Name = "cmdEliminar"
        Me.cmdEliminar.Size = New System.Drawing.Size(66, 56)
        Me.cmdEliminar.TabIndex = 2
        Me.cmdEliminar.Text = "Eliminar"
        Me.cmdEliminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdEliminar.UseVisualStyleBackColor = True
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle)
        Me.TableLayoutPanel2.Controls.Add(Me.dgDatos, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TableLayoutPanel1, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.GroupBox1, 0, 2)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel2.Margin = New System.Windows.Forms.Padding(1)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.Padding = New System.Windows.Forms.Padding(3)
        Me.TableLayoutPanel2.RowCount = 3
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(693, 475)
        Me.TableLayoutPanel2.TabIndex = 2
        '
        'dgDatos
        '
        Me.dgDatos.AllowUserToAddRows = False
        Me.dgDatos.AllowUserToDeleteRows = False
        Me.dgDatos.AllowUserToResizeRows = False
        Me.dgDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgDatos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cUSR_ID, Me.cUSR_LOGIN, Me.cUSR_NOMBRE})
        Me.dgDatos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgDatos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgDatos.Location = New System.Drawing.Point(3, 65)
        Me.dgDatos.Margin = New System.Windows.Forms.Padding(0)
        Me.dgDatos.MultiSelect = False
        Me.dgDatos.Name = "dgDatos"
        Me.dgDatos.ReadOnly = True
        Me.dgDatos.RowHeadersVisible = False
        Me.dgDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgDatos.Size = New System.Drawing.Size(687, 332)
        Me.dgDatos.TabIndex = 1
        '
        'cUSR_ID
        '
        Me.cUSR_ID.DataPropertyName = "USR_ID"
        Me.cUSR_ID.HeaderText = "ID"
        Me.cUSR_ID.Name = "cUSR_ID"
        Me.cUSR_ID.ReadOnly = True
        Me.cUSR_ID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cUSR_ID.Visible = False
        Me.cUSR_ID.Width = 5
        '
        'cUSR_LOGIN
        '
        Me.cUSR_LOGIN.DataPropertyName = "USR_LOGIN"
        Me.cUSR_LOGIN.HeaderText = "LOGIN"
        Me.cUSR_LOGIN.Name = "cUSR_LOGIN"
        Me.cUSR_LOGIN.ReadOnly = True
        Me.cUSR_LOGIN.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cUSR_LOGIN.Width = 140
        '
        'cUSR_NOMBRE
        '
        Me.cUSR_NOMBRE.DataPropertyName = "USR_NOMBRE"
        Me.cUSR_NOMBRE.HeaderText = "NOMBRE"
        Me.cUSR_NOMBRE.Name = "cUSR_NOMBRE"
        Me.cUSR_NOMBRE.ReadOnly = True
        Me.cUSR_NOMBRE.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cUSR_NOMBRE.Width = 520
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.cboFiltroGrupo)
        Me.GroupBox1.Controls.Add(Me.txtFiltroNombre)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtFiltroLogin)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(6, 400)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(681, 69)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Filtros"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(463, 18)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Grupo"
        '
        'cboFiltroGrupo
        '
        Me.cboFiltroGrupo.A_BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.cboFiltroGrupo.A_CampoMostrar = "GRP_NOMBRE"
        Me.cboFiltroGrupo.A_CampoValor = "GRP_ID"
        Me.cboFiltroGrupo.A_ComprobarExistencia = True
        Me.cboFiltroGrupo.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.cboFiltroGrupo.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.cboFiltroGrupo.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.cboFiltroGrupo.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.cboFiltroGrupo.A_ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.cboFiltroGrupo.A_MensajeSeleccion = "(Seleccionar)"
        Me.cboFiltroGrupo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboFiltroGrupo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboFiltroGrupo.BackColor = System.Drawing.SystemColors.Window
        Me.cboFiltroGrupo.DisplayMember = "GRP_NOMBRE"
        Me.cboFiltroGrupo.ForeColor = System.Drawing.SystemColors.WindowText
        Me.cboFiltroGrupo.FormattingEnabled = True
        Me.cboFiltroGrupo.Location = New System.Drawing.Point(467, 37)
        Me.cboFiltroGrupo.Margin = New System.Windows.Forms.Padding(7, 3, 7, 14)
        Me.cboFiltroGrupo.Name = "cboFiltroGrupo"
        Me.cboFiltroGrupo.Size = New System.Drawing.Size(204, 21)
        Me.cboFiltroGrupo.TabIndex = 2
        Me.cboFiltroGrupo.ValueMember = "GRP_ID"
        '
        'txtFiltroNombre
        '
        Me.txtFiltroNombre.A_BackColor = System.Drawing.Color.White
        Me.txtFiltroNombre.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtFiltroNombre.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtFiltroNombre.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtFiltroNombre.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtFiltroNombre.A_ForeColor = System.Drawing.Color.Black
        Me.txtFiltroNombre.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtFiltroNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtFiltroNombre.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtFiltroNombre.Location = New System.Drawing.Point(143, 37)
        Me.txtFiltroNombre.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtFiltroNombre.MaxLength = 100
        Me.txtFiltroNombre.Name = "txtFiltroNombre"
        Me.txtFiltroNombre.Size = New System.Drawing.Size(312, 21)
        Me.txtFiltroNombre.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(140, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Nombre"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Login"
        '
        'txtFiltroLogin
        '
        Me.txtFiltroLogin.A_BackColor = System.Drawing.Color.White
        Me.txtFiltroLogin.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtFiltroLogin.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtFiltroLogin.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtFiltroLogin.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtFiltroLogin.A_ForeColor = System.Drawing.Color.Black
        Me.txtFiltroLogin.BackColor = Global.winViajes.My.MySettings.Default.BackColorOpcional
        Me.txtFiltroLogin.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtFiltroLogin.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorOpcional
        Me.txtFiltroLogin.Location = New System.Drawing.Point(10, 37)
        Me.txtFiltroLogin.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtFiltroLogin.MaxLength = 10
        Me.txtFiltroLogin.Name = "txtFiltroLogin"
        Me.txtFiltroLogin.Size = New System.Drawing.Size(122, 21)
        Me.txtFiltroLogin.TabIndex = 0
        '
        'tmrFiltros
        '
        Me.tmrFiltros.Interval = 1000
        '
        'frmSEGURIDAD_USUARIOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(693, 475)
        Me.Controls.Add(Me.TableLayoutPanel2)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimumSize = New System.Drawing.Size(699, 457)
        Me.Name = "frmSEGURIDAD_USUARIOS"
        Me.Text = "Usuarios"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        CType(Me.dgDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents cmdAgregar As System.Windows.Forms.Button
    Friend WithEvents cmdModificar As System.Windows.Forms.Button
    Friend WithEvents TableLayoutPanel2 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents cmdSalir As System.Windows.Forms.Button
    Friend WithEvents cmdEliminar As System.Windows.Forms.Button
    Friend WithEvents dgDatos As System.Windows.Forms.DataGridView
    Friend WithEvents cmdReestablecer As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtFiltroNombre As ABMControles.TextBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtFiltroLogin As ABMControles.TextBoxBase
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cboFiltroGrupo As ABMControles.ComboBoxBase
    Friend WithEvents tmrFiltros As System.Windows.Forms.Timer
    Friend WithEvents cUSR_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cUSR_LOGIN As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cUSR_NOMBRE As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
