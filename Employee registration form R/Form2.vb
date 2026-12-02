Imports System.Data.OleDb
Public Class Form2
    Dim constr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\Roopali\EmployeeDB1.accdb"
    Dim con As New OleDbConnection(constr)
    Dim da As New OleDbDataAdapter()
    Dim dt As New DataTable




    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        con.Open()
        Dim cmd As String = "select * from employee"
        da = New OleDbDataAdapter(cmd, con)
        dt.Clear()
        da.Fill(dt)
        DataGridView1.DataSource = dt
        con.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class