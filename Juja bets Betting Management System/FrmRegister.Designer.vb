<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRegister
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
        Me.FullName = New System.Windows.Forms.Label()
        Me.txtFullName = New System.Windows.Forms.TextBox()
        Me.UserName = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.Password = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnRegister = New System.Windows.Forms.Button()
        Me.btnGoToLogin = New System.Windows.Forms.Button()
        Me.BirthDate = New System.Windows.Forms.Label()
        Me.dtpBirthDate = New System.Windows.Forms.DateTimePicker()
        Me.SuspendLayout()
        '
        'FullName
        '
        Me.FullName.AutoSize = True
        Me.FullName.Location = New System.Drawing.Point(30, 13)
        Me.FullName.Name = "FullName"
        Me.FullName.Size = New System.Drawing.Size(76, 20)
        Me.FullName.TabIndex = 0
        Me.FullName.Text = "FullName"
        '
        'txtFullName
        '
        Me.txtFullName.Location = New System.Drawing.Point(225, 13)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.Size = New System.Drawing.Size(100, 26)
        Me.txtFullName.TabIndex = 1
        '
        'UserName
        '
        Me.UserName.AutoSize = True
        Me.UserName.Location = New System.Drawing.Point(30, 65)
        Me.UserName.Name = "UserName"
        Me.UserName.Size = New System.Drawing.Size(85, 20)
        Me.UserName.TabIndex = 2
        Me.UserName.Text = "UserName"
        '
        'txtUsername
        '
        Me.txtUsername.Location = New System.Drawing.Point(225, 59)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(100, 26)
        Me.txtUsername.TabIndex = 3
        '
        'Password
        '
        Me.Password.AutoSize = True
        Me.Password.Location = New System.Drawing.Point(30, 120)
        Me.Password.Name = "Password"
        Me.Password.Size = New System.Drawing.Size(78, 20)
        Me.Password.TabIndex = 4
        Me.Password.Text = "Password"
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(225, 113)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(100, 26)
        Me.txtPassword.TabIndex = 5
        '
        'btnRegister
        '
        Me.btnRegister.Location = New System.Drawing.Point(129, 217)
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.Size = New System.Drawing.Size(110, 38)
        Me.btnRegister.TabIndex = 6
        Me.btnRegister.Text = "Register"
        Me.btnRegister.UseVisualStyleBackColor = True
        '
        'btnGoToLogin
        '
        Me.btnGoToLogin.Location = New System.Drawing.Point(109, 297)
        Me.btnGoToLogin.Name = "btnGoToLogin"
        Me.btnGoToLogin.Size = New System.Drawing.Size(139, 38)
        Me.btnGoToLogin.TabIndex = 7
        Me.btnGoToLogin.Text = "Go to Login"
        Me.btnGoToLogin.UseVisualStyleBackColor = True
        '
        'BirthDate
        '
        Me.BirthDate.AutoSize = True
        Me.BirthDate.Location = New System.Drawing.Point(30, 179)
        Me.BirthDate.Name = "BirthDate"
        Me.BirthDate.Size = New System.Drawing.Size(81, 20)
        Me.BirthDate.TabIndex = 8
        Me.BirthDate.Text = "Birth Date"
        '
        'dtpBirthDate
        '
        Me.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpBirthDate.Location = New System.Drawing.Point(225, 172)
        Me.dtpBirthDate.MaxDate = New Date(2026, 5, 16, 14, 33, 13, 0)
        Me.dtpBirthDate.Name = "dtpBirthDate"
        Me.dtpBirthDate.Size = New System.Drawing.Size(200, 26)
        Me.dtpBirthDate.TabIndex = 9
        Me.dtpBirthDate.Value = New Date(2026, 5, 16, 0, 0, 0, 0)
        '
        'FrmRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.dtpBirthDate)
        Me.Controls.Add(Me.BirthDate)
        Me.Controls.Add(Me.btnGoToLogin)
        Me.Controls.Add(Me.btnRegister)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.Password)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.UserName)
        Me.Controls.Add(Me.txtFullName)
        Me.Controls.Add(Me.FullName)
        Me.Name = "FrmRegister"
        Me.Text = "FrmRegister"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents FullName As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents UserName As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Password As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnRegister As Button
    Friend WithEvents btnGoToLogin As Button
    Friend WithEvents BirthDate As Label
    Friend WithEvents dtpBirthDate As DateTimePicker
End Class
