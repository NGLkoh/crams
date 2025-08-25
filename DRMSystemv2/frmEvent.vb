Imports MySql.Data.MySqlClient
Public Class frmEvent
    Private Sub frmEvent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Sub clear()
        txtEvent.ResetText()
        txtDetails.ResetText()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim arrImage() As Byte = Nothing
        If PictureBox1.Image IsNot Nothing Then
            Dim mstream As New System.IO.MemoryStream
            PictureBox1.Image.Save(mstream, System.Drawing.Imaging.ImageFormat.Jpeg)
            arrImage = mstream.GetBuffer
            mstream.Close()
        End If

        Try
            If txtEvent.Text = String.Empty Or dtpDate.Text = String.Empty Then
                MsgBox("Please input all required data!", vbCritical)
                Return
            End If

            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, "Save Record") = vbYes) Then
                cn.Open()

                cm = New MySqlCommand("INSERT INTO tblevent (event, sdate, details,image) 
                               VALUES (@event, @sdate, @details, @image)", cn)
                With cm
                    .Parameters.AddWithValue("@event", txtEvent.Text)
                    .Parameters.AddWithValue("@sdate", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@details", txtDetails.Text)
                    .Parameters.AddWithValue("@image", If(arrImage Is Nothing, DBNull.Value, arrImage))
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "CREATED NEW EVENT: " & txtEvent.Text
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


                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("New Event", "Visitor record has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                clear()

                cn.Close()

                frmCalendar.InitializeCalendar(frmCalendar.currentMonth)

                With frmDashboard
                    .LoadEvent()
                End With

                Me.Close()
            End If
        Catch ex As MySqlException
            MsgBox("MySQL Error: " & ex.Message, vbCritical)
            cn.Close()
        End Try

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Dim arrImage() As Byte = Nothing
        If PictureBox1.Image IsNot Nothing Then
            Dim mstream As New System.IO.MemoryStream
            PictureBox1.Image.Save(mstream, System.Drawing.Imaging.ImageFormat.Jpeg)
            arrImage = mstream.GetBuffer
            mstream.Close()
        End If
        Try
            If txtEvent.Text = String.Empty Or dtpDate.Text = String.Empty Then
                MsgBox("Please input all required data!", vbCritical)
                Return
            End If

            If (MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Record") = vbYes) Then
                cn.Open()

                cm = New MySqlCommand("UPDATE tblevent 
                               SET event = @event, sdate = @sdate, details=@details, image = @image
                               WHERE id = @id", cn)
                With cm
                    .Parameters.AddWithValue("@event", txtEvent.Text)
                    .Parameters.AddWithValue("@sdate", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@details", txtDetails.Text)
                    .Parameters.AddWithValue("@image", If(arrImage IsNot Nothing, arrImage, DBNull.Value))
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "UPDATED EVENT: " & txtEvent.Text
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

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Event Updated", "Visitor record has been successfully updated", frmMessageBox.alertTypeEnum.Success)

                clear()

                cn.Close()


                With frmDashboard
                    .LoadEvent()
                End With

                Me.Close()
            End If
        Catch ex As MySqlException
            MsgBox("MySQL Error: " & ex.Message, vbCritical)
            cn.Close()
        End Try

    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        OpenFileDialog1.ShowDialog()
    End Sub

    Private Sub OpenFileDialog1_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk
        PictureBox1.ImageLocation = OpenFileDialog1.FileName
        lblImage.Visible = False
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        PictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName)
    End Sub
End Class