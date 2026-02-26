Imports System.Data
Imports System.Data.SqlClient

Public Class DatabaseHelper
    Private ReadOnly connectionString As String = "Data Source=localhost\SQLEXPRESS;Initial Catalog=CompanyPOS;Integrated Security=True;"

    ' Public property to expose the connection string (different name to avoid conflict)
    Public ReadOnly Property DatabaseConnectionString As String
        Get
            Return connectionString
        End Get
    End Property

    Public Function GetDataTable(query As String, Optional parameters As List(Of SqlParameter) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                conn.Open()
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Function ExecuteNonQuery(query As String, Optional parameters As List(Of SqlParameter) = Nothing) As Integer
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function
End Class