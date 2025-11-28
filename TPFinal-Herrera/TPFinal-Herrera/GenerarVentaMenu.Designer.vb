<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GenerarVentaMenu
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
        DBVInforme = New DataGridView()
        Button1 = New Button()
        Button2 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        TxtIDP = New TextBox()
        TxtCantTU = New TextBox()
        Label4 = New Label()
        TxtIDC = New TextBox()
        LBPrecioT = New Label()
        BTNMOstrarT = New Button()
        CType(DBVInforme, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DBVInforme
        ' 
        DBVInforme.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DBVInforme.Location = New Point(12, 32)
        DBVInforme.Name = "DBVInforme"
        DBVInforme.Size = New Size(459, 331)
        DBVInforme.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(962, 412)
        Button1.Name = "Button1"
        Button1.Size = New Size(73, 35)
        Button1.TabIndex = 2
        Button1.Text = "Volver"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        Button2.Location = New Point(636, 298)
        Button2.Name = "Button2"
        Button2.Size = New Size(254, 65)
        Button2.TabIndex = 3
        Button2.Text = "Comprar"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(669, 73)
        Label1.Name = "Label1"
        Label1.Size = New Size(190, 21)
        Label1.TabIndex = 4
        Label1.Text = "Ingresar ID del producto"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label2.Location = New Point(867, 63)
        Label2.Name = "Label2"
        Label2.Size = New Size(148, 42)
        Label2.TabIndex = 5
        Label2.Text = "Ingrese la cantidad" & vbCrLf & " total de unidades"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label3.Location = New Point(723, 168)
        Label3.Name = "Label3"
        Label3.Size = New Size(95, 21)
        Label3.TabIndex = 6
        Label3.Text = "Precio Total"
        ' 
        ' TxtIDP
        ' 
        TxtIDP.Location = New Point(703, 109)
        TxtIDP.Name = "TxtIDP"
        TxtIDP.Size = New Size(126, 23)
        TxtIDP.TabIndex = 7
        ' 
        ' TxtCantTU
        ' 
        TxtCantTU.Location = New Point(876, 109)
        TxtCantTU.Name = "TxtCantTU"
        TxtCantTU.Size = New Size(126, 23)
        TxtCantTU.TabIndex = 8
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(494, 73)
        Label4.Name = "Label4"
        Label4.Size = New Size(170, 21)
        Label4.TabIndex = 10
        Label4.Text = "Ingresar ID del cliente"
        ' 
        ' TxtIDC
        ' 
        TxtIDC.Location = New Point(516, 109)
        TxtIDC.Name = "TxtIDC"
        TxtIDC.Size = New Size(126, 23)
        TxtIDC.TabIndex = 11
        ' 
        ' LBPrecioT
        ' 
        LBPrecioT.AutoSize = True
        LBPrecioT.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        LBPrecioT.Location = New Point(761, 199)
        LBPrecioT.Name = "LBPrecioT"
        LBPrecioT.Size = New Size(19, 21)
        LBPrecioT.TabIndex = 12
        LBPrecioT.Text = "0"
        ' 
        ' BTNMOstrarT
        ' 
        BTNMOstrarT.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        BTNMOstrarT.Location = New Point(677, 223)
        BTNMOstrarT.Name = "BTNMOstrarT"
        BTNMOstrarT.Size = New Size(182, 49)
        BTNMOstrarT.TabIndex = 13
        BTNMOstrarT.Text = "Mostrar Total"
        BTNMOstrarT.UseVisualStyleBackColor = True
        ' 
        ' GenerarVentaMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(1038, 451)
        Controls.Add(BTNMOstrarT)
        Controls.Add(LBPrecioT)
        Controls.Add(TxtIDC)
        Controls.Add(Label4)
        Controls.Add(TxtCantTU)
        Controls.Add(TxtIDP)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(DBVInforme)
        Name = "GenerarVentaMenu"
        Text = "GenerarVentaMenu"
        CType(DBVInforme, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DBVInforme As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtIDP As TextBox
    Friend WithEvents TxtCantTU As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtIDC As TextBox
    Friend WithEvents LBPrecioT As Label
    Friend WithEvents BTNMOstrarT As Button
End Class
