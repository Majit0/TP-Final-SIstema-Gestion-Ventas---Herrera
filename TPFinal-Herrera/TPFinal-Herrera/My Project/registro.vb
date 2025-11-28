Imports MySql.Data.MySqlClient
Public Class registro

    Dim user, contr, email As String
    Dim Conexion As New MySqlConnection("server=localhost;userid=root;password=;port=3306;database=loginyregistro")
    Dim comando As MySqlCommand

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles register.Click

        If TextCont1.Text <> TextConfir1.Text Then
            MsgBox("Las contraseñas no coinciden", vbExclamation)
            Exit Sub
        End If

        Try
            Conexion.Open()

            Dim query As String = "INSERT INTO registro (Usuario, Email, Contraseña) VALUES (@user, @mail, @pass)"
            Dim comando As New MySqlCommand(query, Conexion)

            comando.Parameters.AddWithValue("@user", TextUser1.Text)
            comando.Parameters.AddWithValue("@mail", TextEmail.Text)
            comando.Parameters.AddWithValue("@pass", TextCont1.Text)

            comando.ExecuteNonQuery()

            MsgBox("Registrado correctamente", vbInformation)

            Conexion.Close()

            Me.Hide()
            login.Show()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked

        login.Show()
        Me.Hide()

    End Sub
End Class