<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InformeMenu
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
        BuscarFecha = New Button()
        TxtFecha1 = New TextBox()
        TxtFecha2 = New TextBox()
        Button2 = New Button()
        CType(DBVInforme, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DBVInforme
        ' 
        DBVInforme.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DBVInforme.Location = New Point(93, 46)
        DBVInforme.Name = "DBVInforme"
        DBVInforme.Size = New Size(554, 333)
        DBVInforme.TabIndex = 0
        ' 
        ' BuscarFecha
        ' 
        BuscarFecha.Location = New Point(431, 439)
        BuscarFecha.Name = "BuscarFecha"
        BuscarFecha.Size = New Size(84, 27)
        BuscarFecha.TabIndex = 1
        BuscarFecha.Text = "Buscar"
        BuscarFecha.UseVisualStyleBackColor = True
        ' 
        ' TxtFecha1
        ' 
        TxtFecha1.Location = New Point(295, 424)
        TxtFecha1.Name = "TxtFecha1"
        TxtFecha1.Size = New Size(118, 23)
        TxtFecha1.TabIndex = 2
        ' 
        ' TxtFecha2
        ' 
        TxtFecha2.Location = New Point(295, 453)
        TxtFecha2.Name = "TxtFecha2"
        TxtFecha2.Size = New Size(118, 23)
        TxtFecha2.TabIndex = 3
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(671, 497)
        Button2.Name = "Button2"
        Button2.Size = New Size(74, 32)
        Button2.TabIndex = 4
        Button2.Text = "Volver"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' InformeMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(757, 541)
        Controls.Add(Button2)
        Controls.Add(TxtFecha2)
        Controls.Add(TxtFecha1)
        Controls.Add(BuscarFecha)
        Controls.Add(DBVInforme)
        Name = "InformeMenu"
        Text = "InformeMenu"
        CType(DBVInforme, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DBVInforme As DataGridView
    Friend WithEvents BuscarFecha As Button
    Friend WithEvents TxtFecha1 As TextBox
    Friend WithEvents TxtFecha2 As TextBox
    Friend WithEvents Button2 As Button
End Class
