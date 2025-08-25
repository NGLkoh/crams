Imports MySql.Data.MySqlClient
Public Class frmSelectUser
    Private Sub frmSelectUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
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
                        With frmCheckAnswer
                            .txtQuestion.Text = dr("question").ToString()
                            .lblId.Text = lblId.Text
                            .Show()
                        End With
                        Me.Hide()
                    Else
                        MessageBox.Show("Incorrect Username", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
    Sub clear()
        txtUsername.ResetText()
    End Sub
End Class