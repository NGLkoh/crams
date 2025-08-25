Imports MySql.Data.MySqlClient
Public Class frmMain
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        With frmDashboard
            .TopLevel = False
            showPanel.Controls.Add(frmDashboard)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MsgBox("Are you sure you want to log out?", vbYesNo + vbQuestion, "Logout Confirmation") = vbYes Then
            Dim activity As String = "LOGGED OUT"
            Dim sdate As String = Now.ToString("yyyy-MM-dd")
            Dim stime As String = Now.ToLongTimeString()

            Try
                ' Ensure the connection is open
                If cn.State = ConnectionState.Closed Then
                    cn.Open() ' Open the connection if it's not already open
                End If

                ' Log the logout activity
                cm = New MySqlCommand("INSERT INTO tblhistory (user_id, activity, sdate, stime) 
                                   VALUES (@user_id, @activity, @sdate, @stime)", cn)

                With cm
                    .Parameters.AddWithValue("@user_id", str_id)  ' Assuming str_id holds the current user's ID
                    .Parameters.AddWithValue("@activity", activity)
                    .Parameters.AddWithValue("@sdate", sdate)
                    .Parameters.AddWithValue("@stime", stime)
                    .ExecuteNonQuery()  ' Execute the query
                End With

                ' Clear session variables
                str_user = String.Empty
                str_pass = String.Empty
                str_fname = String.Empty
                str_mname = String.Empty
                str_lname = String.Empty
                str_role = String.Empty
                str_active = String.Empty

                ' Show login form again and close the current form
                Form1.Show()
                Me.Close()

            Catch ex As Exception
                MessageBox.Show("Error logging the activity: " & ex.Message)
            Finally
                ' Always close the connection when done
                If cn.State = ConnectionState.Open Then
                    cn.Close()
                End If
            End Try
        End If
    End Sub


    Private Sub btnParticipants_Click(sender As Object, e As EventArgs) Handles btnParticipants.Click
        With frmProgramList
            .TopLevel = False
            showPanel.Controls.Add(frmProgramList)
            .BringToFront()
            .Show()
        End With
    End Sub


    Private Sub btnDonation_Click(sender As Object, e As EventArgs) Handles btnDonation.Click
        With frmDonationsList
            .TopLevel = False
            showPanel.Controls.Add(frmDonationsList)
            .BringToFront()
            .Show()
        End With
    End Sub



    Private Sub btnPartificpantsFiles_Click(sender As Object, e As EventArgs) Handles btnPartificpantsFiles.Click
        With frmProgramFileList
            .TopLevel = False
            showPanel.Controls.Add(frmProgramFileList)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnCalendar_Click(sender As Object, e As EventArgs) Handles btnCalendar.Click
        With frmCalendar
            .TopLevel = False
            showPanel.Controls.Add(frmCalendar)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles Me.Load
        Connection()
    End Sub


    Private Sub btnMonetary_Click(sender As Object, e As EventArgs) Handles btnMonetary.Click
        With frmMonetaryDonationList
            .TopLevel = False
            showPanel.Controls.Add(frmMonetaryDonationList)
            .BringToFront()
            .Show()
        End With
    End Sub


    Private Sub btnHelp_Click(sender As Object, e As EventArgs) Handles btnHelp.Click
        With frmHelp
            .TopLevel = False
            showPanel.Controls.Add(frmHelp)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnCMS_Click(sender As Object, e As EventArgs) Handles btnCMS.Click
        With frmCMS
            .TopLevel = False
            showPanel.Controls.Add(frmCMS)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click
        frmBackUp.Show()
    End Sub

    Private Sub btnHistory_Click(sender As Object, e As EventArgs) Handles btnHistory.Click
        With frmHistory
            .TopLevel = False
            showPanel.Controls.Add(frmHistory)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnAccounting_Click(sender As Object, e As EventArgs) Handles btnAccounting.Click
        With frmAccountingList
            .TopLevel = False
            showPanel.Controls.Add(frmAccountingList)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnUser_Click(sender As Object, e As EventArgs) Handles btnUser.Click
        With frmStaffList
            .TopLevel = False
            showPanel.Controls.Add(frmStaffList)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnStaffFiles_Click(sender As Object, e As EventArgs) Handles btnStaffFiles.Click
        With frmStaffFileList
            .TopLevel = False
            showPanel.Controls.Add(frmStaffFileList)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        With frmInventoryList
            .TopLevel = False
            showPanel.Controls.Add(frmInventoryList)
            .BringToFront()
            .Show()
        End With
    End Sub
End Class