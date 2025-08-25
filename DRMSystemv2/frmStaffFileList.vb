Imports MySql.Data.MySqlClient
Public Class frmStaffFileList
    Private Sub frmStaffFileList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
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
                                  sf.file  
                           FROM tblstaff_file AS sf 
                           INNER JOIN tblstaff AS s ON s.id = sf.user_id
                           ORDER BY sf.id", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i, dr.Item("id").ToString(), dr.Item("fullname").ToString(), dr.Item("firstname").ToString(), dr.Item("middlename").ToString(), dr.Item("lastname").ToString(), dr.Item("file").ToString())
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


    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With frmStaffFile
            .btnSave.Visible = True
            .btnUpdate.Visible = False
            .Show()
        End With
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name
        If colName = "colEdit" Then
            With frmStaffFile
                Dim staffId As Integer = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

                cn.Open()
                cm = New MySqlCommand("SELECT id, user_id, file FROM tblstaff_file WHERE id = @id", cn)
                cm.Parameters.AddWithValue("@id", staffId)

                dr = cm.ExecuteReader()
                dr.Read()

                If dr.HasRows Then
                    .lblId.Text = dr.Item("id").ToString()
                    .lblUser.Text = dr.Item("user_id").ToString()
                    .lblFile.Text = dr.Item("file").ToString()
                    .cbxUser.Text = DataGridView1.CurrentRow.Cells(2).Value
                End If

                dr.Close()
                cn.Close()
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With
        ElseIf colName = "colDownload" Then
            Dim fileId As Integer = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

            cn.Open()
            cm = New MySqlCommand("SELECT file FROM tblstaff_file WHERE id = @id", cn)
            cm.Parameters.AddWithValue("@id", fileId)

            dr = cm.ExecuteReader()
            dr.Read()

            If dr.HasRows Then
                Dim fileName As String = dr.Item("file").ToString()
                Dim filePath As String = Application.StartupPath & "\PDF_Files\" & fileName

                If System.IO.File.Exists(filePath) Then
                    Using saveFileDialog As New SaveFileDialog()
                        saveFileDialog.FileName = fileName
                        saveFileDialog.Filter = "All Files|*.*"

                        If saveFileDialog.ShowDialog() = DialogResult.OK Then
                            Dim destinationPath As String = saveFileDialog.FileName
                            System.IO.File.Copy(filePath, destinationPath, True)

                            MsgBox("File has been downloaded successfully to: " & destinationPath, vbInformation, "Download Successful")
                        End If
                    End Using
                Else
                    MsgBox("File not found at: " & filePath, vbExclamation, "Download Failed")
                End If
            Else
                MsgBox("No file record found in the database.", vbExclamation, "Download Failed")
            End If

            dr.Close()
            cn.Close()

        ElseIf colName = "colDelete" Then
            If (MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes) Then
                cn.Open()

                Dim activity As String = "DELETED STAFF FILE : " & DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString + " " + DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString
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

                cm = New MySqlCommand("delete from tblstaff_file where id like'" & DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString & "'", cn)
                cm.ExecuteNonQuery()
                cn.Close()
                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Deleted File Staff", "Reports has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)
                LoadRecord()
            End If
        End If
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim i As Integer
        DataGridView1.Rows.Clear()

        cn.Open()

        cm = New MySqlCommand("SELECT sf.id, CONCAT(s.firstname, ' ', s.lastname) AS fullname,s.firstname,s.middlename,s.lastname, sf.file
                           FROM tblstaff_file AS sf 
                           INNER JOIN tblstaff AS s ON s.id = sf.user_id 
                           WHERE CONCAT(sf.id, ' ', s.firstname, ' ', s.lastname, ' ', sf.file) 
                           LIKE @searchText
                           ORDER BY sf.id", cn)

        cm.Parameters.AddWithValue("@searchText", "%" & txtSearch.Text & "%")

        dr = cm.ExecuteReader()
        While dr.Read
            i += 1

            DataGridView1.Rows.Add(i, dr.Item("id").ToString(), dr.Item("fullname").ToString(), dr.Item("firstname").ToString(), dr.Item("middlename").ToString(), dr.Item("lastname").ToString(), dr.Item("file").ToString())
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
End Class