<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Menu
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
        Label1 = New Label()
        Clientes_Button = New Button()
        Productos_Button = New Button()
        Registros_Button = New Button()
        Informe_Button = New Button()
        Salir = New Button()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Historic", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(290, 27)
        Label1.Name = "Label1"
        Label1.Size = New Size(213, 50)
        Label1.TabIndex = 0
        Label1.Text = "Bienvenido"
        ' 
        ' Clientes_Button
        ' 
        Clientes_Button.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Clientes_Button.Location = New Point(96, 112)
        Clientes_Button.Name = "Clientes_Button"
        Clientes_Button.Size = New Size(199, 65)
        Clientes_Button.TabIndex = 1
        Clientes_Button.Text = "Clientes"
        Clientes_Button.UseVisualStyleBackColor = True
        ' 
        ' Productos_Button
        ' 
        Productos_Button.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        Productos_Button.Location = New Point(502, 112)
        Productos_Button.Name = "Productos_Button"
        Productos_Button.Size = New Size(199, 65)
        Productos_Button.TabIndex = 2
        Productos_Button.Text = "Productos"
        Productos_Button.UseVisualStyleBackColor = True
        ' 
        ' Registros_Button
        ' 
        Registros_Button.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        Registros_Button.Location = New Point(96, 266)
        Registros_Button.Name = "Registros_Button"
        Registros_Button.Size = New Size(199, 65)
        Registros_Button.TabIndex = 3
        Registros_Button.Text = "Registros"
        Registros_Button.UseVisualStyleBackColor = True
        ' 
        ' Informe_Button
        ' 
        Informe_Button.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        Informe_Button.Location = New Point(502, 266)
        Informe_Button.Name = "Informe_Button"
        Informe_Button.Size = New Size(199, 65)
        Informe_Button.TabIndex = 4
        Informe_Button.Text = "Informe"
        Informe_Button.UseVisualStyleBackColor = True
        ' 
        ' Salir
        ' 
        Salir.Location = New Point(710, 412)
        Salir.Name = "Salir"
        Salir.Size = New Size(85, 31)
        Salir.TabIndex = 5
        Salir.Text = "Salir"
        Salir.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        Button1.Location = New Point(290, 356)
        Button1.Name = "Button1"
        Button1.Size = New Size(213, 65)
        Button1.TabIndex = 6
        Button1.Text = "Generar venta"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Menu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(800, 450)
        Controls.Add(Button1)
        Controls.Add(Salir)
        Controls.Add(Informe_Button)
        Controls.Add(Registros_Button)
        Controls.Add(Productos_Button)
        Controls.Add(Clientes_Button)
        Controls.Add(Label1)
        Name = "Menu"
        Text = "Menu"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Clientes_Button As Button
    Friend WithEvents Productos_Button As Button
    Friend WithEvents Registros_Button As Button
    Friend WithEvents Informe_Button As Button
    Friend WithEvents Salir As Button
    Friend WithEvents Button1 As Button
End Class
