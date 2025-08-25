Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing.Imaging

Public Class frmCMS

    Private Sub frmCMS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadAboutData()
        DisableEditing()
        LoadFontControls()
        LoadCms()
        FontDisableEditing()
    End Sub

    Private Sub EnableEditing()
        txtTitle.Enabled = True
        txtReachOut.Enabled = True
        txtAboutUs.Enabled = True
        btnBrowse.Enabled = True
        btnSave.Enabled = True
    End Sub

    Private Sub DisableEditing()
        txtTitle.Enabled = False
        txtReachOut.Enabled = False
        txtAboutUs.Enabled = False
        btnBrowse.Enabled = False
        btnSave.Enabled = False
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            cn.Open()

            Dim query As String = "UPDATE tblabout SET title = @title, description = @description, reachout = @reachout, image = @image WHERE id = 1"
            cm = New MySqlCommand(query, cn)

            cm.Parameters.AddWithValue("@title", txtTitle.Text)
            cm.Parameters.AddWithValue("@description", txtAboutUs.Text)
            cm.Parameters.AddWithValue("@reachout", txtReachOut.Text)

            Dim imgBytes() As Byte = Nothing
            If PictureBox1.Image IsNot Nothing Then
                Using ms As New MemoryStream()
                    PictureBox1.Image.Save(ms, ImageFormat.Png)
                    imgBytes = ms.ToArray()
                End Using
            End If
            cm.Parameters.AddWithValue("@image", imgBytes)

            cm.ExecuteNonQuery()
            cn.Close()

            MessageBox.Show("About section updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            DisableEditing()

        Catch ex As Exception
            cn.Close()
            MessageBox.Show("Error saving data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadAboutData()
        Try
            cn.Open()
            Dim query As String = "SELECT title, description, reachout, image FROM tblabout WHERE id = 1"
            cm = New MySqlCommand(query, cn)
            dr = cm.ExecuteReader()

            If dr.Read() Then
                txtTitle.Text = dr("title").ToString()
                txtAboutUs.Text = dr("description").ToString()
                txtReachOut.Text = dr("reachout").ToString()

                If Not dr.IsDBNull(3) Then
                    Dim len As Long = dr.GetBytes(3, 0, Nothing, 0, 0)
                    If len > 0 Then
                        Dim array(CInt(len - 1)) As Byte
                        dr.GetBytes(3, 0, array, 0, CInt(len))
                        Using ms As New MemoryStream(array)
                            PictureBox1.Image = Image.FromStream(ms)
                        End Using
                    End If
                Else
                    PictureBox1.Image = Nothing
                End If
            End If

            dr.Close()
            cn.Close()
        Catch ex As Exception
            cn.Close()
            MessageBox.Show("Error loading data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub LoadCms()
        Try
            cn.Open()
            Dim query As String = "SELECT id, font, size FROM tblcms"
            cm = New MySqlCommand(query, cn)
            dr = cm.ExecuteReader()

            While dr.Read()
                Dim id As Integer = Convert.ToInt32(dr("id"))
                Dim font As String = dr("font").ToString()
                Dim size As Integer = Convert.ToInt32(dr("size"))

                Select Case id
                    Case 1
                        cmbFont.Items.Clear()
                        cmbFontSize.Items.Clear()
                        cmbFont.Items.Add(font)
                        cmbFontSize.Items.Add(size)
                        cmbFont.SelectedIndex = 0
                        cmbFontSize.SelectedIndex = 0
                    Case 2
                        cmbFont2.Items.Clear()
                        cmbFontSize2.Items.Clear()
                        cmbFont2.Items.Add(font)
                        cmbFontSize2.Items.Add(size)
                        cmbFont2.SelectedIndex = 0
                        cmbFontSize2.SelectedIndex = 0
                    Case 3
                        cmbFont3.Items.Clear()
                        cmbFontSize3.Items.Clear()
                        cmbFont3.Items.Add(font)
                        cmbFontSize3.Items.Add(size)
                        cmbFont3.SelectedIndex = 0
                        cmbFontSize3.SelectedIndex = 0
                End Select
            End While

            dr.Close()
            cn.Close()

        Catch ex As Exception
            cn.Close()
            MessageBox.Show("Error loading CMS data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub FontDisableEditing()
        cmbFont.Enabled = False
        cmbFontSize.Enabled = False
        cmbFont2.Enabled = False
        cmbFontSize2.Enabled = False
        cmbFont3.Enabled = False
        cmbFontSize3.Enabled = False
        btnSave2.Enabled = False
    End Sub

    Private Sub FontEnableEditing()
        cmbFont.Enabled = True
        cmbFontSize.Enabled = True
        cmbFont2.Enabled = True
        cmbFontSize2.Enabled = True
        cmbFont3.Enabled = True
        cmbFontSize3.Enabled = True
        btnSave2.Enabled = True

        LoadFontControls()

        SetSelectedFontAndSize(cmbFont, cmbFontSize, lblTitle)
        SetSelectedFontAndSize(cmbFont2, cmbFontSize2, lblDescription)
        SetSelectedFontAndSize(cmbFont3, cmbFontSize3, lblReachOut)
    End Sub

    Private Sub SetSelectedFontAndSize(cmbFont As ComboBox, cmbFontSize As ComboBox, targetControl As Control)
        Dim selectedFont As String = targetControl.Font.FontFamily.Name
        Dim selectedSize As Integer = targetControl.Font.Size

        If cmbFont.Items.Contains(selectedFont) Then
            cmbFont.SelectedItem = selectedFont
        End If

        If cmbFontSize.Items.Contains(selectedSize) Then
            cmbFontSize.SelectedItem = selectedSize
        End If
    End Sub


    Private Sub LoadFontControls()
        Dim fontCombos() As ComboBox = {cmbFont, cmbFont2, cmbFont3}
        Dim sizeCombos() As ComboBox = {cmbFontSize, cmbFontSize2, cmbFontSize3}

        For Each fontBox In fontCombos
            fontBox.Items.Clear()
            For Each font As FontFamily In FontFamily.Families
                fontBox.Items.Add(font.Name)
            Next
            If fontBox.Items.Count > 0 Then
                fontBox.SelectedIndex = 0
            End If
        Next

        For Each sizeBox In sizeCombos
            sizeBox.Items.Clear()
            For i As Integer = 8 To 72 Step 2
                sizeBox.Items.Add(i)
            Next
            If sizeBox.Items.Count > 0 Then
                sizeBox.SelectedIndex = 2
            End If
        Next
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Dim tempImg As Image = Image.FromFile(OpenFileDialog1.FileName)
            PictureBox1.Image = New Bitmap(tempImg)
            tempImg.Dispose()
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        EnableEditing()
    End Sub



    Private Sub Font_Changed(sender As Object, e As EventArgs) Handles cmbFont.SelectedIndexChanged, cmbFont2.SelectedIndexChanged, cmbFont3.SelectedIndexChanged, cmbFontSize.SelectedIndexChanged, cmbFontSize2.SelectedIndexChanged, cmbFontSize3.SelectedIndexChanged
        Dim cmb = CType(sender, ComboBox)

        Select Case cmb.Name
            Case "cmbFont", "cmbFontSize"
                UpdateFontDynamic(cmbFont, cmbFontSize, lblTitle)
            Case "cmbFont2", "cmbFontSize2"
                UpdateFontDynamic(cmbFont2, cmbFontSize2, lblDescription)
            Case "cmbFont3", "cmbFontSize3"
                UpdateFontDynamic(cmbFont3, cmbFontSize3, lblReachOut)
        End Select
    End Sub

    Private Sub UpdateFontDynamic(cmbFont As ComboBox, cmbFontSize As ComboBox, targetControl As Control)
        Dim selectedFont As String = cmbFont.SelectedItem.ToString()

        Dim selectedSize As Integer = Convert.ToInt32(cmbFontSize.SelectedItem)
        If selectedSize <= 0 Then
            selectedSize = 10
        End If

        targetControl.Font = New Font(selectedFont, selectedSize)
    End Sub

    Private Sub btnSave2_Click(sender As Object, e As EventArgs) Handles btnSave2.Click
        Try
            cn.Open()

            Dim defaultFontSize As Integer = 10

            Dim fontSize1 As Integer = If(Convert.ToInt32(cmbFontSize.SelectedItem) > 0, Convert.ToInt32(cmbFontSize.SelectedItem), defaultFontSize)
            Dim fontSize2 As Integer = If(Convert.ToInt32(cmbFontSize2.SelectedItem) > 0, Convert.ToInt32(cmbFontSize2.SelectedItem), defaultFontSize)
            Dim fontSize3 As Integer = If(Convert.ToInt32(cmbFontSize3.SelectedItem) > 0, Convert.ToInt32(cmbFontSize3.SelectedItem), defaultFontSize)

            Dim query As String = "UPDATE tblcms SET font = @font, size = @size WHERE id = 1"
            cm = New MySqlCommand(query, cn)
            cm.Parameters.AddWithValue("@font", cmbFont.SelectedItem.ToString())
            cm.Parameters.AddWithValue("@size", fontSize1)
            cm.ExecuteNonQuery()

            query = "UPDATE tblcms SET font = @font, size = @size WHERE id = 2"
            cm = New MySqlCommand(query, cn)
            cm.Parameters.AddWithValue("@font", cmbFont2.SelectedItem.ToString())
            cm.Parameters.AddWithValue("@size", fontSize2)
            cm.ExecuteNonQuery()

            query = "UPDATE tblcms SET font = @font, size = @size WHERE id = 3"
            cm = New MySqlCommand(query, cn)
            cm.Parameters.AddWithValue("@font", cmbFont3.SelectedItem.ToString())
            cm.Parameters.AddWithValue("@size", fontSize3)
            cm.ExecuteNonQuery()

            cn.Close()

            MessageBox.Show("Font and size updated successfully! Please restart the application for changes to take effect.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)


            FontDisableEditing()

        Catch ex As Exception
            cn.Close()
            MessageBox.Show("Error saving CMS data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEdit2_Click(sender As Object, e As EventArgs) Handles btnEdit2.Click
        FontEnableEditing()
    End Sub

End Class
