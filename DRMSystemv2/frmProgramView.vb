Imports MySql.Data.MySqlClient
Public Class frmProgramView
    Private Sub frmProgramView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblparticipants_file WHERE user_id = @user_id ORDER BY id", cn)
        cm.Parameters.AddWithValue("@user_id", lblId.Text)
        dr = cm.ExecuteReader()
        While dr.Read
            i += 1
            DataGridView1.Rows.Add(i, dr.Item("id").ToString, dr.Item("user_id").ToString, dr.Item("file").ToString)
        End While
        dr.Close()
        cn.Close()
    End Sub
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name
        If colName = "colDownload" Then
            Dim fileId As Integer = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

            cn.Open()
            cm = New MySqlCommand("SELECT file FROM tblparticipants_file WHERE id = @id", cn)
            cm.Parameters.AddWithValue("@id", fileId)

            dr = cm.ExecuteReader()
            dr.Read()

            If dr.HasRows Then
                Dim fileName As String = dr.Item("file").ToString()
                Dim filePath As String = Application.StartupPath & "\Participants\" & fileName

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
        End If
    End Sub
End Class