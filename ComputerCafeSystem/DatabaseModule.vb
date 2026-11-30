Imports MySql.Data.MySqlClient

Module DatabaseModule
    ' Default XAMPP MySQL connection string (change password if your XAMPP root user has one)
    Public ReadOnly ConnectionString As String = "server=localhost;port=3306;userid=root;password=;database=computer_cafe_db;"

    ' Active logged-in user session state
    Public CurrentUsername As String = String.Empty
    Public CurrentUserRole As String = String.Empty

    Public Sub ClearSession()
        CurrentUsername = String.Empty
        CurrentUserRole = String.Empty
    End Sub

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnectionString)
    End Function

    ''' <summary>
    ''' Executes a SELECT query and returns the results as a DataTable.
    ''' </summary>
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

    ''' <summary>
    ''' Executes an INSERT, UPDATE, or DELETE statement and returns affected row count.
    ''' </summary>
    Public Function ExecuteNonQuery(sql As String) As Integer
        Using conn As MySqlConnection = GetConnection()
            Using cmd As New MySqlCommand(sql, conn)
                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function
End Module
