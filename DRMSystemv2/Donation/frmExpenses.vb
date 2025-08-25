Imports MySql.Data.MySqlClient
Public Class frmExpenses
    Private Sub frmExpenses_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validations
        If txtFullname.Text.Trim() = "" Or txtPurpose.Text.Trim() = "" Or txtAmount.Text.Trim() = "" Then
            MsgBox("Please fill in all fields.", vbExclamation)
            Exit Sub
        End If

        If Not IsNumeric(txtAmount.Text) OrElse Convert.ToDecimal(txtAmount.Text) < 0 Then
            MsgBox("Amount must be a valid number and not negative.", vbExclamation)
            txtAmount.Focus()
            Exit Sub
        End If

        If MsgBox("Are you sure you want to save this expense record?", vbYesNo + vbQuestion, "Save Expense") = vbYes Then
            Try
                cn.Open()
                cm = New MySqlCommand("INSERT INTO tblexpenses (name, purpose, amount, moded, date) 
                                       VALUES (@name, @purpose, @amount, @moded, @date)", cn)
                With cm
                    .Parameters.AddWithValue("@name", txtFullname.Text.Trim())
                    .Parameters.AddWithValue("@purpose", txtPurpose.Text.Trim())
                    .Parameters.AddWithValue("@amount", Convert.ToDecimal(txtAmount.Text))
                    .Parameters.AddWithValue("@moded", "OUT")
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .ExecuteNonQuery()
                End With

                ' Save log to tblhistory
                Dim activity As String = "SAVED EXPENSE : " & txtFullname.Text.Trim() & " - " & txtPurpose.Text.Trim() & " - " & txtAmount.Text.Trim() & " (" & "OUT" & ")"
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
                f.setAlert("Expenses", "Record successfully saved", frmMessageBox.alertTypeEnum.Success)

                clear()
                Me.Close()

            Catch ex As Exception
                cn.Close()
                MsgBox("Error saving expense: " & ex.Message, vbCritical)
            End Try
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If lblId.Text = "" Then
            MsgBox("No record selected to update.", vbExclamation)
            Exit Sub
        End If

        If txtFullname.Text.Trim() = "" Or txtPurpose.Text.Trim() = "" Or txtAmount.Text.Trim() = "" Then
            MsgBox("Please fill in all fields.", vbExclamation)
            Exit Sub
        End If

        If Not IsNumeric(txtAmount.Text) OrElse Convert.ToDecimal(txtAmount.Text) < 0 Then
            MsgBox("Amount must be a valid number and not negative.", vbExclamation)
            txtAmount.Focus()
            Exit Sub
        End If

        If MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Expense") = vbYes Then
            Try
                cn.Open()
                cm = New MySqlCommand("UPDATE tblexpenses SET name=@name, purpose=@purpose, amount=@amount, moded=@moded, date=@date 
                                       WHERE id=@id", cn)
                With cm
                    .Parameters.AddWithValue("@name", txtFullname.Text.Trim())
                    .Parameters.AddWithValue("@purpose", txtPurpose.Text.Trim())
                    .Parameters.AddWithValue("@amount", Convert.ToDecimal(txtAmount.Text))
                    .Parameters.AddWithValue("@moded", "OUT")
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                ' Log history
                Dim activity As String = "UPDATED EXPENSE : " & txtFullname.Text.Trim() & " - " & txtPurpose.Text.Trim() & " - " & txtAmount.Text.Trim() & " (" & "OUT" & ")"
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
                f.setAlert("Expenses", "Record successfully saved", frmMessageBox.alertTypeEnum.Edit)

                clear()
                Me.Close()
            Catch ex As Exception
                cn.Close()
                MsgBox("Error updating expense: " & ex.Message, vbCritical)
            End Try
        End If
    End Sub
    Sub clear()
        txtFullname.Clear()
        txtPurpose.Clear()
        txtAmount.Clear()
        dtpDate.Value = Date.Now
        lblId.Text = ""
        btnSave.Visible = True
        btnUpdate.Visible = False
    End Sub
End Class