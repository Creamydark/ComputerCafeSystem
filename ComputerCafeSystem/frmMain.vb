Imports MySql.Data.MySqlClient

Public Class frmMain
    Private ReadOnly _loginForm As frmLogin
    Private _selectedPcId As Integer = -1
    Private _isLoggingOut As Boolean = False

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(loginForm As frmLogin)
        InitializeComponent()
        _loginForm = loginForm
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = String.Format("Computer Cafe System  |  User: {0} ({1})", DatabaseModule.CurrentUsername, DatabaseModule.CurrentUserRole)
        cmbStatus.SelectedIndex = 0
        AddLog(String.Format("Logged in as {0} ({1})", DatabaseModule.CurrentUsername, DatabaseModule.CurrentUserRole))
        LoadComputers()
    End Sub

    Private Sub AddLog(message As String)
        Dim entry As String = String.Format("[{0:HH:mm:ss}] {1}", DateTime.Now, message)
        lstLogs.Items.Insert(0, entry)
    End Sub

    ' ============================================================
    ' READ: Load computer records into DataGridView
    ' ============================================================
    Private Sub LoadComputers(Optional searchText As String = "")
        Try
            Dim sql As String =
                "SELECT pc_id AS 'ID', pc_name AS 'PC Name', pc_type AS 'Type', " &
                "hourly_rate AS 'Rate/Hr', status AS 'Status', customer_name AS 'Customer', " &
                "CASE WHEN has_headset = 1 THEN 'Yes' ELSE 'No' END AS 'Headset' " &
                "FROM computers WHERE 1=1"

            If Not String.IsNullOrWhiteSpace(searchText) Then
                Dim search As String = searchText.Trim()
                sql &= " AND (pc_name LIKE '%" & search & "%' OR pc_type LIKE '%" & search & "%' OR status LIKE '%" & search & "%' OR customer_name LIKE '%" & search & "%')"
            End If

            If chkAvailableOnly.Checked Then
                sql &= " AND status = 'Available'"
            End If

            sql &= " ORDER BY pc_id ASC;"

            dgvComputers.DataSource = DatabaseModule.ExecuteQuery(sql)
            dgvComputers.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Failed to load computer records: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateInputs(ByRef rate As Decimal) As Boolean
        If String.IsNullOrWhiteSpace(txtPCName.Text) Then
            MessageBox.Show("Please enter a PC Name (e.g., PC-05).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPCName.Focus()
            Return False
        End If

        If Not Decimal.TryParse(txtHourlyRate.Text.Trim(), rate) OrElse rate <= 0D Then
            MessageBox.Show("Please enter a valid positive Hourly Rate.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHourlyRate.Focus()
            Return False
        End If

        If cmbStatus.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a PC Status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbStatus.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ClearFields()
        _selectedPcId = -1
        txtPCName.Clear()
        rbRegular.Checked = True
        txtHourlyRate.Text = "20.00"
        cmbStatus.SelectedIndex = 0
        txtCustomer.Text = "None"
        chkHasHeadset.Checked = True
        dgvComputers.ClearSelection()
        txtPCName.Focus()
    End Sub

    ' ============================================================
    ' CREATE: Insert a new computer station
    ' ============================================================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim rate As Decimal
        If Not ValidateInputs(rate) Then Return

        Dim pcName As String = txtPCName.Text.Trim()
        Dim pcType As String = If(rbVIP.Checked, "VIP", "Regular")
        Dim status As String = cmbStatus.SelectedItem.ToString()
        Dim customer As String = If(String.IsNullOrWhiteSpace(txtCustomer.Text), "None", txtCustomer.Text.Trim())
        Dim hasHeadset As Integer = If(chkHasHeadset.Checked, 1, 0)

        Try
            Dim sql As String =
                "INSERT INTO computers (pc_name, pc_type, hourly_rate, status, customer_name, has_headset) " &
                "VALUES ('" & txtPCName.Text.Trim() & "', '" & pcType & "', " & rate & ", '" & cmbStatus.Text & "', '" & customer & "', " & hasHeadset & ");"

            DatabaseModule.ExecuteNonQuery(sql)
            AddLog(String.Format("Added {0} ({1}, {2})", pcName, pcType, status))
            MessageBox.Show("Computer station added successfully.", "Created", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ClearFields()
            LoadComputers(txtSearch.Text)
        Catch ex As MySqlException When ex.Number = 1062
            MessageBox.Show(String.Format("A computer named '{0}' already exists.", pcName), "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Failed to add computer: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' UPDATE: Modify the selected computer station
    ' ============================================================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If _selectedPcId <= 0 Then
            MessageBox.Show("Please select a computer record from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim rate As Decimal
        If Not ValidateInputs(rate) Then Return

        Dim pcName As String = txtPCName.Text.Trim()
        Dim pcType As String = If(rbVIP.Checked, "VIP", "Regular")
        Dim status As String = cmbStatus.SelectedItem.ToString()
        Dim customer As String = If(String.IsNullOrWhiteSpace(txtCustomer.Text), "None", txtCustomer.Text.Trim())
        Dim hasHeadset As Integer = If(chkHasHeadset.Checked, 1, 0)

        Try
            Dim sql As String =
                "UPDATE computers SET pc_name = '" & txtPCName.Text.Trim() & "', " &
                "pc_type = '" & pcType & "', " &
                "hourly_rate = " & rate & ", " &
                "status = '" & cmbStatus.Text & "', " &
                "customer_name = '" & customer & "', " &
                "has_headset = " & hasHeadset & " " &
                "WHERE pc_id = " & _selectedPcId & ";"

            DatabaseModule.ExecuteNonQuery(sql)
            AddLog(String.Format("Updated {0} (Status: {1})", pcName, status))
            MessageBox.Show("Computer station updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ClearFields()
            LoadComputers(txtSearch.Text)
        Catch ex As MySqlException When ex.Number = 1062
            MessageBox.Show(String.Format("Another computer named '{0}' already exists.", pcName), "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Failed to update computer: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' DELETE: Remove the selected computer station
    ' ============================================================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _selectedPcId <= 0 Then
            MessageBox.Show("Please select a computer record from the table to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim pcName As String = txtPCName.Text.Trim()
        Dim confirm = MessageBox.Show(String.Format("Are you sure you want to delete '{0}'?", pcName), "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then Return

        Try
            Dim sql As String = "DELETE FROM computers WHERE pc_id = " & _selectedPcId & ";"

            DatabaseModule.ExecuteNonQuery(sql)
            AddLog(String.Format("Deleted {0} (ID: {1})", pcName, _selectedPcId))
            MessageBox.Show("Computer station deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ClearFields()
            LoadComputers(txtSearch.Text)
        Catch ex As Exception
            MessageBox.Show("Failed to delete computer: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    ' Populate form inputs when a DataGridView row is clicked
    Private Sub dgvComputers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvComputers.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvComputers.Rows(e.RowIndex)
        _selectedPcId = Convert.ToInt32(row.Cells("ID").Value)
        txtPCName.Text = row.Cells("PC Name").Value.ToString()

        Dim pcType As String = row.Cells("Type").Value.ToString()
        rbVIP.Checked = (pcType = "VIP")
        rbRegular.Checked = (pcType <> "VIP")

        txtHourlyRate.Text = Convert.ToDecimal(row.Cells("Rate/Hr").Value).ToString("0.00")
        cmbStatus.SelectedItem = row.Cells("Status").Value.ToString()
        txtCustomer.Text = row.Cells("Customer").Value.ToString()
        chkHasHeadset.Checked = (row.Cells("Headset").Value.ToString() = "Yes")
    End Sub

    ' Auto-suggest default rate when switching PC Type if rate is empty or default
    Private Sub rbRegular_CheckedChanged(sender As Object, e As EventArgs) Handles rbRegular.CheckedChanged
        If rbRegular.Checked AndAlso (String.IsNullOrWhiteSpace(txtHourlyRate.Text) OrElse txtHourlyRate.Text.Trim() = "35.00") Then
            txtHourlyRate.Text = "20.00"
        End If
    End Sub

    Private Sub rbVIP_CheckedChanged(sender As Object, e As EventArgs) Handles rbVIP.CheckedChanged
        If rbVIP.Checked AndAlso (String.IsNullOrWhiteSpace(txtHourlyRate.Text) OrElse txtHourlyRate.Text.Trim() = "20.00") Then
            txtHourlyRate.Text = "35.00"
        End If
    End Sub

    ' Search & Filter
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadComputers(txtSearch.Text)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        chkAvailableOnly.Checked = False
        LoadComputers()
    End Sub

    Private Sub chkAvailableOnly_CheckedChanged(sender As Object, e As EventArgs) Handles chkAvailableOnly.CheckedChanged
        LoadComputers(txtSearch.Text)
    End Sub

    ' ============================================================
    ' LOGOUT: Clear session and return to Login form
    ' ============================================================
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim confirm = MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then Return

        _isLoggingOut = True
        DatabaseModule.ClearSession()

        If _loginForm IsNot Nothing Then
            _loginForm.ResetLoginForm()
            _loginForm.Show()
        End If

        Me.Close()
    End Sub

    Private Sub frmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Not _isLoggingOut Then
            Application.Exit()
        End If
    End Sub
End Class
