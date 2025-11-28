Imports MySql.Data.MySqlClient
Public Class Conexion
    Public Shared Function ObtenerConexion() As MySqlConnection
        Return New MySqlConnection("server=localhost;userid=root;password=;port=3306;database=base_de_datos_de_ventas")
    End Function

End Class
