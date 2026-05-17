Imports MySql.Data.MySqlClient
Public Class FrmRegister
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Please fill in all fields.")
            Exit Sub
        End If

        If Not txtUsername.Text.All(Function(c) Char.IsLetterOrDigit(c)) Then
            MessageBox.Show("Username can only contain letters and numbers.")
            Exit Sub
        End If

        If Not txtFullName.Text.All(Function(c) Char.IsLetter(c) Or Char.IsWhiteSpace(c)) Then
            MessageBox.Show("Full Name can only contain letters and spaces.")
            Exit Sub
        End If

        If txtPassword.Text.Length < 6 Then
            MessageBox.Show("Password must be at least 6 characters long.")
            Exit Sub
        End If

        Dim birthDate As Date = dtpBirthDate.Value
        Dim age As Integer = DateTime.Now.Year - birthDate.Year

        If DateTime.Now < birthDate.AddYears(age) Then
            age -= 1
        End If

        If age < 18 Then
            MessageBox.Show("You must be at least 18 years old to register.")
            Exit Sub
        End If

        Dim cmd As New MySqlCommand("INSERT INTO Users(FullName,UserName,Password,BirthDate) VALUES(@name,@user,@pass,@dob)", con)
        cmd.Parameters.AddWithValue("@name", txtFullName.Text)
        cmd.Parameters.AddWithValue("@user", txtUsername.Text)
        cmd.Parameters.AddWithValue("@pass", txtPassword.Text)
        cmd.Parameters.AddWithValue("@dob", dtpBirthDate.Value.ToString("yyyy-MM-dd"))

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Registration successful! You can now log in.")

        FrmLogin.Show()
        Me.Hide()
    End Sub

    Private Sub FrmRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnGoToLogin_Click(sender As Object, e As EventArgs) Handles btnGoToLogin.Click
        FrmLogin.Show()
        Me.Hide()
    End Sub
End Class