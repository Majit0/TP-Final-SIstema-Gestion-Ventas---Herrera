Public Class InformeMenu

    Dim IDVenta As Integer
    Dim IDCliente As Integer
    Dim Total As Integer
    Dim Fecha As Date

    Dim v As New Ventas(0, IDVenta, 0, 0, 0, 0, IDCliente, Total, Fecha)
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Menu.Show()
        Me.Close()

    End Sub

    Private Sub InformeMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        v.CargarVentas(DBVInforme)

    End Sub

    Private Sub BuscarFecha_Click(sender As Object, e As EventArgs) Handles BuscarFecha.Click

        Dim FechaIni As Date = Date.Parse(TxtFecha1.Text)
        Dim FechaFin As Date = Date.Parse(TxtFecha2.Text)
        v.FechaVentas(FechaIni, FechaFin, DBVInforme)

    End Sub
End Class