Imports MySql.Data.MySqlClient
Public Class frmVisitor
    Private Sub frmVisitor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        dtpTimeOut.Format = DateTimePickerFormat.Time
        dtpTimeOut.ShowUpDown = True

        dtpTimeIn.Format = DateTimePickerFormat.Time
        dtpTimeIn.ShowUpDown = True

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        clear()
        Me.Close()
    End Sub
    Sub clear()
        txtFullname.ResetText()
        txtPurpose.ResetText()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtFullname.Text = String.Empty Or dtpDate.Text = String.Empty Or dtpTimeIn.Text = String.Empty Or txtPurpose.Text = String.Empty Then
                MsgBox("Please input all required data!", vbCritical)
                Return
            End If

            If (MsgBox("Are you sure you want to save this visitor record?", vbYesNo + vbQuestion, "Save Record") = vbYes) Then
                cn.Open()

                cm = New MySqlCommand("INSERT INTO tblvisitors (visitor_name, date, time_in, time_out, purpose) 
                               VALUES (@visitor_name, @date, @time_in, @time_out, @purpose)", cn)
                With cm
                    .Parameters.AddWithValue("@visitor_name", txtFullname.Text)
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@time_in", dtpTimeIn.Value.ToString("HH:mm:ss"))
                    .Parameters.AddWithValue("@time_out", DBNull.Value)
                    .Parameters.AddWithValue("@purpose", txtPurpose.Text)
                    .ExecuteNonQuery()
                End With

                Dim info As String = "CREATED NEW VISITOR RECORD FOR: " & txtFullname.Text
                Dim sdates As String = Now.ToString("yyyy-MM-dd")
                Dim stimes As String = Now.ToLongTimeString
                cm = New MySqlCommand("INSERT INTO tblhistory(user_id, activity, sdate, stime) 
                               VALUES(@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", info)
                    .Parameters.AddWithValue("@sdate", sdates)
                    .Parameters.AddWithValue("@stime", stimes)
                    .ExecuteNonQuery()
                End With

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("New Visitor", "Visitor record has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                clear()

                cn.Close()

                With frmDashboard
                    .LoadRecord()
                End With

                Me.Close()

            End If
        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If txtFullname.Text = String.Empty Or dtpDate.Text = String.Empty Or dtpTimeIn.Text = String.Empty Or txtPurpose.Text = String.Empty Then
                MsgBox("Please input all required data!", vbCritical)
                Return
            End If

            If (MsgBox("Are you sure you want to update this visitor record?", vbYesNo + vbQuestion, "Update Record") = vbYes) Then
                cn.Open()

                cm = New MySqlCommand("UPDATE tblvisitors 
                               SET visitor_name=@visitor_name, date=@date,time_in=@time_in,time_out = @time_out, purpose=@purpose  
                               WHERE id=@id", cn)
                With cm

                    .Parameters.AddWithValue("@visitor_name", txtFullname.Text)
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@time_in", dtpTimeIn.Value.ToString("HH:mm:ss"))
                    .Parameters.AddWithValue("@time_out", dtpTimeOut.Value.ToString("HH:mm:ss"))
                    .Parameters.AddWithValue("@purpose", txtPurpose.Text)
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                Dim info As String = "UPDATED VISITOR RECORD FOR: " & txtFullname.Text
                Dim sdates As String = Now.ToString("yyyy-MM-dd")
                Dim stimes As String = Now.ToLongTimeString
                cm = New MySqlCommand("INSERT INTO tblhistory(user_id, activity, sdate, stime) 
                               VALUES(@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", info)
                    .Parameters.AddWithValue("@sdate", sdates)
                    .Parameters.AddWithValue("@stime", stimes)
                    .ExecuteNonQuery()
                End With

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Visitor Updated", "Visitor record has been successfully updated", frmMessageBox.alertTypeEnum.Success)

                clear()

                cn.Close()

                With frmDashboard
                    .LoadRecord()
                End With

                Me.Close()

            End If
        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try

    End Sub
End Class