<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtNom = New System.Windows.Forms.TextBox()
        Me.txtQuantite = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtPrix = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtCategorie = New System.Windows.Forms.ComboBox()
        Me.dgvProduits = New System.Windows.Forms.DataGridView()
        Me.picProduit = New System.Windows.Forms.PictureBox()
        Me.Ajouter = New System.Windows.Forms.Button()
        Me.Modifier = New System.Windows.Forms.Button()
        Me.Supprimer = New System.Windows.Forms.Button()
        Me.Parcourir = New System.Windows.Forms.Button()
        Me.Reinitialiser = New System.Windows.Forms.Button()
        Me.BtnDasboard = New System.Windows.Forms.Button()
        Me.Panel.SuspendLayout()
        CType(Me.dgvProduits, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picProduit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel
        '
        Me.Panel.Controls.Add(Me.Label1)
        Me.Panel.Location = New System.Drawing.Point(0, 1)
        Me.Panel.Name = "Panel"
        Me.Panel.Size = New System.Drawing.Size(1922, 100)
        Me.Panel.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(917, 82)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "GESTION DES PRODUITS"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(30, 127)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(153, 29)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Code produit"
        '
        'txtCode
        '
        Me.txtCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCode.Location = New System.Drawing.Point(35, 168)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(538, 35)
        Me.txtCode.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(30, 228)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(179, 29)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Nom du produit"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(30, 337)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(119, 29)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Categorie"
        '
        'txtNom
        '
        Me.txtNom.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNom.Location = New System.Drawing.Point(35, 276)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.Size = New System.Drawing.Size(538, 35)
        Me.txtNom.TabIndex = 5
        '
        'txtQuantite
        '
        Me.txtQuantite.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQuantite.Location = New System.Drawing.Point(35, 496)
        Me.txtQuantite.Name = "txtQuantite"
        Me.txtQuantite.Size = New System.Drawing.Size(538, 35)
        Me.txtQuantite.TabIndex = 6
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(30, 447)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(198, 29)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Quantite en stock"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(30, 567)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(139, 29)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Prix unitaire"
        '
        'txtPrix
        '
        Me.txtPrix.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrix.Location = New System.Drawing.Point(35, 626)
        Me.txtPrix.Name = "txtPrix"
        Me.txtPrix.Size = New System.Drawing.Size(234, 35)
        Me.txtPrix.TabIndex = 9
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(30, 708)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(194, 29)
        Me.Label7.TabIndex = 10
        Me.Label7.Text = "Image du produit"
        '
        'txtCategorie
        '
        Me.txtCategorie.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCategorie.FormattingEnabled = True
        Me.txtCategorie.Items.AddRange(New Object() {"Visserie", "Peinture", "Plomberie", "Electricite", "Outils"})
        Me.txtCategorie.Location = New System.Drawing.Point(35, 386)
        Me.txtCategorie.Name = "txtCategorie"
        Me.txtCategorie.Size = New System.Drawing.Size(538, 37)
        Me.txtCategorie.TabIndex = 12
        '
        'dgvProduits
        '
        Me.dgvProduits.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgvProduits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProduits.Location = New System.Drawing.Point(704, 152)
        Me.dgvProduits.Name = "dgvProduits"
        Me.dgvProduits.RowHeadersWidth = 62
        Me.dgvProduits.RowTemplate.Height = 28
        Me.dgvProduits.Size = New System.Drawing.Size(1196, 674)
        Me.dgvProduits.TabIndex = 13
        '
        'picProduit
        '
        Me.picProduit.Location = New System.Drawing.Point(312, 626)
        Me.picProduit.Name = "picProduit"
        Me.picProduit.Size = New System.Drawing.Size(234, 200)
        Me.picProduit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picProduit.TabIndex = 14
        Me.picProduit.TabStop = False
        '
        'Ajouter
        '
        Me.Ajouter.Location = New System.Drawing.Point(945, 922)
        Me.Ajouter.Name = "Ajouter"
        Me.Ajouter.Size = New System.Drawing.Size(157, 47)
        Me.Ajouter.TabIndex = 15
        Me.Ajouter.Text = "Ajouter"
        Me.Ajouter.UseVisualStyleBackColor = True
        '
        'Modifier
        '
        Me.Modifier.Location = New System.Drawing.Point(1158, 922)
        Me.Modifier.Name = "Modifier"
        Me.Modifier.Size = New System.Drawing.Size(157, 47)
        Me.Modifier.TabIndex = 16
        Me.Modifier.Text = "Modifier"
        Me.Modifier.UseVisualStyleBackColor = True
        '
        'Supprimer
        '
        Me.Supprimer.Location = New System.Drawing.Point(1368, 922)
        Me.Supprimer.Name = "Supprimer"
        Me.Supprimer.Size = New System.Drawing.Size(157, 47)
        Me.Supprimer.TabIndex = 17
        Me.Supprimer.Text = "Supprimer"
        Me.Supprimer.UseVisualStyleBackColor = True
        '
        'Parcourir
        '
        Me.Parcourir.Location = New System.Drawing.Point(26, 763)
        Me.Parcourir.Name = "Parcourir"
        Me.Parcourir.Size = New System.Drawing.Size(192, 53)
        Me.Parcourir.TabIndex = 18
        Me.Parcourir.Text = "Parcourir..."
        Me.Parcourir.UseVisualStyleBackColor = True
        '
        'Reinitialiser
        '
        Me.Reinitialiser.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.Reinitialiser.Location = New System.Drawing.Point(26, 963)
        Me.Reinitialiser.Name = "Reinitialiser"
        Me.Reinitialiser.Size = New System.Drawing.Size(157, 47)
        Me.Reinitialiser.TabIndex = 19
        Me.Reinitialiser.Text = "Reinitialiser"
        Me.Reinitialiser.UseVisualStyleBackColor = False
        '
        'BtnDasboard
        '
        Me.BtnDasboard.BackColor = System.Drawing.SystemColors.Highlight
        Me.BtnDasboard.Location = New System.Drawing.Point(26, 891)
        Me.BtnDasboard.Name = "BtnDasboard"
        Me.BtnDasboard.Size = New System.Drawing.Size(157, 47)
        Me.BtnDasboard.TabIndex = 20
        Me.BtnDasboard.Text = "Dashboard"
        Me.BtnDasboard.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1924, 1050)
        Me.Controls.Add(Me.BtnDasboard)
        Me.Controls.Add(Me.Reinitialiser)
        Me.Controls.Add(Me.Parcourir)
        Me.Controls.Add(Me.Supprimer)
        Me.Controls.Add(Me.Modifier)
        Me.Controls.Add(Me.Ajouter)
        Me.Controls.Add(Me.picProduit)
        Me.Controls.Add(Me.dgvProduits)
        Me.Controls.Add(Me.txtCategorie)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtPrix)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtQuantite)
        Me.Controls.Add(Me.txtNom)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtCode)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "GestionQuaincaillerie"
        Me.Panel.ResumeLayout(False)
        Me.Panel.PerformLayout()
        CType(Me.dgvProduits, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picProduit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCode As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtNom As TextBox
    Friend WithEvents txtQuantite As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtPrix As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtCategorie As ComboBox
    Friend WithEvents dgvProduits As DataGridView
    Friend WithEvents picProduit As PictureBox
    Friend WithEvents Ajouter As Button
    Friend WithEvents Modifier As Button
    Friend WithEvents Supprimer As Button
    Friend WithEvents Parcourir As Button
    Friend WithEvents Reinitialiser As Button
    Friend WithEvents BtnDasboard As Button
End Class
