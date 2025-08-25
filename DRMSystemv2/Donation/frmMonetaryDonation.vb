Imports MySql.Data.MySqlClient
Public Class frmMonetaryDonation
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub clear()
        txtAmount.ResetText()
        txtContact.ResetText()
        txtEmail.ResetText()
        txtFullname.ResetText()
        cbxMode.SelectedIndex = -1
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        lblAmountError.Text = ""
        lblContactError.Text = ""
        lblEmailError.Text = ""

        If txtFullname.Text.Trim() = "" Or txtAmount.Text.Trim() = "" Or cbxMode.SelectedIndex = -1 Or txtContact.Text.Trim() = "" Or txtEmail.Text.Trim() = "" Then
            MsgBox("Please fill in all required fields.", vbExclamation)
            Exit Sub
        End If

        If Not IsNumeric(txtAmount.Text) OrElse Convert.ToDecimal(txtAmount.Text) < 0 Then
            MsgBox("Please enter a valid amount. Amount cannot be negative.", vbExclamation)
            txtAmount.Focus()
            Exit Sub
        End If

        If txtContact.Text.Length <> 11 OrElse Not IsNumeric(txtContact.Text) Then
            MsgBox("Please enter a valid 11-digit contact number.", vbExclamation)
            txtContact.Focus()
            Exit Sub
        End If

        If Not System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$") Then
            MsgBox("Please enter a valid email address.", vbExclamation)
            txtEmail.Focus()
            Exit Sub
        End If

        If MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, "Save Monetary Donation") = vbYes Then
            Try
                cn.Open()

                Dim query As String = "INSERT INTO tblmonetary (name, amount, date, method, contact, email, moded, bank_name, account_number, account_holder) 
                                   VALUES (@name, @amount, @date, @method, @contact, @email, @moded, @bank_name, @account_number, @account_holder)"

                cm = New MySqlCommand(query, cn)

                With cm
                    .Parameters.AddWithValue("@name", txtFullname.Text.Trim())
                    .Parameters.AddWithValue("@amount", Convert.ToDecimal(txtAmount.Text))
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@method", cbxMode.Text)
                    .Parameters.AddWithValue("@contact", txtContact.Text.Trim())
                    .Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                    .Parameters.AddWithValue("@moded", cbxMode.Text)

                    If cbxMode.Text = "BANK TRANSFER" Then
                        .Parameters.AddWithValue("@bank_name", txtBankName.Text.Trim())
                        .Parameters.AddWithValue("@account_number", txtAccountNumber.Text.Trim())
                        .Parameters.AddWithValue("@account_holder", txtAccountHolder.Text.Trim())
                    Else
                        .Parameters.AddWithValue("@bank_name", DBNull.Value)
                        .Parameters.AddWithValue("@account_number", DBNull.Value)
                        .Parameters.AddWithValue("@account_holder", DBNull.Value)
                    End If

                    .ExecuteNonQuery()
                End With

                ' History log
                Dim activity As String = "SAVED MONETARY DONATION : " & txtFullname.Text.Trim() & " , " & cbxMode.Text & " , " & txtAmount.Text.Trim()
                Dim sdate As String = Now.ToString("yyyy-MM-dd")
                Dim stime As String = Now.ToLongTimeString()

                cm = New MySqlCommand("INSERT INTO tblhistory (user_id, activity, sdate, stime) VALUES (@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", activity)
                    .Parameters.AddWithValue("@sdate", sdate)
                    .Parameters.AddWithValue("@stime", stime)
                    .ExecuteNonQuery()
                End With

                cn.Close()

                Dim f As New frmMessageBox
                f.setAlert("Monetary Donation", "Donation successfully saved", frmMessageBox.alertTypeEnum.Success)

                clear()
                frmMonetaryDonationList.LoadRecord()
                Me.Close()

            Catch ex As Exception
                cn.Close()
                MsgBox("Error: " & ex.Message, vbCritical)
            End Try
        End If
    End Sub

    Private Sub frmMonetaryDonation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        lblAmountError.Text = ""
        lblContactError.Text = ""
        lblEmailError.Text = ""

        If txtFullname.Text.Trim() = "" Or txtAmount.Text.Trim() = "" Or cbxMode.SelectedIndex = -1 Or txtContact.Text.Trim() = "" Or txtEmail.Text.Trim() = "" Then
            MsgBox("Please fill in all required fields.", vbExclamation)
            Exit Sub
        End If

        If Not IsNumeric(txtAmount.Text) OrElse Convert.ToDecimal(txtAmount.Text) < 0 Then
            MsgBox("Please enter a valid amount. Amount cannot be negative.", vbExclamation)
            txtAmount.Focus()
            Exit Sub
        End If

        If txtContact.Text.Length <> 11 OrElse Not IsNumeric(txtContact.Text) Then
            MsgBox("Please enter a valid 11-digit contact number.", vbExclamation)
            txtContact.Focus()
            Exit Sub
        End If

        If Not System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$") Then
            MsgBox("Please enter a valid email address.", vbExclamation)
            txtEmail.Focus()
            Exit Sub
        End If

        If MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Monetary Donation") = vbYes Then
            Try
                cn.Open()

                Dim query As String = "UPDATE tblmonetary SET name = @name, amount = @amount, date = @date, method = @method, contact = @contact, email = @email, moded = @moded, bank_name = @bank_name, account_number = @account_number, account_holder = @account_holder 
                                   WHERE id = @id"

                cm = New MySqlCommand(query, cn)

                With cm
                    .Parameters.AddWithValue("@name", txtFullname.Text.Trim())
                    .Parameters.AddWithValue("@amount", Convert.ToDecimal(txtAmount.Text))
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@method", cbxMode.Text)
                    .Parameters.AddWithValue("@contact", txtContact.Text.Trim())
                    .Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                    .Parameters.AddWithValue("@moded", cbxMode.Text)

                    If cbxMode.Text = "BANK TRANSFER" Then
                        .Parameters.AddWithValue("@bank_name", txtBankName.Text.Trim())
                        .Parameters.AddWithValue("@account_number", txtAccountNumber.Text.Trim())
                        .Parameters.AddWithValue("@account_holder", txtAccountHolder.Text.Trim())
                    Else
                        .Parameters.AddWithValue("@bank_name", DBNull.Value)
                        .Parameters.AddWithValue("@account_number", DBNull.Value)
                        .Parameters.AddWithValue("@account_holder", DBNull.Value)
                    End If

                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                ' Log update
                Dim activity As String = "UPDATED MONETARY DONATION : " & txtFullname.Text.Trim() & " , " & cbxMode.Text & " , " & txtAmount.Text.Trim()
                Dim sdate As String = Now.ToString("yyyy-MM-dd")
                Dim stime As String = Now.ToLongTimeString()

                cm = New MySqlCommand("INSERT INTO tblhistory (user_id, activity, sdate, stime) VALUES (@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", activity)
                    .Parameters.AddWithValue("@sdate", sdate)
                    .Parameters.AddWithValue("@stime", stime)
                    .ExecuteNonQuery()
                End With

                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Updated Donation", "Donation has been successfully updated", frmMessageBox.alertTypeEnum.Success)

                clear()
                frmMonetaryDonationList.LoadRecord()
                Me.Close()

            Catch ex As Exception
                cn.Close()
                MsgBox("Error: " & ex.Message, vbCritical)
            End Try
        End If
    End Sub

    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmount.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If

        If e.KeyChar = "." AndAlso txtAmount.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtContact_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtContact.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub cbxMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxMode.SelectedIndexChanged
        If cbxMode.SelectedItem IsNot Nothing AndAlso cbxMode.SelectedItem.ToString().ToUpper() = "BANK TRANSFER" Then
            txtBankName.Enabled = True
            txtAccountNumber.Enabled = True
            txtAccountHolder.Enabled = True
        Else
            txtBankName.Enabled = False
            txtAccountNumber.Enabled = False
            txtAccountHolder.Enabled = False

            txtBankName.Clear()
            txtAccountNumber.Clear()
            txtAccountHolder.Clear()
        End If
    End Sub
End Class