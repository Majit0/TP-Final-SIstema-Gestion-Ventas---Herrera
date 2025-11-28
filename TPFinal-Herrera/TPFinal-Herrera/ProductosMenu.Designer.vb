<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ProductosMenu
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
        DGVProductos = New DataGridView()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        Button5 = New Button()
        BTNRefrescarP = New Button()
        CType(DGVProductos, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DGVProductos
        ' 
        DGVProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DGVProductos.Location = New Point(26, 43)
        DGVProductos.Name = "DGVProductos"
        DGVProductos.Size = New Size(745, 283)
        DGVProductos.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(141, 346)
        Button1.Name = "Button1"
        Button1.Size = New Size(113, 46)
        Button1.TabIndex = 1
        Button1.Text = "Alta"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(285, 346)
        Button2.Name = "Button2"
        Button2.Size = New Size(113, 46)
        Button2.TabIndex = 2
        Button2.Text = "Baja"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(425, 346)
        Button3.Name = "Button3"
        Button3.Size = New Size(113, 46)
        Button3.TabIndex = 3
        Button3.Text = "Actualizar"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(567, 346)
        Button4.Name = "Button4"
        Button4.Size = New Size(113, 46)
        Button4.TabIndex = 4
        Button4.Text = "Buscar"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(726, 413)
        Button5.Name = "Button5"
        Button5.Size = New Size(69, 32)
        Button5.TabIndex = 6
        Button5.Text = "Volver"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' BTNRefrescarP
        ' 
        BTNRefrescarP.Location = New Point(285, 406)
        BTNRefrescarP.Name = "BTNRefrescarP"
        BTNRefrescarP.Size = New Size(253, 32)
        BTNRefrescarP.TabIndex = 7
        BTNRefrescarP.Text = "Refrescar"
        BTNRefrescarP.UseVisualStyleBackColor = True
        ' 
        ' ProductosMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(800, 450)
        Controls.Add(BTNRefrescarP)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(DGVProductos)
        Name = "ProductosMenu"
        Text = "ProductosMenu"
        CType(DGVProductos, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents DGVProductos As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents BTNRefrescarP As Button
End Class
