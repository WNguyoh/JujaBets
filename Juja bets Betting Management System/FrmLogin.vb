Imports MySql.Data.MySqlClient
Public Class FrmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim cmd As New MySqlCommand("SELECT * FROM Users WHERE UserName=@user AND Password=@pass", con)
        cmd.Parameters.AddWithValue("@user", txtUserName.Text)
        cmd.Parameters.AddWithValue("@pass", txtPassword.Text)

        Dim da As New MySqlDataAdapter(cmd)
        Dim dt As New DataTable()

        da.Fill(dt)

        If dt.Rows.Count > 0 Then
            LoggedInUserID = dt.Rows(0)("UserID")
            MessageBox.Show("Login successful!")
            FrmDashboard.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password.")
        End If
    End Sub

    Private Sub btnGoToRegister_Click(sender As Object, e As EventArgs) Handles btnGoToRegister.Click
        FrmRegister.Show()
        Me.Hide()
    End Sub

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

End Class