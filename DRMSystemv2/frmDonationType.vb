Imports MySql.Data.MySqlClient
Public Class frmDonationType
    Private Sub frmDonationType_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Sub clear()
        txtDonation.ResetText()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtDonation.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If
            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, title) = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("INSERT INTO tbldonationtype(donation) VALUES(@donation)", cn)
                With cm
                    .Parameters.AddWithValue("@donation", txtDonation.Text)
                    .ExecuteNonQuery()
                End With
                cn.Close()
                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("New Donation", "Reports has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                With frmDonationTypeList
                    .LoadRecord()
                End With
                clear()
                Me.Close()
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If txtDonation.Text = "" Then
                MsgBox("Please fill in all required fields.", vbExclamation)
                Return
            End If

            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, title) = vbYes) Then
                cn.Open()
                cm = New MySqlCommand("UPDATE tbldonationtype SET donation=@donation WHERE id = @id", cn)
                With cm
                    .Parameters.AddWithValue("@donation", txtDonation.Text)
                    .Parameters.AddWithValue("@id", lblId.Text)
                    .ExecuteNonQuery()
                End With
                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Donation Type Updated", "Reports have been successfully updated", frmMessageBox.alertTypeEnum.Edit)

                With frmDonationTypeList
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