Imports MySql.Data.MySqlClient
Public Class Productos

    Inherits VentasItems
    Private Conexion As New Conexion()
    Private _ID_Producto As Integer
    Private _Precio As Decimal
    Private _Nombre As String
    Private _Categoria As String
    Private _Stock

    Public Property ID_Producto As Integer
        Get
            Return _ID_Producto
        End Get
        Set(value As Integer)
            If value = 0 Then Throw New Exception("Ingrese la ID del producto.")
            _ID_Producto = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _Nombre
        End Get
        Set(value As String)
            If value = "" Then Throw New Exception("Ingrese el nombre del producto.")
            _Nombre = value
        End Set
    End Property

    Public Property Precio As Decimal
        Get
            Return _Precio
        End Get
        Set(value As Decimal)
            If value <= 0 Then Throw New Exception("Ingrese el precio del producto.")
            _Precio = value
        End Set
    End Property

    Public Property Categoria As String
        Get
            Return _Categoria
        End Get
        Set(value As String)
            If value = "" Then Throw New Exception("Ingrese la categoría del producto.")
            _Categoria = value
        End Set
    End Property
    Public Property Stock As Integer
        Get
            Return _Stock
        End Get
        Set(value As Integer)
            If value = 0 Then Throw New Exception("Ingrese la cantidad de stock del producto.")
            _Stock = value
        End Set
    End Property

    Public Sub New(IDVentaI As Integer, IDVenta As Integer, IDProd As Integer, PrecioU As Decimal, Cant As Integer, PrecioT As Decimal, nom As String, prcio As Decimal, categ As String, CantStock As Integer)
        MyBase.New(IDVentaI, IDVenta, IDProd, PrecioU, Cant, PrecioT)

        Me.ID_Producto = IDProd
        Me.Nombre = nom
        Me.Precio = prcio
        Me.Categoria = categ
        Me.Stock = CantStock

    End Sub

    Public Sub New()
        MyBase.New()
    End Sub

    Dim conex As MySqlConnection = Conexion.ObtenerConexion()
    Public Sub CargaProductos(DGVProductos As DataGridView)

        Dim conex As New MySqlConnection("server=localhost;userid=root;password=;port=3306;database=base_de_datos_de_ventas")

        Try

            conex.Open()

            Dim Consulta As String = "SELECT * FROM productos"
            Dim Adaptador As New MySqlDataAdapter(Consulta, conex)
            Dim Tabla As New DataTable()
            Adaptador.Fill(Tabla)

            DGVProductos.DataSource = Tabla

        Catch ex As Exception

            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub

    Public Sub AltaProductos()

        ID_Producto = InputBox("Ingrese la ID del producto")
        Nombre = InputBox("Ingrese el nombre del producto")
        Precio = InputBox("Ingrese el precio del producto")
        Categoria = InputBox("Ingrese la categoria del producto")
        Stock = InputBox("Ingrese la cantidad de stock del producto")

        Try

            conex.Open()

            Dim ConsID As String = "SELECT COUNT(*) FROM productos WHERE ID_Producto = @id"
            Dim cmdCheck As New MySqlCommand(ConsID, conex)
            cmdCheck.Parameters.AddWithValue("@id", ID_Producto)

            Dim exts As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

            If exts > 0 Then
                MessageBox.Show("Error: La ID de venta ya existe. Ingrese otra.")
                Exit Sub
            End If

            Dim Consulta As String = "INSERT INTO productos (ID_Producto, Nombre, Precio, Categoria, Stock) VALUES (@id, @nom, @precio, @categ, @Cstock)"
            Dim comando As New MySqlCommand(Consulta, conex)
            comando.Parameters.AddWithValue("@id", ID_Producto)
            comando.Parameters.AddWithValue("@nom", Nombre)
            comando.Parameters.AddWithValue("@precio", Precio)
            comando.Parameters.AddWithValue("@categ", Categoria)
            comando.Parameters.AddWithValue("@Cstock", Stock)
            comando.ExecuteNonQuery()
            MessageBox.Show("Producto Agregado")

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub

    Public Sub BajaProductos()

        ID_Producto = InputBox("Ingrese la ID del producto que desea eliminar")

        Try
            conex.Open()

            Dim Consulta As String = "DELETE FROM productos WHERE ID_Producto = @id"
            Dim comando As New MySqlCommand(Consulta, conex)
            comando.Parameters.AddWithValue("@id", ID_Producto)

            Dim filas As Integer = comando.ExecuteNonQuery()

            If filas > 0 Then

                MessageBox.Show("Producto eliminado correctamente.")

            Else

                MessageBox.Show("No existe un producto con esa ID.")

            End If

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message)

        Finally
            conex.Close()
        End Try

    End Sub

    Public Sub BuscarProducto(DGVProductos As DataGridView)

        Dim dato = InputBox("Ingrese dato a buscar (ID, Nombre, Precio o Categoria)")

        Try
            conex.Open()

            Dim Consulta As String = "SELECT * FROM productos WHERE Nombre LIKE @dato OR ID_Producto LIKE @dato OR Precio LIKE @dato OR Categoria LIKE @dato OR Stock LIKE @dato"

            Dim adaptador As New MySqlDataAdapter(Consulta, conex)
            adaptador.SelectCommand.Parameters.AddWithValue("@dato", "%" & dato & "%")
            Dim Tabla As New DataTable()
            adaptador.Fill(Tabla)

            DGVProductos.DataSource = Tabla

            If Tabla.Rows.Count = 0 Then
                MessageBox.Show("No se encontraron resultados.")
            End If

        Catch ex As Exception

            MessageBox.Show("Error en la búsqueda: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub

    Public Sub ActualizarProducto(DGVProductos As DataGridView)

        Try

            conex.Open()

            Dim idselec = DGVProductos.CurrentRow.Cells("ID_Producto").Value

            Dim Consulta As String = "UPDATE productos SET Nombre = @nom, Precio = @precio, Categoria = @categ, Stock = @Cstock WHERE ID_Producto = @id"

            Dim comando = New MySqlCommand(Consulta, conex)
            comando.Parameters.AddWithValue("@nom",
            DGVProductos.CurrentRow.Cells("Nombre").Value)
            comando.Parameters.AddWithValue("@precio",
            DGVProductos.CurrentRow.Cells("Precio").Value)
            comando.Parameters.AddWithValue("@categ",
            DGVProductos.CurrentRow.Cells("Categoria").Value)
            comando.Parameters.AddWithValue("@Cstock",
            DGVProductos.CurrentRow.Cells("Stock").Value)
            comando.Parameters.AddWithValue("@id", idselec)
            comando.ExecuteNonQuery()
            MessageBox.Show("Producto actualizado")

        Catch ex As Exception

            MessageBox.Show("Error en la búsqueda: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub
    Public Function ObtenerPrecio(ID_Producto As Integer) As Decimal
        Using conex As MySqlConnection = Conexion.ObtenerConexion()
            conex.Open()

            Dim comando As New MySqlCommand("SELECT Precio FROM productos WHERE ID_Producto = @id", conex)
            comando.Parameters.AddWithValue("@id", ID_Producto)

            Dim resultado As Object = comando.ExecuteScalar()

            If resultado Is Nothing OrElse IsDBNull(resultado) Then
                Throw New Exception("No existe un producto con ese ID.")
            End If

            Return Convert.ToDecimal(resultado)
        End Using
    End Function

    Public Function ObtenerStock(ID_Producto As Integer)

        Dim stock As Integer = 0

        Using con As MySqlConnection = Conexion.ObtenerConexion()
            con.Open()

            Dim comando As New MySqlCommand("SELECT Stock FROM productos WHERE ID_Producto = @id", con)
            comando.Parameters.AddWithValue("@id", ID_Producto)

            Dim resultado = comando.ExecuteScalar()

            If resultado IsNot Nothing AndAlso resultado IsNot DBNull.Value Then
                stock = CInt(resultado)
            End If
        End Using

        Return stock

    End Function

    Public Sub DescontarStock(ID_Producto As Integer, cantidad As Integer)
        Using con As MySqlConnection = Conexion.ObtenerConexion()
            con.Open()

            Dim cmd As New MySqlCommand("UPDATE productos SET Stock = Stock - @cant WHERE ID_Producto = @id", con)
            cmd.Parameters.AddWithValue("@cant", cantidad)
            cmd.Parameters.AddWithValue("@id", ID_Producto)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub InformeStock(DGVProductos As DataGridView)

        Using con As MySqlConnection = Conexion.ObtenerConexion()
            Try
                con.Open()
                Dim consulta As String = "SELECT p.ID_Producto, p.Nombre, p.Categoria, p.Precio, IFNULL(SUM(vi.Cantidad), 0) AS TotalVendido, p.Stock AS StockActual
                FROM productos p
                LEFT JOIN ventasitems vi ON p.ID_Producto = vi.ID_Producto
                GROUP BY p.ID_Producto, p.Nombre, p.Categoria, p.Precio
                ORDER BY p.Nombre;"

                Dim adaptador As New MySqlDataAdapter(consulta, con)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)
                DGVProductos.DataSource = tabla

            Catch ex As Exception
                MessageBox.Show("Error al cargar informe de stock: " & ex.Message)
            End Try
        End Using

    End Sub

End Class
