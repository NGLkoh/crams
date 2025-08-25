Imports MySql.Data.MySqlClient
Public Class frmStocks
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtMinusQuantity.Text) Then
            MsgBox("Please enter quantity to deduct.", vbExclamation, "Validation")
            txtMinusQuantity.Focus()
            Exit Sub
        End If

        If Not IsNumeric(txtMinusQuantity.Text) Then
            MsgBox("Quantity must be a valid number.", vbExclamation, "Validation")
            txtMinusQuantity.Focus()
            Exit Sub
        End If

        If Val(txtMinusQuantity.Text) <= 0 Then
            MsgBox("Quantity must be greater than zero.", vbExclamation, "Validation")
            txtMinusQuantity.Focus()
            Exit Sub
        End If

        If Val(txtMinusQuantity.Text) > Val(txtQty.Text) Then
            MsgBox("Cannot deduct more than available quantity.", vbCritical, "Validation")
            txtMinusQuantity.Focus()
            Exit Sub
        End If

        If MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, "Save Donation") = vbYes Then
            Try
                cn.Open()

                cm = New MySqlCommand("INSERT INTO tbldonation (name, type, date, qty, items, movement_type, contact, email) 
                                   VALUES (@name, @type, @date, @qty, @items, @movement_type, @contact, @email)", cn)

                With cm
                    .Parameters.AddWithValue("@name", txtFullname.Text)
                    .Parameters.AddWithValue("@type", txtDonationType.Text)
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@qty", txtMinusQuantity.Text)
                    .Parameters.AddWithValue("@items", txtItem.Text)
                    .Parameters.AddWithValue("@movement_type", "OUT")
                    .Parameters.AddWithValue("@contact", txtContact.Text)
                    .Parameters.AddWithValue("@email", txtEmail.Text)
                    .ExecuteNonQuery()
                End With

                cm = New MySqlCommand("UPDATE tbldonation 
                                   SET qty = qty - @minusQty 
                                   WHERE id = @id AND movement_type = 'IN'", cn)
                With cm
                    .Parameters.AddWithValue("@minusQty", txtMinusQuantity.Text)
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "OUTGOING DONATION : " & txtFullname.Text & " , " & txtDonationType.Text & " , " & txtMinusQuantity.Text & " , " & txtItem.Text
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

                Dim f As New frmMessageBox
                f.setAlert("Donation", "Outgoing donation has been recorded and quantity updated.", frmMessageBox.alertTypeEnum.Success)

                frmDonationsList.LoadRecord()
                clear()
                Me.Close()

            Catch ex As Exception
                cn.Close()
                MsgBox("Error: " & ex.Message, vbCritical)
            End Try
        End If
    End Sub

    Private Sub frmStocks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        clear()
        Me.Close()
    End Sub
    Sub clear()

    End Sub
End Class