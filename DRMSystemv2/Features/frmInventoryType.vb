Imports MySql.Data.MySqlClient

Public Class frmInventoryType
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub clear()
        txtInventory.ResetText()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtInventory.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If

            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, "Save Record") = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("INSERT INTO tblinventorytype(inventory) VALUES(@inventory)", cn)
                With cm
                    .Parameters.AddWithValue("@inventory", txtInventory.Text)
                    .ExecuteNonQuery()
                End With
                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("New Inventory Type", "Inventory has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                With frmInventoryTypeList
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

    Private Sub frmInventoryType_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If txtInventory.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If

            If (MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Record") = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("UPDATE tblinventorytype SET inventory = @inventory WHERE id = @id", cn)
                With cm
                    .Parameters.AddWithValue("@inventory", txtInventory.Text)
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With
                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Inventory Type Updated", "Inventory has been successfully updated", frmMessageBox.alertTypeEnum.Edit)

                With frmInventoryTypeList
                    .LoadRecord()
                End With

                clear()
                Me.Close()
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message & vbCrLf & "StackTrace: " & ex.StackTrace, vbCritical)
        End Try
    End Sub
End Class
