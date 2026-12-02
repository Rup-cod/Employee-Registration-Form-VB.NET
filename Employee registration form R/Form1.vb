Imports System.Data.OleDb
Public Class Form1

    Dim constr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\Roopali\EmployeeDB1.accdb"
    Dim con As New OleDbConnection(constr)
    Dim da As New OleDbDataAdapter
    Dim dt As New DataTable

    

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cmbdesignation.Items.Clear()
        


        cmpdepartment.Items.Clear()

        cmpdepartment.Items.Add("IT")
        cmpdepartment.Items.Add("HR")
        cmpdepartment.Items.Add("Accounts")
        cmpdepartment.Items.Add("Marketing")

        ComboBox1.Items.Add("IT")
        ComboBox1.Items.Add("HR")
        ComboBox1.Items.Add("Accounts")
        ComboBox1.Items.Add("Marketing")
        cmbdesignation.SelectedIndex = -1
        cmpdepartment.SelectedIndex = -1
        con.Open()
        Dim query As String = "Select max (EmployeeID) from employee"
        Dim cmd As New OleDbCommand(query, con)
        Dim result As Integer = cmd.ExecuteScalar()
        If result.ToString() = "" Then
            txtemployeeid.Text = "101"
        Else
            txtemployeeid.Text = result + 1

        End If
        con.Close()
    End Sub

    Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

        '========================================
        ' 1. EMPLOYEE ID CHECK
        '========================================
        If txtemployeeid.Text.Trim() = "" Then

            MessageBox.Show("Please enter Employee ID.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            txtemployeeid.Focus()
            Exit Sub

        End If


        '========================================
        ' 2. EMPLOYEE NAME CHECK
        '========================================
        If txtname.Text.Trim() = "" Then

            MessageBox.Show("Please enter Employee Name.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            txtname.Focus()
            Exit Sub

        End If


        '========================================
        ' 3. EMPLOYEE NUMBER CHECK
        '========================================
        If txtmobile.Text.Trim() = "" Then

            MessageBox.Show("Please enter Employee Number.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            txtmobile.Focus()
            Exit Sub

        End If


        '========================================
        ' 4. EMPLOYEE NUMBER NUMERIC CHECK
        '========================================
        If Not IsNumeric(txtmobile.Text.Trim()) Then

            MessageBox.Show("Employee Number must contain numbers only.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            txtmobile.Focus()
            Exit Sub

        End If


        '========================================
        ' 5. DESIGNATION CHECK
        '========================================
        If cmbdesignation.SelectedIndex = -1 Then

            MessageBox.Show("Please select Employee Designation.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            cmbdesignation.Focus()
            Exit Sub

        End If


        '========================================
        ' 6. DEPARTMENT CHECK
        '========================================
        If cmpdepartment.SelectedIndex = -1 Then

            MessageBox.Show("Please select Employee Department.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            cmpdepartment.Focus()
            Exit Sub

        End If


        '========================================
        ' 7. GENDER CHECK
        '========================================
        If rdomale.Checked = False And rdofemale.Checked = False Then

            MessageBox.Show("Please select Gender.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            Exit Sub

        End If


        '========================================
        ' 8. GET GENDER
        '========================================
        Dim gender As String = ""

        If rdomale.Checked = True Then

            gender = "Male"

        ElseIf rdofemale.Checked = True Then

            gender = "Female"

        End If


        '========================================
        ' 9. INSERT DATA INTO MS ACCESS
        '========================================

        Try

        Catch ex As Exception

        End Try

        Dim query As String

        query = "INSERT INTO employee " &
                "(EmployeeID, EmployeeName, EmployeeNumber, EmployeeDOB, Designation, Department, Gender) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?)"


        Dim cmd As New OleDbCommand(query, con)


        'Values same order as INSERT fields
        cmd.Parameters.AddWithValue("@EmployeeID", txtemployeeid.Text.Trim())

        cmd.Parameters.AddWithValue("@EmployeeName", txtname.Text.Trim())

        cmd.Parameters.AddWithValue("@EmployeeNumber", txtmobile.Text.Trim())

        cmd.Parameters.AddWithValue("@EmployeeDOB", dtpDOB.Value.Date)

        cmd.Parameters.AddWithValue("@Department", cmpdepartment.Text)
        cmd.Parameters.AddWithValue("@Designation", cmbdesignation.Text)



        cmd.Parameters.AddWithValue("@Gender", gender)


        'Open Connection
        con.Open()


        'Execute INSERT command
        cmd.ExecuteNonQuery()


        'Close Connection
        con.Close()


        '========================================
        ' SUCCESS MESSAGE
        '========================================

        MessageBox.Show("Employee record saved successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)


        '========================================
        ' CLEAR FORM AFTER SUBMIT
        '========================================

        txtemployeeid.Clear()
        txtname.Clear()
        txtmobile.Clear()

        dtpDOB.Value = Date.Today

        cmbdesignation.SelectedIndex = -1
        cmpdepartment.SelectedIndex = -1

        rdomale.Checked = False
        rdofemale.Checked = False

        txtemployeeid.Focus()
    End Sub
    Private Sub btnclose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub


    Private Sub show_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles show.Click
        con.Open()
        Dim cmd As String = "select * from employee"
        Dim da = New OleDbDataAdapter(cmd, con)
        dt.Clear()
        da.Fill(dt)
        DataGridView1.DataSource = dt
        con.Close()
    End Sub

    Private Sub cmpdepartment_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmpdepartment.SelectedIndexChanged
        cmbdesignation.Items.Clear()
        cmpdepartment.Items.Clear()

        If cmpdepartment.Text = "HR" Then
            cmbdesignation.Items.Add("HR Manager")
            cmbdesignation.Items.Add("HR Executive")
            cmbdesignation.Items.Add("Recruiter")

        ElseIf cmpdepartment.Text = "IT" Then
            cmbdesignation.Items.Add("Designer Developer")
            cmbdesignation.Items.Add("Analyst")
            cmbdesignation.Items.Add("Tester")

        ElseIf cmpdepartment.Text = "Accounts" Then
            cmbdesignation.Items.Add("Finance Manager")
            cmbdesignation.Items.Add(" SR.Accountant")
            cmbdesignation.Items.Add("Financial Analyst")

        ElseIf cmpdepartment.Text = "Marketing" Then
            cmbdesignation.Items.Add("sales Manager")
            cmbdesignation.Items.Add("junior Manager ")
            cmbdesignation.Items.Add("senior manager")
        End If
    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
        If row.IsNewRow Then Exit Sub
        txtemployeeid.Text = row.Cells("EmployeeId").Value & ""
        txtname.Text = row.Cells("Employeename").Value & ""
        txtmobile.Text = row.Cells("EmployeeNumber").Value & ""
        cmpdepartment.Text = row.Cells("Department").Value & ""
        cmbdesignation.Text = row.Cells("Designation").Value & ""

        If Not IsDBNull(row.Cells("EmployeeDOB").Value) AndAlso (row.Cells("EmployeeDOB").Value) IsNot Nothing Then
            dtpDOB.Value = CDate(row.Cells("EmployeeDOB").Value).ToString()
        End If

        Dim gender As String = row.Cells("Gender").Value
        rdofemale.Checked = (gender = "Female")
        rdomale.Checked = (gender = "Male")
   










    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub btn_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_update.Click


        Dim ename As String = txtname.Text
        Dim emobile As String = txtmobile.Text
        Dim edob As Date = dtpDOB.Value
        Dim edep As String = cmpdepartment.Text
        Dim edes As String = cmbdesignation.Text
        Dim egen As String = If(rdofemale.Checked, "Female", "Male")
        Dim eid As String = txtemployeeid.Text


        con.Open()


        Dim query As String = "Update employee set EmployeeName =@ename ,EmployeeNumber=@emobile,EmployeeDOB=@edob,Department=@edep,Designation=@edes,Gender=@egen where EmployeeID=@eid"
        Dim cmd As New OleDbCommand(query, con)

        cmd.Parameters.AddWithValue("@ename", ename)
        cmd.Parameters.AddWithValue("@emobile", emobile)
        cmd.Parameters.AddWithValue("@edob", edob)
        cmd.Parameters.AddWithValue("@edep", edep)
        cmd.Parameters.AddWithValue("@edes", edes)
        cmd.Parameters.AddWithValue("@egen", egen)

        cmd.Parameters.AddWithValue("@eid", eid)
        Dim result As Integer = cmd.ExecuteNonQuery()
        If result > 0 Then

            MessageBox.Show("Data update")
        Else



            MessageBox.Show("Data not update")
        End If

        con.Close()
        txtemployeeid.Clear()
        txtmobile.Clear()
        txtname.Clear()



        cmpdepartment.Items.Clear()
        cmpdepartment.Text = ""
        cmbdesignation.Text = ""

        cmbdesignation.Items.Clear()
        rdomale.Checked = False
        rdofemale.Checked = False
    End Sub

    Private Sub btn_del_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_del.Click
        DataGridView1.EndEdit()
       
    
        con.Open()


        Dim query As String = "delete from  employee  where EmployeeID=eid"
        Dim cmd As New OleDbCommand(query, con)

       

        cmd.Parameters.AddWithValue("eid", txtemployeeid.Text)
        Dim result As Integer = cmd.ExecuteNonQuery()
        If result > 0 Then
            MessageBox.Show("delete")
        Else
            MessageBox.Show("not delete")
        End If
        con.Close()
        txtemployeeid.Clear()
        txtmobile.Clear()
        txtname.Clear()



        cmpdepartment.Items.Clear()
        cmpdepartment.Text = ""
        cmbdesignation.Text = ""

        cmbdesignation.Items.Clear()
        rdomale.Checked = False
        rdofemale.Checked = False
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim dep As String = ComboBox1.Text



        con.Open()
        Dim query As String = "select * from employee where Department = ?"
        Dim cmd As New OleDbCommand(query, con)
        cmd.Parameters.AddWithValue("?", dep)
        Dim da As New OleDbDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt
        con.Close()
    End Sub
End Class
