Imports MySql.Data.MySqlClient
Public Class frmStaffFile
    Private Sub frmStaffFile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadUser()
    End Sub

    Sub LoadUser()
        cbxUser.Items.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT id, firstname, lastname FROM tblstaff ORDER BY firstname, lastname ASC", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            Dim fullName As String = dr.Item("firstname").ToString() & " " & dr.Item("lastname").ToString()
            cbxUser.Items.Add(New UserItem With {.Id = dr.Item("id").ToString(), .FullName = fullName})
        End While
        dr.Close()
        cn.Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        clear()
        Me.Close()
    End Sub

    Private Sub btnAttachFile_Click(sender As Object, e As EventArgs) Handles btnAttachFile.Click
        Try
            OpenFileDialog2.Filter = "PDF | *.pdf"
            If OpenFileDialog2.ShowDialog = DialogResult.OK Then
                lblLocation.Text = OpenFileDialog2.FileName
                lblFile.Text = System.IO.Path.GetFileName(OpenFileDialog2.FileName)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cbxUser_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxUser.SelectedIndexChanged
        Dim selectedUser = CType(cbxUser.SelectedItem, UserItem)
        lblUser.Text = selectedUser.Id
    End Sub

    Public Class UserItem
        Public Property Id As String
        Public Property FullName As String

        Public Overrides Function ToString() As String
            Return FullName
        End Function
    End Class

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If lblUser.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If

            If (MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, title) = vbYes) Then
                ' Generate a unique file name before saving
                Dim destinationFolder As String = Application.StartupPath & "\PDF_Files\"
                Dim originalFileName As String = System.IO.Path.GetFileName(lblLocation.Text)
                Dim destinationPath As String = GetUniqueFileName(destinationFolder, originalFileName)

                ' Copy the file to the new location with the new name
                System.IO.File.Copy(lblLocation.Text, destinationPath, True)

                cn.Open()
                cm = New MySqlCommand("UPDATE tblstaff_file SET user_id = @user_id, file = @file WHERE id = @file_id", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", lblUser.Text)
                    .Parameters.AddWithValue("@file", System.IO.Path.GetFileName(destinationPath)) ' Use the renamed file
                    .Parameters.AddWithValue("@file_id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "UPDATED STAFF FILE : " & cbxUser.Text + " " + lblFile.Text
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

                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("File Updated", "The file has been successfully updated.", frmMessageBox.alertTypeEnum.Success)

                With frmStaffFileList
                    .LoadRecord()
                End With

                clear()
                Me.Close()
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox(ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If lblUser.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If

            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, title) = vbYes) Then
                ' Generate a unique file name before saving
                Dim destinationFolder As String = Application.StartupPath & "\PDF_Files\"
                Dim originalFileName As String = System.IO.Path.GetFileName(lblLocation.Text)
                Dim destinationPath As String = GetUniqueFileName(destinationFolder, originalFileName)

                ' Copy the file to the new location with the new name
                System.IO.File.Copy(lblLocation.Text, destinationPath, True)

                cn.Open()
                cm = New MySqlCommand("INSERT INTO tblstaff_file (user_id, file) VALUES(@user_id, @file)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", lblUser.Text)
                    .Parameters.AddWithValue("@file", System.IO.Path.GetFileName(destinationPath)) ' Use the renamed file
                    .ExecuteNonQuery()
                End With


                Dim activity As String = "SAVED STAFF FILE : " & cbxUser.Text + " " + lblFile.Text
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

                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("New File Uploaded on Staff", "Reports have been successfully saved", frmMessageBox.alertTypeEnum.Success)

                With frmStaffFileList
                    .LoadRecord()
                End With

                clear()
                Me.Close()
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox(ex.Message, vbCritical)
        End Try
    End Sub

    ' Helper function to rename and check if file already exists
    Private Function GetUniqueFileName(destinationFolder As String, fileName As String) As String
        Dim destinationPath As String = destinationFolder & fileName
        If Not System.IO.File.Exists(destinationPath) Then
            Return destinationPath
        End If

        Dim fileNameWithoutExt As String = System.IO.Path.GetFileNameWithoutExtension(fileName)
        Dim extension As String = System.IO.Path.GetExtension(fileName)
        Dim newFileName As String
        Dim counter As Integer = 1

        ' Loop to generate a unique file name
        Do
            newFileName = fileNameWithoutExt & "_" & counter.ToString() & extension
            destinationPath = destinationFolder & newFileName
            counter += 1
        Loop While System.IO.File.Exists(destinationPath)

        Return destinationPath
    End Function

    Sub clear()
        lblUser.ResetText()
        lblId.ResetText()
        cbxUser.ResetText()
        lblFile.ResetText()
    End Sub
End Class
