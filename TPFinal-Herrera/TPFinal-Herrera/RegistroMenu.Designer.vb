<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegistroMenu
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
        DGVVentasItems = New DataGridView()
        Button1 = New Button()
        BTNRefrescar = New Button()
        CType(DGVVentasItems, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DGVVentasItems
        ' 
        DGVVentasItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DGVVentasItems.Location = New Point(66, 43)
        DGVVentasItems.Name = "DGVVentasItems"
        DGVVentasItems.Size = New Size(669, 286)
        DGVVentasItems.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(726, 414)
        Button1.Name = "Button1"
        Button1.Size = New Size(68, 29)
        Button1.TabIndex = 1
        Button1.Text = "Volver"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' BTNRefrescar
        ' 
        BTNRefrescar.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BTNRefrescar.Location = New Point(274, 362)
        BTNRefrescar.Name = "BTNRefrescar"
        BTNRefrescar.Size = New Size(268, 42)
        BTNRefrescar.TabIndex = 2
        BTNRefrescar.Text = "Refrescar"
        BTNRefrescar.UseVisualStyleBackColor = True
        ' 
        ' RegistroMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(800, 450)
        Controls.Add(BTNRefrescar)
        Controls.Add(Button1)
        Controls.Add(DGVVentasItems)
        Name = "RegistroMenu"
        Text = "RegistroMenu"
        CType(DGVVentasItems, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Button1 As Button
    Public WithEvents DGVVentasItems As DataGridView
    Friend WithEvents BTNRefrescar As Button
End Class
