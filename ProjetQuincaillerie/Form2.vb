Imports MySql.Data.MySqlClient
Imports System.Timers
Public Class Form2

    Private conn As New MySqlConnection("server=localhost;user id=root;password=;database=quincaillerie;")
    Private WithEvents clockTimer As New System.Windows.Forms.Timer()

    Dim cmd As MySqlCommand
    Dim da As MySqlDataAdapter
    Dim dt As DataTable
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        clockTimer.Interval = 1000
        clockTimer.Start()

        LoadStats()
        LoadStock()
        LoadRupture()
    End Sub

    Private Sub LoadStats()
        Try
            conn.Open()

            ' Nombre de produits différents
            Dim cmd1 As New MySqlCommand("SELECT COUNT(*) FROM produits", conn)
            LblTotalStock.Text = cmd1.ExecuteScalar().ToString()

            ' Nombre de produits en rupture (quantité < 10)
            Dim cmd2 As New MySqlCommand("SELECT COUNT(*) FROM produits WHERE quantite < 10", conn)
            LblTotalRupture.Text = cmd2.ExecuteScalar().ToString()

            ' Gain total = somme(qté * prix)
            Dim cmd3 As New MySqlCommand("SELECT SUM(quantite * prix_unitaire) FROM produits", conn)
            Dim result = cmd3.ExecuteScalar()

            If IsDBNull(result) Or result Is Nothing Then
                gain.Text = "0 FCFA"
            Else
                gain.Text = result.ToString() & " FCFA"
            End If

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement des statistiques : " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadStock()
        Try
            conn.Open()
            Dim query As String = "SELECT id, code_produit, nom_produit, categorie, quantite, prix_unitaire 
                               FROM produits 
                               WHERE quantite > 10"

            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)

            dtgvstock.DataSource = table

        Catch ex As Exception
            MessageBox.Show("Erreur chargement stock : " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadRupture()
        Try
            conn.Open()
            Dim query As String = "SELECT id, code_produit, nom_produit, categorie, quantite, prix_unitaire 
                               FROM produits 
                               WHERE quantite < 10"

            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)

            DGV2.DataSource = table

        Catch ex As Exception
            MessageBox.Show("Erreur chargement rupture : " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub Btnajouter_Click(sender As Object, e As EventArgs) Handles Btnajouter.Click
        Me.Hide()
        Form1.Show()
    End Sub
    ' Charger la liste des produits
    Private Sub ChargerProduits()
        Try
            dt = New DataTable()
            da = New MySqlDataAdapter("SELECT * FROM produits WHERE quantite > 10", conn)
            da.Fill(dt)
            dtgvstock.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub Btnclose_Click(sender As Object, e As EventArgs) Handles Btnclose.Click
        Me.Close()
    End Sub
End Class