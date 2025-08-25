Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Public Class frmNewPassword
    Private Sub frmNewPassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        GenerateDefaultPassword()
    End Sub
    Private Sub GenerateDefaultPassword()
        ' Generate a simple default password
        Dim defaultPassword As String = "Pass" & New Random().Next(100, 999).ToString() & "!"
        txtPassword.Text = defaultPassword
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Try
            If String.IsNullOrEmpty(txtPassword.Text) Then
                MsgBox("Please input all required data!", vbCritical)
                Return
            End If
            Dim password As Object = If(String.IsNullOrEmpty(txtPassword.Text), DBNull.Value, txtPassword.Text)

            If MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Record") = vbYes Then
                cn.Open()

                Try
                    cm = New MySqlCommand("UPDATE tblstaff SET password = @password WHERE id = @id", cn)

                    With cm
                        .Parameters.AddWithValue("@password", If(password Is DBNull.Value, DBNull.Value, HashPassword(password.ToString())))
                        .Parameters.AddWithValue("@id", lblId2.Text)
                        .ExecuteNonQuery()
                    End With

                    Dim activity As String = "RESET PASSWORD FOR STAFF ID: " & lblId2.Text
                    Dim sdate As String = Now.ToString("yyyy-MM-dd")
                    Dim stime As String = Now.ToLongTimeString

                    cm = New MySqlCommand("INSERT INTO tblhistory(user_id, activity, sdate, stime) VALUES (@user_id, @activity, @sdate, @stime)", cn)
                    With cm
                        .Parameters.AddWithValue("@user_id", str_id)
                        .Parameters.AddWithValue("@activity", activity)
                        .Parameters.AddWithValue("@sdate", sdate)
                        .Parameters.AddWithValue("@stime", stime)
                        .ExecuteNonQuery()
                    End With

                    cn.Close()

                    Dim f As New frmMessageBox
                    f.setAlert("Password Reset", "Password was successfully reset.", frmMessageBox.alertTypeEnum.Success)


                    Me.Close()

                    With frmStaffList
                        .LoadRecord()
                    End With

                    Me.Close()

                Catch ex As MySqlException
                    MsgBox("MySQL Error: " & ex.Message, vbCritical)
                    cn.Close()
                Catch ex As Exception
                    MsgBox("General Error: " & ex.Message, vbCritical)
                    cn.Close()
                End Try
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = sha256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hashBytes As Byte() = sha256.ComputeHash(bytes)
            Dim sb As New StringBuilder()
            For Each b In hashBytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class