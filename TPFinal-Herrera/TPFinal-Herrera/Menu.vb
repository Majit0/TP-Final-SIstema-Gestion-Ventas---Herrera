Public Class Menu
    Private Sub Salir_Click(sender As Object, e As EventArgs) Handles Salir.Click

        Application.Exit()

    End Sub

    Private Sub Clientes_Button_Click(sender As Object, e As EventArgs) Handles Clientes_Button.Click

        ClientesMenu.Show()
        Me.Hide()

    End Sub

    Private Sub Productos_Button_Click(sender As Object, e As EventArgs) Handles Productos_Button.Click

        ProductosMenu.Show()
        Me.Hide()

    End Sub

    Private Sub Informe_Button_Click(sender As Object, e As EventArgs) Handles Informe_Button.Click

        InformeMenu.Show()
        Me.Hide()

    End Sub

    Private Sub Registros_Button_Click(sender As Object, e As EventArgs) Handles Registros_Button.Click

        RegistroMenu.Show()
        Me.Hide()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        GenerarVentaMenu.Show()
        Me.Hide()

    End Sub
End Class