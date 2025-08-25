Imports MySql.Data.MySqlClient
Public Class frmDonations
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        lblQtyError.Text = ""
        lblContactError.Text = ""
        lblEmailError.Text = ""

        If Not IsNumeric(txtQty.Text) OrElse Convert.ToDecimal(txtQty.Text) < 0 Then
            MsgBox("Please enter a valid amount. Amount cannot be negative.", vbExclamation)
            txtQty.Focus()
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

        If txtFullname.Text = "" Or txtQty.Text = "" Or txtContact.Text = "" Or txtEmail.Text = "" Or txtItem.Text = "" Or cbxDonation.SelectedIndex = -1 Then
            MsgBox("Please fill in all required fields.", vbExclamation)
            Return
        End If

        If MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, "Save Donation") = vbYes Then
            Try
                cn.Open()

                cm = New MySqlCommand("INSERT INTO tbldonation (name, type, date, qty, items, contact, email) 
                               VALUES (@name, @type, @date, @qty, @items, @contact, @email)", cn)

                With cm
                    .Parameters.AddWithValue("@name", txtFullname.Text)
                    .Parameters.AddWithValue("@type", cbxDonation.SelectedItem.ToString())
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@qty", txtQty.Text)
                    .Parameters.AddWithValue("@items", txtItem.Text)
                    .Parameters.AddWithValue("@contact", txtContact.Text)
                    .Parameters.AddWithValue("@email", txtEmail.Text)
                    .ExecuteNonQuery()
                End With

                ' Log history
                Dim activity As String = "SAVED DONATION : " & txtFullname.Text & " , " & cbxDonation.Text & " , " & txtQty.Text & " , " & txtItem.Text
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
                f.setAlert("New Donation", "Donation has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                With frmDonationsList
                    .LoadRecord()
                End With

                clear()
                Me.Close()

            Catch ex As Exception
                cn.Close()
                MsgBox("Error: " & ex.Message, vbCritical)
            End Try
        End If



    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        lblQtyError.Text = ""
        lblContactError.Text = ""
        lblEmailError.Text = ""

        If Not IsNumeric(txtQty.Text) OrElse Convert.ToDecimal(txtQty.Text) < 0 Then
            MsgBox("Please enter a valid amount. Amount cannot be negative.", vbExclamation)
            txtQty.Focus()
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

        Try
            If txtFullname.Text = "" Or txtQty.Text = "" Or txtContact.Text = "" Or txtEmail.Text = "" Or txtItem.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If
            If cbxDonation.Text Is Nothing Then
                MsgBox("Please reselect a donation type.", vbExclamation)
                Return
            End If

            If (MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Donation") = vbYes) Then
                Try
                    cn.Open()

                    cm = New MySqlCommand("UPDATE tbldonation 
                               SET name = @name, type = @type, date = @date, qty = @qty, items = @items, contact = @contact, email = @email 
                               WHERE id = @id", cn)

                    With cm
                        .Parameters.AddWithValue("@name", txtFullname.Text)
                        .Parameters.AddWithValue("@type", cbxDonation.Text)
                        .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                        .Parameters.AddWithValue("@qty", txtQty.Text)
                        .Parameters.AddWithValue("@items", txtItem.Text)
                        .Parameters.AddWithValue("@contact", txtContact.Text)
                        .Parameters.AddWithValue("@email", txtEmail.Text)
                        .Parameters.AddWithValue("@id", lblId.Text)
                        .ExecuteNonQuery()
                    End With

                    Dim activity As String = "UPDATED DONATION : " & txtFullname.Text & " , " & cbxDonation.Text & " , " & txtQty.Text & " , " & txtItem.Text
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
                    f.setAlert("Updated Donation", "Donation has been successfully updated", frmMessageBox.alertTypeEnum.Success)

                    With frmDonationsList
                        .LoadRecord()
                    End With
                    clear()

                    Me.Close()
                Catch ex As Exception
                    cn.Close()
                    MsgBox("Error: " & ex.Message)
                End Try
            End If

        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Sub clear()
        txtFullname.ResetText()
        cbxDonation.SelectedIndex = -1
        txtQty.ResetText()
        txtItem.ResetText()
        txtContact.ResetText()
        txtEmail.ResetText()
    End Sub
    Private Sub frmDonations_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadDonation()
    End Sub


    Sub LoadDonation()
        cbxDonation.Items.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tbldonationtype ORDER BY donation ASC", cn)
        dr = cm.ExecuteReader
        While dr.Read
            cbxDonation.Items.Add(dr.Item("donation").ToString)
        End While
        dr.Close()
        cn.Close()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQty.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If

        If e.KeyChar = "." AndAlso txtQty.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtContact_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtContact.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

End Class