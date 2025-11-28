Imports MySql.Data.MySqlClient
Public Class login
    Dim user, contr, email As String
    Dim Conexion As New MySqlConnection("server=localhost;userid=root;password=;port=3306;database=loginyregistro")
    Dim comando As MySqlCommand

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Entrar_Click(sender As Object, e As EventArgs) Handles Entrar.Click

        Try
            Conexion.Open()

            Dim query As String = "SELECT * FROM registro WHERE Usuario=@user AND Contraseña=@pass"
            Dim comando As New MySqlCommand(query, Conexion)

            comando.Parameters.AddWithValue("@user", TextUser.Text)
            comando.Parameters.AddWithValue("@pass", TextContr.Text)


            Dim lector As MySqlDataReader = comando.ExecuteReader()

            If lector.HasRows Then
                MsgBox("Bienvenido", vbInformation)

                Menu.Show()
                Me.Hide()
            Else
                MsgBox("Usuario o contraseña incorrectos", vbExclamation)
            End If

            lector.Close()
            Conexion.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        registro.Show()
        Me.Hide()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextContr.UseSystemPasswordChar = True
    End Sub
End Class
