<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDashboard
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnBets = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.exitApplication = New System.Windows.Forms.Button()
        Me.btnWallet = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Location = New System.Drawing.Point(228, 27)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(200, 20)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Betting System Dashboard"
        '
        'btnBets
        '
        Me.btnBets.Location = New System.Drawing.Point(222, 96)
        Me.btnBets.Name = "btnBets"
        Me.btnBets.Size = New System.Drawing.Size(196, 65)
        Me.btnBets.TabIndex = 2
        Me.btnBets.Text = "Manage Bets"
        Me.btnBets.UseVisualStyleBackColor = True
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(256, 253)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(104, 32)
        Me.btnLogout.TabIndex = 3
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'exitApplication
        '
        Me.exitApplication.Location = New System.Drawing.Point(256, 300)
        Me.exitApplication.Name = "exitApplication"
        Me.exitApplication.Size = New System.Drawing.Size(91, 35)
        Me.exitApplication.TabIndex = 4
        Me.exitApplication.Text = "Exit App"
        Me.exitApplication.UseVisualStyleBackColor = True
        '
        'btnWallet
        '
        Me.btnWallet.Location = New System.Drawing.Point(247, 172)
        Me.btnWallet.Name = "btnWallet"
        Me.btnWallet.Size = New System.Drawing.Size(133, 57)
        Me.btnWallet.TabIndex = 5
        Me.btnWallet.Text = "My Wallet"
        Me.btnWallet.UseVisualStyleBackColor = True
        '
        'FrmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnWallet)
        Me.Controls.Add(Me.exitApplication)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.btnBets)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "FrmDashboard"
        Me.Text = "FrmDashboard"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents btnBets As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents exitApplication As Button
    Friend WithEvents btnWallet As Button
End Class
