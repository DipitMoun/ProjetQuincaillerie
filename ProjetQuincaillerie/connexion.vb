Imports MySql.Data.MySqlClient
Public Class connexion

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub btnconnect_Click(sender As Object, e As EventArgs) Handles btnconnect.Click

        Dim noms = nom.Text
        Dim password = pass.Text
        Dim count As Integer = 0

        Dim connString As String = " server=localhost;user=root;database=quincaillerie;port=3306;password=;SslMode=None; "
        Dim conn As New MySqlConnection(connString)
        Dim cmd As MySqlCommand
        Dim sql As String = " SELECT* FROM utilisateur "
        cmd = New MySqlCommand(sql, conn)
        Dim reader As MySqlDataReader

        Try
            conn.Open()
            reader = cmd.ExecuteReader()
            Dim utilisateur As New Utilisateur

            If reader.Read() Then

                utilisateur.id = CInt(reader("id"))
                utilisateur.nom = CStr(reader("nom"))
                utilisateur.password = CInt(reader("password"))

            End If

            If utilisateur.nom = noms Then
                count = count + 1
            Else
                nameerror.Text = " Nom incorrect "
            End If

            If utilisateur.password = password Then
                count = count + 1
            Else
                passerror.Text = " Mot de passe incorect "
            End If

            If count = 2 Then
                Me.Hide()
                Form1.Show()
            Else
                MessageError.Text = " Connection echoue "
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
        End Try


    End Sub
End Class