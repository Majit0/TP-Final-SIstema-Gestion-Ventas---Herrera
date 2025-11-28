Imports MySql.Data.MySqlClient

Public Class ClientesMenu

    Dim c As New Clientes()
    Private Sub VolverMenu1_Click(sender As Object, e As EventArgs) Handles VolverMenu1.Click

        Menu.Show()
        Me.Hide()

    End Sub

    Private Sub ClientesMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        c.CargarClientes(DGVClientes)

    End Sub

    Private Sub DGVClientes_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVClientes.CellContentClick

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        c.AltaClientes()
        c.CargarClientes(DGVClientes)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        c.BajaClientes()
        c.CargarClientes(DGVClientes)

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        c.BuscarCliente(DGVClientes)

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        c.ActualizarCliente(DGVClientes)

    End Sub
End Class