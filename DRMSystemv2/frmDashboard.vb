Imports MySql.Data.MySqlClient
Public Class frmDashboard
    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadStaff()
        LoadRecord()
        LoadDonation()
        LoadVisitors()
        LoadEvent()
        LoadAftercare()
        LoadInHouse()
    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView2.Rows.Clear()

        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblvisitors ORDER BY date DESC, time_in DESC", cn)
        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            DataGridView2.Rows.Add(i, dr.Item("id").ToString(), dr.Item("visitor_name").ToString(), dr.Item("date").ToString(), dr.Item("time_in").ToString(), dr.Item("time_out").ToString(), dr.Item("purpose").ToString())
        End While

        dr.Close()
        cn.Close()
    End Sub
    Sub LoadEvent()
        Dim i As Integer
        Dim currentDate As Date = Date.Today
        DataGridView1.Rows.Clear()

        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblevent ORDER BY sdate DESC", cn)
        dr = cm.ExecuteReader()

        While dr.Read
            Dim eventDate As Date = Convert.ToDateTime(dr.Item("sdate").ToString())

            If eventDate >= currentDate Then
                i += 1
                DataGridView1.Rows.Add(i, dr.Item("id").ToString(), dr.Item("event").ToString(), dr.Item("sdate").ToString(), dr.Item("details").ToString())
            End If
        End While

        dr.Close()
        cn.Close()
    End Sub


    Sub LoadInHouse()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT COUNT(*) FROM tblparticipants WHERE category='IN-HOUSE'", cn)
            lblInhouse.Text = cm.ExecuteScalar().ToString()
            cn.Close()
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub
    Sub LoadAftercare()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT COUNT(*) FROM tblparticipants WHERE category='AFTERCARE'", cn)
            lblAftercare.Text = cm.ExecuteScalar().ToString()
            cn.Close()
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub
    Sub LoadStaff()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT COUNT(*) FROM tblstaff", cn)
            lblStaff.Text = cm.ExecuteScalar().ToString()
            cn.Close()
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub
    Sub LoadVisitors()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT COUNT(*) FROM tblvisitors", cn)
            lblVisitors.Text = cm.ExecuteScalar().ToString()
            cn.Close()
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub

    Sub LoadDonation()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT COUNT(*) FROM tbldonation", cn)
            lblDonation.Text = cm.ExecuteScalar().ToString()
            cn.Close()
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub


    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick
        Dim colName As String = DataGridView2.Columns(e.ColumnIndex).Name
        If colName = "colOut" Then
            With frmVisitor
                .lblId.Text = DataGridView2.CurrentRow.Cells(1).Value
                .txtFullname.Text = DataGridView2.CurrentRow.Cells(2).Value
                .dtpDate.Text = DataGridView2.CurrentRow.Cells(3).Value
                .dtpTimeIn.Text = DataGridView2.CurrentRow.Cells(4).Value
                .dtpTimeOut.Text = DataGridView2.CurrentRow.Cells(5).Value
                .txtPurpose.Text = DataGridView2.CurrentRow.Cells(6).Value
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With
        ElseIf colName = "colRemove" Then
            If (MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("delete from tblvisitors where id like'" & DataGridView2.Rows(e.RowIndex).Cells(1).Value.ToString & "'", cn)
                cm.ExecuteNonQuery()
                cn.Close()
                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Visitors", "Reports has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)
                LoadVisitors()
                LoadRecord()
            End If
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name
        If colName = "colEdit" Then
            With frmEvent
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value
                .txtEvent.Text = DataGridView1.CurrentRow.Cells(2).Value
                .dtpDate.Text = DataGridView1.CurrentRow.Cells(3).Value
                .txtDetails.Text = DataGridView1.CurrentRow.Cells(4).Value
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With
        ElseIf colName = "colDelete" Then
            If (MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("delete from tblevent where id like'" & DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString & "'", cn)
                cm.ExecuteNonQuery()
                cn.Close()
                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Event", "Reports has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)
                LoadEvent()
            End If
        End If
    End Sub


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnVisitor_Click(sender As Object, e As EventArgs) Handles btnVisitor.Click
        With frmVisitor
            .btnUpdate.Visible = False
            .btnSave.Visible = True
            .dtpTimeOut.Enabled = False
            .dtpTimeIn.Value = DateTime.Now
            .dtpDate.Value = DateTime.Now
            .clear()
            .Show()
        End With
    End Sub

    Private Sub btnEvent_Click(sender As Object, e As EventArgs) Handles btnEvent.Click
        With frmEvent
            .btnUpdate.Visible = False
            .btnSave.Visible = True
            .dtpDate.Value = DateTime.Now
            .clear()
            .Show()
        End With
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        LoadStaff()
        LoadRecord()
        LoadDonation()
        LoadVisitors()
        LoadEvent()
        LoadAftercare()
        LoadInHouse()
    End Sub

    Private Sub btnMinimize_Click(sender As Object, e As EventArgs) Handles btnMinimize.Click
        frmMain.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub DataGridView1_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        If e.RowIndex >= 0 Then
            Dim eventName As String = DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString()
            Dim eventDetails As String = DataGridView1.Rows(e.RowIndex).Cells(4).Value.ToString()

            MsgBox("Event: " & eventName & vbCrLf & "Details: " & eventDetails, vbInformation, "Event Details")
        End If
    End Sub
End Class