Imports MySql.Data.MySqlClient
Public Class frmMonetaryDonationList
    Private Sub frmMonetaryDonationList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
        DataGridView1.DefaultCellStyle.Font = myFont
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblmonetary ORDER BY name", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("name").ToString(),
                               dr.Item("amount").ToString(),
                               dr.Item("method").ToString(),
                               dr.Item("date").ToString(),
                               dr.Item("contact").ToString(),
                               dr.Item("email").ToString(),
                               If(IsDBNull(dr.Item("bank_name")), "", dr.Item("bank_name").ToString()),
                               If(IsDBNull(dr.Item("account_number")), "", dr.Item("account_number").ToString()),
                               If(IsDBNull(dr.Item("account_holder")), "", dr.Item("account_holder").ToString()))
        End While
        dr.Close()
        cn.Close()

        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 60
        Next

        Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
        imageColumn.Width = 100
    End Sub


    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblmonetary 
                           WHERE CONCAT(id, name, amount, method, date, contact, email, bank_name, account_number, account_holder) 
                           LIKE @search ORDER BY name", cn)
        cm.Parameters.AddWithValue("@search", "%" & txtSearch.Text & "%")
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("name").ToString(),
                               dr.Item("amount").ToString(),
                               dr.Item("method").ToString(),
                               dr.Item("date").ToString(),
                               dr.Item("contact").ToString(),
                               dr.Item("email").ToString(),
                               If(IsDBNull(dr.Item("bank_name")), "", dr.Item("bank_name").ToString()),
                               If(IsDBNull(dr.Item("account_number")), "", dr.Item("account_number").ToString()),
                               If(IsDBNull(dr.Item("account_holder")), "", dr.Item("account_holder").ToString()))
        End While
        dr.Close()
        cn.Close()

        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 60
        Next

        Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
        imageColumn.Width = 100
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name

        If colName = "colEdit" Then
            With frmMonetaryDonation
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value.ToString()
                .txtFullname.Text = DataGridView1.CurrentRow.Cells(2).Value.ToString()
                .txtAmount.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString()
                .cbxMode.Text = DataGridView1.CurrentRow.Cells(4).Value.ToString()
                .dtpDate.Text = DataGridView1.CurrentRow.Cells(5).Value.ToString()
                .txtContact.Text = DataGridView1.CurrentRow.Cells(6).Value.ToString()
                .txtEmail.Text = DataGridView1.CurrentRow.Cells(7).Value.ToString()

                ' Populate additional bank details if available
                If DataGridView1.CurrentRow.Cells(4).Value.ToString() = "BANK TRANSFER" Then
                    .txtBankName.Text = If(IsDBNull(DataGridView1.CurrentRow.Cells(8).Value), "", DataGridView1.CurrentRow.Cells(8).Value.ToString())
                    .txtAccountNumber.Text = If(IsDBNull(DataGridView1.CurrentRow.Cells(9).Value), "", DataGridView1.CurrentRow.Cells(9).Value.ToString())
                    .txtAccountHolder.Text = If(IsDBNull(DataGridView1.CurrentRow.Cells(10).Value), "", DataGridView1.CurrentRow.Cells(10).Value.ToString())
                Else
                    .txtBankName.Text = ""
                    .txtAccountNumber.Text = ""
                    .txtAccountHolder.Text = ""
                End If

                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With

        ElseIf colName = "colDelete" Then
            If MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes Then
                cn.Open()

                ' Log deletion
                Dim activity As String = "DELETED MONETARY DONATION : " & DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString() _
                                      & " , " & DataGridView1.Rows(e.RowIndex).Cells(4).Value.ToString() _
                                      & " , ₱" & DataGridView1.Rows(e.RowIndex).Cells(3).Value.ToString()
                Dim sdate As String = Now.ToString("yyyy-MM-dd")
                Dim stime As String = Now.ToLongTimeString()

                cm = New MySqlCommand("INSERT INTO tblhistory (user_id, activity, sdate, stime) VALUES (@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", activity)
                    .Parameters.AddWithValue("@sdate", sdate)
                    .Parameters.AddWithValue("@stime", stime)
                    .ExecuteNonQuery()
                End With

                ' Delete record
                cm = New MySqlCommand("DELETE FROM tblmonetary WHERE id = @id", cn)
                cm.Parameters.AddWithValue("@id", DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString())
                cm.ExecuteNonQuery()

                cn.Close()

                Dim f As New frmMessageBox
                f.setAlert("Monetary Donation", "Record has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)

                LoadRecord()
            End If
        End If
    End Sub
    Sub Filter()
        Dim i As Integer
        DataGridView1.Rows.Clear()

        If cbxMonth.SelectedItem IsNot Nothing Then
            Dim selectedMonth As Integer = -1
            Dim monthName As String = cbxMonth.SelectedItem.ToString()

            Select Case monthName
                Case "January" : selectedMonth = 1
                Case "February" : selectedMonth = 2
                Case "March" : selectedMonth = 3
                Case "April" : selectedMonth = 4
                Case "May" : selectedMonth = 5
                Case "June" : selectedMonth = 6
                Case "July" : selectedMonth = 7
                Case "August" : selectedMonth = 8
                Case "September" : selectedMonth = 9
                Case "October" : selectedMonth = 10
                Case "November" : selectedMonth = 11
                Case "December" : selectedMonth = 12
                Case "All" : selectedMonth = 0
            End Select

            cn.Open()

            If selectedMonth > 0 Then
                cm = New MySqlCommand("SELECT * FROM tblmonetary WHERE MONTH(STR_TO_DATE(`date`, '%Y-%m-%d')) = @month ORDER BY name", cn)
                cm.Parameters.AddWithValue("@month", selectedMonth)
            ElseIf selectedMonth = 0 Then
                cm = New MySqlCommand("SELECT * FROM tblmonetary ORDER BY name", cn)
            Else
                cn.Close()
                MsgBox("Invalid month selection.", vbExclamation)
                Return
            End If

            dr = cm.ExecuteReader()
            While dr.Read
                i += 1
                DataGridView1.Rows.Add(i,
                                   dr.Item("id").ToString(),
                                   dr.Item("name").ToString(),
                                   dr.Item("amount").ToString(),
                                   dr.Item("method").ToString(),
                                   dr.Item("date").ToString(),
                                   dr.Item("contact").ToString(),
                                   dr.Item("email").ToString())
            End While
            dr.Close()
            cn.Close()

            For i = 0 To DataGridView1.Rows.Count - 1
                Dim r As DataGridViewRow = DataGridView1.Rows(i)
                r.Height = 60
            Next

            Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
            imageColumn.Width = 100
        End If
    End Sub

    'Sub Filter()
    '    Dim i As Integer
    '    DataGridView1.Rows.Clear()

    '    If cbxMonth.SelectedItem IsNot Nothing Then
    '        Dim selectedMonth As Integer

    '        ' Convert month name to number
    '        Select Case cbxMonth.SelectedItem.ToString()
    '            Case "January" : selectedMonth = 1
    '            Case "February" : selectedMonth = 2
    '            Case "March" : selectedMonth = 3
    '            Case "April" : selectedMonth = 4
    '            Case "May" : selectedMonth = 5
    '            Case "June" : selectedMonth = 6
    '            Case "July" : selectedMonth = 7
    '            Case "August" : selectedMonth = 8
    '            Case "September" : selectedMonth = 9
    '            Case "October" : selectedMonth = 10
    '            Case "November" : selectedMonth = 11
    '            Case "December" : selectedMonth = 12
    '            Case Else : selectedMonth = -1
    '        End Select

    '        If selectedMonth > 0 Then
    '            cn.Open()
    '            cm = New MySqlCommand("SELECT * FROM tblmonetary WHERE MONTH(STR_TO_DATE(`date`, '%Y-%m-%d')) = @month ORDER BY name", cn)
    '            cm.Parameters.AddWithValue("@month", selectedMonth)
    '            dr = cm.ExecuteReader()
    '            While dr.Read
    '                i += 1
    '                DataGridView1.Rows.Add(i,
    '                                   dr.Item("id").ToString(),
    '                                   dr.Item("name").ToString(),
    '                                   dr.Item("amount").ToString(),
    '                                   dr.Item("method").ToString(),
    '                                   dr.Item("date").ToString(),
    '                                   dr.Item("contact").ToString(),
    '                                   dr.Item("email").ToString())
    '            End While
    '            dr.Close()
    '            cn.Close()
    '            For i = 0 To DataGridView1.Rows.Count - 1
    '                Dim r As DataGridViewRow = DataGridView1.Rows(i)
    '                r.Height = 60
    '            Next

    '            Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
    '            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
    '            imageColumn.Width = 100
    '        Else
    '            ' Fallback: load all records
    '            cn.Open()
    '            cm = New MySqlCommand("SELECT * FROM tblmonetary ORDER BY name", cn)
    '            dr = cm.ExecuteReader()
    '            While dr.Read
    '                i += 1
    '                DataGridView1.Rows.Add(i,
    '                                   dr.Item("id").ToString(),
    '                                   dr.Item("name").ToString(),
    '                                   dr.Item("amount").ToString(),
    '                                   dr.Item("method").ToString(),
    '                                   dr.Item("date").ToString(),
    '                                   dr.Item("contact").ToString(),
    '                                   dr.Item("email").ToString())
    '            End While
    '            dr.Close()
    '            cn.Close()
    '            For i = 0 To DataGridView1.Rows.Count - 1
    '                Dim r As DataGridViewRow = DataGridView1.Rows(i)
    '                r.Height = 60
    '            Next

    '            Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
    '            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
    '            imageColumn.Width = 100
    '        End If
    '    End If
    'End Sub

    Private Sub cbxMonth_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxMonth.SelectedIndexChanged
        Filter()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With frmMonetaryDonation
            .btnSave.Visible = True
            .btnUpdate.Visible = False
            .Show()
        End With
    End Sub

    Private Sub btnViewSummary_Click(sender As Object, e As EventArgs) Handles btnViewSummary.Click
        With frmFinancialSummary
            .TopLevel = False
            frmMain.showPanel.Controls.Add(frmFinancialSummary)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnExpenses_Click(sender As Object, e As EventArgs) Handles btnExpenses.Click
        With frmExpenses
            .btnSave.Visible = True
            .btnUpdate.Visible = False
            .Show()
        End With
    End Sub
End Class