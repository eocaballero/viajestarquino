<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSEGURIDAD_USUARIOSGet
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmdAceptar = New System.Windows.Forms.Button
        Me.cmdCancelar = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.pagDatos = New System.Windows.Forms.TabPage
        Me.Label2 = New System.Windows.Forms.Label
        Me.dgUGR = New System.Windows.Forms.DataGridView
        Me.cUGR_GRP_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cUGR_SELECCIONADA = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.cGRP_NOMBRE = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.txtUSR_NOMBRE = New ABMControles.TextBoxBase
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtUSR_LOGIN = New ABMControles.TextBoxBase
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        CType(Me.dgUGR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 323)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(471, 46)
        Me.Panel1.TabIndex = 0
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.Location = New System.Drawing.Point(253, 9)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(100, 29)
        Me.cmdAceptar.TabIndex = 0
        Me.cmdAceptar.Text = "Aceptar"
        Me.cmdAceptar.UseVisualStyleBackColor = True
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCancelar.Image = Global.winViajes.My.Resources.Resources.cancelar16
        Me.cmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdCancelar.Location = New System.Drawing.Point(359, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(471, 323)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(471, 323)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.dgUGR)
        Me.pagDatos.Controls.Add(Me.txtUSR_NOMBRE)
        Me.pagDatos.Controls.Add(Me.Label3)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtUSR_LOGIN)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(463, 297)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Usuario"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(3, 69)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(119, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Grupos de Usuarios"
        '
        'dgUGR
        '
        Me.dgUGR.AllowUserToAddRows = False
        Me.dgUGR.AllowUserToDeleteRows = False
        Me.dgUGR.AllowUserToResizeRows = False
        Me.dgUGR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgUGR.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cUGR_GRP_ID, Me.cUGR_SELECCIONADA, Me.cGRP_NOMBRE})
        Me.dgUGR.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dgUGR.Location = New System.Drawing.Point(7, 88)
        Me.dgUGR.Margin = New System.Windows.Forms.Padding(3, 3, 3, 14)
        Me.dgUGR.Name = "dgUGR"
        Me.dgUGR.RowHeadersVisible = False
        Me.dgUGR.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgUGR.Size = New System.Drawing.Size(450, 200)
        Me.dgUGR.TabIndex = 2
        '
        'cUGR_GRP_ID
        '
        Me.cUGR_GRP_ID.DataPropertyName = "UGR_GRP_ID"
        Me.cUGR_GRP_ID.HeaderText = "ID"
        Me.cUGR_GRP_ID.Name = "cUGR_GRP_ID"
        Me.cUGR_GRP_ID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cUGR_GRP_ID.Visible = False
        Me.cUGR_GRP_ID.Width = 5
        '
        'cUGR_SELECCIONADA
        '
        Me.cUGR_SELECCIONADA.DataPropertyName = "UGR_SELECCIONADA"
        Me.cUGR_SELECCIONADA.FalseValue = "N"
        Me.cUGR_SELECCIONADA.HeaderText = ""
        Me.cUGR_SELECCIONADA.Name = "cUGR_SELECCIONADA"
        Me.cUGR_SELECCIONADA.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cUGR_SELECCIONADA.TrueValue = "S"
        Me.cUGR_SELECCIONADA.Width = 35
        '
        'cGRP_NOMBRE
        '
        Me.cGRP_NOMBRE.DataPropertyName = "GRP_NOMBRE"
        DataGridViewCellStyle1.NullValue = Nothing
        Me.cGRP_NOMBRE.DefaultCellStyle = DataGridViewCellStyle1
        Me.cGRP_NOMBRE.HeaderText = "GRUPO"
        Me.cGRP_NOMBRE.Name = "cGRP_NOMBRE"
        Me.cGRP_NOMBRE.ReadOnly = True
        Me.cGRP_NOMBRE.Width = 385
        '
        'txtUSR_NOMBRE
        '
        Me.txtUSR_NOMBRE.A_BackColor = System.Drawing.Color.Tan
        Me.txtUSR_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtUSR_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtUSR_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtUSR_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtUSR_NOMBRE.A_ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtUSR_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtUSR_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtUSR_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtUSR_NOMBRE.Location = New System.Drawing.Point(140, 32)
        Me.txtUSR_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtUSR_NOMBRE.MaxLength = 100
        Me.txtUSR_NOMBRE.Name = "txtUSR_NOMBRE"
        Me.txtUSR_NOMBRE.Size = New System.Drawing.Size(317, 21)
        Me.txtUSR_NOMBRE.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(136, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Nombre"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Login"
        '
        'txtUSR_LOGIN
        '
        Me.txtUSR_LOGIN.A_BackColor = System.Drawing.Color.Tan
        Me.txtUSR_LOGIN.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtUSR_LOGIN.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtUSR_LOGIN.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtUSR_LOGIN.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtUSR_LOGIN.A_ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtUSR_LOGIN.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtUSR_LOGIN.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtUSR_LOGIN.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtUSR_LOGIN.Location = New System.Drawing.Point(7, 32)
        Me.txtUSR_LOGIN.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtUSR_LOGIN.MaxLength = 10
        Me.txtUSR_LOGIN.Name = "txtUSR_LOGIN"
        Me.txtUSR_LOGIN.Size = New System.Drawing.Size(122, 21)
        Me.txtUSR_LOGIN.TabIndex = 0
        '
        'frmSEGURIDAD_USUARIOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(471, 369)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSEGURIDAD_USUARIOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Usuario"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        CType(Me.dgUGR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents txtUSR_LOGIN As ABMControles.TextBoxBase
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents txtUSR_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents dgUGR As System.Windows.Forms.DataGridView
    Friend WithEvents cUGR_GRP_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cUGR_SELECCIONADA As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents cGRP_NOMBRE As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
