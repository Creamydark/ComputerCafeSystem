Imports MySql.Data.MySqlClient

Public Class frmLogin
    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DatabaseModule.ApplyRogTheme(Me)
    End Sub

    Public Sub ResetLoginForm()
        txtUsername.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        txtUsername.Focus()
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
            MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim sql As String = "SELECT username, role FROM users WHERE username = '" & txtUsername.Text.Trim() & "' AND password = '" & txtPassword.Text & "' LIMIT 1;"
            Dim dt As DataTable = DatabaseModule.ExecuteQuery(sql)

            If dt.Rows.Count > 0 Then
                DatabaseModule.CurrentUsername = dt.Rows(0)("username").ToString()
                DatabaseModule.CurrentUserRole = dt.Rows(0)("role").ToString()

                Dim mainForm As New frmMain(Me)
                Me.Hide()
                mainForm.Show()
            Else
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPassword.Clear()
                txtPassword.Focus()
            End If
        Catch ex As MySqlException
            MessageBox.Show("Database connection error. Make sure XAMPP MySQL is running and 'computer_cafe_db' is imported." & Environment.NewLine & Environment.NewLine & ex.Message,
                            "MySQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub
End Class
