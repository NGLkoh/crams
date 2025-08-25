Imports MySql.Data.MySqlClient
Public Class frmProgram

    Private Sub frmProgram_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Connection()
        LoadAbuse()

    End Sub
    Sub LoadAbuse()
        cbxAbuse.Items.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT * FROM tblabuse ORDER BY abuse ASC", cn)
        dr = cm.ExecuteReader
        While dr.Read
            cbxAbuse.Items.Add(dr.Item("abuse").ToString)
        End While
        dr.Close()
        cn.Close()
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
            If txtFirstname.Text = String.Empty Then
                MsgBox("Please input First Name!", vbCritical)
                txtFirstname.Focus()
                Return
            ElseIf txtLastname.Text = String.Empty Then
                MsgBox("Please input Last Name!", vbCritical)
                txtLastname.Focus()
                Return
            ElseIf cbxGender.Text = String.Empty Then
                MsgBox("Please select Gender!", vbCritical)
                cbxGender.Focus()
                Return
            ElseIf dtpBirthdate.Text = String.Empty Then
                MsgBox("Please select Birthdate!", vbCritical)
                dtpBirthdate.Focus()
                Return
            ElseIf txtAge.Text = String.Empty Then
                MsgBox("Please input Age!", vbCritical)
                txtAge.Focus()
                Return
            ElseIf txtStreet.Text = String.Empty Then
                MsgBox("Please input Address!", vbCritical)
                txtStreet.Focus()
                Return
            ElseIf cbxAbuse.Text = String.Empty Then
                MsgBox("Please select Abuse category!", vbCritical)
                cbxAbuse.Focus()
                Return
            End If

            ' Concatenate address components with commas
            Dim fullAddress As String = txtStreet.Text & ", " & txtBarangay.Text & ", " & txtMunicipality.Text & ", " & txtCity.Text

            ' Check if discharge date is valid
            If dtpDischarge.Value.Date < dtpAdmission.Value.Date Then
                MsgBox("Discharge date cannot be earlier than the admission date.", vbCritical)
                dtpDischarge.Focus()
                Return
            End If

            Dim arrImage() As Byte = Nothing
            If Not PictureBox1.Image Is Nothing Then
                Dim filesize As UInt32
                Dim mstream As New System.IO.MemoryStream
                PictureBox1.Image.Save(mstream, System.Drawing.Imaging.ImageFormat.Jpeg)
                arrImage = mstream.GetBuffer
                filesize = mstream.Length
                mstream.Close()
            End If

            If (MsgBox("Are you sure you want to save this record?", vbYesNo + vbQuestion, "Save Record") = vbYes) Then
                cn.Open()

                Try
                    cm = New MySqlCommand("INSERT INTO tblparticipants (firstname, middlename, lastname, gender, birthdate, age, address, category, date_admission, date_discharge, prepetrator, abuse, image, status) 
                                       VALUES (@firstname, @middlename, @lastname, @gender, @birthdate, @age, @address, @category, @date_admission, @date_discharge, @prepetrator, @abuse, @image, @status)", cn)

                    With cm
                        .Parameters.AddWithValue("@firstname", txtFirstname.Text)
                        .Parameters.AddWithValue("@middlename", If(String.IsNullOrEmpty(txtMiddlename.Text), DBNull.Value, txtMiddlename.Text))
                        .Parameters.AddWithValue("@lastname", txtLastname.Text)
                        .Parameters.AddWithValue("@gender", cbxGender.Text)
                        .Parameters.AddWithValue("@birthdate", dtpBirthdate.Value.ToString("yyyy-MM-dd"))
                        .Parameters.AddWithValue("@age", Convert.ToInt32(txtAge.Text))
                        .Parameters.AddWithValue("@address", fullAddress)
                        .Parameters.AddWithValue("@category", cbxCategory.Text)
                        .Parameters.AddWithValue("@date_admission", dtpAdmission.Text)
                        .Parameters.AddWithValue("@date_discharge", dtpDischarge.Text)
                        .Parameters.AddWithValue("@prepetrator", If(String.IsNullOrEmpty(txtPrepetrator.Text), DBNull.Value, txtPrepetrator.Text))
                        .Parameters.AddWithValue("@abuse", cbxAbuse.Text)
                        .Parameters.AddWithValue("@image", If(arrImage Is Nothing, DBNull.Value, arrImage))
                        .Parameters.AddWithValue("@status", "active")
                        .ExecuteNonQuery()
                    End With

                    Dim info As String = "CREATED NEW PARTICIPANT RECORD FOR: " & txtFirstname.Text & " " & txtMiddlename.Text & " " & txtLastname.Text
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
                    f.setAlert("New Program Participant", "Record has been successfully saved", frmMessageBox.alertTypeEnum.Success)

                    clear()

                    cn.Close()
                    With frmProgramList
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
        txtStreet.ResetText()
        txtAge.ResetText()
        txtFirstname.ResetText()
        txtMiddlename.ResetText()
        txtLastname.ResetText()
        txtPrepetrator.ResetText()

        cbxAbuse.SelectedIndex = -1
        cbxGender.SelectedIndex = -1
        cbxCategory.SelectedIndex = -1


        dtpAdmission.Value = DateTime.Now
        dtpDischarge.Value = DateTime.Now

        PictureBox1.Image = Nothing
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If txtFirstname.Text = String.Empty Then
                MsgBox("Please input First Name!", vbCritical)
                txtFirstname.Focus()
                Return
            ElseIf txtAge.Text = String.Empty Then
                MsgBox("Please input Age!", vbCritical)
                txtAge.Focus()
                Return
            ElseIf cbxGender.Text = String.Empty Then
                MsgBox("Please select Gender!", vbCritical)
                cbxGender.Focus()
                Return
            ElseIf dtpBirthdate.Text = String.Empty Then
                MsgBox("Please select Birthdate!", vbCritical)
                dtpBirthdate.Focus()
                Return
            ElseIf txtStreet.Text = String.Empty Then
                MsgBox("Please input Address!", vbCritical)
                txtStreet.Focus()
                Return
            ElseIf cbxAbuse.Text = String.Empty Then
                MsgBox("Please select Abuse category!", vbCritical)
                cbxAbuse.Focus()
                Return
            End If

            ' Concatenate the address components with commas
            Dim fullAddress As String = txtStreet.Text & ", " & txtBarangay.Text & ", " & txtMunicipality.Text & ", " & txtCity.Text

            ' Check if discharge date is valid
            If dtpDischarge.Value.Date < dtpAdmission.Value.Date Then
                MsgBox("Discharge date cannot be earlier than the admission date.", vbCritical)
                dtpDischarge.Focus()
                Return
            End If

            Dim arrImage() As Byte = Nothing
            If Not PictureBox1.Image Is Nothing Then
                Dim filesize As UInt32
                Dim mstream As New System.IO.MemoryStream
                PictureBox1.Image.Save(mstream, System.Drawing.Imaging.ImageFormat.Jpeg)
                arrImage = mstream.GetBuffer
                filesize = mstream.Length
                mstream.Close()
            End If
            Dim age As Integer = Convert.ToInt32(txtAge.Text)

            If (MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion, "Update Record") = vbYes) Then
                cn.Open()

                Try
                    cm = New MySqlCommand("UPDATE tblparticipants 
                                       SET firstname = @firstname, middlename = @middlename, lastname = @lastname, gender = @gender, birthdate = @birthdate, age = @age, address = @address, 
                                           category = @category, date_admission = @date_admission, date_discharge = @date_discharge, prepetrator = @prepetrator, abuse = @abuse, 
                                           image = @image, status = @status
                                       WHERE id = @id", cn)

                    With cm
                        .Parameters.AddWithValue("@firstname", txtFirstname.Text)
                        .Parameters.AddWithValue("@middlename", If(String.IsNullOrEmpty(txtMiddlename.Text), DBNull.Value, txtMiddlename.Text))
                        .Parameters.AddWithValue("@lastname", txtLastname.Text)
                        .Parameters.AddWithValue("@gender", cbxGender.Text)
                        .Parameters.AddWithValue("@birthdate", dtpBirthdate.Value.ToString("yyyy-MM-dd"))
                        .Parameters.AddWithValue("@age", age) ' Use the age as an integer
                        .Parameters.AddWithValue("@address", fullAddress) ' Use the concatenated address here
                        .Parameters.AddWithValue("@category", cbxCategory.Text)
                        .Parameters.AddWithValue("@date_admission", dtpAdmission.Text)
                        .Parameters.AddWithValue("@date_discharge", dtpDischarge.Text)
                        .Parameters.AddWithValue("@prepetrator", If(String.IsNullOrEmpty(txtPrepetrator.Text), DBNull.Value, txtPrepetrator.Text))
                        .Parameters.AddWithValue("@abuse", cbxAbuse.Text)
                        .Parameters.AddWithValue("@image", If(arrImage Is Nothing, DBNull.Value, arrImage))
                        .Parameters.AddWithValue("@status", "active")
                        .Parameters.AddWithValue("@id", lblId.Text) ' Use the ID of the record to update
                        .ExecuteNonQuery()
                    End With

                    Dim info As String = "UPDATED PARTICIPANT RECORD FOR: " & txtFirstname.Text & " " & txtMiddlename.Text & " " & txtLastname.Text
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
                    f.setAlert("Updated Program Participant", "Record has been successfully updated", frmMessageBox.alertTypeEnum.Success)

                    clear()

                    cn.Close()

                    With frmProgramList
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

    Private Sub cbxCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxCategory.SelectedIndexChanged
        If cbxCategory.Text = "IN-HOUSE" Then
            dtpDischarge.Enabled = False
            dtpDischarge.Value = DateTime.Now
        ElseIf cbxCategory.Text = "AFTERCARE" Then
            dtpDischarge.Enabled = True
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
End Class