<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class connexion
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.MessageError = New System.Windows.Forms.Label()
        Me.nameerror = New System.Windows.Forms.Label()
        Me.passerror = New System.Windows.Forms.Label()
        Me.btnconnect = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.pass = New System.Windows.Forms.MaskedTextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.nom = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Panel1.Controls.Add(Me.MessageError)
        Me.Panel1.Controls.Add(Me.nameerror)
        Me.Panel1.Controls.Add(Me.passerror)
        Me.Panel1.Controls.Add(Me.btnconnect)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.pass)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.nom)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(61, 80)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1029, 525)
        Me.Panel1.TabIndex = 0
        '
        'MessageError
        '
        Me.MessageError.AutoSize = True
        Me.MessageError.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!)
        Me.MessageError.ForeColor = System.Drawing.Color.Red
        Me.MessageError.Location = New System.Drawing.Point(460, 473)
        Me.MessageError.Name = "MessageError"
        Me.MessageError.Size = New System.Drawing.Size(0, 37)
        Me.MessageError.TabIndex = 10
        '
        'nameerror
        '
        Me.nameerror.AutoSize = True
        Me.nameerror.ForeColor = System.Drawing.Color.Red
        Me.nameerror.Location = New System.Drawing.Point(275, 218)
        Me.nameerror.Name = "nameerror"
        Me.nameerror.Size = New System.Drawing.Size(0, 20)
        Me.nameerror.TabIndex = 9
        '
        'passerror
        '
        Me.passerror.AutoSize = True
        Me.passerror.ForeColor = System.Drawing.Color.Red
        Me.passerror.Location = New System.Drawing.Point(275, 356)
        Me.passerror.Name = "passerror"
        Me.passerror.Size = New System.Drawing.Size(0, 20)
        Me.passerror.TabIndex = 8
        '
        'btnconnect
        '
        Me.btnconnect.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnconnect.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!)
        Me.btnconnect.Location = New System.Drawing.Point(416, 408)
        Me.btnconnect.Name = "btnconnect"
        Me.btnconnect.Size = New System.Drawing.Size(226, 62)
        Me.btnconnect.TabIndex = 7
        Me.btnconnect.Text = "Connexion"
        Me.btnconnect.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!)
        Me.Label4.Location = New System.Drawing.Point(272, 254)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(158, 37)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Password"
        '
        'pass
        '
        Me.pass.Location = New System.Drawing.Point(279, 317)
        Me.pass.Mask = "99999"
        Me.pass.Name = "pass"
        Me.pass.Size = New System.Drawing.Size(480, 26)
        Me.pass.TabIndex = 5
        Me.pass.ValidatingType = GetType(Integer)
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!)
        Me.Label3.Location = New System.Drawing.Point(272, 254)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(0, 37)
        Me.Label3.TabIndex = 4
        '
        'nom
        '
        Me.nom.Location = New System.Drawing.Point(279, 189)
        Me.nom.Name = "nom"
        Me.nom.Size = New System.Drawing.Size(480, 26)
        Me.nom.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!)
        Me.Label2.Location = New System.Drawing.Point(272, 139)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 37)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Nom"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!)
        Me.Label1.Location = New System.Drawing.Point(427, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(189, 40)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Connexion"
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(487, 14)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(179, 46)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Cadenas"
        '
        'connexion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1142, 617)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "connexion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "connexion"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents nom As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnconnect As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents pass As MaskedTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents nameerror As Label
    Friend WithEvents passerror As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents MessageError As Label
End Class
