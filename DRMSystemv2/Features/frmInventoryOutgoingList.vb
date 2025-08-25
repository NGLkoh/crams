Imports MySql.Data.MySqlClient
Public Class frmInventoryOutgoingList
    Private Sub frmInventoryOutgoingList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
        LoadIncoming()
        LoadOutgoing()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Sub LoadIncoming()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT IFNULL(SUM(qty), 0) FROM tblinventory WHERE movement_type = 'IN'", cn)
            lblIncoming.Text = Convert.ToInt32(cm.ExecuteScalar()).ToString()
            cn.Close()
        Catch ex As Exception
            MsgBox("Error loading incoming total: " & ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub

    Sub LoadOutgoing()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT IFNULL(SUM(qty), 0) FROM tblinventory WHERE movement_type = 'OUT'", cn)
            lblOutgoing.Text = Convert.ToInt32(cm.ExecuteScalar()).ToString()
            cn.Close()
        Catch ex As Exception
            MsgBox("Error loading outgoing total: " & ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()

        cm = New MySqlCommand("SELECT id, items, type, qty, movement_type, date FROM tblinventory ORDER BY items", cn)
        dr = cm.ExecuteReader()

        ' Add rows with proper column order
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("items").ToString(),
                               dr.Item("type").ToString(),
                               dr.Item("qty").ToString(),
                               dr.Item("movement_type").ToString(),
                               dr.Item("date").ToString(),
                               "")
        End While
        dr.Close()
        cn.Close()

        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 60
        Next

        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells("qty").Value IsNot Nothing AndAlso Not String.IsNullOrEmpty(row.Cells("qty").Value.ToString()) Then
                Dim qty As Integer
                If Integer.TryParse(row.Cells("qty").Value.ToString(), qty) Then
                    Dim stockStatus As String = ""
                    Dim statusCell As DataGridViewCell = row.Cells("stock")
                    If qty > 20 Then
                        stockStatus = "In Stock"
                        statusCell.Style.BackColor = Color.Green
                    ElseIf qty <= 20 And qty > 0 Then
                        stockStatus = "Low Stock"
                        statusCell.Style.BackColor = Color.Orange
                    ElseIf qty = 0 Then
                        stockStatus = "Out of Stock"
                        statusCell.Style.BackColor = Color.Red
                    End If

                    statusCell.Value = stockStatus
                End If
            End If
        Next
    End Sub





    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()

        cm = New MySqlCommand("SELECT id, items, type, qty, movement_type, date 
                           FROM tblinventory 
                           WHERE CONCAT(id, items, type, qty, movement_type, date) 
                           LIKE '%" & txtSearch.Text & "%' 
                           ORDER BY items", cn)
        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("items").ToString(),
                               dr.Item("type").ToString(),
                               dr.Item("qty").ToString(),
                               dr.Item("movement_type").ToString(),
                               dr.Item("date").ToString(),
                               "")
        End While

        dr.Close()
        cn.Close()

        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 60
        Next

        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells("qty").Value IsNot Nothing AndAlso Not String.IsNullOrEmpty(row.Cells("qty").Value.ToString()) Then
                Dim qty As Integer
                If Integer.TryParse(row.Cells("qty").Value.ToString(), qty) Then
                    Dim stockStatus As String = ""
                    Dim statusCell As DataGridViewCell = row.Cells("stock")

                    If qty > 20 Then
                        stockStatus = "In Stock"
                        statusCell.Style.BackColor = Color.Green
                    ElseIf qty <= 20 And qty > 0 Then
                        stockStatus = "Low Stock"
                        statusCell.Style.BackColor = Color.Orange
                    ElseIf qty = 0 Then
                        stockStatus = "Out of Stock"
                        statusCell.Style.BackColor = Color.Red
                    End If

                    statusCell.Value = stockStatus
                End If
            End If
        Next
    End Sub

    Private Sub cbxMonth_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxMonth.SelectedIndexChanged
        Filter()
    End Sub
    Sub Filter()
        Dim i As Integer
        DataGridView1.Rows.Clear()

        If cbxMonth.SelectedItem IsNot Nothing Then
            Dim selectedMonth As Integer

            Select Case cbxMonth.SelectedItem.ToString()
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
                Case Else : selectedMonth = -1
            End Select

            If selectedMonth > 0 Then
                cn.Open()
                cm = New MySqlCommand("SELECT * FROM tblinventory 
                                   WHERE MONTH(STR_TO_DATE(`date`, '%Y-%m-%d')) = @month 
                                   ORDER BY items", cn)
                cm.Parameters.AddWithValue("@month", selectedMonth)
                dr = cm.ExecuteReader()

                While dr.Read
                    i += 1
                    DataGridView1.Rows.Add(i,
                                           dr("id").ToString(),
                                           dr("items").ToString(),
                                           dr("type").ToString(),
                                           dr("qty").ToString(),
                                           dr("movement_type").ToString(),
                                           dr("date").ToString(),
                                           "")
                End While
                dr.Close()
                cn.Close()
            Else
                cn.Open()
                cm = New MySqlCommand("SELECT * FROM tblinventory ORDER BY items", cn)
                dr = cm.ExecuteReader()

                While dr.Read
                    i += 1
                    DataGridView1.Rows.Add(i,
                                           dr("id").ToString(),
                                           dr("items").ToString(),
                                           dr("type").ToString(),
                                           dr("qty").ToString(),
                                           dr("movement_type").ToString(),
                                           dr("date").ToString(),
                                           "")
                End While
                dr.Close()
                cn.Close()
            End If

            For i = 0 To DataGridView1.Rows.Count - 1
                Dim r As DataGridViewRow = DataGridView1.Rows(i)
                r.Height = 60
            Next

            For Each row As DataGridViewRow In DataGridView1.Rows
                If row.Cells("qty").Value IsNot Nothing AndAlso Not String.IsNullOrEmpty(row.Cells("qty").Value.ToString()) Then
                    Dim qty As Integer
                    If Integer.TryParse(row.Cells("qty").Value.ToString(), qty) Then
                        Dim stockStatus As String = ""
                        Dim statusCell As DataGridViewCell = row.Cells("stock")

                        If qty > 20 Then
                            stockStatus = "In Stock"
                            statusCell.Style.BackColor = Color.Green
                        ElseIf qty <= 20 And qty > 0 Then
                            stockStatus = "Low Stock"
                            statusCell.Style.BackColor = Color.Orange
                        ElseIf qty = 0 Then
                            stockStatus = "Out of Stock"
                            statusCell.Style.BackColor = Color.Red
                        End If

                        statusCell.Value = stockStatus
                    End If
                End If
            Next

            If DataGridView1.Columns.Contains("colEdit") Then
                Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
                imageColumn.Width = 100
            End If
        End If
    End Sub


End Class