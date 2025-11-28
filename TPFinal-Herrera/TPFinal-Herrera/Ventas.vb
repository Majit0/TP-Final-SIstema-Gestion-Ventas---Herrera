Imports MySql.Data.MySqlClient

Public Class Ventas

    Inherits VentasItems
    Private Conexion As New Conexion()
    Public Property ID_Ventas As Integer
    Public Property ID_Cliente As Integer
    Public Property Total As Decimal
    Public Property Fecha As Date

    Public Sub New(IDVentaI As Integer, IDVenta As Integer, IDProd As Integer, PrecioU As Decimal, Cant As Integer, PrecioT As Decimal, IDClient As Integer, tot As Decimal, fec As Date)
        MyBase.New(IDVentaI, IDVenta, IDProd, PrecioU, Cant, PrecioT)

        Me.ID_Ventas = IDVenta
        Me.ID_Cliente = IDClient
        Me.Total = tot
        Me.Fecha = fec

    End Sub

    Public Sub New()
        MyBase.New()
    End Sub

    Dim cn As MySqlConnection = Conexion.ObtenerConexion()

    Public Sub CargarVentas(DBVInforme As DataGridView)

        Dim conex As New MySqlConnection("server=localhost;userid=root;password=;port=3306;database=base_de_datos_de_ventas")

        Try

            conex.Open()

            Dim Consulta As String = "SELECT * FROM ventas"
            Dim Adaptador As New MySqlDataAdapter(Consulta, conex)
            Dim Tabla As New DataTable()
            Adaptador.Fill(Tabla)

            DBVInforme.DataSource = Tabla

        Catch ex As Exception

            MessageBox.Show("Error al conectar  con la base de datos: " & ex.Message)

        Finally

            conex.Close()

        End Try

    End Sub

    Public Sub FechaVentas(FechaIni As Date, FechaFin As Date, DBVInforme As DataGridView)

        Try
            cn.Open()

            Dim Consulta As String = "SELECT * FROM ventas WHERE Fecha BETWEEN @ini AND @fin"

            Dim adaptador As New MySqlDataAdapter(Consulta, cn)
            adaptador.SelectCommand.Parameters.AddWithValue("@ini", FechaIni)
            adaptador.SelectCommand.Parameters.AddWithValue("@fin", FechaFin)

            Dim tabla As New DataTable()
            adaptador.Fill(tabla)

            DBVInforme.DataSource = tabla

            If tabla.Rows.Count = 0 Then
                MessageBox.Show("No se encontraron ventas en el período.")
            End If

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message)

        Finally

            cn.Close()

        End Try
    End Sub

    Public Function RegistrarVenta(DBVInforme As DataGridView) As Integer
        Using conex As MySqlConnection = Conexion.ObtenerConexion()
            conex.Open()

            Dim comando As New MySqlCommand("INSERT INTO ventas (ID_Cliente, Fecha, Total) VALUES (@cliente, @fecha, @total);", conex)

            comando.Parameters.AddWithValue("@cliente", ID_Cliente)
            comando.Parameters.AddWithValue("@fecha", Fecha)
            comando.Parameters.AddWithValue("@total", Total)

            comando.ExecuteNonQuery()

            Dim cmdID As New MySqlCommand("SELECT LAST_INSERT_ID();", conex)
            Return Convert.ToInt32(cmdID.ExecuteScalar())
        End Using
    End Function

End Class


