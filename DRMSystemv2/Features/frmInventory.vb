Imports MySql.Data.MySqlClient
Public Class frmInventory
    Private Sub frmInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadInventory()
    End Sub
    Sub LoadInventory()
        cbxInventory.Items.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblinventorytype ORDER BY inventory ASC", cn)
        dr = cm.ExecuteReader
        While dr.Read
            cbxInventory.Items.Add(dr.Item("inventory").ToString)
        End While
        dr.Close()
        cn.Close()
    End Sub
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        clear()
        Me.Close()
    End Sub
    Sub clear()
        cbxInventory.SelectedIndex = -1
        txtQty.ResetText()
        txtItem.ResetText()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        lblQtyError.Text = ""

        If Not IsNumeric(txtQty.Text) OrElse Convert.ToDecimal(txtQty.Text) < 0 Then
            MsgBox("Please enter a valid amount. Amount cannot be negative.", vbExclamation)
            txtQty.Focus()
            Exit Sub
        End If
        If txtQty.Text = "" Or txtItem.Text = "" Or cbxInventory.SelectedIndex = -1 Then
            MsgBox("Please fill in all required fields.", vbExclamation)
            Return
        End If

        If MsgBox("Are you sure you want to save this inventory record?", vbYesNo + vbQuestion, "Save Inventory") = vbYes Then
            Try
                cn.Open()

                cm = New MySqlCommand("INSERT INTO tblinventory (items, type, qty, movement_type, date) 
                               VALUES (@items, @type, @qty, @movement_type, @date)", cn)
                With cm
                    .Parameters.AddWithValue("@items", txtItem.Text)
                    .Parameters.AddWithValue("@type", cbxInventory.SelectedItem.ToString())
                    .Parameters.AddWithValue("@qty", txtQty.Text)
                    .Parameters.AddWithValue("@movement_type", "IN")
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "SAVED INVENTORY : " & txtItem.Text & " , " & cbxInventory.Text & " , " & txtQty.Text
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
                f.setAlert("New Inventory", "Inventory has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                With frmInventoryList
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
        If txtQty.Text = "" Or txtItem.Text = "" Or cbxInventory.SelectedIndex = -1 Then
            MsgBox("Please fill in all required fields.", vbExclamation)
            Return
        End If

        If Not IsNumeric(txtQty.Text) OrElse Convert.ToDecimal(txtQty.Text) < 0 Then
            MsgBox("Please enter a valid amount. Amount cannot be negative.", vbExclamation)
            txtQty.Focus()
            Exit Sub
        End If

        If MsgBox("Are you sure you want to update this inventory record?", vbYesNo + vbQuestion, "Update Inventory") = vbYes Then
            Try

                cn.Open()

                cm = New MySqlCommand("UPDATE tblinventory SET 
                                   items = @items, 
                                   type = @type, 
                                   qty = @qty, 
                                   movement_type = @movement_type, 
                                   date = @date 
                                   WHERE id = @id", cn)
                With cm
                    .Parameters.AddWithValue("@items", txtItem.Text)
                    .Parameters.AddWithValue("@type", cbxInventory.SelectedItem.ToString())
                    .Parameters.AddWithValue("@qty", txtQty.Text)
                    .Parameters.AddWithValue("@movement_type", "IN")
                    .Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"))
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With

                Dim activity As String = "UPDATED INVENTORY : " & txtItem.Text & " , " & cbxInventory.Text & " , " & txtQty.Text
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
                f.setAlert("Inventory Updated", "Inventory record has been successfully updated", frmMessageBox.alertTypeEnum.Success)

                With frmInventoryList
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

End Class