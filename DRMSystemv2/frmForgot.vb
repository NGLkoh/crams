Imports MySql.Data.MySqlClient
Public Class frmForgot
    Private Sub frmForgot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Form1.Show()
        Me.Close()
    End Sub
    Sub clear()
        txtUsername.ResetText()
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Dim username As String = txtUsername.Text.Trim()

        If String.IsNullOrEmpty(username) Then
            clear()
            Return
        End If

        Try
            cn.Open()

            Dim query As String = "SELECT id, username, password, role, question, answer, status FROM tblstaff WHERE username= @username"

            Using cmd As New MySqlCommand(query, cn)
                cmd.Parameters.AddWithValue("@username", username)

                Using dr As MySqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        lblId.Text = dr("id").ToString()
                        txtUsername.Text = dr("username").ToString()
                        txtQuestion.Text = dr("question").ToString()
                    Else
                        clear()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If cn.State = ConnectionState.Open Then cn.Close()
        End Try
    End Sub

    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim answer As String = txtAnswer.Text.Trim()

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(answer) Then
            MessageBox.Show("Please enter both username and answer.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            cn.Open()

            Dim query As String = "SELECT answer FROM tblstaff WHERE username = @username"

            Using cmd As New MySqlCommand(query, cn)
                cmd.Parameters.AddWithValue("@username", username)

                Using dr As MySqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        Dim correctAnswer As String = dr("answer").ToString()

                        If answer.Equals(correctAnswer, StringComparison.OrdinalIgnoreCase) Then
                            txtPassword.Enabled = True
                            txtConfirm.Enabled = True
                            btnReset.Enabled = True
                        Else
                            MessageBox.Show("The answer is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            txtPassword.Enabled = False
                            txtConfirm.Enabled = False
                            btnReset.Enabled = False
                        End If
                    Else
                        MessageBox.Show("Username not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If cn.State = ConnectionState.Open Then cn.Close()
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Dim newPassword As String = txtPassword.Text.Trim()
        Dim confirmPassword As String = txtConfirm.Text.Trim()
        Dim userId As String = lblId.Text.Trim()

        ' Check if passwords match
        If String.IsNullOrEmpty(newPassword) OrElse String.IsNullOrEmpty(confirmPassword) Then
            MessageBox.Show("Please enter and confirm the new password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If newPassword <> confirmPassword Then
            MessageBox.Show("Passwords do not match. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Check if userId is valid
        If String.IsNullOrEmpty(userId) Then
            MessageBox.Show("No user ID found. Please re-enter your username and try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Check if username is valid
        If String.IsNullOrEmpty(txtUsername.Text) Then
            MessageBox.Show("No username found. Please re-enter your username and try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            cn.Open()
            Dim query As String = "UPDATE tblstaff SET password = @newPassword WHERE id = @id"

            Using cm As New MySqlCommand(query, cn)
                cm.Parameters.AddWithValue("@newPassword", newPassword)
                cm.Parameters.AddWithValue("@id", userId)

                Dim rowsAffected As Integer = cm.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Password has been successfully reset.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    clear()
                    Form1.Show()
                    Me.Close()
                Else
                    MessageBox.Show("Failed to reset password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            If cn.State = ConnectionState.Open Then
                cn.Close()
            End If
        End Try
    End Sub
End Class