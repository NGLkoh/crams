Imports MySql.Data.MySqlClient

Public Class frmInventoryTypeList
    Private Sub frmInventoryTypeList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
        DataGridView1.DefaultCellStyle.Font = myFont
    End Sub

    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblinventorytype order by inventory", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i, dr.Item("id").ToString, dr.Item("inventory").ToString)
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
        cm = New MySqlCommand("SELECT id,inventory FROM tblinventorytype WHERE CONCAT(id,inventory) LIKE'%" & txtSearch.Text & "%' order by inventory", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i, dr.Item("id").ToString, dr.Item("inventory").ToString)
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
            With frmInventoryType
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value
                .txtInventory.Text = DataGridView1.CurrentRow.Cells(2).Value
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With
        ElseIf colName = "colDelete" Then
            If (MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("delete from tblinventorytype where id like'" & DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString & "'", cn)
                cm.ExecuteNonQuery()
                cn.Close()
                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Inventory Type", "Inventory has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)
                LoadRecord()
            End If
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With frmInventoryType
            .btnSave.Visible = True
            .btnUpdate.Visible = False
            .Show()
        End With
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
