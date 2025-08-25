Imports MySql.Data.MySqlClient
Public Class frmAbuse
    Private Sub frmAbuse_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub
    Sub clear()
        txtAbuse.ResetText()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtAbuse.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If
            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, title) = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("INSERT INTO tblabuse(abuse) VALUES(@abuse)", cn)
                With cm
                    .Parameters.AddWithValue("@abuse", txtAbuse.Text)
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "SAVED ABUSE : " & txtAbuse.Text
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
                f.setAlert("New Abuse", "Reports has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                With frmAbuseList
                    .LoadRecord()
                End With
                clear()
                Me.Close()
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If txtAbuse.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If
            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, title) = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("UPDATE tblabuse SET abuse=@abuse where id like '" & lblId.Text & "'", cn)
                With cm
                    .Parameters.AddWithValue("@abuse", txtAbuse.Text)
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "UPDATED ABUSE : " & txtAbuse.Text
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
                f.setAlert("Abuse Type Updated", "Reports has been successfully updated", frmMessageBox.alertTypeEnum.Edit)
                With frmAbuseList
                    .LoadRecord()
                End With
                clear()
                Me.Close()
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox(ex.Message)
        End Try
    End Sub
End Class