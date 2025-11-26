Imports MySql.Data.MySqlClient

Public Class Form1

    Dim cmd As MySqlCommand
    Dim da As MySqlDataAdapter
    Dim dt As DataTable
    Dim cheminImage As String = ""
    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Connecter()
        ChargerProduits()






        Me.BackColor = ColorTranslator.FromHtml("#ECF0F1")

        Panel.BackColor = ColorTranslator.FromHtml("#2980B9")
        Panel.ForeColor = Color.White

        Ajouter.BackColor = ColorTranslator.FromHtml("#2980B9")
        Ajouter.ForeColor = Color.White

        Modifier.BackColor = ColorTranslator.FromHtml("#2980B9")
        Modifier.ForeColor = Color.White

        Supprimer.BackColor = ColorTranslator.FromHtml("#2980B9")
        Supprimer.ForeColor = Color.White
    End Sub

    ' Charger la liste des produits
    Private Sub ChargerProduits()
        Try
            dt = New DataTable()
            da = New MySqlDataAdapter("SELECT * FROM produits", conn)
            da.Fill(dt)
            dgvProduits.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub Ajouter_Click(sender As Object, e As EventArgs) Handles Ajouter.Click
        Try
            If txtCode.Text = "" And txtNom.Text = "" And txtCategorie.Text = "" And txtQuantite.Text = "" And txtPrix.Text = "" Then
                MsgBox(" Vous devez remplir tous les champs ")
            Else
                Dim sql As String = "INSERT INTO produits (code_produit, nom_produit, categorie, quantite, prix_unitaire, image_path) VALUES (@code, @nom, @cat, @qt, @prix, @img)"
                cmd = New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@code", txtCode.Text)
                cmd.Parameters.AddWithValue("@nom", txtNom.Text)
                cmd.Parameters.AddWithValue("@cat", txtCategorie.Text)
                cmd.Parameters.AddWithValue("@qt", txtQuantite.Text)
                cmd.Parameters.AddWithValue("@prix", txtPrix.Text)
                cmd.Parameters.AddWithValue("@img", cheminImage)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Produit ajouté avec succès ✅")
                ChargerProduits()

            End If
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' Modifier un produit
    Private Sub Modifier_Click(sender As Object, e As EventArgs) Handles Modifier.Click
        Try
            If dgvProduits.CurrentRow IsNot Nothing Then

                MsgBox("veuillez selecctionner la ligne a modifier")
            Else
                Dim sql As String = "UPDATE produits SET nom_produit=@nom, categorie=@cat, quantite=@qt, prix_unitaire=@prix, image_path=@img WHERE code_produit=@code"
                cmd = New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@code", txtCode.Text)
                cmd.Parameters.AddWithValue("@nom", txtNom.Text)
                cmd.Parameters.AddWithValue("@cat", txtCategorie.Text)
                cmd.Parameters.AddWithValue("@qt", txtQuantite.Text)
                cmd.Parameters.AddWithValue("@prix", txtPrix.Text)
                cmd.Parameters.AddWithValue("@img", cheminImage)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Produit modifié ✅")
                ChargerProduits()
                ReinitialiserChamps()


            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' Supprimer un produit
    Private Sub Supprimer_Click(sender As Object, e As EventArgs) Handles Supprimer.Click
        Try
            If dgvProduits.CurrentRow IsNot Nothing Then
                MsgBox("veuillez selecctionner la ligne a supprimer")

            Else
                Dim sql As String = "DELETE FROM produits WHERE code_produit=@code"
                cmd = New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@code", txtCode.Text)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Produit supprimé 🗑")
                ChargerProduits()
                ReinitialiserChamps()

            End If



        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' Réinitialiser les champs
    Private Sub Reinitialiser_Click(sender As Object, e As EventArgs) Handles Reinitialiser.Click
        ReinitialiserChamps()
    End Sub

    Private Sub ReinitialiserChamps()
        txtCode.Clear()
        txtNom.Clear()
        txtCategorie.SelectedIndex = -1
        txtQuantite.Clear()
        txtPrix.Clear()
        picProduit.Image = Nothing
        cheminImage = ""
        txtCode.Focus()
    End Sub

    ' Sélection d’image
    Private Sub Parcourir_Click(sender As Object, e As EventArgs) Handles Parcourir.Click
        'Dim ofd As New OpenFileDialog()
        'ofd.Filter = "Images|.jpg;.jpeg;.png;.bmp"
        'If ofd.ShowDialog() = DialogResult.OK Then
        '    cheminImage = ofd.FileName
        '    picProduit.Image = Image.FromFile(cheminImage)
        'End If

        Dim ofd As New OpenFileDialog()
        ofd.Title = "Sélectionnez une image"
        ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
        ofd.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp|Tous les fichiers|."
        ofd.RestoreDirectory = True

        If ofd.ShowDialog() = DialogResult.OK Then
            ' afficher le chemin sélectionné
            MessageBox.Show("Fichier choisi : " & ofd.FileName)
            picProduit.Image = Image.FromFile(ofd.FileName)
        End If



    End Sub

    ' Cliquer sur le tableau → remplir les champs
    Private Sub dgvProduits_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProduits.CellClick
        If e.RowIndex >= 0 Then
            Dim ligne As DataGridViewRow = dgvProduits.Rows(e.RowIndex)
            txtCode.Text = ligne.Cells("code_produit").Value.ToString()
            txtNom.Text = ligne.Cells("nom_produit").Value.ToString()
            txtCategorie.Text = ligne.Cells("categorie").Value.ToString()
            txtQuantite.Text = ligne.Cells("quantite").Value.ToString()
            txtPrix.Text = ligne.Cells("prix_unitaire").Value.ToString()
            cheminImage = ligne.Cells("image_path").Value.ToString()

            If IO.File.Exists(cheminImage) Then
                picProduit.Image = Image.FromFile(cheminImage)
            Else
                picProduit.Image = Nothing
            End If
        End If
    End Sub

    Private Sub BtnDasboard_Click(sender As Object, e As EventArgs) Handles BtnDasboard.Click
        Me.Hide()
        Form2.Show()
    End Sub

    Private Sub dgvProduits_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProduits.CellContentClick

    End Sub
End Class
