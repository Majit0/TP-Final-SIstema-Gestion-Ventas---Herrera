

Public Class ProductosMenu

    Dim p As New Productos()
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        Menu.Show()
        Me.Hide()

    End Sub

    Private Sub ProductosMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        p.CargaProductos(DGVProductos)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        p.AltaProductos()
        p.CargaProductos(DGVProductos)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        p.BajaProductos()
        p.CargaProductos(DGVProductos)

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        p.BuscarProducto(DGVProductos)
        p.CargaProductos(DGVProductos)

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        p.ActualizarProducto(DGVProductos)
        p.CargaProductos(DGVProductos)

    End Sub

    Private Sub BTNRefrescarP_Click(sender As Object, e As EventArgs) Handles BTNRefrescarP.Click

        p.CargaProductos(DGVProductos)
        p.InformeStock(DGVProductos)

    End Sub
End Class