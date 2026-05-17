<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmBets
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
        Me.BetID = New System.Windows.Forms.Label()
        Me.txtBetID = New System.Windows.Forms.TextBox()
        Me.MatchName = New System.Windows.Forms.Label()
        Me.Team = New System.Windows.Forms.Label()
        Me.cmbTeam = New System.Windows.Forms.ComboBox()
        Me.Odds = New System.Windows.Forms.Label()
        Me.txtOdds = New System.Windows.Forms.TextBox()
        Me.Amount = New System.Windows.Forms.Label()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.potentialWin = New System.Windows.Forms.Label()
        Me.txtWin = New System.Windows.Forms.TextBox()
        Me.btnPlaceBet = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.dgvBets = New System.Windows.Forms.DataGridView()
        Me.backToDashboard = New System.Windows.Forms.Button()
        Me.cmbMatch = New System.Windows.Forms.ComboBox()
        CType(Me.dgvBets, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BetID
        '
        Me.BetID.AutoSize = True
        Me.BetID.Location = New System.Drawing.Point(13, 13)
        Me.BetID.Name = "BetID"
        Me.BetID.Size = New System.Drawing.Size(55, 20)
        Me.BetID.TabIndex = 0
        Me.BetID.Text = "Bet ID"
        '
        'txtBetID
        '
        Me.txtBetID.Location = New System.Drawing.Point(142, 7)
        Me.txtBetID.Name = "txtBetID"
        Me.txtBetID.ReadOnly = True
        Me.txtBetID.Size = New System.Drawing.Size(100, 26)
        Me.txtBetID.TabIndex = 1
        '
        'MatchName
        '
        Me.MatchName.AutoSize = True
        Me.MatchName.Location = New System.Drawing.Point(13, 93)
        Me.MatchName.Name = "MatchName"
        Me.MatchName.Size = New System.Drawing.Size(99, 20)
        Me.MatchName.TabIndex = 4
        Me.MatchName.Text = "Match Name"
        '
        'Team
        '
        Me.Team.AutoSize = True
        Me.Team.Location = New System.Drawing.Point(16, 142)
        Me.Team.Name = "Team"
        Me.Team.Size = New System.Drawing.Size(49, 20)
        Me.Team.TabIndex = 6
        Me.Team.Text = "Team"
        '
        'cmbTeam
        '
        Me.cmbTeam.FormattingEnabled = True
        Me.cmbTeam.Location = New System.Drawing.Point(142, 133)
        Me.cmbTeam.Name = "cmbTeam"
        Me.cmbTeam.Size = New System.Drawing.Size(121, 28)
        Me.cmbTeam.TabIndex = 7
        '
        'Odds
        '
        Me.Odds.AutoSize = True
        Me.Odds.Location = New System.Drawing.Point(17, 183)
        Me.Odds.Name = "Odds"
        Me.Odds.Size = New System.Drawing.Size(47, 20)
        Me.Odds.TabIndex = 8
        Me.Odds.Text = "Odds"
        '
        'txtOdds
        '
        Me.txtOdds.Location = New System.Drawing.Point(142, 183)
        Me.txtOdds.Name = "txtOdds"
        Me.txtOdds.Size = New System.Drawing.Size(100, 26)
        Me.txtOdds.TabIndex = 9
        '
        'Amount
        '
        Me.Amount.AutoSize = True
        Me.Amount.Location = New System.Drawing.Point(16, 219)
        Me.Amount.Name = "Amount"
        Me.Amount.Size = New System.Drawing.Size(65, 20)
        Me.Amount.TabIndex = 10
        Me.Amount.Text = "Amount"
        '
        'txtAmount
        '
        Me.txtAmount.Location = New System.Drawing.Point(142, 219)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(100, 26)
        Me.txtAmount.TabIndex = 11
        '
        'potentialWin
        '
        Me.potentialWin.AutoSize = True
        Me.potentialWin.Location = New System.Drawing.Point(21, 282)
        Me.potentialWin.Name = "potentialWin"
        Me.potentialWin.Size = New System.Drawing.Size(102, 20)
        Me.potentialWin.TabIndex = 12
        Me.potentialWin.Text = "Potential Win"
        '
        'txtWin
        '
        Me.txtWin.Location = New System.Drawing.Point(152, 282)
        Me.txtWin.Name = "txtWin"
        Me.txtWin.ReadOnly = True
        Me.txtWin.Size = New System.Drawing.Size(100, 26)
        Me.txtWin.TabIndex = 13
        '
        'btnPlaceBet
        '
        Me.btnPlaceBet.Location = New System.Drawing.Point(25, 341)
        Me.btnPlaceBet.Name = "btnPlaceBet"
        Me.btnPlaceBet.Size = New System.Drawing.Size(110, 33)
        Me.btnPlaceBet.TabIndex = 14
        Me.btnPlaceBet.Text = "Place Bet"
        Me.btnPlaceBet.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(177, 341)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(99, 33)
        Me.btnUpdate.TabIndex = 15
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(330, 335)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(97, 39)
        Me.btnDelete.TabIndex = 16
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(486, 335)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(99, 39)
        Me.btnClear.TabIndex = 17
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnCalculate
        '
        Me.btnCalculate.Location = New System.Drawing.Point(643, 335)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(105, 39)
        Me.btnCalculate.TabIndex = 18
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'dgvBets
        '
        Me.dgvBets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBets.Location = New System.Drawing.Point(368, 7)
        Me.dgvBets.Name = "dgvBets"
        Me.dgvBets.RowHeadersWidth = 62
        Me.dgvBets.RowTemplate.Height = 28
        Me.dgvBets.Size = New System.Drawing.Size(240, 301)
        Me.dgvBets.TabIndex = 19
        '
        'backToDashboard
        '
        Me.backToDashboard.Location = New System.Drawing.Point(229, 382)
        Me.backToDashboard.Name = "backToDashboard"
        Me.backToDashboard.Size = New System.Drawing.Size(198, 39)
        Me.backToDashboard.TabIndex = 20
        Me.backToDashboard.Text = "Return To Dashboard"
        Me.backToDashboard.UseVisualStyleBackColor = True
        '
        'cmbMatch
        '
        Me.cmbMatch.FormattingEnabled = True
        Me.cmbMatch.Location = New System.Drawing.Point(142, 85)
        Me.cmbMatch.Name = "cmbMatch"
        Me.cmbMatch.Size = New System.Drawing.Size(121, 28)
        Me.cmbMatch.TabIndex = 21
        '
        'FrmBets
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmbMatch)
        Me.Controls.Add(Me.backToDashboard)
        Me.Controls.Add(Me.dgvBets)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnPlaceBet)
        Me.Controls.Add(Me.txtWin)
        Me.Controls.Add(Me.potentialWin)
        Me.Controls.Add(Me.txtAmount)
        Me.Controls.Add(Me.Amount)
        Me.Controls.Add(Me.txtOdds)
        Me.Controls.Add(Me.Odds)
        Me.Controls.Add(Me.cmbTeam)
        Me.Controls.Add(Me.Team)
        Me.Controls.Add(Me.MatchName)
        Me.Controls.Add(Me.txtBetID)
        Me.Controls.Add(Me.BetID)
        Me.Name = "FrmBets"
        Me.Text = "FrmBets"
        CType(Me.dgvBets, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BetID As Label
    Friend WithEvents txtBetID As TextBox
    Friend WithEvents MatchName As Label
    Friend WithEvents Team As Label
    Friend WithEvents cmbTeam As ComboBox
    Friend WithEvents Odds As Label
    Friend WithEvents txtOdds As TextBox
    Friend WithEvents Amount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents potentialWin As Label
    Friend WithEvents txtWin As TextBox
    Friend WithEvents btnPlaceBet As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents dgvBets As DataGridView
    Friend WithEvents backToDashboard As Button
    Friend WithEvents cmbMatch As ComboBox
End Class
