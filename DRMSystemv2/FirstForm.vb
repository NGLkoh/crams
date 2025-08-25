Imports System.IO
Imports MySql.Data.MySqlClient

Public Class FirstForm
    Private Sub FirstForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadEvents()
        About()
        LoadCms()
    End Sub

    Sub LoadCms()
        cn.Open()

        Dim query As String = "SELECT id, font, size FROM tblcms WHERE id IN (1, 2, 3)"
        cm = New MySqlCommand(query, cn)
        dr = cm.ExecuteReader()

        While dr.Read()
            Dim fontName As String = dr("font").ToString()
            Dim fontSize As Integer = Convert.ToInt32(dr("size"))
            Dim labelId As Integer = Convert.ToInt32(dr("id"))

            Select Case labelId
                Case 1
                    lblTitle.Font = New Font(fontName, fontSize)
                Case 2
                    lblDescription.Font = New Font(fontName, fontSize)
                Case 3
                    lblReachout.Font = New Font(fontName, fontSize)
            End Select
        End While

        dr.Close()
        cn.Close()
    End Sub


    ' Method to apply Light Theme
    Private Sub SetLightTheme()
        ' Form background color
        Me.BackColor = Color.White

        ' Label colors
        lblAbout.ForeColor = Color.Black
        lblDescription.ForeColor = Color.Gray
        lblReach.ForeColor = Color.Black
        lblReachout.ForeColor = Color.Blue
        lblBulletin.ForeColor = Color.Black
        lblTitle.ForeColor = Color.Black
        lblUpcoming.ForeColor = Color.Black

        ' PictureBox background color (if any)
        PictureBox1.BackColor = Color.White

        ' FlowLayoutPanel settings for Light Theme
        FlowLayoutPanel1.BackColor = Color.WhiteSmoke
        FlowLayoutPanel1.ForeColor = Color.Black

        ' Panel background color
        Panel1.BackColor = Color.WhiteSmoke

        ' Style for btnLogin in Light Mode
        btnLogin.BackColor = Color.FromArgb(66, 88, 98)
        btnLogin.ForeColor = Color.Black

        btnReload.BackColor = Color.LightGreen
        btnReload.ForeColor = Color.Black

        btnClose.BackColor = Color.LightGray
        btnClose.ForeColor = Color.Black

        ' Show "On" button for light mode and hide "Off" button
        btnOn.Visible = False
        btnOff.Visible = True

        LoadEvents()
    End Sub

    ' Method to apply Dark Theme
    Private Sub SetDarkTheme()
        ' Form background color
        Me.BackColor = Color.FromArgb(45, 45, 45)

        ' Label colors
        lblAbout.ForeColor = Color.White
        lblDescription.ForeColor = Color.LightGray
        lblReach.ForeColor = Color.White
        lblReachout.ForeColor = Color.LightBlue
        lblBulletin.ForeColor = Color.White
        lblTitle.ForeColor = Color.White
        lblUpcoming.ForeColor = Color.LightGray

        ' PictureBox background color (if any)
        PictureBox1.BackColor = Color.FromArgb(60, 60, 60)

        ' FlowLayoutPanel settings for Dark Theme
        FlowLayoutPanel1.BackColor = Color.FromArgb(60, 60, 60)
        FlowLayoutPanel1.ForeColor = Color.White

        ' Panel background color
        Panel1.BackColor = Color.FromArgb(60, 60, 60)

        ' Style for btnLogin in Dark Mode
        btnLogin.BackColor = Color.FromArgb(30, 30, 30)
        btnLogin.ForeColor = Color.White

        btnReload.BackColor = Color.SeaGreen
        btnReload.ForeColor = Color.White

        btnClose.BackColor = Color.DarkGray
        btnClose.ForeColor = Color.White

        ' Show "Off" button for dark mode and hide "On" button
        btnOn.Visible = True
        btnOff.Visible = False


        LoadEvents()
    End Sub

    ' Method to toggle between Light and Dark themes based on the visibility of btnOn or btnOff
    Private Sub ToggleTheme()
        If btnOn.Visible Then
            SetDarkTheme() ' If "On" is visible, apply dark theme
        Else
            SetLightTheme() ' Otherwise, apply light theme
        End If
    End Sub

    ' Add event handlers for btnOn and btnOff

    ' Show light theme when btnOn is clicked
    Private Sub btnOn_Click(sender As Object, e As EventArgs) Handles btnOn.Click
        SetLightTheme() ' Apply light theme
    End Sub

    ' Show dark theme when btnOff is clicked
    Private Sub btnOff_Click(sender As Object, e As EventArgs) Handles btnOff.Click
        SetDarkTheme() ' Apply dark theme
    End Sub

    Sub About()
        cn.Open()

        Dim query As String = "SELECT title, description, reachout, image FROM tblabout WHERE id = 1"
        cm = New MySqlCommand(query, cn)
        dr = cm.ExecuteReader()

        If dr.Read() Then
            lblTitle.Text = dr("title").ToString()
            lblDescription.Text = dr("description").ToString()
            lblReachout.Text = dr("reachout").ToString()

            If Not dr.IsDBNull(3) Then
                Dim len As Long = dr.GetBytes(3, 0, Nothing, 0, 0)
                If len > 0 Then
                    Dim array(CInt(len - 1)) As Byte
                    dr.GetBytes(3, 0, array, 0, CInt(len))
                    Using ms As New MemoryStream(array)
                        PictureBox1.Image = Image.FromStream(ms)
                    End Using
                End If
            End If
        End If

        dr.Close()
        cn.Close()
    End Sub

    Private Sub LoadEvents()
        FlowLayoutPanel1.AutoScroll = True
        FlowLayoutPanel1.Controls.Clear()

        cn.Open()
        Dim query As String = "SELECT id, event, sdate, details, image FROM tblevent WHERE STR_TO_DATE(sdate, '%Y-%m-%d') >= CURDATE() ORDER BY STR_TO_DATE(sdate, '%Y-%m-%d') ASC"
        cm = New MySqlCommand(query, cn)
        dr = cm.ExecuteReader()

        While dr.Read()
            Dim eventName As String = dr("event").ToString()
            Dim sdateStr As String = dr("sdate").ToString()
            Dim details As String = dr("details").ToString()
            Dim img As Image = Nothing

            If Not dr.IsDBNull(4) Then
                Dim len As Long = dr.GetBytes(4, 0, Nothing, 0, 0)
                If len > 0 Then
                    Dim array(CInt(len - 1)) As Byte
                    dr.GetBytes(4, 0, array, 0, CInt(len))
                    Using ms As New MemoryStream(array)
                        img = Image.FromStream(ms)
                    End Using
                End If
            End If

            Dim sdate As Date
            If Date.TryParse(sdateStr, sdate) Then
                Dim daysUntil As Integer = (sdate - Date.Today).Days
                If daysUntil >= 0 AndAlso daysUntil <= 3 Then
                    Dim f As New frmMessageBox
                    f.setAlert("Upcoming Event", $"‘{eventName}’ is happening soon on {sdate:MMMM dd, yyyy}", frmMessageBox.alertTypeEnum.Success)
                End If
            End If

            ' Create a panel for each event
            Dim panel As New Panel With {
                .Width = 520,
                .Height = 130,
                .BackColor = If(Me.BackColor = Color.White, Color.WhiteSmoke, Color.FromArgb(45, 45, 45)),
                .Margin = New Padding(10),
                .BorderStyle = BorderStyle.FixedSingle,
                .Cursor = Cursors.Hand
            }

            Dim pic As New PictureBox With {
                .Width = 100,
                .Height = 100,
                .Left = 10,
                .Top = 15,
                .SizeMode = PictureBoxSizeMode.StretchImage,
                .BorderStyle = BorderStyle.FixedSingle,
                .Image = img
            }

            Dim lblDate As New Label With {
                .Text = "📅 " & sdateStr,
                .Font = New Font("Segoe UI", 9, FontStyle.Bold),
                .ForeColor = If(Me.BackColor = Color.White, Color.FromArgb(64, 64, 64), Color.LightGray),
                .AutoSize = True,
                .Location = New Point(120, 10)
            }

            Dim lblEvent As New Label With {
                .Text = eventName,
                .Font = New Font("Segoe UI", 12, FontStyle.Bold),
                .ForeColor = If(Me.BackColor = Color.White, Color.FromArgb(0, 102, 204), Color.FromArgb(150, 150, 255)),
                .AutoSize = True,
                .Location = New Point(120, 35)
            }

            Dim lblDetails As New Label With {
                .Text = details,
                .Font = New Font("Segoe UI", 9, FontStyle.Regular),
                .ForeColor = If(Me.BackColor = Color.White, Color.DimGray, Color.LightGray),
                .Size = New Size(370, 40),
                .Location = New Point(120, 65),
                .AutoEllipsis = True
            }

            panel.Controls.Add(pic)
            panel.Controls.Add(lblDate)
            panel.Controls.Add(lblEvent)
            panel.Controls.Add(lblDetails)

            FlowLayoutPanel1.Controls.Add(panel)

            ' Event click to show details
            AddHandler panel.Click, Sub(senderObj, evt)
                                        With frmEventView
                                            .txtEvent.Text = eventName
                                            .txtDate.Text = sdateStr
                                            .txtDetails.Text = details
                                            .PictureBox1.Image = img
                                            .ShowDialog()
                                        End With
                                    End Sub
        End While

        dr.Close()
        cn.Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        If (MsgBox("Are you sure you want to Exit?", vbYesNo + vbQuestion, "Exit?") = vbYes) Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        LoadEvents()
        About()
    End Sub
End Class
