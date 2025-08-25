Imports MySql.Data.MySqlClient
Public Class frmHistory
    Private Sub frmHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
        DataGridView1.AllowUserToAddRows = False   ' Prevent adding new rows
        DataGridView1.AllowUserToDeleteRows = False ' Prevent deleting rows
        DataGridView1.DefaultCellStyle.Font = myFont

    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()

        cm = New MySqlCommand("SELECT sf.id, 
                                  CONCAT(s.firstname, ' ', s.lastname) AS fullname, 
                                  s.firstname, 
                                  s.middlename, 
                                  s.lastname, 
                                  sf.activity,
                                  sf.sdate, 
                                  sf.stime
                           FROM tblhistory AS sf 
                           INNER JOIN tblstaff AS s ON s.id = sf.user_id
                           ORDER BY sf.id DESC", cn)

        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("fullname").ToString(),
                               dr.Item("firstname").ToString(),
                               dr.Item("middlename").ToString(),
                               dr.Item("lastname").ToString(),
                               dr.Item("activity").ToString(),
                               dr.Item("sdate").ToString(),
                               dr.Item("stime").ToString())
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


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim i As Integer
        DataGridView1.Rows.Clear()

        cn.Open()

        cm = New MySqlCommand("SELECT sf.id, 
                                  CONCAT(s.firstname, ' ', s.lastname) AS fullname, 
                                  s.firstname, 
                                  s.middlename, 
                                  s.lastname, 
                                  sf.activity,
                                  sf.sdate, 
                                  sf.stime
                           FROM tblhistory AS sf 
                           INNER JOIN tblstaff AS s ON s.id = sf.user_id
                           WHERE CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) LIKE @searchText 
                              OR sf.activity LIKE @searchText
                              OR sf.sdate LIKE @searchText
                              OR sf.stime LIKE @searchText
                           ORDER BY sf.id DESC", cn)

        cm.Parameters.AddWithValue("@searchText", "%" & txtSearch.Text & "%")

        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i,
                                   dr.Item("id").ToString(),
                                   dr.Item("fullname").ToString(),
                                   dr.Item("firstname").ToString(),
                                   dr.Item("middlename").ToString(),
                                   dr.Item("lastname").ToString(),
                                   dr.Item("activity").ToString(),
                                   dr.Item("sdate").ToString(),
                                   dr.Item("stime").ToString())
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

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        LoadRecord()
    End Sub
End Class