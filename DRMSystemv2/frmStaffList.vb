Imports MySql.Data.MySqlClient
Public Class frmStaffList
    Private Sub frmStaffList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()
        DataGridView1.DefaultCellStyle.Font = myFont
    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()

        cn.Open()
        cm = New MySqlCommand("SELECT s.id, 
                              CONCAT(s.firstname, ' ', s.lastname) AS fullname, 
                              s.firstname, 
                              s.middlename, 
                              s.lastname, 
                              s.age, 
                              s.birthdate, 
                              s.gender, 
                              s.role, 
                              s.other, 
                              s.image, 
                              s.status, 
                              s.contact, 
                              s.username, 
                              s.password 
                           FROM tblstaff s 
                           ORDER BY s.id", cn)

        dr = cm.ExecuteReader()
        While dr.Read
            i += 1

            Dim image As Byte() = If(dr.IsDBNull(dr.GetOrdinal("image")) OrElse CType(dr.Item("image"), Byte()).Length = 0,
                                     System.IO.File.ReadAllBytes(".\no-image.png"),
                                     CType(dr.Item("image"), Byte()))
            i += 1
            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("fullname").ToString(),
                               dr.Item("firstname").ToString(),
                               dr.Item("middlename").ToString(),
                               dr.Item("lastname").ToString(),
                               dr.Item("age").ToString(),
                               dr.Item("gender").ToString(),
                               dr.Item("birthdate").ToString(),
                               dr.Item("role").ToString(),
                               If(dr.Item("other") Is DBNull.Value, String.Empty, dr.Item("other").ToString()),
                               dr.Item("status").ToString(),
                               image,
                               If(dr.Item("contact") Is DBNull.Value, String.Empty, dr.Item("contact").ToString()),
                               If(dr.Item("username") Is DBNull.Value, String.Empty, dr.Item("username").ToString()),
                               If(dr.Item("password") Is DBNull.Value, String.Empty, dr.Item("password").ToString()))
        End While

        dr.Close()
        cn.Close()

        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 100
        Next
        Dim imageColumn = DirectCast(DataGridView1.Columns("Column6"), DataGridViewImageColumn)
        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
        imageColumn.Width = 100
    End Sub


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub


    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim i As Integer
        DataGridView1.Rows.Clear()

        cn.Open()
        cm = New MySqlCommand("SELECT s.id, 
                                  CONCAT(s.firstname, ' ', s.lastname) AS fullname, 
                                  s.firstname, 
                                  s.middlename, 
                                  s.lastname, 
                                  s.age, 
                                  s.birthdate, 
                                  s.gender, 
                                  s.role, 
                                  s.other, 
                                  s.image, 
                                  s.status, 
                                  s.contact, 
                                  s.username, 
                                  s.password 
                           FROM tblstaff s 
                           WHERE CONCAT(s.id, ' ', s.firstname, ' ', IFNULL(s.middlename, ''), ' ', s.lastname, ' ', s.age, 
                           ' ', s.gender, ' ', s.birthdate, ' ', s.role, ' ', IFNULL(s.other, ''), ' ', s.status) 
                           LIKE @searchText 
                           ORDER BY s.id", cn)
        cm.Parameters.AddWithValue("@searchText", "%" & txtSearch.Text & "%")
        dr = cm.ExecuteReader()

        While dr.Read
            i += 1

            ' Handle image retrieval with a default image if DBNull or empty
            Dim image As Byte()
            If dr.IsDBNull(dr.GetOrdinal("image")) OrElse CType(dr.Item("image"), Byte()).Length = 0 Then
                ' Use absolute path to ensure the image is found, adjust this path if needed
                Dim defaultImagePath As String = System.IO.Path.Combine(Application.StartupPath, "no-image.png")
                image = System.IO.File.ReadAllBytes(defaultImagePath)
            Else
                image = CType(dr.Item("image"), Byte())
            End If

            ' Add row to DataGridView with image
            DataGridView1.Rows.Add(i,
                                   dr.Item("id").ToString(),
                                   dr.Item("fullname").ToString(),
                                   dr.Item("firstname").ToString(),
                                   dr.Item("middlename").ToString(),
                                   dr.Item("lastname").ToString(),
                                   dr.Item("age").ToString(),
                                   dr.Item("gender").ToString(),
                                   dr.Item("birthdate").ToString(),
                                   dr.Item("role").ToString(),
                                   If(dr.Item("other") Is DBNull.Value, String.Empty, dr.Item("other").ToString()),
                                   dr.Item("status").ToString(),
                                   image,
                                   If(dr.Item("contact") Is DBNull.Value, String.Empty, dr.Item("contact").ToString()),
                                   If(dr.Item("username") Is DBNull.Value, String.Empty, dr.Item("username").ToString()),
                                   If(dr.Item("password") Is DBNull.Value, String.Empty, dr.Item("password").ToString()))
        End While

        dr.Close()
        cn.Close()

        ' Set row height for better display of images
        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 100
        Next

        ' Set image column layout and width
        Dim imageColumn = DirectCast(DataGridView1.Columns("Column6"), DataGridViewImageColumn)
        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
        imageColumn.Width = 100
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With frmStaff
            .btnSave.Visible = True
            .btnUpdate.Visible = False
            .Show()
        End With
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name

        If colName = "colEdit" Then
            With frmStaff
                Dim staffId As Integer = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

                cn.Open()
                cm = New MySqlCommand("SELECT id, firstname, middlename, lastname, age, gender, birthdate, role, other, image, contact, username, password,status,position,question,answer,attended
                           FROM tblstaff WHERE id = @staffId", cn)
                cm.Parameters.AddWithValue("@staffId", staffId)

                dr = cm.ExecuteReader()
                dr.Read()

                If dr.HasRows Then
                    .lblId.Text = dr.Item("id").ToString()
                    .txtFirstname.Text = dr.Item("firstname").ToString()
                    .txtMiddlename.Text = dr.Item("middlename").ToString()
                    .txtLastname.Text = dr.Item("lastname").ToString()

                    .txtAge.Text = dr.Item("age").ToString()
                    .cbxGender.Text = dr.Item("gender").ToString()
                    .dtpBirthdate.Value = Convert.ToDateTime(dr.Item("birthdate"))
                    .cbxRole.Text = dr.Item("role").ToString()

                    ' Address splitting
                    Dim fullAddress As String = dr.Item("other").ToString()
                    Dim addressParts As String() = fullAddress.Split(","c) ' Split the address by commas

                    ' Check if there are enough parts to fill all address fields
                    If addressParts.Length >= 4 Then
                        .txtStreet.Text = addressParts(0).Trim() ' Street
                        .txtBarangay.Text = addressParts(1).Trim() ' Barangay
                        .txtMunicipality.Text = addressParts(2).Trim() ' Municipality
                        .txtCity.Text = addressParts(3).Trim() ' City
                    End If

                    .txtContact.Text = dr.Item("contact").ToString()
                    .txtUsername.Text = dr.Item("username").ToString()
                    .txtPassword.Text = dr.Item("password").ToString()
                    .txtPosition.Text = dr.Item("position").ToString()
                    .cbxQuestion.Text = dr.Item("question").ToString()
                    .txtAnswer.Text = dr.Item("answer").ToString()
                    .txtAttended.Text = dr.Item("attended").ToString()
                    .lblImage.Visible = False

                    If Not IsDBNull(dr.Item("image")) Then
                        Dim arrImage() As Byte = CType(dr.Item("image"), Byte())
                        If arrImage IsNot Nothing AndAlso arrImage.Length > 0 Then
                            Dim mstream As New System.IO.MemoryStream(arrImage)
                            .PictureBox1.Image = System.Drawing.Image.FromStream(mstream)
                        Else
                            .PictureBox1.Image = System.Drawing.Image.FromFile(".\no-image.png")
                        End If
                    Else
                        .PictureBox1.Image = System.Drawing.Image.FromFile(".\no-image.png")
                    End If

                End If

                dr.Close()
                cn.Close()
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With
        ElseIf colName = "colView" Then
            With frmStaffView
                Dim staffId As Integer = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

                cn.Open()
                cm = New MySqlCommand("SELECT id, firstname, middlename, lastname, age, gender, birthdate, role, other, image, contact, username, password,status
                           FROM tblstaff WHERE id = @staffId", cn)
                cm.Parameters.AddWithValue("@staffId", staffId)

                dr = cm.ExecuteReader()
                dr.Read()

                If dr.HasRows Then
                    .lblId.Text = dr.Item("id").ToString()
                    .txtFirstname.Text = dr.Item("firstname").ToString()
                    .txtMiddlename.Text = dr.Item("middlename").ToString()
                    .txtLastname.Text = dr.Item("lastname").ToString()

                    .txtAge.Text = dr.Item("age").ToString()
                    .txtGender.Text = dr.Item("gender").ToString()
                    .txtBdate.Text = Convert.ToDateTime(dr.Item("birthdate"))
                    .txtRole.Text = dr.Item("role").ToString()
                    .txtAddress.Text = dr.Item("other").ToString()
                    .txtContact.Text = dr.Item("contact").ToString()
                    .txtUsername.Text = dr.Item("username").ToString()
                    .txtPassword.Text = dr.Item("password").ToString()
                    .txtStatus.Text = dr.Item("status").ToString()

                    If Not IsDBNull(dr.Item("image")) Then
                        Dim arrImage() As Byte = CType(dr.Item("image"), Byte())
                        If arrImage IsNot Nothing AndAlso arrImage.Length > 0 Then
                            Dim mstream As New System.IO.MemoryStream(arrImage)
                            .PictureBox1.Image = System.Drawing.Image.FromStream(mstream)
                        Else
                            .PictureBox1.Image = System.Drawing.Image.FromFile(".\no-image.png")
                        End If
                    Else
                        .PictureBox1.Image = System.Drawing.Image.FromFile(".\no-image.png")
                    End If

                End If

                dr.Close()
                cn.Close()
                .ShowDialog()
            End With

        ElseIf colName = "colDelete" Then
            If (MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes) Then
                cn.Open()

                Dim activity As String = "DELETED STAFF : " & DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString()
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

                cm = New MySqlCommand("DELETE FROM tblstaff WHERE id = @id", cn)
                cm.Parameters.AddWithValue("@id", DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString())
                cm.ExecuteNonQuery()
                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox
                f.setAlert("Staff", "Record has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)
                LoadRecord()
            End If
        ElseIf colName = "colReset" Then
            If (MsgBox("Are you sure you want to reset password of this record?", vbYesNo + vbQuestion) = vbYes) Then
                With frmNewPassword
                    .lblId2.Text = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()
                    .Show()
                End With
            End If
        End If
    End Sub



    Private Sub cbxSort_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSort.SelectedIndexChanged
        Dim i As Integer
        DataGridView1.Rows.Clear()

        cn.Open()

        Dim query As String = "SELECT s.id, 
                                  CONCAT(s.firstname, ' ', s.lastname) AS fullname, 
                                  s.firstname, 
                                  s.middlename, 
                                  s.lastname, 
                                  s.age, 
                                  s.birthdate, 
                                  s.gender, 
                                  s.role, 
                                  s.other, 
                                  s.image, 
                                  s.status, 
                                  s.contact, 
                                  s.username, 
                                  s.password, 
                                  s.created_at 'date_added' 
                           FROM tblstaff s 
                           WHERE CONCAT(s.id, ' ', s.firstname, ' ', IFNULL(s.middlename, ''), ' ', s.lastname, ' ', s.age, 
                           ' ', s.gender, ' ', s.birthdate, ' ', s.role, ' ', IFNULL(s.other, ''), ' ', s.status) 
                           LIKE @searchText"

        Select Case cbxSort.SelectedItem.ToString()
            Case "Ascending"
                query &= " ORDER BY s.firstname ASC, s.lastname ASC"
            Case "Descending"
                query &= " ORDER BY s.firstname DESC, s.lastname DESC"
            Case "Newest to Oldest"
                query &= " ORDER BY s.created_at DESC"
            Case "Oldest to Newest"
                query &= " ORDER BY s.created_at ASC"
        End Select

        cm = New MySqlCommand(query, cn)
        cm.Parameters.AddWithValue("@searchText", "%" & txtSearch.Text & "%")
        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            Dim image As Byte()
            If dr.IsDBNull(dr.GetOrdinal("image")) OrElse CType(dr.Item("image"), Byte()).Length = 0 Then
                Dim defaultImagePath As String = System.IO.Path.Combine(Application.StartupPath, "no-image.png")
                image = System.IO.File.ReadAllBytes(defaultImagePath)
            Else
                image = CType(dr.Item("image"), Byte())
            End If

            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("fullname").ToString(),
                               dr.Item("firstname").ToString(),
                               dr.Item("middlename").ToString(),
                               dr.Item("lastname").ToString(),
                               dr.Item("age").ToString(),
                               dr.Item("gender").ToString(),
                               dr.Item("birthdate").ToString(),
                               dr.Item("role").ToString(),
                               If(dr.Item("other") Is DBNull.Value, String.Empty, dr.Item("other").ToString()),
                               dr.Item("status").ToString(),
                               image,
                               If(dr.Item("contact") Is DBNull.Value, String.Empty, dr.Item("contact").ToString()),
                               If(dr.Item("username") Is DBNull.Value, String.Empty, dr.Item("username").ToString()),
                               If(dr.Item("password") Is DBNull.Value, String.Empty, dr.Item("password").ToString()))
        End While

        dr.Close()
        cn.Close()

        For i = 0 To DataGridView1.Rows.Count - 1
            Dim r As DataGridViewRow = DataGridView1.Rows(i)
            r.Height = 100
        Next

        Dim imageColumn = DirectCast(DataGridView1.Columns("Column6"), DataGridViewImageColumn)
        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
        imageColumn.Width = 100
    End Sub


End Class