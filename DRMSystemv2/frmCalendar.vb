Imports MySql.Data.MySqlClient

Public Class frmCalendar
    Public currentMonth As DateTime = DateTime.Now

    Private Sub frmCalendar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        InitializeCalendar(currentMonth)
    End Sub

    Public Sub InitializeCalendar(currentDate As DateTime)
        ' Clear previous controls before redrawing the calendar
        TableLayoutPanel1.Controls.Clear()
        TableLayoutPanel1.ColumnCount = 7
        TableLayoutPanel1.RowCount = 6

        TableLayoutPanel1.ColumnStyles.Clear()
        TableLayoutPanel1.RowStyles.Clear()

        ' Set the columns for the days of the week
        For i As Integer = 0 To 6
            TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.28F))
        Next

        ' Set the rows for the weeks
        For i As Integer = 0 To 5
            TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 16.66F))
        Next

        ' Define the days of the week
        Dim daysOfWeek As String() = {"Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"}
        For i As Integer = 0 To 6
            Dim header As New Label With {
            .Text = daysOfWeek(i),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Arial", 12, FontStyle.Bold),
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(66, 88, 98),
            .ForeColor = Color.White,
            .Padding = New Padding(5)
        }
            TableLayoutPanel1.Controls.Add(header, i, 0)
        Next

        ' Get the first day of the month and total days in the month
        Dim firstDay As New DateTime(currentDate.Year, currentDate.Month, 1)
        Dim totalDays As Integer = DateTime.DaysInMonth(currentDate.Year, currentDate.Month)

        Dim dayCounter As Integer = 1
        For row As Integer = 1 To 5
            For col As Integer = 0 To 6
                If dayCounter > totalDays Then Exit For

                ' Skip empty cells before the first day of the month
                If row = 1 AndAlso col < firstDay.DayOfWeek Then
                    TableLayoutPanel1.Controls.Add(New Label(), col, row)
                Else
                    ' Create label for each day
                    Dim dayLabel As New Label With {
                    .Text = dayCounter.ToString(),
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .Dock = DockStyle.Fill,
                    .Font = New Font("Arial", 14),
                    .BorderStyle = BorderStyle.FixedSingle,
                    .BackColor = Color.White,  ' Default color for the day
                    .ForeColor = Color.Black,  ' Default text color
                    .Padding = New Padding(10),
                    .Cursor = Cursors.Hand
                }

                    ' Check if there's an event for this day
                    If HasEventForDay(currentDate.Year, currentDate.Month, dayCounter) Then
                        ' Highlight with event color if no other highlighting
                        If dayLabel.BackColor <> Color.LightCoral Then
                            dayLabel.BackColor = Color.LightGreen
                            dayLabel.ForeColor = Color.White
                        End If

                        ' Add hover effect only on days with events
                        AddHandler dayLabel.MouseEnter, Sub(sender As Object, e As EventArgs)
                                                            Dim label = DirectCast(sender, Label)
                                                            label.BackColor = Color.LightYellow
                                                            label.ForeColor = Color.Black
                                                        End Sub

                        AddHandler dayLabel.MouseLeave, Sub(sender As Object, e As EventArgs)
                                                            Dim label = DirectCast(sender, Label)
                                                            label.BackColor = Color.LightGreen
                                                            label.ForeColor = Color.White
                                                        End Sub
                    End If

                    ' Add event handler for when the day is clicked (left-click)
                    AddHandler dayLabel.Click, AddressOf DayLabel_Click

                    ' Add MouseUp event handler for right-click
                    AddHandler dayLabel.MouseUp, AddressOf DayLabel_MouseUp

                    ' Add label to the table layout
                    TableLayoutPanel1.Controls.Add(dayLabel, col, row)
                    dayCounter += 1
                End If
            Next
        Next

        ' Update the label for the current month and year
        lblMonthYear.Text = currentDate.ToString("MMMM yyyy")
    End Sub

    ' Right-click event handler for day label
    Private Sub DayLabel_MouseUp(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Right Then
            Dim clickedDay As Label = CType(sender, Label)
            Dim selectedDate As DateTime = New DateTime(currentMonth.Year, currentMonth.Month, Convert.ToInt32(clickedDay.Text))

            ' Fetch event details for the selected date and open the event form for editing
            Dim eventDetails As String = GetEventDetails(selectedDate)

            ' Open the event form for editing
            With frmEvent
                .txtEvent.Text = eventDetails ' Assuming there's a textbox for event name
                .txtDetails.Text = eventDetails ' Assuming there's a textbox for event details
                .btnSave.Visible = False ' Hide save button initially
                .btnUpdate.Visible = True ' Show update button
                .dtpDate.Value = selectedDate
                .Show()
            End With
        End If
    End Sub

    Private Sub DayLabel_Click(sender As Object, e As EventArgs)
        Dim clickedDay As Label = CType(sender, Label)
        Dim selectedDate As DateTime = New DateTime(currentMonth.Year, currentMonth.Month, Convert.ToInt32(clickedDay.Text))

        ' Fetch and display event details for the clicked date
        Dim eventDetails As String = GetEventDetails(selectedDate)

        If String.IsNullOrEmpty(eventDetails) Then
            MessageBox.Show("No events for this date.", "Event Details", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show(eventDetails, "Event Details", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Check if the day has any events in the database
    Private Function HasEventForDay(year As Integer, month As Integer, day As Integer) As Boolean
        Dim hasEvent As Boolean = False
        Dim query As String = "SELECT COUNT(*) FROM tblevent WHERE YEAR(sdate) = @year AND MONTH(sdate) = @month AND DAY(sdate) = @day"
        Dim cmd As New MySqlCommand(query, cn)
        cmd.Parameters.AddWithValue("@year", year)
        cmd.Parameters.AddWithValue("@month", month)
        cmd.Parameters.AddWithValue("@day", day)

        Try
            cn.Open()
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            If count > 0 Then
                hasEvent = True
            End If
        Catch ex As Exception
            MessageBox.Show("Error checking events: " & ex.Message)
        Finally
            cn.Close()
        End Try

        Return hasEvent
    End Function

    ' Get event details for the selected date
    Private Function GetEventDetails(selectedDate As DateTime) As String
        Dim eventDetails As String = ""
        Dim query As String = "SELECT event, details FROM tblevent WHERE sdate = @sdate"
        Dim cmd As New MySqlCommand(query, cn)
        cmd.Parameters.AddWithValue("@sdate", selectedDate.ToString("yyyy-MM-dd"))

        Try
            cn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.HasRows Then
                While reader.Read()
                    eventDetails &= "Event: " & reader("event").ToString() & Environment.NewLine
                    eventDetails &= "Details: " & reader("details").ToString() & Environment.NewLine & Environment.NewLine
                End While
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error fetching events: " & ex.Message)
        Finally
            cn.Close()
        End Try

        Return eventDetails
    End Function

    ' Navigate to the next month
    Private Sub btnNextMonth_Click(sender As Object, e As EventArgs) Handles btnNextMonth.Click
        currentMonth = currentMonth.AddMonths(1)
        InitializeCalendar(currentMonth)
    End Sub

    ' Navigate to the previous month
    Private Sub btnPreviousMonth_Click(sender As Object, e As EventArgs) Handles btnPreviousMonth.Click
        currentMonth = currentMonth.AddMonths(-1)
        InitializeCalendar(currentMonth)
    End Sub

    ' Close the form
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ' Open event form to add new events
    Private Sub btnEvent_Click(sender As Object, e As EventArgs) Handles btnEvent.Click
        With frmEvent
            .btnUpdate.Visible = False
            .btnSave.Visible = True
            .Show()
        End With
    End Sub
End Class
