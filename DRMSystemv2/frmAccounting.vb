Imports MySql.Data.MySqlClient
Public Class frmAccounting
    Private Sub frmAccounting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadUser()


    End Sub
    Sub LoadUser()
        cbxUser.Items.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT id, firstname, middlename, lastname FROM tblstaff ORDER BY firstname, middlename, lastname ASC", cn)
        dr = cm.ExecuteReader()
        While dr.Read
            Dim firstName As String = dr("firstname").ToString()
            Dim middleName As String = dr("middlename").ToString()
            Dim lastName As String = dr("lastname").ToString()

            Dim fullName As String
            If String.IsNullOrWhiteSpace(middleName) Then
                fullName = $"{firstName} {lastName}"
            Else
                fullName = $"{firstName} {middleName} {lastName}"
            End If

            cbxUser.Items.Add(New UserItem With {.Id = dr("id").ToString(), .FullName = fullName})
        End While

        dr.Close()
        cn.Close()
    End Sub

    Public Class UserItem
        Public Property Id As String
        Public Property FullName As String

        Public Overrides Function ToString() As String
            Return FullName
        End Function
    End Class

    Private Sub cbxUser_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxUser.SelectedIndexChanged
        Dim selectedUser = CType(cbxUser.SelectedItem, UserItem)

        lblUser.Text = selectedUser.Id
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtBasic.Text = "" Or txtOvertime.Text = "" Or txtHoliday.Text = "" Or txtOthers.Text = "" Or
            txtSSS.Text = "" Or txtPhilHealth.Text = "" Or txtTotalEarnings.Text = "" Or
           txtTotalDeduction.Text = "" Or txtNetEarnings.Text = "" Or txtAbsences.Text = "" Or txtOthersDeductions.Text = "" Or txtPagibig.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If

            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, "Save Salary Record") = vbYes) Then
                cn.Open()

                cm = New MySqlCommand("INSERT INTO tblsalary(user_id, from_date, to_date, earning_basic, overtime, holiday, others, 
                                    sss, philhealth, total_earnings, total_deductions, net_earning, 
                                   absences, otherdeduction, pagibig) 
                                   VALUES(@user_id, @from_date, @to_date, @earning_basic, @overtime, @holiday, @others, 
                                    @sss, @philhealth, @total_earnings, @total_deductions, @net_earning, 
                                   @absences, @otherdeduction, @pagibig)", cn)

                With cm
                    .Parameters.AddWithValue("@user_id", lblUser.Text)
                    .Parameters.AddWithValue("@from_date", dtpFrom.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@to_date", dtpTo.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@earning_basic", txtBasic.Text)
                    .Parameters.AddWithValue("@overtime", txtOvertime.Text)
                    .Parameters.AddWithValue("@holiday", txtHoliday.Text)
                    .Parameters.AddWithValue("@others", txtOthers.Text)
                    .Parameters.AddWithValue("@sss", txtSSS.Text)
                    .Parameters.AddWithValue("@philhealth", txtPhilHealth.Text)
                    .Parameters.AddWithValue("@total_earnings", txtTotalEarnings.Text)
                    .Parameters.AddWithValue("@total_deductions", txtTotalDeduction.Text)
                    .Parameters.AddWithValue("@net_earning", txtNetEarnings.Text)
                    .Parameters.AddWithValue("@absences", txtAbsences.Text)
                    .Parameters.AddWithValue("@otherdeduction", txtOthersDeductions.Text)
                    .Parameters.AddWithValue("@pagibig", txtPagibig.Text)

                    .ExecuteNonQuery()
                End With

                Dim activity As String = "SAVED SALARY : " & cbxUser.Text
                Dim sdate As String = Now.ToString("yyyy-MM-dd")
                Dim stime As String = Now.ToLongTimeString()

                cm = New MySqlCommand("INSERT INTO tblhistory (user_id, activity, sdate, stime) 
                               VALUES (@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", activity)
                    .Parameters.AddWithValue("@sdate", sdate)
                    .Parameters.AddWithValue("@stime", stime)
                    .ExecuteNonQuery()
                End With

                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Salary Record", "Salary record has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                With frmAccountingList
                    .LoadRecord()
                End With

                clear()
                Me.Close()
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub
    Private Sub clear()
        txtBasic.Text = ""
        txtOvertime.Text = ""
        txtHoliday.Text = ""
        txtOthers.Text = ""
        txtSSS.Text = ""
        txtPhilHealth.Text = ""
        txtTotalEarnings.Text = ""
        txtTotalDeduction.Text = ""
        txtNetEarnings.Text = ""

        dtpFrom.Value = DateTime.Now
        dtpTo.Value = DateTime.Now

        lblUser.Text = ""
    End Sub


    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If txtBasic.Text = "" Or txtOvertime.Text = "" Or txtHoliday.Text = "" Or txtOthers.Text = "" Or
                txtSSS.Text = "" Or txtPhilHealth.Text = "" Or txtTotalEarnings.Text = "" Or
               txtTotalDeduction.Text = "" Or txtNetEarnings.Text = "" Or txtAbsences.Text = "" Or txtOthersDeductions.Text = "" Or txtPagibig.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If

            If (MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Salary Record") = vbYes) Then
                cn.Open()

                cm = New MySqlCommand("UPDATE tblsalary 
                                   SET user_id = @user_id, 
                                       from_date = @from_date, 
                                       to_date = @to_date, 
                                       earning_basic = @earning_basic, 
                                       overtime = @overtime, 
                                       holiday = @holiday, 
                                       others = @others, 
                                       sss = @sss, 
                                       philhealth = @philhealth, 
                                       total_earnings = @total_earnings, 
                                       total_deductions = @total_deductions, 
                                       net_earning = @net_earning,
                                       absences = @absences, 
                                       otherdeduction = @otherdeduction,
                                       pagibig = @pagibig
                                   WHERE id = @id", cn)

                With cm
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .Parameters.AddWithValue("@user_id", lblUser.Text)
                    .Parameters.AddWithValue("@from_date", dtpFrom.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@to_date", dtpTo.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@earning_basic", txtBasic.Text)
                    .Parameters.AddWithValue("@overtime", txtOvertime.Text)
                    .Parameters.AddWithValue("@holiday", txtHoliday.Text)
                    .Parameters.AddWithValue("@others", txtOthers.Text)
                    .Parameters.AddWithValue("@sss", txtSSS.Text)
                    .Parameters.AddWithValue("@philhealth", txtPhilHealth.Text)
                    .Parameters.AddWithValue("@total_earnings", txtTotalEarnings.Text)
                    .Parameters.AddWithValue("@total_deductions", txtTotalDeduction.Text)
                    .Parameters.AddWithValue("@net_earning", txtNetEarnings.Text)
                    .Parameters.AddWithValue("@absences", txtAbsences.Text)
                    .Parameters.AddWithValue("@otherdeduction", txtOthersDeductions.Text)
                    .Parameters.AddWithValue("@pagibig", txtPagibig.Text)

                    .ExecuteNonQuery()
                End With

                Dim activity As String = "UPDATE SALARY : " & cbxUser.Text
                Dim sdate As String = Now.ToString("yyyy-MM-dd")
                Dim stime As String = Now.ToLongTimeString()

                cm = New MySqlCommand("INSERT INTO tblhistory (user_id, activity, sdate, stime) 
                               VALUES (@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", activity)
                    .Parameters.AddWithValue("@sdate", sdate)
                    .Parameters.AddWithValue("@stime", stime)
                    .ExecuteNonQuery()
                End With

                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Salary Record", "Salary record has been successfully updated", frmMessageBox.alertTypeEnum.Success)

                With frmAccountingList
                    .LoadRecord()
                End With
                clear()
                Me.Close()
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Try
            Dim basic As Decimal = If(Decimal.TryParse(txtBasic.Text, basic), basic, 0)
            Dim overtime As Decimal = If(Decimal.TryParse(txtOvertime.Text, overtime), overtime, 0)
            Dim holiday As Decimal = If(Decimal.TryParse(txtHoliday.Text, holiday), holiday, 0)
            Dim others As Decimal = If(Decimal.TryParse(txtOthers.Text, others), others, 0)

            Dim totalEarnings As Decimal = basic + overtime + holiday + others
            txtTotalEarnings.Text = totalEarnings.ToString("0.00")

            Dim sss As Decimal = If(Decimal.TryParse(txtSSS.Text, sss), sss, 0)
            Dim philHealth As Decimal = If(Decimal.TryParse(txtPhilHealth.Text, philHealth), philHealth, 0)
            Dim pagibig As Decimal = If(Decimal.TryParse(txtPagibig.Text, pagibig), pagibig, 0)

            Dim absences As Decimal = If(Decimal.TryParse(txtAbsences.Text, absences), absences, 0)
            Dim othersDeductions As Decimal = If(Decimal.TryParse(txtOthersDeductions.Text, othersDeductions), othersDeductions, 0)

            Dim totalDeductions As Decimal = sss + philHealth + pagibig + absences + othersDeductions
            txtTotalDeduction.Text = totalDeductions.ToString("0.00")

            Dim netEarnings As Decimal = totalEarnings - totalDeductions
            txtNetEarnings.Text = netEarnings.ToString("0.00")

            btnSave.Enabled = True

        Catch ex As Exception
            MsgBox("Please fill in all required fields.", vbExclamation)
        End Try
    End Sub

    Private Sub txtBasic_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBasic.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtOvertime_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOvertime.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtHoliday_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSSS.KeyPress, txtPhilHealth.KeyPress, txtOthers.KeyPress, txtHoliday.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtAbsences_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOthersDeductions.KeyPress, txtAbsences.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtPagibig_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPagibig.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class