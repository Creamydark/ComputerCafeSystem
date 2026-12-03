Imports MySql.Data.MySqlClient

Module DatabaseModule
    Public ReadOnly ConnectionString As String = "server=localhost;port=3306;userid=root;password=;database=computer_cafe_db;"

    Public CurrentUsername As String = String.Empty
    Public CurrentUserRole As String = String.Empty

    Public Sub ClearSession()
        CurrentUsername = String.Empty
        CurrentUserRole = String.Empty
    End Sub

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnectionString)
    End Function

    Public Function ExecuteQuery(sql As String) As DataTable
        Dim dt As New DataTable()

        Using conn As MySqlConnection = GetConnection()
            Using cmd As New MySqlCommand(sql, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    conn.Open()
                    adapter.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function

    Public Function ExecuteNonQuery(sql As String) As Integer
        Using conn As MySqlConnection = GetConnection()
            Using cmd As New MySqlCommand(sql, conn)
                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Sub ApplyRogTheme(container As Control)
        Dim darkSurface As Color = Color.FromArgb(24, 24, 28)
        Dim darkAltRow As Color = Color.FromArgb(34, 34, 40)
        Dim rogRed As Color = Color.FromArgb(175, 25, 35)
        Dim buttonBg As Color = Color.FromArgb(32, 32, 38)
        Dim dangerBg As Color = Color.FromArgb(145, 22, 32)

        For Each ctrl As Control In container.Controls
            If TypeOf ctrl Is GroupBox Then
                ctrl.BackColor = Color.Transparent
                ctrl.ForeColor = Color.White
                ApplyRogTheme(ctrl)
            ElseIf TypeOf ctrl Is Label OrElse TypeOf ctrl Is CheckBox OrElse TypeOf ctrl Is RadioButton Then
                ctrl.BackColor = Color.Transparent
                ctrl.ForeColor = Color.White
            ElseIf TypeOf ctrl Is TextBox Then
                Dim tb As TextBox = DirectCast(ctrl, TextBox)
                tb.BackColor = darkSurface
                tb.ForeColor = Color.White
                tb.BorderStyle = BorderStyle.FixedSingle
            ElseIf TypeOf ctrl Is ComboBox Then
                Dim cb As ComboBox = DirectCast(ctrl, ComboBox)
                cb.BackColor = darkSurface
                cb.ForeColor = Color.White
                cb.FlatStyle = FlatStyle.Flat
            ElseIf TypeOf ctrl Is ListBox Then
                Dim lb As ListBox = DirectCast(ctrl, ListBox)
                lb.BackColor = darkSurface
                lb.ForeColor = Color.White
                lb.BorderStyle = BorderStyle.FixedSingle
            ElseIf TypeOf ctrl Is Button Then
                Dim btn As Button = DirectCast(ctrl, Button)
                btn.FlatStyle = FlatStyle.Flat
                btn.FlatAppearance.BorderColor = rogRed
                btn.FlatAppearance.BorderSize = 1
                btn.ForeColor = Color.White
                btn.UseVisualStyleBackColor = False
                If btn.Name = "btnLogout" OrElse btn.Name = "btnDelete" OrElse btn.Name = "btnExit" Then
                    btn.BackColor = dangerBg
                Else
                    btn.BackColor = buttonBg
                End If
            ElseIf TypeOf ctrl Is DataGridView Then
                Dim dgv As DataGridView = DirectCast(ctrl, DataGridView)
                dgv.BackgroundColor = Color.FromArgb(18, 18, 22)
                dgv.GridColor = Color.FromArgb(65, 24, 30)
                dgv.BorderStyle = BorderStyle.FixedSingle
                dgv.EnableHeadersVisualStyles = False
                dgv.ColumnHeadersDefaultCellStyle.BackColor = rogRed
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                dgv.ColumnHeadersDefaultCellStyle.Font = New Font(dgv.Font, FontStyle.Bold)
                dgv.DefaultCellStyle.BackColor = darkSurface
                dgv.DefaultCellStyle.ForeColor = Color.White
                dgv.DefaultCellStyle.SelectionBackColor = rogRed
                dgv.DefaultCellStyle.SelectionForeColor = Color.White
                dgv.AlternatingRowsDefaultCellStyle.BackColor = darkAltRow
                dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.White
            End If
        Next
    End Sub
End Module
