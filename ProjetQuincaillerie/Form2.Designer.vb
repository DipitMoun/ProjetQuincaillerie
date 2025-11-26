<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panelstock = New System.Windows.Forms.Panel()
        Me.PanelRupture = New System.Windows.Forms.Panel()
        Me.PanelVendu = New System.Windows.Forms.Panel()
        Me.Btnajouter = New System.Windows.Forms.Button()
        Me.Btnclose = New System.Windows.Forms.Button()
        Me.Lblstock = New System.Windows.Forms.Label()
        Me.LblTotalStock = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LblTotalRupture = New System.Windows.Forms.Label()
        Me.LblVente = New System.Windows.Forms.Label()
        Me.gain = New System.Windows.Forms.Label()
        Me.dtgvstock = New System.Windows.Forms.DataGridView()
        Me.HMS = New System.Windows.Forms.Label()
        Me.TBsearch = New System.Windows.Forms.TextBox()
        Me.Btnsearch = New System.Windows.Forms.Button()
        Me.MonthCalendar1 = New System.Windows.Forms.MonthCalendar()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.DGV2 = New System.Windows.Forms.DataGridView()
        Me.Panel1.SuspendLayout()
        Me.Panelstock.SuspendLayout()
        Me.PanelRupture.SuspendLayout()
        Me.PanelVendu.SuspendLayout()
        CType(Me.dtgvstock, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DGV2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Btnclose)
        Me.Panel1.Controls.Add(Me.Btnajouter)
        Me.Panel1.Location = New System.Drawing.Point(3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(384, 1046)
        Me.Panel1.TabIndex = 0
        '
        'Panelstock
        '
        Me.Panelstock.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.Panelstock.Controls.Add(Me.LblTotalStock)
        Me.Panelstock.Controls.Add(Me.Lblstock)
        Me.Panelstock.Location = New System.Drawing.Point(409, 12)
        Me.Panelstock.Name = "Panelstock"
        Me.Panelstock.Size = New System.Drawing.Size(535, 196)
        Me.Panelstock.TabIndex = 2
        '
        'PanelRupture
        '
        Me.PanelRupture.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.PanelRupture.Controls.Add(Me.Label3)
        Me.PanelRupture.Controls.Add(Me.LblTotalRupture)
        Me.PanelRupture.Location = New System.Drawing.Point(966, 12)
        Me.PanelRupture.Name = "PanelRupture"
        Me.PanelRupture.Size = New System.Drawing.Size(414, 196)
        Me.PanelRupture.TabIndex = 3
        '
        'PanelVendu
        '
        Me.PanelVendu.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.PanelVendu.Controls.Add(Me.LblVente)
        Me.PanelVendu.Controls.Add(Me.gain)
        Me.PanelVendu.Location = New System.Drawing.Point(1398, 12)
        Me.PanelVendu.Name = "PanelVendu"
        Me.PanelVendu.Size = New System.Drawing.Size(514, 196)
        Me.PanelVendu.TabIndex = 4
        '
        'Btnajouter
        '
        Me.Btnajouter.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Btnajouter.Location = New System.Drawing.Point(40, 40)
        Me.Btnajouter.Name = "Btnajouter"
        Me.Btnajouter.Size = New System.Drawing.Size(302, 60)
        Me.Btnajouter.TabIndex = 0
        Me.Btnajouter.Text = "GERER"
        Me.Btnajouter.UseVisualStyleBackColor = False
        '
        'Btnclose
        '
        Me.Btnclose.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Btnclose.Location = New System.Drawing.Point(40, 129)
        Me.Btnclose.Name = "Btnclose"
        Me.Btnclose.Size = New System.Drawing.Size(302, 60)
        Me.Btnclose.TabIndex = 1
        Me.Btnclose.Text = "LOG OUT"
        Me.Btnclose.UseVisualStyleBackColor = False
        '
        'Lblstock
        '
        Me.Lblstock.AutoSize = True
        Me.Lblstock.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lblstock.Location = New System.Drawing.Point(12, 11)
        Me.Lblstock.Name = "Lblstock"
        Me.Lblstock.Size = New System.Drawing.Size(124, 25)
        Me.Lblstock.TabIndex = 5
        Me.Lblstock.Text = "EN STOCK"
        '
        'LblTotalStock
        '
        Me.LblTotalStock.AutoSize = True
        Me.LblTotalStock.Location = New System.Drawing.Point(415, 159)
        Me.LblTotalStock.Name = "LblTotalStock"
        Me.LblTotalStock.Size = New System.Drawing.Size(82, 20)
        Me.LblTotalStock.TabIndex = 6
        Me.LblTotalStock.Text = "total stock"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(25, 11)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(147, 25)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "EN RUPTURE"
        '
        'LblTotalRupture
        '
        Me.LblTotalRupture.AutoSize = True
        Me.LblTotalRupture.Location = New System.Drawing.Point(304, 159)
        Me.LblTotalRupture.Name = "LblTotalRupture"
        Me.LblTotalRupture.Size = New System.Drawing.Size(95, 20)
        Me.LblTotalRupture.TabIndex = 8
        Me.LblTotalRupture.Text = "total rupture"
        '
        'LblVente
        '
        Me.LblVente.AutoSize = True
        Me.LblVente.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVente.Location = New System.Drawing.Point(20, 11)
        Me.LblVente.Name = "LblVente"
        Me.LblVente.Size = New System.Drawing.Size(86, 25)
        Me.LblVente.TabIndex = 9
        Me.LblVente.Text = "VENDU"
        '
        'gain
        '
        Me.gain.AutoSize = True
        Me.gain.Location = New System.Drawing.Point(341, 159)
        Me.gain.Name = "gain"
        Me.gain.Size = New System.Drawing.Size(150, 20)
        Me.gain.TabIndex = 10
        Me.gain.Text = "gain de vente FCFA"
        '
        'dtgvstock
        '
        Me.dtgvstock.BackgroundColor = System.Drawing.SystemColors.Control
        Me.dtgvstock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtgvstock.Location = New System.Drawing.Point(409, 415)
        Me.dtgvstock.Name = "dtgvstock"
        Me.dtgvstock.RowHeadersWidth = 62
        Me.dtgvstock.RowTemplate.Height = 28
        Me.dtgvstock.Size = New System.Drawing.Size(1173, 237)
        Me.dtgvstock.TabIndex = 5
        '
        'HMS
        '
        Me.HMS.AutoSize = True
        Me.HMS.Location = New System.Drawing.Point(405, 270)
        Me.HMS.Name = "HMS"
        Me.HMS.Size = New System.Drawing.Size(67, 20)
        Me.HMS.TabIndex = 6
        Me.HMS.Text = "HEURE"
        '
        'TBsearch
        '
        Me.TBsearch.Location = New System.Drawing.Point(409, 310)
        Me.TBsearch.Name = "TBsearch"
        Me.TBsearch.Size = New System.Drawing.Size(971, 26)
        Me.TBsearch.TabIndex = 7
        '
        'Btnsearch
        '
        Me.Btnsearch.Location = New System.Drawing.Point(1398, 310)
        Me.Btnsearch.Name = "Btnsearch"
        Me.Btnsearch.Size = New System.Drawing.Size(184, 33)
        Me.Btnsearch.TabIndex = 8
        Me.Btnsearch.Text = "RECHERCHER"
        Me.Btnsearch.UseVisualStyleBackColor = True
        '
        'MonthCalendar1
        '
        Me.MonthCalendar1.Location = New System.Drawing.Point(1594, 307)
        Me.MonthCalendar1.Name = "MonthCalendar1"
        Me.MonthCalendar1.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(405, 380)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(111, 22)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "EN STOCK"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(405, 690)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 22)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "SORTIE"
        '
        'DGV2
        '
        Me.DGV2.BackgroundColor = System.Drawing.SystemColors.Control
        Me.DGV2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGV2.Location = New System.Drawing.Point(409, 713)
        Me.DGV2.Name = "DGV2"
        Me.DGV2.RowHeadersWidth = 62
        Me.DGV2.RowTemplate.Height = 28
        Me.DGV2.Size = New System.Drawing.Size(1173, 237)
        Me.DGV2.TabIndex = 12
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1924, 1050)
        Me.Controls.Add(Me.DGV2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.MonthCalendar1)
        Me.Controls.Add(Me.Btnsearch)
        Me.Controls.Add(Me.TBsearch)
        Me.Controls.Add(Me.HMS)
        Me.Controls.Add(Me.dtgvstock)
        Me.Controls.Add(Me.PanelVendu)
        Me.Controls.Add(Me.PanelRupture)
        Me.Controls.Add(Me.Panelstock)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Dashboard"
        Me.Panel1.ResumeLayout(False)
        Me.Panelstock.ResumeLayout(False)
        Me.Panelstock.PerformLayout()
        Me.PanelRupture.ResumeLayout(False)
        Me.PanelRupture.PerformLayout()
        Me.PanelVendu.ResumeLayout(False)
        Me.PanelVendu.PerformLayout()
        CType(Me.dtgvstock, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DGV2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Btnclose As Button
    Friend WithEvents Btnajouter As Button
    Friend WithEvents Panelstock As Panel
    Friend WithEvents PanelRupture As Panel
    Friend WithEvents PanelVendu As Panel
    Friend WithEvents LblTotalStock As Label
    Friend WithEvents Lblstock As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents LblTotalRupture As Label
    Friend WithEvents LblVente As Label
    Friend WithEvents gain As Label
    Friend WithEvents dtgvstock As DataGridView
    Friend WithEvents HMS As Label
    Friend WithEvents TBsearch As TextBox
    Friend WithEvents Btnsearch As Button
    Friend WithEvents MonthCalendar1 As MonthCalendar
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents DGV2 As DataGridView
End Class
