Imports MySql.Data.MySqlClient
Imports System.IO

Imports System.Security.Cryptography
Imports System.Text
Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text.Length >= 30 Then
            MsgBox("Maximum of 30 Characters in Username!", vbExclamation)
            txtUsername.ResetText()
            txtUsername.Focus()
            Return
        ElseIf txtPassword.Text.Length >= 15 Then
            MsgBox("Maximum of 15 Characters in Password!", vbExclamation)
            txtPassword.Focus()
            txtPassword.ResetText()
            Return
        ElseIf String.IsNullOrEmpty(txtUsername.Text) Or String.IsNullOrEmpty(txtPassword.Text) Then
            MsgBox("Required empty field.", vbExclamation)
            Return
        End If

        Try
            Dim found As Boolean = False
            Dim imageData As Byte() = Nothing

            cn.Open()

            'cm = New MySqlCommand("SELECT * FROM tblstaff WHERE username = @username AND password = @password", cn)
            'With cm
            '    .Parameters.AddWithValue("@username", txtUsername.Text)
            '    .Parameters.AddWithValue("@password", txtPassword.Text)
            'End With

            Dim hashedInputPassword As String = HashPassword(txtPassword.Text)

            cm = New MySqlCommand("SELECT * FROM tblstaff WHERE username = @username AND password = @password", cn)
            With cm
                .Parameters.AddWithValue("@username", txtUsername.Text)
                .Parameters.AddWithValue("@password", hashedInputPassword)
            End With

            dr = cm.ExecuteReader()
            If dr.Read() Then
                found = True
                str_id = dr.Item("id").ToString()
                str_user = dr.Item("username").ToString()
                str_pass = dr.Item("password").ToString()
                str_fname = dr.Item("firstname").ToString()
                str_mname = dr.Item("middlename").ToString()
                str_lname = dr.Item("lastname").ToString()
                str_role = dr.Item("role").ToString()
                str_active = dr.Item("status").ToString()
                str_employee = dr.Item("id").ToString()

                If Not IsDBNull(dr("image")) Then
                    imageData = DirectCast(dr("image"), Byte())
                End If
            End If

            dr.Close()

            txtPassword.ResetText()
            txtUsername.ResetText()

            If found Then
                If str_active = "ACTIVE" Then
                    ' Log the login activity
                    Dim activity As String = "LOGGED IN" ' Define the activity as "Logged In"
                    Dim sdate As String = Now.ToString("yyyy-MM-dd") ' Current date
                    Dim stime As String = Now.ToLongTimeString() ' Current time

                    ' Insert log into tblhistory
                    Try
                        cm = New MySqlCommand("INSERT INTO tblhistory (user_id, activity, sdate, stime) 
                                           VALUES (@user_id, @activity, @sdate, @stime)", cn)

                        With cm
                            .Parameters.AddWithValue("@user_id", str_id) ' Assuming str_id holds the current user's ID
                            .Parameters.AddWithValue("@activity", activity)
                            .Parameters.AddWithValue("@sdate", sdate)
                            .Parameters.AddWithValue("@stime", stime)
                            .ExecuteNonQuery()
                        End With
                    Catch ex As Exception
                        MsgBox("Error logging the activity: " & ex.Message)
                    End Try

                    ' Access granted logic based on role
                    Dim f As frmMessageBox = New frmMessageBox
                    f.setAlert("Access Granted! Welcome ", "Name: " + str_fname + " " + str_mname + " " + str_lname, frmMessageBox.alertTypeEnum.Success)

                    Select Case str_role.ToUpper()
                        Case "ADMIN"
                            With frmMain
                                .lblName.Text = str_fname + " " + str_mname + " " + str_lname
                                .lblRole.Text = str_role

                                If imageData IsNot Nothing AndAlso imageData.Length > 0 Then
                                    Using ms As New MemoryStream(imageData)
                                        .PictureBox1.Image = Image.FromStream(ms)
                                    End Using
                                Else
                                    .PictureBox1.Image = Nothing
                                End If

                                With frmDashboard
                                    .TopLevel = False
                                    .Dock = DockStyle.Fill
                                    frmMain.showPanel.Controls.Add(frmDashboard)
                                    .Show()
                                End With

                                frmMain.BringToFront()
                                frmMain.Show()

                                Me.Hide()
                            End With

                        Case "STAFF"
                            With frmMain
                                .lblName.Text = str_fname + " " + str_mname + " " + str_lname
                                .lblRole.Text = str_role

                                If imageData IsNot Nothing AndAlso imageData.Length > 0 Then
                                    Using ms As New MemoryStream(imageData)
                                        .PictureBox1.Image = Image.FromStream(ms)
                                    End Using
                                Else
                                    .PictureBox1.Image = Nothing
                                End If
                                .btnInventory.Visible = False
                                .btnStaffFiles.Visible = False
                                .btnBackup.Visible = False
                                .btnHistory.Visible = False
                                .btnAccounting.Visible = False
                                .btnUser.Visible = False
                                .btnInventory.Visible = True
                                .btnCMS.Visible = False

                                With frmDashboard
                                    .TopLevel = False
                                    .Dock = DockStyle.Fill
                                    frmMain.showPanel.Controls.Add(frmDashboard)
                                    .Show()
                                End With

                                frmMain.BringToFront()
                                frmMain.Show()

                                Me.Hide()
                            End With

                        Case Else
                            MsgBox("Role not recognized. Please contact the administrator.", vbCritical)
                    End Select
                Else
                    Dim f As frmMessageBox = New frmMessageBox
                    f.setAlert("Account", "is not activated", frmMessageBox.alertTypeEnum.Delete)
                End If
            Else
                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Username and Password", "can't be found!", frmMessageBox.alertTypeEnum.Delete)
            End If
        Catch ex As Exception
            MsgBox("An error occurred: " & ex.Message)
        Finally
            If cn IsNot Nothing AndAlso cn.State = ConnectionState.Open Then
                cn.Close()
            End If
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

    Private Sub btnShow_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles btnShow.LinkClicked
        If txtPassword.UseSystemPasswordChar Then
            txtPassword.UseSystemPasswordChar = False
            btnShow.Text = "SHOW"
        Else
            txtPassword.UseSystemPasswordChar = True
            btnShow.Text = "HIDE"
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit this application?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnForgot_Click(sender As Object, e As EventArgs) Handles btnForgot.Click
        With frmSelectUser
            .Show()
        End With
        Me.Hide()
    End Sub


    Private Sub btnCMS_Click(sender As Object, e As EventArgs) Handles btnCMS.Click
        FirstForm.Show()
        Me.Close()
    End Sub
End Class
