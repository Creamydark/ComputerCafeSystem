Imports MySql.Data.MySqlClient

Public Class frmUsers
    Private _selectedUserId As Integer = -1
    Private _selectedRole As String = String.Empty

    Private Sub frmUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackgroundImage = Global.ComputerCafeSystem.My.Resources.Resources.Untitled_Design__17_
        Me.BackgroundImageLayout = ImageLayout.Stretch
        DatabaseModule.ApplyRogTheme(Me)
        LoadUsers()
    End Sub

    Private Sub LoadUsers(Optional searchText As String = "")
        Try
            Dim sql As String = "SELECT user_id AS 'ID', username AS 'Username', password AS 'Password', role AS 'Role' FROM users WHERE 1=1"

            If Not String.IsNullOrWhiteSpace(searchText) Then
                Dim search As String = searchText.Trim()
                sql &= " AND (username LIKE '%" & search & "%' OR role LIKE '%" & search & "%')"
            End If

            sql &= " ORDER BY user_id ASC;"

            dgvUsers.DataSource = DatabaseModule.ExecuteQuery(sql)
            dgvUsers.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Failed to load accounts: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateInputs() As Boolean
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("Please enter a Username.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter a Password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ClearFields()
        _selectedUserId = -1
        _selectedRole = String.Empty
        txtUsername.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        btnDelete.Enabled = True
        dgvUsers.ClearSelection()
        txtUsername.Focus()
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInputs() Then Return

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        Try
            Dim sql As String =
                "INSERT INTO users (username, password, role) " &
                "VALUES ('" & username & "', '" & password & "', 'Staff');"

            DatabaseModule.ExecuteNonQuery(sql)
            MessageBox.Show("Staff account created successfully.", "Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearFields()
            LoadUsers(txtSearch.Text)
        Catch ex As MySqlException When ex.Number = 1062
            MessageBox.Show(String.Format("Username '{0}' already exists.", username), "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Failed to create account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If _selectedUserId <= 0 Then
            MessageBox.Show("Please select an account from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateInputs() Then Return

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        Try
            Dim sql As String =
                "UPDATE users SET username = '" & username & "', " &
                "password = '" & password & "' " &
                "WHERE user_id = " & _selectedUserId & ";"

            DatabaseModule.ExecuteNonQuery(sql)
            MessageBox.Show("Account updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearFields()
            LoadUsers(txtSearch.Text)
        Catch ex As MySqlException When ex.Number = 1062
            MessageBox.Show(String.Format("Username '{0}' is already taken.", username), "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Failed to update account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _selectedUserId <= 0 Then
            MessageBox.Show("Please select an account from the table to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.Equals(_selectedRole, "Admin", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Admin accounts cannot be deleted. You can only update them.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim username As String = txtUsername.Text.Trim()
        If String.Equals(username, DatabaseModule.CurrentUsername, StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("You cannot delete the account you are currently logged in with.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show(String.Format("Delete account '{0}'?", username), "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim sql As String = "DELETE FROM users WHERE user_id = " & _selectedUserId & ";"
            DatabaseModule.ExecuteNonQuery(sql)
            MessageBox.Show("Account deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearFields()
            LoadUsers(txtSearch.Text)
        Catch ex As Exception
            MessageBox.Show("Failed to delete account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
        _selectedUserId = Convert.ToInt32(row.Cells("ID").Value)
        _selectedRole = row.Cells("Role").Value.ToString()
        txtUsername.Text = row.Cells("Username").Value.ToString()
        txtPassword.Text = row.Cells("Password").Value.ToString()
        btnDelete.Enabled = Not String.Equals(_selectedRole, "Admin", StringComparison.OrdinalIgnoreCase)
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadUsers(txtSearch.Text)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        LoadUsers()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
