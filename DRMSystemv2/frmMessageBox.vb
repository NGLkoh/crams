Public Class frmMessageBox
    Enum alertTypeEnum
        Success
        Edit
        Delete
    End Enum
    Dim x, y As Integer
    Public Sub setAlert(title As String, msg As String, type As alertTypeEnum)
        Dim fname As String
        For i As Integer = 1 To 10
            fname = "alert" & i.ToString
            Dim f As frmMessageBox = Application.OpenForms.Item(fname)
            If f Is Nothing Then
                Me.Name = fname
                x = Screen.PrimaryScreen.WorkingArea.Width - Me.Width + 15
                y = Screen.PrimaryScreen.WorkingArea.Height - Me.Height * i - 5 * i
                Me.Location = New Point(x, y)
                Exit For
            End If
        Next
        x = Screen.PrimaryScreen.WorkingArea.Width - Me.Width - 5
        Select Case type
            Case alertTypeEnum.Success
                Me.picSave.Visible = True
                Me.BackColor = Color.FromArgb(31, 157, 161)
                Me.Panel1.BackColor = Color.FromArgb(20, 104, 107)
            Case alertTypeEnum.Edit
                Me.picUpdate.Visible = True
                Me.BackColor = Color.FromArgb(62, 164, 255)
                Me.Panel1.BackColor = Color.FromArgb(41, 109, 170)
            Case alertTypeEnum.Delete
                Me.picDelete.Visible = True
                Me.BackColor = Color.FromArgb(255, 129, 66)
                Me.Panel1.BackColor = Color.FromArgb(170, 86, 44)
        End Select
        Me.lblMessage.Text = msg
        Me.lblTitle.Text = title
        Me.Show()
        Me.Timer1.Interval = 1
        Me.Timer1.Start()
    End Sub
    Enum actionEnum
        wait
        start
        close
    End Enum

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Select Case action
            Case action.start
                Me.Timer1.Interval = 1
                Me.Opacity += 0.1
                If x < Me.Location.X Then
                    Me.Left -= 1
                Else
                    action = actionEnum.wait
                End If
            Case actionEnum.wait
                Timer1.Interval = 5000
                action = actionEnum.close
            Case actionEnum.close
                Timer1.Interval = 1
                Me.Opacity -= 0.1
                Me.Left -= 3
                If Me.Opacity = 0 Then
                    Close()
                End If
        End Select
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Timer1.Interval = 1
        action = actionEnum.close
    End Sub


    Private action As actionEnum = actionEnum.start

End Class