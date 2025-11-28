Public Class GenerarVentaMenu

    Dim p As New Productos()
    Dim v As New Ventas()
    Dim vi As New VentasItems()
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Menu.Show()
        Me.Hide()

    End Sub

    Private Sub GenerarVentaMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        v.CargarVentas(DBVInforme)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Try
            If TxtIDC.Text = "" Or TxtIDP.Text = "" Or TxtCantTU.Text = "" Then
                MsgBox("Complete todos los campos.", vbExclamation)
                Exit Sub
            End If

            Dim IDProd As Integer = CInt(TxtIDP.Text)
            Dim CantidadAV As Integer = CInt(TxtCantTU.Text)
            Dim StockA As Integer = p.ObtenerStock(IDProd)

            If StockA < CantidadAV Then
                MsgBox("Stock insuficiente. Disponible: " & StockA, vbCritical)
                Exit Sub
            End If

            v.ID_Cliente = CInt(TxtIDC.Text)
            v.Fecha = Date.Now

            Dim TotalV = CalcularTotal()
            v.Total = TotalV

            Dim IDVentaG As Integer = v.RegistrarVenta(DBVInforme)

            vi.ID_Venta = IDVentaG
            vi.ID_Producto = CInt(TxtIDP.Text)
            vi.Cantidad = CInt(TxtCantTU.Text)

            vi.PrecioUnitario = p.ObtenerPrecio(vi.ID_Producto)
            vi.PrecioTotal = vi.PrecioUnitario * vi.Cantidad

            vi.RegistrarItem()

            MsgBox("Venta registrada correctamente.", vbInformation)

            p.DescontarStock(idProd, CantidadAV)

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try

        v.CargarVentas(DBVInforme)

    End Sub

    Private Sub DBVInforme_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DBVInforme.CellContentClick

    End Sub

    Private Sub TxtPrecioT_TextChanged(sender As Object, e As EventArgs)



    End Sub

    Private Sub LBPrecioT_Click(sender As Object, e As EventArgs) Handles LBPrecioT.Click

    End Sub

    Private Sub BTNMOstrarT_Click(sender As Object, e As EventArgs) Handles BTNMOstrarT.Click

        LBPrecioT.Text = CalcularTotal().ToString()

    End Sub

    Private Function CalcularTotal() As Decimal
        Try
            If TxtIDP.Text <> "" And TxtCantTU.Text <> "" Then

                Dim IDProd As Integer = CInt(TxtIDP.Text)
                Dim cant As Integer = CInt(TxtCantTU.Text)

                Dim precioU As Decimal = p.ObtenerPrecio(IDProd)

                Return precioU * cant
            End If

        Catch ex As Exception
            Return 0
        End Try

        Return 0
    End Function

End Class

