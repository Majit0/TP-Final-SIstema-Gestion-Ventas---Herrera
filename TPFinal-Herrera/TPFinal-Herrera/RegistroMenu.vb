Public Class RegistroMenu

    Dim VI As New VentasItems()
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Menu.Show()
        Me.Hide()

    End Sub

    Private Sub RegistroMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        VI.CargarVentasItems(DGVVentasItems)

    End Sub

    Private Sub DGVVentasItems_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVVentasItems.CellContentClick

    End Sub

    Private Sub BTNRefrescar_Click(sender As Object, e As EventArgs) Handles BTNRefrescar.Click

        VI.CargarVentasItems(DGVVentasItems)

    End Sub
End Class