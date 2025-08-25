Imports MySql.Data.MySqlClient
Public Class frmCheckAnswer
    Private Sub frmCheckAnswer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        Dim username As String = frmSelectUser.txtUsername.Text.Trim()
        Dim answer As String = txtAnswer.Text.Trim()

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(answer) Then
            MessageBox.Show("Please enter both username and answer.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            cn.Open()

            Dim query As String = "SELECT id, answer FROM tblstaff WHERE username = @username"

            Using cmd As New MySqlCommand(query, cn)
                cmd.Parameters.AddWithValue("@username", username)

                Using dr As MySqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        Dim correctAnswer As String = dr("answer").ToString()
                        Dim userId As String = dr("id").ToString()

                        If answer.Equals(correctAnswer, StringComparison.OrdinalIgnoreCase) Then
                            With frmConfirmPassword
                                .txtPassword.Enabled = True
                                .txtConfirm.Enabled = True
                                .btnReset.Enabled = True
                                .lblId.Text = userId
                                .Show()
                            End With
                            Me.Hide()
                        Else
                            MessageBox.Show("The answer is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            With frmConfirmPassword
                                .txtPassword.Enabled = False
                                .txtConfirm.Enabled = False
                                .btnReset.Enabled = False
                                .clear()
                            End With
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
    Sub clear()
        txtAnswer.ResetText()
    End Sub
End Class