Public Class FrmDashboard


    Private Sub btnBets_Click(sender As Object, e As EventArgs) Handles btnBets.Click
        FrmBets.Show()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        FrmLogin.Show()
        Me.Hide()
    End Sub

    Private Sub exitApplication_Click(sender As Object, e As EventArgs) Handles exitApplication.Click

        Dim result As DialogResult = MessageBox.Show(
        "Are you sure you want to exit?",
        "Exit Application",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If result = DialogResult.Yes Then
            For Each frm As Form In Application.OpenForms.Cast(Of Form).ToList()
                frm.Close()
            Next
        End If

    End Sub



    Private Sub FrmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnWallet_Click(sender As Object, e As EventArgs) Handles btnWallet.Click
        FrmWallet.Show()
        Me.Hide()
    End Sub
End Class