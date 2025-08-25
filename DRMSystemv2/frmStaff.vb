Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class frmStaff

    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hashBytes As Byte() = sha256.ComputeHash(bytes)
            Dim sb As New StringBuilder()
            For Each b In hashBytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function
    Private Sub frmStaff_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        OpenFileDialog1.ShowDialog()
    End Sub

    Private Sub OpenFileDialog1_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk
        PictureBox1.ImageLocation = OpenFileDialog1.FileName
        lblImage.Visible = False
    End Sub


    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        PictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtFirstname.Text = String.Empty Or txtAge.Text = String.Empty Or cbxGender.Text = String.Empty Or dtpBirthdate.Text = String.Empty Or cbxRole.Text = String.Empty Then
                MsgBox("Please input all required data!", vbCritical)
                Return
            End If

            Dim arrImage() As Byte = Nothing
            If PictureBox1.Image IsNot Nothing Then
                Dim mstream As New System.IO.MemoryStream
                PictureBox1.Image.Save(mstream, System.Drawing.Imaging.ImageFormat.Jpeg)
                arrImage = mstream.ToArray()
                mstream.Close()
            End If

            Dim fullAddress As String = txtStreet.Text & ", " & txtBarangay.Text & ", " & txtMunicipality.Text & ", " & txtCity.Text

            Dim middlename As Object = If(String.IsNullOrEmpty(txtMiddlename.Text), DBNull.Value, txtMiddlename.Text)
            Dim username As Object = If(String.IsNullOrEmpty(txtUsername.Text), DBNull.Value, txtUsername.Text)
            Dim password As Object = If(String.IsNullOrEmpty(txtPassword.Text), DBNull.Value, txtPassword.Text)
            Dim question As Object = If(String.IsNullOrEmpty(cbxQuestion.Text), DBNull.Value, cbxQuestion.Text)
            Dim answer As Object = If(String.IsNullOrEmpty(txtAnswer.Text), DBNull.Value, txtAnswer.Text)
            Dim attended As Object = If(String.IsNullOrEmpty(txtAttended.Text), DBNull.Value, txtAttended.Text)

            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, "Save Record") = vbYes) Then
                cn.Open()

                Try
                    cm = New MySqlCommand("INSERT INTO tblstaff (firstname, middlename, lastname, age, gender, birthdate, role, other, image, status, contact, username, password, position, question, answer, attended) 
                                       VALUES (@firstname, @middlename, @lastname, @age, @gender, @birthdate, @role, @other, @image, @status, @contact, @username, @password, @position, @question, @answer, @attended)", cn)
                    With cm
                        .Parameters.AddWithValue("@firstname", txtFirstname.Text)
                        .Parameters.AddWithValue("@middlename", middlename)
                        .Parameters.AddWithValue("@lastname", txtLastname.Text)
                        .Parameters.AddWithValue("@age", Convert.ToInt32(txtAge.Text))
                        .Parameters.AddWithValue("@gender", cbxGender.Text)
                        .Parameters.AddWithValue("@birthdate", dtpBirthdate.Value.ToString("yyyy-MM-dd"))
                        .Parameters.AddWithValue("@role", cbxRole.Text)
                        .Parameters.AddWithValue("@other", fullAddress)
                        .Parameters.AddWithValue("@image", If(arrImage Is Nothing, DBNull.Value, arrImage))
                        .Parameters.AddWithValue("@status", "ACTIVE")
                        .Parameters.AddWithValue("@contact", txtContact.Text)
                        .Parameters.AddWithValue("@username", username)
                        .Parameters.AddWithValue("@password", If(password Is DBNull.Value, DBNull.Value, HashPassword(password)))
                        .Parameters.AddWithValue("@position", txtPosition.Text)
                        .Parameters.AddWithValue("@question", question)
                        .Parameters.AddWithValue("@answer", answer)
                        .Parameters.AddWithValue("@attended", attended)
                        .ExecuteNonQuery()
                    End With
                    Dim info As String = "CREATED NEW STAFF RECORD FOR: " & txtFirstname.Text & " " & txtMiddlename.Text & " " & txtLastname.Text
                    Dim sdates As String = Now.ToString("yyyy-MM-dd")
                    Dim stimes As String = Now.ToLongTimeString
                    cm = New MySqlCommand("INSERT INTO tblhistory(user_id, activity, sdate, stime) 
                                       VALUES(@user_id, @activity, @sdate, @stime)", cn)
                    With cm
                        .Parameters.AddWithValue("@user_id", str_id)
                        .Parameters.AddWithValue("@activity", info)
                        .Parameters.AddWithValue("@sdate", sdates)
                        .Parameters.AddWithValue("@stime", stimes)
                        .ExecuteNonQuery()
                    End With

                    Dim f As frmMessageBox = New frmMessageBox
                    f.setAlert("New Staff", "Record has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                    clear()

                    cn.Close()

                    With frmStaffList
                        .LoadRecord()
                    End With
                    Me.Close()

                Catch ex As MySqlException
                    MsgBox("MySQL Error: " & ex.Message, vbCritical)
                    cn.Close()
                Catch ex As Exception
                    MsgBox("General Error: " & ex.Message, vbCritical)
                    cn.Close()
                End Try
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub clear()
        txtAge.ResetText()
        txtFirstname.ResetText()
        txtLastname.ResetText()
        txtMiddlename.ResetText()
        txtPassword.ResetText()

        txtStreet.ResetText()
        txtBarangay.ResetText()
        txtMunicipality.ResetText()
        txtCity.ResetText()

        txtAnswer.ResetText()
        txtAttended.ResetText()
        txtContact.ResetText()
        txtPosition.ResetText()
        txtUsername.ResetText()
        cbxGender.SelectedIndex = -1
        cbxRole.SelectedIndex = -1
        PictureBox1.Image = Nothing
    End Sub
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If String.IsNullOrEmpty(txtFirstname.Text) OrElse String.IsNullOrEmpty(txtAge.Text) OrElse String.IsNullOrEmpty(cbxGender.SelectedItem?.ToString()) OrElse String.IsNullOrEmpty(dtpBirthdate.Text) OrElse String.IsNullOrEmpty(cbxRole.SelectedItem?.ToString()) Then
                MsgBox("Please input all required data!", vbCritical)
                Return
            End If

            Dim arrImage() As Byte = Nothing
            If PictureBox1.Image IsNot Nothing Then
                Dim mstream As New System.IO.MemoryStream
                PictureBox1.Image.Save(mstream, System.Drawing.Imaging.ImageFormat.Jpeg)
                arrImage = mstream.ToArray()
                mstream.Close()
            End If

            Dim fullAddress As String = txtStreet.Text & ", " & txtBarangay.Text & ", " & txtMunicipality.Text & ", " & txtCity.Text

            Dim middlename As Object = If(String.IsNullOrEmpty(txtMiddlename.Text), DBNull.Value, txtMiddlename.Text)
            Dim username As Object = If(String.IsNullOrEmpty(txtUsername.Text), DBNull.Value, txtUsername.Text)
            Dim password As Object = If(String.IsNullOrEmpty(txtPassword.Text), DBNull.Value, txtPassword.Text)
            Dim question As Object = If(String.IsNullOrEmpty(cbxQuestion.Text), DBNull.Value, cbxQuestion.Text)
            Dim answer As Object = If(String.IsNullOrEmpty(txtAnswer.Text), DBNull.Value, txtAnswer.Text)
            Dim attended As Object = If(String.IsNullOrEmpty(txtAttended.Text), DBNull.Value, txtAttended.Text)

            If MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Record") = vbYes Then
                cn.Open()

                Try
                    cm = New MySqlCommand("UPDATE tblstaff SET 
                                       firstname = @firstname, 
                                       middlename = @middlename, 
                                       lastname = @lastname, 
                                       age = @age, 
                                       gender = @gender, 
                                       birthdate = @birthdate, 
                                       role = @role, 
                                       other = @other, 
                                       image = @image, 
                                       status = @status, 
                                       contact = @contact, 
                                       username = @username, 
                                       password = @password, 
                                       position = @position, 
                                       question = @question, 
                                       answer = @answer,
                                       attended = @attended 
                                       WHERE id = @id", cn)

                    ' Add parameters
                    With cm
                        .Parameters.AddWithValue("@firstname", txtFirstname.Text)
                        .Parameters.AddWithValue("@middlename", middlename)
                        .Parameters.AddWithValue("@lastname", txtLastname.Text)
                        .Parameters.AddWithValue("@age", Convert.ToInt32(txtAge.Text))
                        .Parameters.AddWithValue("@gender", cbxGender.SelectedItem.ToString())
                        .Parameters.AddWithValue("@birthdate", dtpBirthdate.Value.ToString("yyyy-MM-dd"))
                        .Parameters.AddWithValue("@role", cbxRole.SelectedItem.ToString())
                        .Parameters.AddWithValue("@other", fullAddress)
                        .Parameters.AddWithValue("@image", If(arrImage IsNot Nothing, arrImage, DBNull.Value))
                        .Parameters.AddWithValue("@status", "ACTIVE")
                        .Parameters.AddWithValue("@contact", txtContact.Text)
                        .Parameters.AddWithValue("@username", username)
                        .Parameters.AddWithValue("@password", If(password Is DBNull.Value, DBNull.Value, HashPassword(password.ToString())))
                        .Parameters.AddWithValue("@position", txtPosition.Text)
                        .Parameters.AddWithValue("@question", question)
                        .Parameters.AddWithValue("@answer", answer)
                        .Parameters.AddWithValue("@attended", attended)
                        .Parameters.AddWithValue("@id", lblId.Text)
                        .ExecuteNonQuery()
                    End With

                    Dim info As String = "UPDATED STAFF RECORD FOR: " & txtFirstname.Text & " " & txtMiddlename.Text & " " & txtLastname.Text
                    Dim sdates As String = Now.ToString("yyyy-MM-dd")
                    Dim stimes As String = Now.ToLongTimeString
                    cm = New MySqlCommand("INSERT INTO tblhistory(user_id, activity, sdate, stime) 
                                       VALUES(@user_id, @activity, @sdate, @stime)", cn)
                    With cm
                        .Parameters.AddWithValue("@user_id", str_id)
                        .Parameters.AddWithValue("@activity", info)
                        .Parameters.AddWithValue("@sdate", sdates)
                        .Parameters.AddWithValue("@stime", stimes)
                        .ExecuteNonQuery()
                    End With

                    Dim f As frmMessageBox = New frmMessageBox
                    f.setAlert("Staff Updated", "Record has been successfully updated", frmMessageBox.alertTypeEnum.Success)

                    clear()

                    cn.Close()

                    With frmStaffList
                        .LoadRecord()
                    End With

                    Me.Close()

                Catch ex As MySqlException
                    MsgBox("MySQL Error: " & ex.Message, vbCritical)
                    cn.Close()
                Catch ex As Exception
                    MsgBox("General Error: " & ex.Message, vbCritical)
                    cn.Close()
                End Try
            End If
        Catch ex As Exception
            cn.Close()
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        clear()
        Me.Close()
    End Sub

    Private Sub btnShow_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles btnShow.LinkClicked
        If txtPassword.UseSystemPasswordChar Then
            txtPassword.UseSystemPasswordChar = False
            btnShow.Text = "SHOW"
        Else
            txtPassword.UseSystemPasswordChar = True
            btnShow.Text = "HIDE"
        End If
    End Sub

    Private Sub dtpBirthdate_ValueChanged(sender As Object, e As EventArgs) Handles dtpBirthdate.ValueChanged
        Dim birthdate As DateTime = dtpBirthdate.Value
        Dim today As DateTime = DateTime.Today
        If birthdate > today Then
            MessageBox.Show("The birthdate cannot be in the future.", "Invalid Birthdate", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtAge.Clear()
            Exit Sub
        End If

        Dim age As Integer = today.Year - birthdate.Year

        If birthdate > today.AddYears(-age) Then
            age -= 1
        End If

        txtAge.Text = age.ToString()
    End Sub

    Private Sub txtContact_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtContact.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class