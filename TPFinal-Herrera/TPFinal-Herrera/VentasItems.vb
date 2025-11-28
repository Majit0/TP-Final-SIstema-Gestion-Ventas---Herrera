Imports MySql.Data.MySqlClient

Public Class VentasItems

    Private Conex As New Conexion()
    Public Property ID_Ventaitems As Integer
    Public Property ID_Venta As Integer
    Public Property ID_Producto As Integer
    Public Property Cantidad As Integer
    Public Property PrecioUnitario As Decimal
    Public Property PrecioTotal As Decimal

    Public Sub New(IDVentaI As Integer, IDVenta As Integer, IDProd As Integer, PrecioU As Decimal, Cant As Integer, PrecioT As Decimal)

        Me.ID_Ventaitems = IDVentaI
        Me.ID_Venta = IDVenta
        Me.ID_Producto = IDProd
        Me.PrecioUnitario = PrecioU
        Me.Cantidad = Cant
        Me.PrecioTotal = PrecioT

    End Sub

    Public Sub New()
    End Sub

    Dim cn As MySqlConnection = Conex.ObtenerConexion()

    Public Sub CargarVentasItems(DGVVentasItems As DataGridView)

        Dim conex As New MySqlConnection("server=localhost;userid=root;password=;port=3306;database=base_de_datos_de_ventas")

        Try

            conex.Open()

            Dim Consulta As String = "SELECT * FROM ventasitems"
            Dim Adaptador As New MySqlDataAdapter(Consulta, conex)
            Dim Tabla As New DataTable()
            Adaptador.Fill(Tabla)

            DGVVentasItems.DataSource = Tabla

        Catch ex As Exception

            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub

    Public Sub RegistrarItem()

        Try
            cn = Conexion.ObtenerConexion()
            cn.Open()

            Dim comando As New MySqlCommand("INSERT INTO ventasitems (ID_Venta, ID_Producto, PrecioUnitario, Cantidad, PrecioTotal) VALUES (@venta, @prod, @precio, @cant, @total)", cn)
            comando.Parameters.AddWithValue("@venta", ID_Venta)
            comando.Parameters.AddWithValue("@prod", ID_Producto)
            comando.Parameters.AddWithValue("@precio", PrecioUnitario)
            comando.Parameters.AddWithValue("@cant", Cantidad)
            comando.Parameters.AddWithValue("@total", PrecioTotal)

            comando.ExecuteNonQuery()

        Catch ex As Exception

            MessageBox.Show("Error al registrar el item: " & ex.Message)

        Finally

            cn.Close()

        End Try
    End Sub




End Class
