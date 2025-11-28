Imports MySql.Data.MySqlClient
Public Class Clientes
    Inherits Ventas
    Private Conexion As New Conexion()
    Private _ID_Cliente As Integer
    Private _Cliente As String
    Private _Telefono As String
    Private _Correo As String

    Public Property ID_Cliente As Integer
        Get
            Return _ID_Cliente
        End Get
        Set(value As Integer)
            If value = 0 Then Throw New Exception("Ingrese la ID del cliente.")
            _ID_Cliente = value
        End Set
    End Property

    Public Property Cliente As String
        Get
            Return _Cliente
        End Get
        Set(value As String)
            If value = "" Then Throw New Exception("Ingrese el nombre del cliente.")
            _Cliente = value
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _Telefono
        End Get
        Set(value As String)
            If value = "" Then Throw New Exception("Ingrese el número de teléfono.")
            _Telefono = value
        End Set
    End Property

    Public Property Correo As String
        Get
            Return _Correo
        End Get
        Set(value As String)
            If value = "" Then Throw New Exception("Ingrese el correo del cliente.")
            _Correo = value
        End Set
    End Property

    Public Sub New()
    End Sub

    Public Sub New(IDClient As Integer, client As String, tlf As String, mail As String)
        Me.ID_Cliente = IDClient
        Me.Cliente = client
        Me.Telefono = tlf
        Me.Correo = mail
    End Sub

    Dim conex As MySqlConnection = Conexion.ObtenerConexion()

    Public Sub CargarClientes(DGVClientes As DataGridView)

        Dim conex As New MySqlConnection("server=localhost;userid=root;password=;port=3306;database=base_de_datos_de_ventas")

        Try

            conex.Open()
            Dim Consulta As String = "SELECT * FROM clientes"
            Dim Adaptador As New MySqlDataAdapter(Consulta, conex)
            Dim Tabla As New DataTable()
            Adaptador.Fill(Tabla)

            DGVClientes.DataSource = Tabla

        Catch ex As Exception

            MessageBox.Show("Error al conectar  con la base de datos: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub

    Public Sub AltaClientes()

        ID_Cliente = InputBox("Ingrese la ID del cliente")
        Cliente = InputBox("Ingrese el nombre del cliente")
        Telefono = InputBox("Ingrese el numero de telefono del cliente")
        Correo = InputBox("Ingrese el correo electronico del cliente")

        Try

            conex.Open()

            Dim ConsID As String = "SELECT COUNT(*) FROM Clientes WHERE ID_Cliente = @id"
            Dim cmdCheck As New MySqlCommand(ConsID, conex)
            cmdCheck.Parameters.AddWithValue("@id", ID_Cliente)

            Dim exts As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

            If exts > 0 Then
                MessageBox.Show("Error: La ID de venta ya existe. Ingrese otra.")
                Exit Sub
            End If

            Dim Consulta As String = "INSERT INTO clientes (ID_Cliente, Cliente, Telefono, Correo) VALUES (@id, @client, @tlfono, @correo)"
            Dim comando As New MySqlCommand(Consulta, conex)
            comando.Parameters.AddWithValue("@id", ID_Cliente)
            comando.Parameters.AddWithValue("@client", Cliente)
            comando.Parameters.AddWithValue("@tlfono", Telefono)
            comando.Parameters.AddWithValue("@correo", Correo)
            comando.ExecuteNonQuery()
            MessageBox.Show("Cliente Agregado")

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub

    Public Sub BajaClientes()

        ID_Cliente = InputBox("Ingrese la ID del cliente que desea eliminar")

        Try
            conex.Open()

            Dim Consulta As String = "DELETE FROM clientes WHERE ID_Cliente = @id"
            Dim comando As New MySqlCommand(Consulta, conex)
            comando.Parameters.AddWithValue("@id", ID_Cliente)

            Dim filas As Integer = comando.ExecuteNonQuery()

            If filas > 0 Then

                MessageBox.Show("Cliente eliminado correctamente.")

            Else

                MessageBox.Show("No existe un cliente con esa ID.")

            End If

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message)

        Finally
            conex.Close()
        End Try

    End Sub

    Public Sub BuscarCliente(DGVClientes As DataGridView)

        Dim dato As String = InputBox("Ingrese dato a buscar (ID, Nombre, Teléfono o Correo)")

        Try
            conex.Open()

            Dim Consulta As String = "SELECT * FROM clientes WHERE Cliente LIKE @dato OR ID_Cliente LIKE @dato OR Telefono LIKE @dato OR Correo LIKE @dato"

            Dim adaptador As New MySqlDataAdapter(Consulta, conex)
            adaptador.SelectCommand.Parameters.AddWithValue("@dato", "%" & dato & "%")
            Dim Tabla As New DataTable()
            adaptador.Fill(Tabla)

            DGVClientes.DataSource = Tabla

            If Tabla.Rows.Count = 0 Then
                MessageBox.Show("No se encontraron resultados.")
            End If

        Catch ex As Exception
            MessageBox.Show("Error en la búsqueda: " & ex.Message)

        Finally
            conex.Close()
        End Try

    End Sub

    Public Sub ActualizarCliente(DGVClientes As DataGridView)

        Try

            conex.Open()

            Dim idselec = DGVClientes.CurrentRow.Cells("ID_Cliente").Value

            Dim Consulta As String = "UPDATE clientes SET Cliente = @cliente, Telefono = @telefono, Correo = @correo WHERE ID_Cliente = @id"

            Dim comando = New MySqlCommand(Consulta, conex)
            comando.Parameters.AddWithValue("@cliente",
            DGVClientes.CurrentRow.Cells("Cliente").Value)
            comando.Parameters.AddWithValue("@telefono",
            DGVClientes.CurrentRow.Cells("Telefono").Value)
            comando.Parameters.AddWithValue("@correo",
            DGVClientes.CurrentRow.Cells("Correo").Value)
            comando.Parameters.AddWithValue("@id", idselec)
            comando.ExecuteNonQuery()
            MessageBox.Show("Cliente actualizado")

        Catch ex As Exception

            MessageBox.Show("Error en la búsqueda: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub

End Class
