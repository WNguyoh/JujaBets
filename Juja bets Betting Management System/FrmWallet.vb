Imports MySql.Data.MySqlClient
Public Class FrmWallet
    Private Sub LoadBalance()
        Dim cmd As New MySqlCommand("SELECT Balance FROM Users WHERE UserID = @uid", con)
        cmd.Parameters.AddWithValue("@uid", LoggedInUserID)
        con.Open()
        Dim bal As Decimal = cmd.ExecuteScalar()
        con.Close()
        lblBalance.Text = "Current Balance: $" & bal.ToString()
    End Sub

    Private Sub FrmWallet_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBalance()
    End Sub

    Private Sub btnDeposit_Click(sender As Object, e As EventArgs) Handles btnDeposit.Click
        If txtamount.Text = "" Then
            MessageBox.Show("Please enter an amount to deposit.")
            Exit Sub
        End If

        Dim amount As Decimal = Val(txtamount.Text)

        If Not Decimal.TryParse(txtamount.Text, amount) OrElse amount <= 0 Then
            MessageBox.Show("Please enter a valid positive number for the amount.")
            Exit Sub
        End If

        Dim cmd As New MySqlCommand("UPDATE Users SET Balance = Balance + @amt WHERE UserID = @uid", con)
        cmd.Parameters.AddWithValue("@amt", amount)
        cmd.Parameters.AddWithValue("@uid", LoggedInUserID)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Deposit successful!")
        LoadBalance()
    End Sub

    Private Sub btnWithdraw_Click(sender As Object, e As EventArgs) Handles btnWithdraw.Click
        If txtamount.Text = "" Then
            MessageBox.Show("Please enter an amount to withdraw.")
            Exit Sub
        End If

        Dim amount As Decimal = Val(txtamount.Text)
        Dim currentBalance As Decimal = GetBalance()

        If amount > currentBalance Then
            MessageBox.Show("Insufficient balance for this withdrawal.")
            Exit Sub
        End If

        Dim cmd As New MySqlCommand("UPDATE Users SET Balance = Balance - @amt WHERE UserID = @uid", con)
        cmd.Parameters.AddWithValue("@amt", amount)
        cmd.Parameters.AddWithValue("@uid", LoggedInUserID)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Withdrawal successful!")
        LoadBalance()
    End Sub

    Private Function GetBalance() As Decimal
        Dim cmd As New MySqlCommand("SELECT Balance FROM Users WHERE UserID = @uid", con)
        cmd.Parameters.AddWithValue("@uid", LoggedInUserID)
        con.Open()
        Dim result = cmd.ExecuteScalar()
        con.Close()
        If result Is Nothing OrElse IsDBNull(result) Then
            Return 0
        End If
        Return Convert.ToDecimal(result)
    End Function

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadBalance()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        FrmDashboard.Show()
        Me.Hide()
    End Sub
End Class