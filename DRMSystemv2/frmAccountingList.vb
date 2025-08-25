Imports MySql.Data.MySqlClient
Public Class frmAccountingList
    Private Sub frmAccountingList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
        DataGridView1.DefaultCellStyle.Font = myFont
    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()

        cm = New MySqlCommand("SELECT 
                              s.*, 
                              sf.firstname,
                              sf.middlename,
                              sf.lastname
                           FROM 
                              tblsalary AS s
                           INNER JOIN 
                              tblstaff AS sf 
                              ON s.user_id = sf.id", cn)

        dr = cm.ExecuteReader()

        While dr.Read
            i += 1

            Dim firstName As String = dr("firstname").ToString()
            Dim middleName As String = dr("middlename").ToString()
            Dim lastName As String = dr("lastname").ToString()

            Dim fullName As String
            If String.IsNullOrWhiteSpace(middleName) Then
                fullName = $"{firstName} {lastName}"
            Else
                fullName = $"{firstName} {middleName} {lastName}"
            End If

            DataGridView1.Rows.Add(i,
                               dr("id").ToString(),
                               dr("user_id").ToString(),
                               fullName,
                               firstName,
                               middleName,
                               lastName,
                               dr("from_date").ToString(),
                               dr("to_date").ToString(),
                               dr("earning_basic").ToString(),
                               dr("overtime").ToString(),
                               dr("holiday").ToString(),
                               dr("others").ToString(),
                               dr("sss").ToString(),
                               dr("philhealth").ToString(),
                               dr("pagibig").ToString(),
                               dr("absences").ToString(),
                               dr("otherdeduction").ToString(),
                               dr("total_earnings").ToString(),
                               dr("total_deductions").ToString(),
                               dr("net_earning").ToString()
        )
        End While
        dr.Close()
        cn.Close()
        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 50
        Next

        Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
        imageColumn.Width = 100
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadSearch(Optional searchTerm As String = "")
        Dim i As Integer
        DataGridView1.Rows.Clear()

        cn.Open()

        ' Updated query using CONCAT_WS to avoid issues with blank/null middlename
        Dim query As String = "SELECT 
                               s.*, 
                               CONCAT_WS(' ', sf.firstname, sf.middlename, sf.lastname) AS fullname,
                               sf.firstname,
                               sf.middlename,
                               sf.lastname
                           FROM 
                               tblsalary AS s
                           INNER JOIN 
                               tblstaff AS sf 
                               ON s.user_id = sf.id"

        If Not String.IsNullOrEmpty(searchTerm) Then
            query &= " WHERE 
                      CONCAT_WS(' ', sf.firstname, sf.middlename, sf.lastname) LIKE @searchTerm 
                      OR sf.firstname LIKE @searchTerm 
                      OR sf.lastname LIKE @searchTerm"
        End If

        cm = New MySqlCommand(query, cn)

        If Not String.IsNullOrEmpty(searchTerm) Then
            cm.Parameters.AddWithValue("@searchTerm", "%" & searchTerm & "%")
        End If

        dr = cm.ExecuteReader()

        While dr.Read
            i += 1

            Dim firstName As String = dr("firstname").ToString()
            Dim middleName As String = dr("middlename").ToString()
            Dim lastName As String = dr("lastname").ToString()

            Dim fullName As String
            If String.IsNullOrWhiteSpace(middleName) Then
                fullName = $"{firstName} {lastName}"
            Else
                fullName = $"{firstName} {middleName} {lastName}"
            End If

            DataGridView1.Rows.Add(i,
                               dr("id").ToString(),
                               dr("user_id").ToString(),
                               fullName,
                               firstName,
                               middleName,
                               lastName,
                               dr("from_date").ToString(),
                               dr("to_date").ToString(),
                               dr("earning_basic").ToString(),
                               dr("overtime").ToString(),
                               dr("holiday").ToString(),
                               dr("others").ToString(),
                               dr("sss").ToString(),
                               dr("philhealth").ToString(),
                               dr("pagibig").ToString(),
                               dr("absences").ToString(),
                               dr("otherdeduction").ToString(),
                               dr("total_earnings").ToString(),
                               dr("total_deductions").ToString(),
                               dr("net_earning").ToString()
        )
        End While

        dr.Close()
        cn.Close()

        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 50
        Next

        Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
        imageColumn.Width = 100
    End Sub


    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadSearch(txtSearch.Text)
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name
        If colName = "colEdit" Then
            With frmAccounting
                Dim recordId As Integer = DataGridView1.CurrentRow.Cells(1).Value

                cn.Open()
                cm = New MySqlCommand("SELECT 
                                    id, user_id, from_date, to_date, earning_basic, overtime, holiday, others, 
                                    deductions_tax, sss, philhealth, total_earnings, total_deductions, net_earning,absences,otherdeduction,pagibig
                                    FROM tblsalary WHERE id = @id", cn)
                cm.Parameters.AddWithValue("@id", recordId)

                Dim dr As MySqlDataReader = cm.ExecuteReader()

                If dr.Read() Then
                    .lblId.Text = dr.Item("id").ToString()
                    .lblUser.Text = dr.Item("user_id").ToString()
                    .cbxUser.Text = DataGridView1.CurrentRow.Cells(3).Value
                    .dtpFrom.Value = Convert.ToDateTime(dr.Item("from_date"))
                    .dtpTo.Value = Convert.ToDateTime(dr.Item("to_date"))
                    .txtBasic.Text = dr.Item("earning_basic").ToString()
                    .txtOvertime.Text = dr.Item("overtime").ToString()
                    .txtHoliday.Text = dr.Item("holiday").ToString()
                    .txtOthers.Text = dr.Item("others").ToString()
                    .txtSSS.Text = dr.Item("sss").ToString()
                    .txtPhilHealth.Text = dr.Item("philhealth").ToString()
                    .txtTotalEarnings.Text = dr.Item("total_earnings").ToString()
                    .txtTotalDeduction.Text = dr.Item("total_deductions").ToString()
                    .txtNetEarnings.Text = dr.Item("net_earning").ToString()
                    .txtAbsences.Text = dr.Item("absences").ToString()
                    .txtOthersDeductions.Text = dr.Item("otherdeduction").ToString()
                    .txtPagibig.Text = dr.Item("pagibig").ToString()
                End If
                cn.Close()
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .Show()
            End With

        ElseIf colName = "colPrint" Then
            With frmPrintSalary
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value
                .LoadRecord()
                .Show()
            End With
        ElseIf colName = "colDelete" Then
            If (MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes) Then
                cn.Open()

                Dim activity As String = "DELETED SALARY : " & DataGridView1.Rows(e.RowIndex).Cells(3).Value.ToString
                Dim sdate As String = Now.ToString("yyyy-MM-dd")
                Dim stime As String = Now.ToLongTimeString()

                cm = New MySqlCommand("INSERT INTO tblhistory (user_id, activity, sdate, stime) 
                               VALUES (@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", activity)
                    .Parameters.AddWithValue("@sdate", sdate)
                    .Parameters.AddWithValue("@stime", stime)
                    .ExecuteNonQuery()
                End With

                cm = New MySqlCommand("delete from tblsalary where id like'" & DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString & "'", cn)
                cm.ExecuteNonQuery()
                cn.Close()
                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Salary Payslip", "Reports has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)
                LoadRecord()
            End If
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With frmAccounting
            .btnSave.Visible = True
            .btnUpdate.Visible = False
            .dtpFrom.Value = Date.Now
            .dtpFrom.Format = DateTimePickerFormat.Custom
            .dtpFrom.CustomFormat = "MM/dd/yyyy"


            .dtpTo.Value = Date.Now
            .dtpTo.Format = DateTimePickerFormat.Custom
            .dtpTo.CustomFormat = "MM/dd/yyyy"
            .Show()
        End With
    End Sub
End Class