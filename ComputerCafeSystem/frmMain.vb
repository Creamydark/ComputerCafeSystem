Imports MySql.Data.MySqlClient

Public Class frmMain
    Private Const RegularBaseRate As Decimal = 20D
    Private Const VipBaseRate As Decimal = 35D

    Private ReadOnly _loginForm As frmLogin
    Private _selectedPcId As Integer = -1
    Private _isLoggingOut As Boolean = False
    Private _isLoadingRow As Boolean = False

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(loginForm As frmLogin)
        InitializeComponent()
        _loginForm = loginForm
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = String.Format("Computer Cafe System  |  User: {0} ({1})", DatabaseModule.CurrentUsername, DatabaseModule.CurrentUserRole)
        btnManageAccounts.Visible = String.Equals(DatabaseModule.CurrentUserRole, "Admin", StringComparison.OrdinalIgnoreCase)
        cmbStatus.SelectedIndex = 0
        UpdateTotalPreview()
        AddLog(String.Format("Logged in as {0} ({1})", DatabaseModule.CurrentUsername, DatabaseModule.CurrentUserRole))
        LoadComputers()
    End Sub

    Private Sub btnManageAccounts_Click(sender As Object, e As EventArgs) Handles btnManageAccounts.Click
        Using usersForm As New frmUsers()
            usersForm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub AddLog(message As String)
        Dim entry As String = String.Format("[{0:HH:mm:ss}] {1}", DateTime.Now, message)
        lstLogs.Items.Insert(0, entry)
    End Sub

    ' Parses time entered as H:MM (e.g. "1:30", "0:45") OR plain/decimal hours (e.g. "2", "1.5")
    Private Function TryParseDuration(input As String, ByRef totalMinutes As Integer) As Boolean
        totalMinutes = 0
        Dim text As String = If(input, String.Empty).Replace("(Open)", "").Trim()
        If String.IsNullOrEmpty(text) Then Return False

        If text.Contains(":") Then
            Dim parts() As String = text.Split(":"c)
            If parts.Length <> 2 Then Return False

            Dim h As Integer
            Dim m As Integer
            If Not Integer.TryParse(parts(0).Trim(), h) OrElse h < 0 Then Return False
            If Not Integer.TryParse(parts(1).Trim(), m) OrElse m < 0 OrElse m >= 60 Then Return False

            totalMinutes = (h * 60) + m
            Return True
        Else
            Dim decHours As Decimal
            If Decimal.TryParse(text, decHours) AndAlso decHours >= 0D Then
                totalMinutes = CInt(Math.Round(decHours * 60D))
                Return True
            End If
            Return False
        End If
    End Function

    Private Function FormatDuration(totalMinutes As Integer) As String
        If totalMinutes < 0 Then totalMinutes = 0
        Dim h As Integer = totalMinutes \ 60
        Dim m As Integer = totalMinutes Mod 60
        Return String.Format("{0}:{1:00}", h, m)
    End Function

    Private Function CalculateTotalAmount(rate As Decimal, totalMinutes As Integer) As Decimal
        If rate <= 0D OrElse totalMinutes <= 0 Then Return 0D
        Return Math.Round((CDec(totalMinutes) / 60D) * rate, 2)
    End Function

    Private Sub UpdateTotalPreview()
        Dim rate As Decimal = 0D
        Dim totalMinutes As Integer = 0

        If Decimal.TryParse(txtHourlyRate.Text.Trim(), rate) AndAlso rate > 0D AndAlso TryParseDuration(txtHours.Text, totalMinutes) Then
            lblTotalAmount.Text = CalculateTotalAmount(rate, totalMinutes).ToString("0.00")
        Else
            lblTotalAmount.Text = "0.00"
        End If
    End Sub

    ' ============================================================
    ' READ: Load computer records into DataGridView
    ' ============================================================
    Private Sub LoadComputers(Optional searchText As String = "")
        Try
            Dim sql As String =
                "SELECT pc_id AS 'ID', pc_name AS 'PC Name', pc_type AS 'Type', " &
                "hourly_rate AS 'Rate/Hr', " &
                "CASE WHEN is_open_time = 1 THEN 'Open' ELSE hours END AS 'Time', " &
                "CASE WHEN is_open_time = 1 AND start_time IS NOT NULL " &
                "THEN CONCAT(FLOOR(TIMESTAMPDIFF(MINUTE, start_time, NOW()) / 60), ':', LPAD(MOD(TIMESTAMPDIFF(MINUTE, start_time, NOW()), 60), 2, '0')) " &
                "ELSE '-' END AS 'Consumed', " &
                "CASE WHEN is_open_time = 1 AND start_time IS NOT NULL " &
                "THEN ROUND((TIMESTAMPDIFF(MINUTE, start_time, NOW()) / 60.0) * hourly_rate, 2) " &
                "ELSE total_amount END AS 'Total', " &
                "status AS 'Status', customer_name AS 'Customer', " &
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

    Private Function ValidateInputs(ByRef rate As Decimal, ByRef totalMinutes As Integer) As Boolean
        If String.IsNullOrWhiteSpace(txtPCName.Text) Then
            MessageBox.Show("Please enter a PC Name (e.g., PC-05).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPCName.Focus()
            Return False
        End If

        If Not Decimal.TryParse(txtHourlyRate.Text.Trim(), rate) OrElse rate <= 0D Then
            MessageBox.Show("Please enter a valid positive Base Rate/Hr.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHourlyRate.Focus()
            Return False
        End If

        If Not chkOpenTime.Checked Then
            If Not TryParseDuration(txtHours.Text, totalMinutes) Then
                MessageBox.Show("Please enter a valid Time in H:MM format (e.g., 1:30, 0:45) or hours (e.g., 2, 1.5).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtHours.Focus()
                Return False
            End If
        End If

        If cmbStatus.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a PC Status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbStatus.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ClearFields()
        _isLoadingRow = True
        _selectedPcId = -1
        txtPCName.Clear()
        rbRegular.Checked = True
        txtHourlyRate.Text = RegularBaseRate.ToString("0.00")
        chkOpenTime.Checked = False
        txtHours.Enabled = True
        btnAddTime.Enabled = True
        btnEndTime.Enabled = False
        txtHours.Text = "0:00"
        cmbStatus.SelectedIndex = 0
        txtCustomer.Text = "None"
        chkHasHeadset.Checked = True
        _isLoadingRow = False

        UpdateTotalPreview()
        dgvComputers.ClearSelection()
        txtPCName.Focus()
    End Sub

    ' ============================================================
    ' CREATE: Insert a new computer station
    ' ============================================================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim rate As Decimal
        Dim totalMinutes As Integer
        If Not ValidateInputs(rate, totalMinutes) Then Return

        Dim pcName As String = txtPCName.Text.Trim()
        Dim pcType As String = If(rbVIP.Checked, "VIP", "Regular")
        Dim customer As String = If(String.IsNullOrWhiteSpace(txtCustomer.Text), "None", txtCustomer.Text.Trim())
        Dim hasHeadset As Integer = If(chkHasHeadset.Checked, 1, 0)

        Dim isOpenTime As Integer = If(chkOpenTime.Checked, 1, 0)
        Dim formattedTime As String = If(chkOpenTime.Checked, "0:00", FormatDuration(totalMinutes))
        Dim totalAmount As Decimal = If(chkOpenTime.Checked, 0D, CalculateTotalAmount(rate, totalMinutes))
        Dim status As String = If(chkOpenTime.Checked, "In Use", cmbStatus.Text)
        Dim startTimeSql As String = If(chkOpenTime.Checked, "NOW()", "NULL")

        Try
            Dim sql As String =
                "INSERT INTO computers (pc_name, pc_type, hourly_rate, hours, is_open_time, start_time, total_amount, status, customer_name, has_headset) " &
                "VALUES ('" & pcName & "', '" & pcType & "', " & rate & ", '" & formattedTime & "', " & isOpenTime & ", " & startTimeSql & ", " & totalAmount & ", '" & status & "', '" & customer & "', " & hasHeadset & ");"

            DatabaseModule.ExecuteNonQuery(sql)
            If chkOpenTime.Checked Then
                AddLog(String.Format("Started Open Time on {0} ({1}, {2}/hr)", pcName, pcType, rate))
            Else
                AddLog(String.Format("Added {0} ({1}, {2}, Total: {3:0.00})", pcName, pcType, formattedTime, totalAmount))
            End If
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
        Dim totalMinutes As Integer
        If Not ValidateInputs(rate, totalMinutes) Then Return

        Dim pcName As String = txtPCName.Text.Trim()
        Dim pcType As String = If(rbVIP.Checked, "VIP", "Regular")
        Dim customer As String = If(String.IsNullOrWhiteSpace(txtCustomer.Text), "None", txtCustomer.Text.Trim())
        Dim hasHeadset As Integer = If(chkHasHeadset.Checked, 1, 0)

        Dim isOpenTime As Integer = If(chkOpenTime.Checked, 1, 0)
        Dim formattedTime As String = If(chkOpenTime.Checked, "0:00", FormatDuration(totalMinutes))
        Dim totalAmount As Decimal = If(chkOpenTime.Checked, 0D, CalculateTotalAmount(rate, totalMinutes))
        Dim status As String = If(chkOpenTime.Checked, "In Use", cmbStatus.Text)
        Dim startTimeSql As String = If(chkOpenTime.Checked, "IF(is_open_time = 1 AND start_time IS NOT NULL, start_time, NOW())", "NULL")

        Try
            Dim sql As String =
                "UPDATE computers SET pc_name = '" & pcName & "', " &
                "pc_type = '" & pcType & "', " &
                "hourly_rate = " & rate & ", " &
                "hours = '" & formattedTime & "', " &
                "is_open_time = " & isOpenTime & ", " &
                "start_time = " & startTimeSql & ", " &
                "total_amount = " & totalAmount & ", " &
                "status = '" & status & "', " &
                "customer_name = '" & customer & "', " &
                "has_headset = " & hasHeadset & " " &
                "WHERE pc_id = " & _selectedPcId & ";"

            DatabaseModule.ExecuteNonQuery(sql)
            If chkOpenTime.Checked Then
                AddLog(String.Format("Updated {0} (Open Time active)", pcName))
            Else
                AddLog(String.Format("Updated {0} ({1}, Total: {2:0.00})", pcName, formattedTime, totalAmount))
            End If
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
    ' ADD TIME (+1 Hr): Add 1 hour to Fixed Time or Open Time consumed hours
    ' ============================================================
    Private Sub btnAddTime_Click(sender As Object, e As EventArgs) Handles btnAddTime.Click
        Dim rate As Decimal = 0D
        If Not Decimal.TryParse(txtHourlyRate.Text.Trim(), rate) OrElse rate <= 0D Then
            rate = If(rbVIP.Checked, VipBaseRate, RegularBaseRate)
            txtHourlyRate.Text = rate.ToString("0.00")
        End If

        ' If Open Time is active on a selected PC, shift start_time back by 1 hour to add consumed hours
        If chkOpenTime.Checked Then
            If _selectedPcId <= 0 Then
                MessageBox.Show("Select an active Open Time PC from the table first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                Dim sql As String =
                    "UPDATE computers SET start_time = DATE_SUB(IFNULL(start_time, NOW()), INTERVAL 60 MINUTE) " &
                    "WHERE pc_id = " & _selectedPcId & " AND is_open_time = 1;"
                DatabaseModule.ExecuteNonQuery(sql)

                Dim currentMinutes As Integer = 0
                TryParseDuration(txtHours.Text, currentMinutes)
                Dim updatedMinutes As Integer = currentMinutes + 60
                txtHours.Text = FormatDuration(updatedMinutes)
                UpdateTotalPreview()

                AddLog(String.Format("Added +1 hr consumed to Open Time on {0} (Consumed: {1})", txtPCName.Text.Trim(), txtHours.Text))
                LoadComputers(txtSearch.Text)
            Catch ex As Exception
                MessageBox.Show("Failed to add consumed hours: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Return
        End If

        Dim fixedMinutes As Integer = 0
        If Not TryParseDuration(txtHours.Text, fixedMinutes) Then
            fixedMinutes = 0
        End If

        Dim newMinutes As Integer = fixedMinutes + 60
        Dim formattedTime As String = FormatDuration(newMinutes)
        Dim newTotal As Decimal = CalculateTotalAmount(rate, newMinutes)

        txtHours.Text = formattedTime
        cmbStatus.SelectedItem = "In Use"
        UpdateTotalPreview()

        If _selectedPcId > 0 Then
            Dim pcName As String = txtPCName.Text.Trim()
            Dim customer As String = If(String.IsNullOrWhiteSpace(txtCustomer.Text), "None", txtCustomer.Text.Trim())

            Try
                Dim sql As String =
                    "UPDATE computers SET hours = '" & formattedTime & "', " &
                    "is_open_time = 0, start_time = NULL, " &
                    "hourly_rate = " & rate & ", " &
                    "total_amount = " & newTotal & ", " &
                    "status = 'In Use', " &
                    "customer_name = '" & customer & "' " &
                    "WHERE pc_id = " & _selectedPcId & ";"

                DatabaseModule.ExecuteNonQuery(sql)
                AddLog(String.Format("Added +1 hr to {0} (Time: {1}, Total: {2:0.00})", pcName, formattedTime, newTotal))
                LoadComputers(txtSearch.Text)
            Catch ex As Exception
                MessageBox.Show("Failed to add time: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' ============================================================
    ' END / BILL: Stop Open Time and finalize elapsed time & total
    ' ============================================================
    Private Sub btnEndTime_Click(sender As Object, e As EventArgs) Handles btnEndTime.Click
        If _selectedPcId <= 0 Then
            MessageBox.Show("Please select an Open Time PC from the table.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim checkSql As String =
                "SELECT pc_name, customer_name, hourly_rate, is_open_time, " &
                "IFNULL(TIMESTAMPDIFF(MINUTE, start_time, NOW()), 0) AS elapsed_mins " &
                "FROM computers WHERE pc_id = " & _selectedPcId & " LIMIT 1;"

            Dim dt As DataTable = DatabaseModule.ExecuteQuery(checkSql)
            If dt.Rows.Count = 0 Then Return

            Dim isOpen As Integer = Convert.ToInt32(dt.Rows(0)("is_open_time"))
            If isOpen <> 1 Then
                MessageBox.Show("This PC is not currently running Open Time.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim pcName As String = dt.Rows(0)("pc_name").ToString()
            Dim customer As String = dt.Rows(0)("customer_name").ToString()
            Dim rate As Decimal = Convert.ToDecimal(dt.Rows(0)("hourly_rate"))
            Dim elapsedMins As Integer = Math.Max(0, Convert.ToInt32(dt.Rows(0)("elapsed_mins")))

            Dim finalTime As String = FormatDuration(elapsedMins)
            Dim finalTotal As Decimal = CalculateTotalAmount(rate, elapsedMins)

            Dim msg As String = String.Format(
                "End Open Time for {0} ({1})?{2}{2}Elapsed Time: {3}{2}Rate/Hr: {4:0.00}{2}Total Amount: {5:0.00}",
                pcName, customer, Environment.NewLine, finalTime, rate, finalTotal)

            If MessageBox.Show(msg, "End Open Time & Bill", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If

            Dim updateSql As String =
                "UPDATE computers SET is_open_time = 0, start_time = NULL, " &
                "hours = '" & finalTime & "', total_amount = " & finalTotal & ", " &
                "status = 'Available' WHERE pc_id = " & _selectedPcId & ";"

            DatabaseModule.ExecuteNonQuery(updateSql)
            AddLog(String.Format("Ended Open Time on {0} ({1}, Total: {2:0.00})", pcName, finalTime, finalTotal))
            MessageBox.Show(String.Format("Session ended.{0}Final Time: {1}{0}Amount Due: {2:0.00}", Environment.NewLine, finalTime, finalTotal),
                            "Billed", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ClearFields()
            LoadComputers(txtSearch.Text)
        Catch ex As Exception
            MessageBox.Show("Failed to end Open Time: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

        _isLoadingRow = True
        Dim row As DataGridViewRow = dgvComputers.Rows(e.RowIndex)
        _selectedPcId = Convert.ToInt32(row.Cells("ID").Value)
        txtPCName.Text = row.Cells("PC Name").Value.ToString()

        Dim pcType As String = row.Cells("Type").Value.ToString()
        rbVIP.Checked = (pcType = "VIP")
        rbRegular.Checked = (pcType <> "VIP")

        txtHourlyRate.Text = Convert.ToDecimal(row.Cells("Rate/Hr").Value).ToString("0.00")

        Dim rawTime As String = row.Cells("Time").Value.ToString()
        Dim rawConsumed As String = row.Cells("Consumed").Value.ToString()
        Dim isOpen As Boolean = (rawTime = "Open")
        chkOpenTime.Checked = isOpen
        txtHours.Enabled = Not isOpen
        btnAddTime.Enabled = True
        btnEndTime.Enabled = isOpen

        Dim mins As Integer = 0
        Dim timeSource As String = If(isOpen, rawConsumed, rawTime)
        If TryParseDuration(timeSource, mins) Then
            txtHours.Text = FormatDuration(mins)
        Else
            txtHours.Text = "0:00"
        End If

        cmbStatus.SelectedItem = row.Cells("Status").Value.ToString()
        txtCustomer.Text = row.Cells("Customer").Value.ToString()
        chkHasHeadset.Checked = (row.Cells("Headset").Value.ToString() = "Yes")
        _isLoadingRow = False

        UpdateTotalPreview()
    End Sub

    Private Sub chkOpenTime_CheckedChanged(sender As Object, e As EventArgs) Handles chkOpenTime.CheckedChanged
        If _isLoadingRow Then Return

        Dim isOpen As Boolean = chkOpenTime.Checked
        txtHours.Enabled = Not isOpen
        btnAddTime.Enabled = (Not isOpen OrElse _selectedPcId > 0)

        If isOpen Then
            cmbStatus.SelectedItem = "In Use"
            If _selectedPcId <= 0 Then
                txtHours.Text = "0:00"
            End If
        Else
            btnEndTime.Enabled = False
        End If

        UpdateTotalPreview()
    End Sub

    ' Automatically apply base hourly price when switching between Regular and VIP
    Private Sub rbRegular_CheckedChanged(sender As Object, e As EventArgs) Handles rbRegular.CheckedChanged
        If _isLoadingRow Then Return
        If rbRegular.Checked Then
            txtHourlyRate.Text = RegularBaseRate.ToString("0.00")
            UpdateTotalPreview()
        End If
    End Sub

    Private Sub rbVIP_CheckedChanged(sender As Object, e As EventArgs) Handles rbVIP.CheckedChanged
        If _isLoadingRow Then Return
        If rbVIP.Checked Then
            txtHourlyRate.Text = VipBaseRate.ToString("0.00")
            UpdateTotalPreview()
        End If
    End Sub

    Private Sub txtHourlyRate_TextChanged(sender As Object, e As EventArgs) Handles txtHourlyRate.TextChanged
        UpdateTotalPreview()
    End Sub

    Private Sub txtHours_TextChanged(sender As Object, e As EventArgs) Handles txtHours.TextChanged
        UpdateTotalPreview()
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
