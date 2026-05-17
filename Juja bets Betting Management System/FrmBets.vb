Imports MySql.Data.MySqlClient

Public Class FrmBets

    Private Sub LoadBets()

        Dim cmd As New MySqlCommand("SELECT Bets.BetID, CONCAT(Matches.Team1, ' vs ', Matches.Team2) AS MatchName, Bets.TeamChosen, Bets.Odds, Bets.Amount, Bets.PotentialWin, Bets.Result FROM Bets INNER JOIN Matches ON Bets.MatchID = Matches.MatchID WHERE Bets.UserID = @uid", con)
        cmd.Parameters.AddWithValue("@uid", LoggedInUserID)

        Dim da As New MySqlDataAdapter(cmd)
        Dim dt As New DataTable()

        da.Fill(dt)

        dgvBets.DataSource = dt

    End Sub

    Private Sub LoadMatches()
        Dim cmd As New MySqlCommand("SELECT MatchID, CONCAT(Team1, ' vs ', Team2) AS MatchName FROM Matches", con)
        Dim da As New MySqlDataAdapter(cmd)
        Dim dt As New DataTable()
        da.Fill(dt)
        cmbMatch.DataSource = dt
        cmbMatch.DisplayMember = "MatchName"
        cmbMatch.ValueMember = "MatchID"
    End Sub

    Private Function GetBalance() As Decimal
        Dim cmd As New MySqlCommand("SELECT Balance FROM Users WHERE UserID = @uid", con)
        cmd.Parameters.AddWithValue("@uid", LoggedInUserID)

        con.Open()

        Dim result = cmd.ExecuteScalar()

        con.Close()

        If IsDBNull(result) Or result Is Nothing Then
            Return 0
        End If
        Return Convert.ToDecimal(result)
    End Function

    Private Sub DeductBalance(amount As Decimal)
        Dim cmd As New MySqlCommand("UPDATE Users SET Balance = Balance - @amount WHERE UserID = @uid", con)
        cmd.Parameters.AddWithValue("@amount", amount)
        cmd.Parameters.AddWithValue("@uid", LoggedInUserID)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
    End Sub

    Private Sub UpdateBetResults()
        Try
            Dim cmd As New MySqlCommand("UPDATE Bets  INNER JOIN Matches  ON Bets.MatchID = Matches.MatchID 
                 SET Bets.Result =
                  CASE 
                    WHEN Bets.TeamChosen = Matches.MatchResult THEN 'Win'
                    ELSE 'Loss'
                  END", con)
            con.Open()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub
    Private Sub FrmBets_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadMatches()

        UpdateBetResults()

        LoadBets()
    End Sub

    Private Sub cmbMatch_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMatch.SelectedIndexChanged
        If cmbMatch.SelectedValue Is Nothing Then Exit Sub

        Dim cmd As New MySqlCommand("SELECT * FROM Matches WHERE MatchID = @id", con)
        cmd.Parameters.AddWithValue("@id", cmbMatch.SelectedValue)

        Dim dr As MySqlDataReader
        con.Open()
        dr = cmd.ExecuteReader()
        If dr.Read() Then
            cmbTeam.Items.Clear()
            cmbTeam.Items.Add(dr("Team1").ToString())
            cmbTeam.Items.Add(dr("Team2").ToString())
            cmbTeam.Items.Add("Draw")
        End If
        con.Close()
    End Sub

    Private Sub GenerateRandomResult(matchID As Integer)
        Dim rnd As New Random()
        Dim outcomes As String() = {}
        Dim cmd As New MySqlCommand("SELECT Team1, Team2 FROM Matches WHERE MatchID = @id", con)
        cmd.Parameters.AddWithValue("@id", matchID)
        con.Open()
        Dim dr As MySqlDataReader = cmd.ExecuteReader()
        If dr.Read() Then
            outcomes = {dr("Team1").ToString(), dr("Team2").ToString(), "Draw"}
        End If
        dr.Close()

        Dim result As String = outcomes(rnd.Next(0, 3))

        Dim cmd2 As New MySqlCommand("UPDATE Matches SET MatchResult = @result WHERE MatchID = @id", con)
        cmd2.Parameters.AddWithValue("@result", result)
        cmd2.Parameters.AddWithValue("@id", matchID)
        cmd2.ExecuteNonQuery()
        con.Close()
    End Sub


    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If txtOdds.Text = "" Or txtAmount.Text = "" Then
            MessageBox.Show("Please enter both Odds and Amount to calculate potential winnings.")
            Exit Sub
        End If

        Dim odds As Double = Val(txtOdds.Text)
        Dim amount As Double = Val(txtAmount.Text)

        txtWin.Text = (odds * amount).ToString()

    End Sub

    Private Sub btnPlaceBet_Click(sender As Object, e As EventArgs) Handles btnPlaceBet.Click
        Try
            If cmbMatch.SelectedValue = -1 Or cmbTeam.SelectedIndex = -1 Or txtOdds.Text = "" Or txtAmount.Text = "" Then
                MessageBox.Show("Please fill in all fields to place a bet.")
                Exit Sub
            End If
            Dim amount As Decimal = Val(txtAmount.Text)
            Dim odds As Decimal = Val(txtOdds.Text)

            Dim currentBalance As Decimal = GetBalance()

            If amount > currentBalance Then
                MessageBox.Show("Insufficient balance to place this bet.")
                Exit Sub
            End If

            Dim win As Decimal = amount * odds

            Dim cmd As New MySqlCommand(
            "INSERT INTO Bets(UserID,MatchID,TeamChosen,Odds,Amount,PotentialWin)
         VALUES(@uid,@matchid,@team,@odds,@amount,@win)", con)

            cmd.Parameters.AddWithValue("@uid", LoggedInUserID)
            cmd.Parameters.AddWithValue("@matchid", cmbMatch.SelectedValue)
            cmd.Parameters.AddWithValue("@team", cmbTeam.Text)
            cmd.Parameters.AddWithValue("@odds", txtOdds.Text)
            cmd.Parameters.AddWithValue("@amount", txtAmount.Text)
            cmd.Parameters.AddWithValue("@win", txtWin.Text)

            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            Dim upd As New MySqlCommand("UPDATE Users SET Balance = Balance - @amount WHERE UserID = @uid", con)
            upd.Parameters.AddWithValue("@amount", txtAmount.Text)
            upd.Parameters.AddWithValue("@uid", LoggedInUserID)
            con.Open()
            upd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Bet placed successfully !")
            GenerateRandomResult(cmbMatch.SelectedValue)
            UpdateBetResults()
            LoadBets()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            con.Close()
        End Try



    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Dim cmd As New MySqlCommand(
        "UPDATE Bets
         SET MatchName=@match,
             TeamChosen=@team,
             Odds=@odds,
             Amount=@amount,
             PotentialWin=@win
         WHERE BetID=@id", con)

        cmd.Parameters.AddWithValue("@id", txtBetID.Text)
        cmd.Parameters.AddWithValue("@match", cmbMatch.Text)
        cmd.Parameters.AddWithValue("@team", cmbTeam.Text)
        cmd.Parameters.AddWithValue("@odds", txtOdds.Text)
        cmd.Parameters.AddWithValue("@amount", txtAmount.Text)
        cmd.Parameters.AddWithValue("@win", txtWin.Text)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Bet updated successfully !")

        LoadBets()

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        Dim cmd As New MySqlCommand(
        "DELETE FROM Bets WHERE BetID=@id", con)

        cmd.Parameters.AddWithValue("@id", txtBetID.Text)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Bet deleted successfully !")

        LoadBets()

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtBetID.Clear()
        cmbMatch.SelectedIndex = -1
        cmbTeam.SelectedIndex = -1
        txtOdds.Clear()
        txtAmount.Clear()
        txtWin.Clear()

    End Sub

    Private Sub dgvBets_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBets.CellClick

        txtBetID.Text = dgvBets.CurrentRow.Cells(0).Value
        cmbMatch.Text = dgvBets.CurrentRow.Cells(2).Value
        cmbTeam.Text = dgvBets.CurrentRow.Cells(3).Value
        txtOdds.Text = dgvBets.CurrentRow.Cells(4).Value
        txtAmount.Text = dgvBets.CurrentRow.Cells(5).Value
        txtWin.Text = dgvBets.CurrentRow.Cells(6).Value

    End Sub

    Private Sub dgvBets_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBets.CellContentClick
        If dgvBets.CurrentRow Is Nothing Then Exit Sub

        txtBetID.Text = dgvBets.CurrentRow.Cells(0).Value.ToString()
        cmbMatch.Text = dgvBets.CurrentRow.Cells(1).Value.ToString()
        cmbTeam.Text = dgvBets.CurrentRow.Cells(2).Value.ToString()
        txtOdds.Text = dgvBets.CurrentRow.Cells(3).Value.ToString()
        txtAmount.Text = dgvBets.CurrentRow.Cells(4).Value.ToString()
        txtWin.Text = dgvBets.CurrentRow.Cells(5).Value.ToString()
    End Sub

    Private Sub dgvBets_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvBets.CellFormatting

        If dgvBets.Columns(e.ColumnIndex).Name = "Result" Then

            If e.Value IsNot Nothing Then

                Select Case e.Value.ToString()

                    Case "Win"
                        dgvBets.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightGreen

                    Case "Loss"
                        dgvBets.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightSalmon

                    Case "Pending"
                        dgvBets.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.LightYellow

                End Select

            End If

        End If

    End Sub
    Private Sub backToDashboard_Click(sender As Object, e As EventArgs) Handles backToDashboard.Click
        FrmDashboard.Show()
        Me.Hide()
    End Sub


End Class