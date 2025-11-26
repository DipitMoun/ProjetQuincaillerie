Imports MySql.Data.MySqlClient

Module ModuleConnexion
    Public conn As MySqlConnection


    Public Sub Connecter()
        Dim chaine As String = "server=localhost;user=root;database=quincaillerie;port=3306;password=;SslMode=None;"
        conn = New MySqlConnection(chaine)
        Try
            conn.Open()
        Catch ex As Exception
            MessageBox.Show("Erreur de connexion : " & ex.Message)
        End Try
    End Sub



End Module
