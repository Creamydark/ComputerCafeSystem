<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.btnManageAccounts = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.grpPCDetails = New System.Windows.Forms.GroupBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.chkHasHeadset = New System.Windows.Forms.CheckBox()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblTotalAmount = New System.Windows.Forms.Label()
        Me.lblTotalLabel = New System.Windows.Forms.Label()
        Me.btnEndTime = New System.Windows.Forms.Button()
        Me.chkOpenTime = New System.Windows.Forms.CheckBox()
        Me.btnAddTime = New System.Windows.Forms.Button()
        Me.txtHours = New System.Windows.Forms.TextBox()
        Me.lblHours = New System.Windows.Forms.Label()
        Me.txtHourlyRate = New System.Windows.Forms.TextBox()
        Me.lblHourlyRate = New System.Windows.Forms.Label()
        Me.grpPCType = New System.Windows.Forms.GroupBox()
        Me.rbVIP = New System.Windows.Forms.RadioButton()
        Me.rbRegular = New System.Windows.Forms.RadioButton()
        Me.txtPCName = New System.Windows.Forms.TextBox()
        Me.lblPCName = New System.Windows.Forms.Label()
        Me.grpActivityLog = New System.Windows.Forms.GroupBox()
        Me.lstLogs = New System.Windows.Forms.ListBox()
        Me.grpRecords = New System.Windows.Forms.GroupBox()
        Me.dgvComputers = New System.Windows.Forms.DataGridView()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.chkAvailableOnly = New System.Windows.Forms.CheckBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.grpPCDetails.SuspendLayout()
        Me.grpPCType.SuspendLayout()
        Me.grpActivityLog.SuspendLayout()
        Me.grpRecords.SuspendLayout()
        CType(Me.dgvComputers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.BackColor = System.Drawing.Color.Transparent
        Me.lblWelcome.Font = New System.Drawing.Font("Visitor TT1 BRK", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.ForeColor = System.Drawing.Color.Transparent
        Me.lblWelcome.Location = New System.Drawing.Point(47, 14)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(380, 17)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Computer Cafe Management System"
        '
        'btnManageAccounts
        '
        Me.btnManageAccounts.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnManageAccounts.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnManageAccounts.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnManageAccounts.Location = New System.Drawing.Point(696, 7)
        Me.btnManageAccounts.Name = "btnManageAccounts"
        Me.btnManageAccounts.Size = New System.Drawing.Size(140, 32)
        Me.btnManageAccounts.TabIndex = 1
        Me.btnManageAccounts.Text = "Manage Accounts"
        Me.btnManageAccounts.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnLogout.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.Location = New System.Drawing.Point(846, 7)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(100, 32)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'grpPCDetails
        '
        Me.grpPCDetails.BackColor = System.Drawing.Color.Transparent
        Me.grpPCDetails.Controls.Add(Me.btnClear)
        Me.grpPCDetails.Controls.Add(Me.btnDelete)
        Me.grpPCDetails.Controls.Add(Me.btnUpdate)
        Me.grpPCDetails.Controls.Add(Me.btnAdd)
        Me.grpPCDetails.Controls.Add(Me.chkHasHeadset)
        Me.grpPCDetails.Controls.Add(Me.txtCustomer)
        Me.grpPCDetails.Controls.Add(Me.lblCustomer)
        Me.grpPCDetails.Controls.Add(Me.cmbStatus)
        Me.grpPCDetails.Controls.Add(Me.lblStatus)
        Me.grpPCDetails.Controls.Add(Me.lblTotalAmount)
        Me.grpPCDetails.Controls.Add(Me.lblTotalLabel)
        Me.grpPCDetails.Controls.Add(Me.btnEndTime)
        Me.grpPCDetails.Controls.Add(Me.chkOpenTime)
        Me.grpPCDetails.Controls.Add(Me.btnAddTime)
        Me.grpPCDetails.Controls.Add(Me.txtHours)
        Me.grpPCDetails.Controls.Add(Me.lblHours)
        Me.grpPCDetails.Controls.Add(Me.txtHourlyRate)
        Me.grpPCDetails.Controls.Add(Me.lblHourlyRate)
        Me.grpPCDetails.Controls.Add(Me.grpPCType)
        Me.grpPCDetails.Controls.Add(Me.txtPCName)
        Me.grpPCDetails.Controls.Add(Me.lblPCName)
        Me.grpPCDetails.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPCDetails.ForeColor = System.Drawing.Color.White
        Me.grpPCDetails.Location = New System.Drawing.Point(26, 66)
        Me.grpPCDetails.Name = "grpPCDetails"
        Me.grpPCDetails.Size = New System.Drawing.Size(314, 444)
        Me.grpPCDetails.TabIndex = 2
        Me.grpPCDetails.TabStop = False
        Me.grpPCDetails.Text = "Computer Station & Customer Time"
        '
        'btnClear
        '
        Me.btnClear.ForeColor = System.Drawing.Color.DimGray
        Me.btnClear.Location = New System.Drawing.Point(166, 400)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(136, 34)
        Me.btnClear.TabIndex = 20
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.ForeColor = System.Drawing.Color.DimGray
        Me.btnDelete.Location = New System.Drawing.Point(16, 400)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(136, 34)
        Me.btnDelete.TabIndex = 19
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.ForeColor = System.Drawing.Color.DimGray
        Me.btnUpdate.Location = New System.Drawing.Point(166, 356)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(136, 34)
        Me.btnUpdate.TabIndex = 18
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.ForeColor = System.Drawing.Color.DimGray
        Me.btnAdd.Location = New System.Drawing.Point(16, 356)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(136, 34)
        Me.btnAdd.TabIndex = 17
        Me.btnAdd.Text = "Add (Create)"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'chkHasHeadset
        '
        Me.chkHasHeadset.AutoSize = True
        Me.chkHasHeadset.Checked = True
        Me.chkHasHeadset.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkHasHeadset.Location = New System.Drawing.Point(110, 320)
        Me.chkHasHeadset.Name = "chkHasHeadset"
        Me.chkHasHeadset.Size = New System.Drawing.Size(152, 20)
        Me.chkHasHeadset.TabIndex = 16
        Me.chkHasHeadset.Text = "Includes Gaming Headset"
        Me.chkHasHeadset.UseVisualStyleBackColor = True
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(110, 285)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(192, 21)
        Me.txtCustomer.TabIndex = 15
        Me.txtCustomer.Text = "None"
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = True
        Me.lblCustomer.Location = New System.Drawing.Point(16, 288)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(57, 16)
        Me.lblCustomer.TabIndex = 14
        Me.lblCustomer.Text = "Customer:"
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Available", "In Use", "Maintenance"})
        Me.cmbStatus.Location = New System.Drawing.Point(110, 251)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(192, 24)
        Me.cmbStatus.TabIndex = 13
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(16, 254)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(42, 16)
        Me.lblStatus.TabIndex = 12
        Me.lblStatus.Text = "Status:"
        '
        'lblTotalAmount
        '
        Me.lblTotalAmount.AutoSize = True
        Me.lblTotalAmount.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalAmount.Location = New System.Drawing.Point(110, 218)
        Me.lblTotalAmount.Name = "lblTotalAmount"
        Me.lblTotalAmount.Size = New System.Drawing.Size(37, 19)
        Me.lblTotalAmount.TabIndex = 11
        Me.lblTotalAmount.Text = "0.00"
        '
        'lblTotalLabel
        '
        Me.lblTotalLabel.AutoSize = True
        Me.lblTotalLabel.Location = New System.Drawing.Point(16, 220)
        Me.lblTotalLabel.Name = "lblTotalLabel"
        Me.lblTotalLabel.Size = New System.Drawing.Size(75, 16)
        Me.lblTotalLabel.TabIndex = 10
        Me.lblTotalLabel.Text = "Total Amount:"
        '
        'btnEndTime
        '
        Me.btnEndTime.Enabled = False
        Me.btnEndTime.ForeColor = System.Drawing.Color.DimGray
        Me.btnEndTime.Location = New System.Drawing.Point(218, 183)
        Me.btnEndTime.Name = "btnEndTime"
        Me.btnEndTime.Size = New System.Drawing.Size(84, 25)
        Me.btnEndTime.TabIndex = 9
        Me.btnEndTime.Text = "End / Bill"
        Me.btnEndTime.UseVisualStyleBackColor = True
        '
        'chkOpenTime
        '
        Me.chkOpenTime.AutoSize = True
        Me.chkOpenTime.Location = New System.Drawing.Point(110, 186)
        Me.chkOpenTime.Name = "chkOpenTime"
        Me.chkOpenTime.Size = New System.Drawing.Size(78, 20)
        Me.chkOpenTime.TabIndex = 8
        Me.chkOpenTime.Text = "Open Time"
        Me.chkOpenTime.UseVisualStyleBackColor = True
        '
        'btnAddTime
        '
        Me.btnAddTime.ForeColor = System.Drawing.Color.DimGray
        Me.btnAddTime.Location = New System.Drawing.Point(218, 152)
        Me.btnAddTime.Name = "btnAddTime"
        Me.btnAddTime.Size = New System.Drawing.Size(84, 25)
        Me.btnAddTime.TabIndex = 7
        Me.btnAddTime.Text = "+1 Hr"
        Me.btnAddTime.UseVisualStyleBackColor = True
        '
        'txtHours
        '
        Me.txtHours.Location = New System.Drawing.Point(110, 153)
        Me.txtHours.Name = "txtHours"
        Me.txtHours.Size = New System.Drawing.Size(102, 21)
        Me.txtHours.TabIndex = 6
        Me.txtHours.Text = "0:00"
        '
        'lblHours
        '
        Me.lblHours.AutoSize = True
        Me.lblHours.Location = New System.Drawing.Point(16, 156)
        Me.lblHours.Name = "lblHours"
        Me.lblHours.Size = New System.Drawing.Size(75, 16)
        Me.lblHours.TabIndex = 5
        Me.lblHours.Text = "Time (H:MM):"
        '
        'txtHourlyRate
        '
        Me.txtHourlyRate.Location = New System.Drawing.Point(110, 119)
        Me.txtHourlyRate.Name = "txtHourlyRate"
        Me.txtHourlyRate.Size = New System.Drawing.Size(192, 21)
        Me.txtHourlyRate.TabIndex = 4
        Me.txtHourlyRate.Text = "20.00"
        '
        'lblHourlyRate
        '
        Me.lblHourlyRate.AutoSize = True
        Me.lblHourlyRate.Location = New System.Drawing.Point(16, 122)
        Me.lblHourlyRate.Name = "lblHourlyRate"
        Me.lblHourlyRate.Size = New System.Drawing.Size(79, 16)
        Me.lblHourlyRate.TabIndex = 3
        Me.lblHourlyRate.Text = "Base Rate/Hr:"
        '
        'grpPCType
        '
        Me.grpPCType.Controls.Add(Me.rbVIP)
        Me.grpPCType.Controls.Add(Me.rbRegular)
        Me.grpPCType.Location = New System.Drawing.Point(16, 58)
        Me.grpPCType.Name = "grpPCType"
        Me.grpPCType.Size = New System.Drawing.Size(286, 50)
        Me.grpPCType.TabIndex = 2
        Me.grpPCType.TabStop = False
        Me.grpPCType.Text = "PC Type (Base Hourly Price)"
        '
        'rbVIP
        '
        Me.rbVIP.AutoSize = True
        Me.rbVIP.Location = New System.Drawing.Point(154, 21)
        Me.rbVIP.Name = "rbVIP"
        Me.rbVIP.Size = New System.Drawing.Size(82, 20)
        Me.rbVIP.TabIndex = 1
        Me.rbVIP.Text = "VIP (35/hr)"
        Me.rbVIP.UseVisualStyleBackColor = True
        '
        'rbRegular
        '
        Me.rbRegular.AutoSize = True
        Me.rbRegular.Checked = True
        Me.rbRegular.Location = New System.Drawing.Point(14, 21)
        Me.rbRegular.Name = "rbRegular"
        Me.rbRegular.Size = New System.Drawing.Size(105, 20)
        Me.rbRegular.TabIndex = 0
        Me.rbRegular.TabStop = True
        Me.rbRegular.Text = "Regular (20/hr)"
        Me.rbRegular.UseVisualStyleBackColor = True
        '
        'txtPCName
        '
        Me.txtPCName.Location = New System.Drawing.Point(110, 25)
        Me.txtPCName.Name = "txtPCName"
        Me.txtPCName.Size = New System.Drawing.Size(192, 21)
        Me.txtPCName.TabIndex = 1
        '
        'lblPCName
        '
        Me.lblPCName.AutoSize = True
        Me.lblPCName.Location = New System.Drawing.Point(16, 28)
        Me.lblPCName.Name = "lblPCName"
        Me.lblPCName.Size = New System.Drawing.Size(56, 16)
        Me.lblPCName.TabIndex = 0
        Me.lblPCName.Text = "PC Name:"
        '
        'grpActivityLog
        '
        Me.grpActivityLog.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.grpActivityLog.BackColor = System.Drawing.Color.Transparent
        Me.grpActivityLog.Controls.Add(Me.lstLogs)
        Me.grpActivityLog.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpActivityLog.ForeColor = System.Drawing.Color.White
        Me.grpActivityLog.Location = New System.Drawing.Point(26, 516)
        Me.grpActivityLog.Name = "grpActivityLog"
        Me.grpActivityLog.Size = New System.Drawing.Size(314, 133)
        Me.grpActivityLog.TabIndex = 3
        Me.grpActivityLog.TabStop = False
        Me.grpActivityLog.Text = "Session Activity Log"
        '
        'lstLogs
        '
        Me.lstLogs.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstLogs.FormattingEnabled = True
        Me.lstLogs.HorizontalScrollbar = True
        Me.lstLogs.ItemHeight = 16
        Me.lstLogs.Location = New System.Drawing.Point(6, 20)
        Me.lstLogs.Name = "lstLogs"
        Me.lstLogs.Size = New System.Drawing.Size(296, 100)
        Me.lstLogs.TabIndex = 0
        '
        'grpRecords
        '
        Me.grpRecords.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpRecords.BackColor = System.Drawing.Color.Transparent
        Me.grpRecords.Controls.Add(Me.dgvComputers)
        Me.grpRecords.Controls.Add(Me.btnRefresh)
        Me.grpRecords.Controls.Add(Me.btnSearch)
        Me.grpRecords.Controls.Add(Me.chkAvailableOnly)
        Me.grpRecords.Controls.Add(Me.txtSearch)
        Me.grpRecords.Controls.Add(Me.lblSearch)
        Me.grpRecords.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpRecords.ForeColor = System.Drawing.Color.White
        Me.grpRecords.Location = New System.Drawing.Point(346, 66)
        Me.grpRecords.Name = "grpRecords"
        Me.grpRecords.Size = New System.Drawing.Size(600, 583)
        Me.grpRecords.TabIndex = 4
        Me.grpRecords.TabStop = False
        Me.grpRecords.Text = "Computer Stations List"
        '
        'dgvComputers
        '
        Me.dgvComputers.AllowUserToAddRows = False
        Me.dgvComputers.AllowUserToDeleteRows = False
        Me.dgvComputers.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvComputers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvComputers.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.dgvComputers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvComputers.GridColor = System.Drawing.Color.DarkGray
        Me.dgvComputers.Location = New System.Drawing.Point(16, 65)
        Me.dgvComputers.MultiSelect = False
        Me.dgvComputers.Name = "dgvComputers"
        Me.dgvComputers.ReadOnly = True
        Me.dgvComputers.RowHeadersVisible = False
        Me.dgvComputers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvComputers.Size = New System.Drawing.Size(572, 505)
        Me.dgvComputers.TabIndex = 5
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnRefresh.Location = New System.Drawing.Point(498, 24)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 28)
        Me.btnRefresh.TabIndex = 4
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'btnSearch
        '
        Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSearch.Location = New System.Drawing.Point(400, 24)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(90, 28)
        Me.btnSearch.TabIndex = 3
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'chkAvailableOnly
        '
        Me.chkAvailableOnly.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkAvailableOnly.AutoSize = True
        Me.chkAvailableOnly.Location = New System.Drawing.Point(272, 29)
        Me.chkAvailableOnly.Name = "chkAvailableOnly"
        Me.chkAvailableOnly.Size = New System.Drawing.Size(96, 20)
        Me.chkAvailableOnly.TabIndex = 2
        Me.chkAvailableOnly.Text = "Available Only"
        Me.chkAvailableOnly.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.Location = New System.Drawing.Point(68, 27)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(195, 21)
        Me.txtSearch.TabIndex = 1
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(16, 30)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(45, 16)
        Me.lblSearch.TabIndex = 0
        Me.lblSearch.Text = "Search:"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImage = Global.ComputerCafeSystem.My.Resources.Resources.Untitled_Design__17_
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(960, 666)
        Me.Controls.Add(Me.grpRecords)
        Me.Controls.Add(Me.grpActivityLog)
        Me.Controls.Add(Me.grpPCDetails)
        Me.Controls.Add(Me.btnManageAccounts)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.lblWelcome)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.MinimumSize = New System.Drawing.Size(976, 705)
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Computer Cafe System - Dashboard"
        Me.grpPCDetails.ResumeLayout(False)
        Me.grpPCDetails.PerformLayout()
        Me.grpPCType.ResumeLayout(False)
        Me.grpPCType.PerformLayout()
        Me.grpActivityLog.ResumeLayout(False)
        Me.grpRecords.ResumeLayout(False)
        Me.grpRecords.PerformLayout()
        CType(Me.dgvComputers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnManageAccounts As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents grpPCDetails As GroupBox
    Friend WithEvents lblPCName As Label
    Friend WithEvents txtPCName As TextBox
    Friend WithEvents grpPCType As GroupBox
    Friend WithEvents rbRegular As RadioButton
    Friend WithEvents rbVIP As RadioButton
    Friend WithEvents lblHourlyRate As Label
    Friend WithEvents txtHourlyRate As TextBox
    Friend WithEvents lblHours As Label
    Friend WithEvents txtHours As TextBox
    Friend WithEvents btnAddTime As Button
    Friend WithEvents chkOpenTime As CheckBox
    Friend WithEvents btnEndTime As Button
    Friend WithEvents lblTotalLabel As Label
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents lblCustomer As Label
    Friend WithEvents txtCustomer As TextBox
    Friend WithEvents chkHasHeadset As CheckBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents grpActivityLog As GroupBox
    Friend WithEvents lstLogs As ListBox
    Friend WithEvents grpRecords As GroupBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents chkAvailableOnly As CheckBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvComputers As DataGridView
End Class
