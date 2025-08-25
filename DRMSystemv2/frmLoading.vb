Public Class frmLoading
    Private Sub frmLoading_Load(sender As Object, e As EventArgs) Handles Me.Load
        ProgressBar1.Value = 0
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ProgressBar1.Increment(20)
        Label2.Text = ProgressBar1.Value & "%"
        If ProgressBar1.Value = 100 Then
            Form1.Show()
            Me.Hide()
            Timer1.Stop()
        End If
    End Sub
End Class