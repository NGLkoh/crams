Imports MySql.Data.MySqlClient
Public Class frmProgramList
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        With frmProgram
            .btnUpdate.Visible = False
            .btnSave.Visible = True
            .dtpDischarge.Value = DateTime.Now
            '.dtpBirthdate.Value = DateTime.Now
            .clear()
            .Show()
        End With
    End Sub

    Private Sub frmProgramList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadRecord()

        DataGridView1.DefaultCellStyle.Font = myFont
    End Sub
    Sub LoadRecord()
        Dim i As Integer
        DataGridView1.Rows.Clear()
        cn.Open()
        cm = New MySqlCommand("SELECT p.id, CONCAT(p.firstname,' ',p.lastname) as fullname,p.firstname,p.middlename,p.lastname, p.gender, p.birthdate, p.age, p.address, p.category, p.date_admission, p.date_discharge, p.prepetrator, p.abuse, p.image, p.status FROM tblparticipants p ORDER BY p.date_admission DESC", cn)
        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            Dim image As Byte() = If(dr.IsDBNull(dr.GetOrdinal("image")) OrElse CType(dr.Item("image"), Byte()).Length = 0,
                                 System.IO.File.ReadAllBytes(".\no-image.png"),
                                 CType(dr.Item("image"), Byte()))

            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("fullname").ToString(),
                               dr.Item("firstname").ToString(),
                               dr.Item("middlename").ToString(),
                               dr.Item("lastname").ToString(),
                               dr.Item("gender").ToString(),
                               dr.Item("birthdate").ToString(),
                               dr.Item("age").ToString(),
                               dr.Item("address").ToString(),
                               dr.Item("category").ToString(),
                               dr.Item("date_admission").ToString(),
                               dr.Item("date_discharge").ToString(),
                               dr.Item("prepetrator").ToString(),
                               dr.Item("abuse").ToString(),
                               image,
                               dr.Item("status").ToString())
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

        cm = New MySqlCommand("SELECT p.id, CONCAT(IFNULL(p.firstname, ''), ' ', IFNULL(p.lastname, '')) as fullname, 
                                  IFNULL(p.firstname, '') as firstname, 
                                  IFNULL(p.middlename, '') as middlename, 
                                  IFNULL(p.lastname, '') as lastname, 
                                  IFNULL(p.gender, '') as gender, 
                                  IFNULL(p.birthdate, '') as birthdate, 
                                  IFNULL(p.age, '') as age, 
                                  IFNULL(p.address, '') as address, 
                                  IFNULL(p.category, '') as category, 
                                  IFNULL(p.date_admission, '') as date_admission, 
                                  IFNULL(p.date_discharge, '') as date_discharge, 
                                  IFNULL(p.prepetrator, '') as prepetrator, 
                                  IFNULL(p.abuse, '') as abuse, 
                                  p.image, 
                                  IFNULL(p.status, '') as status 
                            FROM tblparticipants p 
                            WHERE CONCAT(IFNULL(p.id, ''), ' ', IFNULL(p.firstname, ''), ' ', IFNULL(p.lastname, ''), ' ', IFNULL(p.gender, ''), 
                                         ' ', IFNULL(p.birthdate, ''), ' ', IFNULL(p.age, ''), ' ', IFNULL(p.address, ''), ' ', IFNULL(p.category, ''), 
                                         ' ', IFNULL(p.date_admission, ''), ' ', IFNULL(p.date_discharge, ''), ' ', IFNULL(p.prepetrator, ''), 
                                         ' ', IFNULL(p.abuse, ''), ' ', IFNULL(p.status, '')) LIKE @searchText 
                            ORDER BY p.id", cn)

        cm.Parameters.AddWithValue("@searchText", "%" & txtSearch.Text & "%")
        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            Dim image As Byte()
            If dr.IsDBNull(dr.GetOrdinal("image")) OrElse CType(dr.Item("image"), Byte()).Length = 0 Then
                image = System.IO.File.ReadAllBytes(".\no-image.png")
            Else
                image = CType(dr.Item("image"), Byte())
            End If

            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("fullname").ToString(),
                               dr.Item("firstname").ToString(),
                               dr.Item("middlename").ToString(),
                               dr.Item("lastname").ToString(),
                               dr.Item("gender").ToString(),
                               dr.Item("birthdate").ToString(),
                               dr.Item("age").ToString(),
                               dr.Item("address").ToString(),
                               dr.Item("category").ToString(),
                               dr.Item("date_admission").ToString(),
                               dr.Item("date_discharge").ToString(),
                               dr.Item("prepetrator").ToString(),
                               dr.Item("abuse").ToString(),
                               image,
                               dr.Item("status").ToString())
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

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub FilterData()
        Dim i As Integer
        DataGridView1.Rows.Clear()

        cn.Open()

        Dim query As String = "SELECT p.id, CONCAT(p.firstname, ' ', p.lastname) AS fullname, 
                                   p.firstname, p.middlename, p.lastname, p.gender, p.birthdate, p.age, p.address, 
                                   p.category, p.date_admission, p.date_discharge, p.prepetrator, p.abuse, p.image, p.status 
                           FROM tblparticipants p 
                           WHERE (p.firstname LIKE @searchText OR p.lastname LIKE @searchText OR p.address LIKE @searchText OR p.category LIKE @searchText)"

        If cbxCategory.SelectedItem IsNot Nothing AndAlso cbxCategory.SelectedItem.ToString() <> "ALL" AndAlso cbxCategory.SelectedItem.ToString() <> "" Then
            query &= " AND p.category = @category"
        End If

        query &= " ORDER BY p.id"

        cm = New MySqlCommand(query, cn)
        cm.Parameters.AddWithValue("@searchText", "%" & txtSearch.Text & "%")

        If cbxCategory.SelectedItem IsNot Nothing AndAlso cbxCategory.SelectedItem.ToString() <> "ALL" AndAlso cbxCategory.SelectedItem.ToString() <> "" Then
            cm.Parameters.AddWithValue("@category", cbxCategory.SelectedItem.ToString())
        End If

        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            Dim image As Byte()
            If dr.IsDBNull(dr.GetOrdinal("image")) OrElse CType(dr.Item("image"), Byte()).Length = 0 Then
                image = System.IO.File.ReadAllBytes(".\no-image.png") ' Default image if none exists
            Else
                image = CType(dr.Item("image"), Byte())
            End If

            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("fullname").ToString(),
                               dr.Item("firstname").ToString(),
                               dr.Item("middlename").ToString(),
                               dr.Item("lastname").ToString(),
                               dr.Item("gender").ToString(),
                               dr.Item("birthdate").ToString(),
                               dr.Item("age").ToString(),
                               dr.Item("address").ToString(),
                               dr.Item("category").ToString(),
                               dr.Item("date_admission").ToString(),
                               dr.Item("date_discharge").ToString(),
                               dr.Item("prepetrator").ToString(),
                               dr.Item("abuse").ToString(),
                               image,
                               dr.Item("status").ToString())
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



    Private Sub cbxCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxCategory.SelectedIndexChanged
        FilterData()
    End Sub

    Private Sub DataGridView1_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name

        If colName = "colEdit" Then
            With frmProgram
                Dim participantId As Integer = Convert.ToInt32(DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString())

                cn.Open()
                cm = New MySqlCommand("SELECT id, firstname, middlename, lastname, gender, birthdate, age, address, category, date_admission, date_discharge, prepetrator, abuse, image, status
                                   FROM tblparticipants WHERE id = @participantId", cn)
                cm.Parameters.AddWithValue("@participantId", participantId)

                dr = cm.ExecuteReader()
                dr.Read()

                If dr.HasRows Then
                    .lblId.Text = dr.Item("id").ToString()
                    .txtFirstname.Text = dr.Item("firstname").ToString()
                    .txtMiddlename.Text = dr.Item("middlename").ToString()
                    .txtLastname.Text = dr.Item("lastname").ToString()
                    .cbxGender.Text = dr.Item("gender").ToString()
                    .txtAge.Text = dr.Item("age").ToString()

                    ' Address splitting
                    Dim fullAddress As String = dr.Item("address").ToString()
                    Dim addressParts As String() = fullAddress.Split(","c) ' Split the address by commas

                    ' Check if there are enough parts to fill all address fields
                    If addressParts.Length >= 4 Then
                        .txtStreet.Text = addressParts(0).Trim() ' Street
                        .txtBarangay.Text = addressParts(1).Trim() ' Barangay
                        .txtMunicipality.Text = addressParts(2).Trim() ' Municipality
                        .txtCity.Text = addressParts(3).Trim() ' City
                    End If

                    .cbxCategory.Text = dr.Item("category").ToString()
                    .dtpAdmission.Value = Convert.ToDateTime(dr.Item("date_admission"))
                    .dtpDischarge.Value = Convert.ToDateTime(dr.Item("date_discharge"))
                    .txtPrepetrator.Text = dr.Item("prepetrator").ToString()
                    .cbxAbuse.Text = dr.Item("abuse").ToString()
                    .lblImage.Visible = False

                    ' Handle Image
                    If Not IsDBNull(dr.Item("image")) Then
                        Dim arrImage() As Byte = CType(dr.Item("image"), Byte())
                        If arrImage IsNot Nothing Then
                            Dim mstream As New System.IO.MemoryStream(arrImage)
                            .PictureBox1.Image = System.Drawing.Image.FromStream(mstream)
                        End If
                    End If

                    .btnUpdate.Visible = True
                    .btnSave.Visible = False
                    .ShowDialog()
                End If

                dr.Close()
                cn.Close()
            End With
        ElseIf colName = "colView" Then
            With frmProgramView
                Dim staffId As Integer = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()

                cn.Open()
                cm = New MySqlCommand("SELECT p.*, CONCAT(p.firstname,' ',p.lastname) as fullname FROM tblparticipants as p WHERE id = @staffId", cn)
                cm.Parameters.AddWithValue("@staffId", staffId)

                dr = cm.ExecuteReader()
                dr.Read()

                If dr.HasRows Then
                    .lblId.Text = dr.Item("id").ToString()
                    .txtFullname.Text = dr.Item("fullname").ToString()
                    .txtGender.Text = dr.Item("gender").ToString()
                    .txtAge.Text = dr.Item("age").ToString()
                    .txtGender.Text = dr.Item("gender").ToString()
                    .txtBdate.Text = Convert.ToDateTime(dr.Item("birthdate"))
                    .txtAddress.Text = dr.Item("address").ToString()
                    .txtCategory.Text = dr.Item("category").ToString()
                    .txtDateAdmission.Text = dr.Item("date_admission").ToString()
                    .txtDischarge.Text = dr.Item("date_discharge").ToString()
                    .txtPre.Text = dr.Item("prepetrator").ToString()
                    .txtAbuse.Text = dr.Item("abuse").ToString()

                    ' Handle Image
                    If dr.IsDBNull(dr.GetOrdinal("image")) OrElse CType(dr.Item("image"), Byte()).Length = 0 Then
                        .PictureBox1.Image = Nothing
                    Else
                        Dim arrImage() As Byte = CType(dr.Item("image"), Byte())
                        If arrImage IsNot Nothing Then
                            Dim mstream As New System.IO.MemoryStream(arrImage)
                            .PictureBox1.Image = System.Drawing.Image.FromStream(mstream)
                        End If
                    End If
                End If

                dr.Close()
                cn.Close()
                .ShowDialog()
            End With
        ElseIf colName = "colDelete" Then
            If MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion) = vbYes Then
                Dim participantId As String = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()
                Dim fullName As String = DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString()

                Dim info As String = "DELETED PARTICIPANT RECORD FOR: " & fullName
                Dim sdates As String = Now.ToString("yyyy-MM-dd")
                Dim stimes As String = Now.ToLongTimeString()

                cn.Open()
                cm = New MySqlCommand("INSERT INTO tblhistory(user_id, activity, sdate, stime) VALUES(@user_id, @activity, @sdate, @stime)", cn)
                With cm
                    .Parameters.AddWithValue("@user_id", str_id)
                    .Parameters.AddWithValue("@activity", info)
                    .Parameters.AddWithValue("@sdate", sdates)
                    .Parameters.AddWithValue("@stime", stimes)
                    .ExecuteNonQuery()
                End With
                cn.Close()

                cn.Open()
                cm = New MySqlCommand("DELETE FROM tblparticipants WHERE id = @id", cn)
                cm.Parameters.AddWithValue("@id", participantId)
                cm.ExecuteNonQuery()
                cn.Close()

                Dim f As frmMessageBox = New frmMessageBox()
                f.setAlert("Participant", "Record has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)

                LoadRecord()
            End If
        End If

    End Sub

    Private Sub btnAbuse_Click(sender As Object, e As EventArgs) Handles btnAbuse.Click
        With frmAbuseList
            .TopLevel = False
            frmMain.showPanel.Controls.Add(frmAbuseList)
            .BringToFront()
            .Show()
        End With
    End Sub

    Private Sub cbxSort_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxSort.SelectedIndexChanged
        Dim i As Integer
        DataGridView1.Rows.Clear()

        cn.Open()

        Dim query As String = "SELECT p.id, CONCAT(p.firstname, ' ', p.lastname) AS fullname, 
                                   p.firstname, p.middlename, p.lastname, p.gender, p.birthdate, 
                                   p.age, p.address, p.category, p.date_admission, p.date_discharge, 
                                   p.prepetrator, p.abuse, p.image, p.status 
                           FROM tblparticipants p 
                           WHERE (p.firstname LIKE @searchText OR p.lastname LIKE @searchText OR 
                                  p.address LIKE @searchText OR p.category LIKE @searchText)"

        If cbxCategory.SelectedItem IsNot Nothing AndAlso cbxCategory.SelectedItem.ToString() <> "ALL" AndAlso cbxCategory.SelectedItem.ToString() <> "" Then
            query &= " AND p.category = @category"
        End If

        Select Case cbxSort.SelectedItem.ToString()
            Case "Ascending"
                query &= " ORDER BY p.firstname ASC, p.lastname ASC"
            Case "Descending"
                query &= " ORDER BY p.firstname DESC, p.lastname DESC"
            Case "Newest to Oldest"
                query &= " ORDER BY p.date_admission DESC"
            Case "Oldest to Newest"
                query &= " ORDER BY p.date_admission ASC"
        End Select

        cm = New MySqlCommand(query, cn)
        cm.Parameters.AddWithValue("@searchText", "%" & txtSearch.Text & "%")

        If cbxCategory.SelectedItem IsNot Nothing AndAlso cbxCategory.SelectedItem.ToString() <> "ALL" AndAlso cbxCategory.SelectedItem.ToString() <> "" Then
            cm.Parameters.AddWithValue("@category", cbxCategory.SelectedItem.ToString())
        End If

        dr = cm.ExecuteReader()

        While dr.Read
            i += 1
            Dim image As Byte()
            If dr.IsDBNull(dr.GetOrdinal("image")) OrElse CType(dr.Item("image"), Byte()).Length = 0 Then
                image = System.IO.File.ReadAllBytes(".\no-image.png")
            Else
                image = CType(dr.Item("image"), Byte())
            End If

            DataGridView1.Rows.Add(i,
                               dr.Item("id").ToString(),
                               dr.Item("fullname").ToString(),
                               dr.Item("firstname").ToString(),
                               dr.Item("middlename").ToString(),
                               dr.Item("lastname").ToString(),
                               dr.Item("gender").ToString(),
                               dr.Item("birthdate").ToString(),
                               dr.Item("age").ToString(),
                               dr.Item("address").ToString(),
                               dr.Item("category").ToString(),
                               dr.Item("date_admission").ToString(),
                               dr.Item("date_discharge").ToString(),
                               dr.Item("prepetrator").ToString(),
                               dr.Item("abuse").ToString(),
                               image,
                               dr.Item("status").ToString())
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