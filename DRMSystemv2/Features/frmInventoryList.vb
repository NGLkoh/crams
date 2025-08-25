Imports MySql.Data.MySqlClient
Public Class frmInventoryList
    Private Sub frmInventoryList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With frmInventory
            .btnSave.Visible = True
            .btnUpdate.Visible = False
            .cbxInventory.SelectedIndex = -1
            .dtpDate.Value = Date.Now
            .dtpDate.Format = DateTimePickerFormat.Custom
            .dtpDate.CustomFormat = "MM/dd/yyyy"
            .clear()
            .Show()
        End With
    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblinventory WHERE movement_type='IN' ORDER BY items", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i, dr.Item("id").ToString, dr.Item("items").ToString, dr.Item("type").ToString, dr.Item("qty").ToString, dr.Item("movement_type").ToString, dr.Item("date").ToString)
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
        cm = New MySqlCommand("SELECT id, items, type, qty, movement_type, date FROM tblinventory 
                            WHERE movement_type='IN' AND CONCAT(id, items, type, qty, movement_type, date) LIKE '%" & txtSearch.Text & "%' 
                            ORDER BY items", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i, dr.Item("id").ToString, dr.Item("items").ToString, dr.Item("type").ToString, dr.Item("qty").ToString, dr.Item("movement_type").ToString, dr.Item("date").ToString)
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
            With frmInventory
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value
                .txtItem.Text = DataGridView1.CurrentRow.Cells(2).Value.ToString
                .cbxInventory.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString
                .txtQty.Text = DataGridView1.CurrentRow.Cells(4).Value.ToString
                .dtpDate.Text = DataGridView1.CurrentRow.Cells(6).Value.ToString
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With
        ElseIf colName = "colDelete" Then
            If (MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes) Then
                cn.Open()

                Dim activity As String = "DELETED INVENTORY : " & DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString & " , " & DataGridView1.Rows(e.RowIndex).Cells(3).Value.ToString & " , " & DataGridView1.Rows(e.RowIndex).Cells(4).Value.ToString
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

                cm = New MySqlCommand("DELETE FROM tblinventory WHERE id = @id", cn)
                cm.Parameters.AddWithValue("@id", DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString)
                cm.ExecuteNonQuery()
                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Inventory", "Record has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)
                LoadRecord()
            End If

        ElseIf colName = "colStock" Then
            With frmInventoryOutgoing
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value
                .txtItem.Text = DataGridView1.CurrentRow.Cells(2).Value.ToString
                .txtCategory.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString
                .txtQty.Text = DataGridView1.CurrentRow.Cells(4).Value.ToString
                .dtpDate.Text = DataGridView1.CurrentRow.Cells(6).Value.ToString
                .btnSave.Visible = True
                .ShowDialog()
            End With
        End If
    End Sub

    Private Sub btnViewSummary_Click(sender As Object, e As EventArgs) Handles btnViewSummary.Click
        With frmInventoryOutgoingList
            .TopLevel = False
            frmMain.showPanel.Controls.Add(frmInventoryOutgoingList)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnInventoryType_Click(sender As Object, e As EventArgs) Handles btnInventoryType.Click

        With frmInventoryTypeList
            .TopLevel = False
            frmMain.showPanel.Controls.Add(frmInventoryTypeList)
            .BringToFront()
            .Show()
        End With
    End Sub
End Class