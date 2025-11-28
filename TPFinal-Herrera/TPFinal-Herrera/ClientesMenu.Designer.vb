<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ClientesMenu
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        VolverMenu1 = New Button()
        DGVClientes = New DataGridView()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        CType(DGVClientes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' VolverMenu1
        ' 
        VolverMenu1.Location = New Point(731, 415)
        VolverMenu1.Name = "VolverMenu1"
        VolverMenu1.Size = New Size(57, 23)
        VolverMenu1.TabIndex = 0
        VolverMenu1.Text = "Volver"
        VolverMenu1.UseVisualStyleBackColor = True
        ' 
        ' DGVClientes
        ' 
        DGVClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DGVClientes.Location = New Point(114, 31)
        DGVClientes.Name = "DGVClientes"
        DGVClientes.Size = New Size(559, 278)
        DGVClientes.TabIndex = 1
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(114, 334)
        Button1.Name = "Button1"
        Button1.Size = New Size(119, 43)
        Button1.TabIndex = 2
        Button1.Text = "Alta"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(264, 334)
        Button2.Name = "Button2"
        Button2.Size = New Size(119, 43)
        Button2.TabIndex = 3
        Button2.Text = "Baja"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(412, 334)
        Button3.Name = "Button3"
        Button3.Size = New Size(119, 43)
        Button3.TabIndex = 4
        Button3.Text = "Actualizar"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(554, 334)
        Button4.Name = "Button4"
        Button4.Size = New Size(119, 43)
        Button4.TabIndex = 5
        Button4.Text = "Buscar"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' ClientesMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(800, 450)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(DGVClientes)
        Controls.Add(VolverMenu1)
        Name = "ClientesMenu"
        Text = "ClientesMenu"
        CType(DGVClientes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents VolverMenu1 As Button
    Friend WithEvents DGVClientes As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
End Class
