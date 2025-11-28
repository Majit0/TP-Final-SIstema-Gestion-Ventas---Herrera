<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class registro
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
        Label2 = New Label()
        TextEmail = New TextBox()
        Label3 = New Label()
        TextUser1 = New TextBox()
        TextCont1 = New TextBox()
        TextConfir1 = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        register = New Button()
        Label6 = New Label()
        LinkLabel1 = New LinkLabel()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold)
        Label1.Location = New Point(168, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(120, 30)
        Label1.TabIndex = 0
        Label1.Text = "Registrarse"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label2.Location = New Point(86, 83)
        Label2.Name = "Label2"
        Label2.Size = New Size(148, 21)
        Label2.TabIndex = 1
        Label2.Text = "Correo electronico"
        ' 
        ' TextEmail
        ' 
        TextEmail.Location = New Point(86, 107)
        TextEmail.Name = "TextEmail"
        TextEmail.Size = New Size(264, 23)
        TextEmail.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label3.Location = New Point(86, 151)
        Label3.Name = "Label3"
        Label3.Size = New Size(65, 21)
        Label3.TabIndex = 3
        Label3.Text = "Usuario"
        ' 
        ' TextUser1
        ' 
        TextUser1.Location = New Point(86, 175)
        TextUser1.Name = "TextUser1"
        TextUser1.Size = New Size(264, 23)
        TextUser1.TabIndex = 4
        ' 
        ' TextCont1
        ' 
        TextCont1.Location = New Point(86, 249)
        TextCont1.Name = "TextCont1"
        TextCont1.Size = New Size(264, 23)
        TextCont1.TabIndex = 5
        ' 
        ' TextConfir1
        ' 
        TextConfir1.Location = New Point(86, 319)
        TextConfir1.Name = "TextConfir1"
        TextConfir1.Size = New Size(264, 23)
        TextConfir1.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label4.Location = New Point(86, 225)
        Label4.Name = "Label4"
        Label4.Size = New Size(92, 21)
        Label4.TabIndex = 7
        Label4.Text = "Contraseña"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label5.Location = New Point(86, 295)
        Label5.Name = "Label5"
        Label5.Size = New Size(167, 21)
        Label5.TabIndex = 8
        Label5.Text = "Confirmar contraseña"
        ' 
        ' register
        ' 
        register.Location = New Point(158, 362)
        register.Name = "register"
        register.Size = New Size(120, 30)
        register.TabIndex = 9
        register.Text = "Regristrarse"
        register.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(128, 410)
        Label6.Name = "Label6"
        Label6.Size = New Size(102, 15)
        Label6.TabIndex = 10
        Label6.Text = "¿Ya tienes cuenta?"
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.LinkColor = Color.Black
        LinkLabel1.Location = New Point(226, 410)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(71, 15)
        LinkLabel1.TabIndex = 11
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "Inicia sesión"
        ' 
        ' registro
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(442, 453)
        Controls.Add(LinkLabel1)
        Controls.Add(Label6)
        Controls.Add(register)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(TextConfir1)
        Controls.Add(TextCont1)
        Controls.Add(TextUser1)
        Controls.Add(Label3)
        Controls.Add(TextEmail)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "registro"
        Text = "registro"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TextEmail As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TextUser1 As TextBox
    Friend WithEvents TextCont1 As TextBox
    Friend WithEvents TextConfir1 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents register As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents LinkLabel1 As LinkLabel
End Class
