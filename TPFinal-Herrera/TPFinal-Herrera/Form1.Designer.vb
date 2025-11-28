<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        TextUser = New TextBox()
        Label3 = New Label()
        TextContr = New TextBox()
        Entrar = New Button()
        Label4 = New Label()
        LinkLabel1 = New LinkLabel()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(143, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(141, 30)
        Label1.TabIndex = 0
        Label1.Text = "Iniciar sesión"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(101, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(65, 21)
        Label2.TabIndex = 1
        Label2.Text = "Usuario"
        ' 
        ' TextUser
        ' 
        TextUser.Location = New Point(101, 112)
        TextUser.Name = "TextUser"
        TextUser.Size = New Size(233, 23)
        TextUser.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(101, 156)
        Label3.Name = "Label3"
        Label3.Size = New Size(92, 21)
        Label3.TabIndex = 3
        Label3.Text = "Contraseña"
        ' 
        ' TextContr
        ' 
        TextContr.Location = New Point(101, 180)
        TextContr.Name = "TextContr"
        TextContr.Size = New Size(233, 23)
        TextContr.TabIndex = 4
        ' 
        ' Entrar
        ' 
        Entrar.Location = New Point(143, 218)
        Entrar.Name = "Entrar"
        Entrar.Size = New Size(159, 30)
        Entrar.TabIndex = 5
        Entrar.Text = "Entrar"
        Entrar.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(140, 262)
        Label4.Name = "Label4"
        Label4.Size = New Size(106, 15)
        Label4.TabIndex = 6
        Label4.Text = "¿No tienes cuenta?"
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.DisabledLinkColor = Color.Black
        LinkLabel1.LinkColor = Color.Black
        LinkLabel1.Location = New Point(243, 262)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(59, 15)
        LinkLabel1.TabIndex = 7
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "Registrate"
        ' 
        ' login
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(427, 339)
        Controls.Add(LinkLabel1)
        Controls.Add(Label4)
        Controls.Add(Entrar)
        Controls.Add(TextContr)
        Controls.Add(Label3)
        Controls.Add(TextUser)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "login"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TextUser As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TextContr As TextBox
    Friend WithEvents Entrar As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents LinkLabel1 As LinkLabel

End Class
