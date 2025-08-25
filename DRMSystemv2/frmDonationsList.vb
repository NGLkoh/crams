Imports MySql.Data.MySqlClient
Public Class frmDonationsList
    Private Sub frmDonationsList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
        DataGridView1.DefaultCellStyle.Font = myFont

    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tbldonation WHERE movement_type='IN' ORDER BY name", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i, dr.Item("id").ToString, dr.Item("name").ToString, dr.Item("type").ToString, dr.Item("date").ToString, dr.Item("qty").ToString, dr.Item("items").ToString, dr.Item("contact").ToString, dr.Item("email").ToString)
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
        cm = New MySqlCommand("SELECT id, name, type, date, qty, items, contact, email FROM tbldonation 
                            WHERE movement_type='IN' AND CONCAT(id, name, type, date, qty, items, contact, email) LIKE '%" & txtSearch.Text & "%' 
                            ORDER BY name", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i, dr.Item("id").ToString, dr.Item("name").ToString, dr.Item("type").ToString, dr.Item("date").ToString, dr.Item("qty").ToString, dr.Item("items").ToString, dr.Item("contact").ToString, dr.Item("email").ToString)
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

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With frmDonations
            .btnSave.Visible = True
            .btnUpdate.Visible = False
            .cbxDonation.SelectedIndex = -1
            .dtpDate.Value = Date.Now
            .dtpDate.Format = DateTimePickerFormat.Custom
            .dtpDate.CustomFormat = "MM/dd/yyyy"
            .clear()
            .Show()
        End With
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name
        If colName = "colEdit" Then
            With frmDonations
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value
                .txtFullname.Text = DataGridView1.CurrentRow.Cells(2).Value
                .cbxDonation.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString
                .dtpDate.Text = DataGridView1.CurrentRow.Cells(4).Value
                .txtQty.Text = DataGridView1.CurrentRow.Cells(5).Value
                .txtItem.Text = DataGridView1.CurrentRow.Cells(6).Value
                .txtContact.Text = DataGridView1.CurrentRow.Cells(7).Value
                .txtEmail.Text = DataGridView1.CurrentRow.Cells(8).Value
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With
        ElseIf colName = "colDelete" Then
            If (MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes) Then
                cn.Open()

                Dim activity As String = "DELETED DONATION : " & DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString & " , " & DataGridView1.Rows(e.RowIndex).Cells(3).Value.ToString & " , " & DataGridView1.Rows(e.RowIndex).Cells(5).Value.ToString & " , " & DataGridView1.Rows(e.RowIndex).Cells(6).Value.ToString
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

                cm = New MySqlCommand("DELETE FROM tbldonation WHERE id = @id", cn)
                cm.Parameters.AddWithValue("@id", DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString)
                cm.ExecuteNonQuery()
                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Donation", "Record has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)
                LoadRecord()
            End If

        ElseIf colName = "colStock" Then
            With frmStocks
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value

                .txtDonationType.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString
                .txtQty.Text = DataGridView1.CurrentRow.Cells(5).Value
                .txtItem.Text = DataGridView1.CurrentRow.Cells(6).Value


                .btnUpdate.Visible = False
                .btnSave.Visible = True
                .ShowDialog()
            End With
        End If
    End Sub

    Private Sub btnDonationType_Click(sender As Object, e As EventArgs) Handles btnDonationType.Click
        With frmDonationTypeList
            .TopLevel = False
            frmMain.showPanel.Controls.Add(frmDonationTypeList)
            .BringToFront()
            .Show()
        End With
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
                cm = New MySqlCommand("SELECT * FROM tbldonation 
                                   WHERE movement_type = 'IN' 
                                   AND MONTH(STR_TO_DATE(`date`, '%Y-%m-%d')) = @month 
                                   ORDER BY name", cn)
                cm.Parameters.AddWithValue("@month", selectedMonth)
            ElseIf selectedMonth = 0 Then
                cm = New MySqlCommand("SELECT * FROM tbldonation 
                                   WHERE movement_type = 'IN' 
                                   ORDER BY name", cn)
            Else
                cn.Close()
                MsgBox("Invalid month selection.", vbExclamation)
                Return
            End If

            dr = cm.ExecuteReader()
            While dr.Read
                i += 1
                DataGridView1.Rows.Add(i,
                                   dr("id").ToString(),
                                   dr("name").ToString(),
                                   dr("type").ToString(),
                                   dr("date").ToString(),
                                   dr("items").ToString(),
                                   dr("qty").ToString(),
                                   dr("contact").ToString(),
                                   dr("email").ToString())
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



    Private Sub cbxMonth_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxMonth.SelectedIndexChanged
        Filter()
    End Sub

    Private Sub btnViewSummary_Click(sender As Object, e As EventArgs) Handles btnViewSummary.Click
        With frmStockList
            .TopLevel = False
            frmMain.showPanel.Controls.Add(frmStockList)
            .BringToFront()
            .Show()
        End With
    End Sub
End Class