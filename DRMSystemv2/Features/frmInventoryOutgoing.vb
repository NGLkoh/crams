Imports MySql.Data.MySqlClient
Public Class frmInventoryOutgoing

    Private Sub frmInventoryOutgoing_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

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

                cm = New MySqlCommand("INSERT INTO tblinventory (items, type, date, qty, movement_type) 
                               VALUES (@items, @type, @date, @qty, @movement_type)", cn)

                With cm
                    .Parameters.AddWithValue("@items", txtItem.Text)
                    .Parameters.AddWithValue("@type", txtCategory.Text)
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@qty", txtMinusQuantity.Text)
                    .Parameters.AddWithValue("@movement_type", "OUT")
                    .ExecuteNonQuery()
                End With

                cm = New MySqlCommand("UPDATE tblinventory 
                               SET qty = qty - @minusQty 
                               WHERE id = @id AND movement_type = 'IN'", cn)

                With cm
                    .Parameters.AddWithValue("@minusQty", txtMinusQuantity.Text)
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "OUTGOING INVENTORY : " & txtItem.Text & " , " & txtCategory.Text & " , " & txtMinusQuantity.Text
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
                f.setAlert("Inventory", "Outgoing inventory has been recorded and quantity updated.", frmMessageBox.alertTypeEnum.Success)

                frmInventoryList.LoadRecord()
                clear()
                Me.Close()

            Catch ex As Exception
                cn.Close()
                MsgBox("Error: " & ex.Message, vbCritical)
            End Try
        End If

    End Sub
    Sub clear()
        lblId.ResetText()
        txtCategory.ResetText()
        txtItem.ResetText()
        txtMinusQuantity.ResetText()
        txtQty.ResetText()
    End Sub
End Class