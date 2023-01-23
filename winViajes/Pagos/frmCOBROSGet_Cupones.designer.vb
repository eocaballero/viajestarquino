<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCOBROSGet_Cupones
    Inherits Form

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
        Me.txtCOB_MEDIO = New ABMControles.TextBoxBase
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtBarras = New System.Windows.Forms.TextBox
        Me.grpALU = New System.Windows.Forms.GroupBox
        Me.cmdAgregar = New System.Windows.Forms.Button
        Me.cmdModificar = New System.Windows.Forms.Button
        Me.cmdEliminar = New System.Windows.Forms.Button
        Me.dgCUO = New System.Windows.Forms.DataGridView
        Me.CUO_ID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CCODIGO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cALU_NUMERO = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        Me.grpALU.SuspendLayout()
        CType(Me.dgCUO, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 437)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(789, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAceptar.Location = New System.Drawing.Point(571, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(677, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(789, 437)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(789, 437)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.txtCOB_MEDIO)
        Me.pagDatos.Controls.Add(Me.Label16)
        Me.pagDatos.Controls.Add(Me.txtBarras)
        Me.pagDatos.Controls.Add(Me.grpALU)
        Me.pagDatos.Location = New System.Drawing.Point(4, 22)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(781, 411)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Registrar Cobros Varios"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'txtCOB_MEDIO
        '
        Me.txtCOB_MEDIO.A_BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCOB_MEDIO.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtCOB_MEDIO.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtCOB_MEDIO.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtCOB_MEDIO.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtCOB_MEDIO.A_ForeColor = System.Drawing.Color.Black
        Me.txtCOB_MEDIO.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtCOB_MEDIO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCOB_MEDIO.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtCOB_MEDIO.Location = New System.Drawing.Point(7, 383)
        Me.txtCOB_MEDIO.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtCOB_MEDIO.MaxLength = 32000
        Me.txtCOB_MEDIO.Name = "txtCOB_MEDIO"
        Me.txtCOB_MEDIO.Size = New System.Drawing.Size(266, 21)
        Me.txtCOB_MEDIO.TabIndex = 140
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(4, 365)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(97, 13)
        Me.Label16.TabIndex = 141
        Me.Label16.Text = "Medio de Cobro"
        '
        'txtBarras
        '
        Me.txtBarras.Location = New System.Drawing.Point(385, 383)
        Me.txtBarras.Name = "txtBarras"
        Me.txtBarras.ReadOnly = True
        Me.txtBarras.Size = New System.Drawing.Size(388, 21)
        Me.txtBarras.TabIndex = 105
        '
        'grpALU
        '
        Me.grpALU.Controls.Add(Me.cmdAgregar)
        Me.grpALU.Controls.Add(Me.cmdModificar)
        Me.grpALU.Controls.Add(Me.cmdEliminar)
        Me.grpALU.Controls.Add(Me.dgCUO)
        Me.grpALU.Location = New System.Drawing.Point(7, 3)
        Me.grpALU.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.grpALU.Name = "grpALU"
        Me.grpALU.Size = New System.Drawing.Size(768, 348)
        Me.grpALU.TabIndex = 103
        Me.grpALU.TabStop = False
        '
        'cmdAgregar
        '
        Me.cmdAgregar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAgregar.Image = Global.winViajes.My.Resources.Resources.Agregar16_2
        Me.cmdAgregar.Location = New System.Drawing.Point(660, 315)
        Me.cmdAgregar.Name = "cmdAgregar"
        Me.cmdAgregar.Size = New System.Drawing.Size(30, 29)
        Me.cmdAgregar.TabIndex = 9
        Me.cmdAgregar.UseVisualStyleBackColor = True
        '
        'cmdModificar
        '
        Me.cmdModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdModificar.Image = Global.winViajes.My.Resources.Resources.Editar16_2
        Me.cmdModificar.Location = New System.Drawing.Point(696, 315)
        Me.cmdModificar.Name = "cmdModificar"
        Me.cmdModificar.Size = New System.Drawing.Size(30, 29)
        Me.cmdModificar.TabIndex = 7
        Me.cmdModificar.UseVisualStyleBackColor = True
        '
        'cmdEliminar
        '
        Me.cmdEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdEliminar.Image = Global.winViajes.My.Resources.Resources.Eliminar16_2
        Me.cmdEliminar.Location = New System.Drawing.Point(732, 315)
        Me.cmdEliminar.Name = "cmdEliminar"
        Me.cmdEliminar.Size = New System.Drawing.Size(30, 29)
        Me.cmdEliminar.TabIndex = 8
        Me.cmdEliminar.UseVisualStyleBackColor = True
        '
        'dgCUO
        '
        Me.dgCUO.AllowUserToAddRows = False
        Me.dgCUO.AllowUserToDeleteRows = False
        Me.dgCUO.AllowUserToResizeRows = False
        Me.dgCUO.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgCUO.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgCUO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgCUO.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CUO_ID, Me.Column4, Me.CCODIGO, Me.Column1, Me.Column3, Me.cALU_NUMERO})
        Me.dgCUO.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgCUO.Location = New System.Drawing.Point(5, 14)
        Me.dgCUO.Margin = New System.Windows.Forms.Padding(0)
        Me.dgCUO.MultiSelect = False
        Me.dgCUO.Name = "dgCUO"
        Me.dgCUO.RowHeadersVisible = False
        Me.dgCUO.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgCUO.Size = New System.Drawing.Size(757, 298)
        Me.dgCUO.TabIndex = 2
        '
        'CUO_ID
        '
        Me.CUO_ID.DataPropertyName = "CUO_ID"
        Me.CUO_ID.HeaderText = "CUO_ID"
        Me.CUO_ID.Name = "CUO_ID"
        Me.CUO_ID.Visible = False
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "ALU_NOMBRE"
        Me.Column4.HeaderText = "ALUMNO"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 340
        '
        'CCODIGO
        '
        Me.CCODIGO.DataPropertyName = "ALU_CODIGO"
        Me.CCODIGO.HeaderText = "CODIGO"
        Me.CCODIGO.Name = "CCODIGO"
        Me.CCODIGO.ReadOnly = True
        Me.CCODIGO.Width = 150
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "CUO_NUMERO"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N0"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle2
        Me.Column1.HeaderText = "CUOTA"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 60
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "COB_FECHA"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "d"
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column3.HeaderText = "FECHA"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'cALU_NUMERO
        '
        Me.cALU_NUMERO.DataPropertyName = "COB_IMPORTE"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        Me.cALU_NUMERO.DefaultCellStyle = DataGridViewCellStyle4
        Me.cALU_NUMERO.HeaderText = "IMPORTE"
        Me.cALU_NUMERO.Name = "cALU_NUMERO"
        Me.cALU_NUMERO.ReadOnly = True
        Me.cALU_NUMERO.Width = 75
        '
        'Timer1
        '
        Me.Timer1.Interval = 2000
        '
        'frmCOBROSGet_Cupones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(789, 483)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCOBROSGet_Cupones"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Registrar Cobros Varios"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        Me.grpALU.ResumeLayout(False)
        CType(Me.dgCUO, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents grpALU As System.Windows.Forms.GroupBox
    Friend WithEvents dgCUO As System.Windows.Forms.DataGridView
    Friend WithEvents txtBarras As System.Windows.Forms.TextBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents CUO_ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CCODIGO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cALU_NUMERO As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtCOB_MEDIO As ABMControles.TextBoxBase
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents cmdAgregar As System.Windows.Forms.Button
    Friend WithEvents cmdModificar As System.Windows.Forms.Button
    Friend WithEvents cmdEliminar As System.Windows.Forms.Button
End Class
