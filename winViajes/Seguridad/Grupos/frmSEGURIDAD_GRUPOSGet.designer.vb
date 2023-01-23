<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSEGURIDAD_GRUPOSGet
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
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtGRP_NOMBRE = New ABMControles.TextBoxBase
        Me.dgOpciones = New System.Windows.Forms.DataGridView
        Me.cOPC_NOMBRE = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.cEJECUTAR = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.cAGREGAR = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.cMODIFICAR = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.cELIMINAR = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.cVER = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.pagDatos.SuspendLayout()
        CType(Me.dgOpciones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cmdAceptar)
        Me.Panel1.Controls.Add(Me.cmdCancelar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 610)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(793, 46)
        Me.Panel1.TabIndex = 1
        '
        'cmdAceptar
        '
        Me.cmdAceptar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdAceptar.Image = Global.winViajes.My.Resources.Resources.Aceptar16
        Me.cmdAceptar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.cmdAceptar.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.cmdAceptar.Location = New System.Drawing.Point(575, 9)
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
        Me.cmdCancelar.Location = New System.Drawing.Point(681, 9)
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
        Me.Panel2.Size = New System.Drawing.Size(793, 610)
        Me.Panel2.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.pagDatos)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(793, 610)
        Me.TabControl1.TabIndex = 0
        '
        'pagDatos
        '
        Me.pagDatos.Controls.Add(Me.Label2)
        Me.pagDatos.Controls.Add(Me.Label1)
        Me.pagDatos.Controls.Add(Me.txtGRP_NOMBRE)
        Me.pagDatos.Controls.Add(Me.dgOpciones)
        Me.pagDatos.Location = New System.Drawing.Point(4, 24)
        Me.pagDatos.Name = "pagDatos"
        Me.pagDatos.Padding = New System.Windows.Forms.Padding(3, 14, 3, 3)
        Me.pagDatos.Size = New System.Drawing.Size(785, 582)
        Me.pagDatos.TabIndex = 0
        Me.pagDatos.Text = "Grupo"
        Me.pagDatos.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label2.Location = New System.Drawing.Point(3, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 15)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Nombre"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.Label1.Location = New System.Drawing.Point(3, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 15)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Opciones"
        '
        'txtGRP_NOMBRE
        '
        Me.txtGRP_NOMBRE.A_BackColor = System.Drawing.Color.Tan
        Me.txtGRP_NOMBRE.A_DisabledBackColor = Global.winViajes.My.MySettings.Default.BackColorDeshabilitado
        Me.txtGRP_NOMBRE.A_DisabledForeColor = Global.winViajes.My.MySettings.Default.ForeColorDeshabilitado
        Me.txtGRP_NOMBRE.A_FocusBackColor = Global.winViajes.My.MySettings.Default.BackColorSeleccionado
        Me.txtGRP_NOMBRE.A_FocusForeColor = Global.winViajes.My.MySettings.Default.ForeColorSeleccionado
        Me.txtGRP_NOMBRE.A_ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtGRP_NOMBRE.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtGRP_NOMBRE.BackColor = Global.winViajes.My.MySettings.Default.BackColorObligatorio
        Me.txtGRP_NOMBRE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtGRP_NOMBRE.ForeColor = Global.winViajes.My.MySettings.Default.ForeColorObligatorio
        Me.txtGRP_NOMBRE.Location = New System.Drawing.Point(7, 32)
        Me.txtGRP_NOMBRE.Margin = New System.Windows.Forms.Padding(7, 3, 3, 14)
        Me.txtGRP_NOMBRE.MaxLength = 100
        Me.txtGRP_NOMBRE.Name = "txtGRP_NOMBRE"
        Me.txtGRP_NOMBRE.Size = New System.Drawing.Size(772, 23)
        Me.txtGRP_NOMBRE.TabIndex = 0
        '
        'dgOpciones
        '
        Me.dgOpciones.AllowUserToAddRows = False
        Me.dgOpciones.AllowUserToDeleteRows = False
        Me.dgOpciones.AllowUserToResizeRows = False
        Me.dgOpciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgOpciones.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cOPC_NOMBRE, Me.cEJECUTAR, Me.cAGREGAR, Me.cMODIFICAR, Me.cELIMINAR, Me.cVER})
        Me.dgOpciones.Location = New System.Drawing.Point(6, 88)
        Me.dgOpciones.Margin = New System.Windows.Forms.Padding(3, 3, 3, 14)
        Me.dgOpciones.Name = "dgOpciones"
        Me.dgOpciones.RowHeadersVisible = False
        Me.dgOpciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgOpciones.Size = New System.Drawing.Size(773, 488)
        Me.dgOpciones.TabIndex = 1
        '
        'cOPC_NOMBRE
        '
        Me.cOPC_NOMBRE.DataPropertyName = "OPC_DESCRIPCION"
        DataGridViewCellStyle1.NullValue = Nothing
        Me.cOPC_NOMBRE.DefaultCellStyle = DataGridViewCellStyle1
        Me.cOPC_NOMBRE.HeaderText = "OPCION"
        Me.cOPC_NOMBRE.Name = "cOPC_NOMBRE"
        Me.cOPC_NOMBRE.ReadOnly = True
        Me.cOPC_NOMBRE.Width = 490
        '
        'cEJECUTAR
        '
        Me.cEJECUTAR.DataPropertyName = "GOP_EJECUTAR"
        Me.cEJECUTAR.FalseValue = "N"
        Me.cEJECUTAR.HeaderText = "EJEC"
        Me.cEJECUTAR.Name = "cEJECUTAR"
        Me.cEJECUTAR.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cEJECUTAR.TrueValue = "S"
        Me.cEJECUTAR.Width = 50
        '
        'cAGREGAR
        '
        Me.cAGREGAR.DataPropertyName = "GOP_AGREGAR"
        Me.cAGREGAR.FalseValue = "N"
        Me.cAGREGAR.HeaderText = "AÑD"
        Me.cAGREGAR.Name = "cAGREGAR"
        Me.cAGREGAR.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cAGREGAR.TrueValue = "S"
        Me.cAGREGAR.Width = 50
        '
        'cMODIFICAR
        '
        Me.cMODIFICAR.DataPropertyName = "GOP_MODIFICAR"
        Me.cMODIFICAR.FalseValue = "N"
        Me.cMODIFICAR.HeaderText = "MOD"
        Me.cMODIFICAR.Name = "cMODIFICAR"
        Me.cMODIFICAR.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cMODIFICAR.TrueValue = "S"
        Me.cMODIFICAR.Width = 50
        '
        'cELIMINAR
        '
        Me.cELIMINAR.DataPropertyName = "GOP_ELIMINAR"
        Me.cELIMINAR.FalseValue = "N"
        Me.cELIMINAR.HeaderText = "ELIM"
        Me.cELIMINAR.Name = "cELIMINAR"
        Me.cELIMINAR.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cELIMINAR.TrueValue = "S"
        Me.cELIMINAR.Width = 50
        '
        'cVER
        '
        Me.cVER.DataPropertyName = "GOP_VER"
        Me.cVER.FalseValue = "N"
        Me.cVER.HeaderText = "VER"
        Me.cVER.Name = "cVER"
        Me.cVER.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.cVER.TrueValue = "S"
        Me.cVER.Width = 50
        '
        'frmSEGURIDAD_GRUPOSGet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(793, 656)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSEGURIDAD_GRUPOSGet"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Grupos de usuarios"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.pagDatos.ResumeLayout(False)
        Me.pagDatos.PerformLayout()
        CType(Me.dgOpciones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pagDatos As System.Windows.Forms.TabPage
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents cmdAceptar As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents dgOpciones As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtGRP_NOMBRE As ABMControles.TextBoxBase
    Friend WithEvents cOPC_NOMBRE As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cEJECUTAR As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents cAGREGAR As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents cMODIFICAR As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents cELIMINAR As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents cVER As System.Windows.Forms.DataGridViewCheckBoxColumn
End Class
