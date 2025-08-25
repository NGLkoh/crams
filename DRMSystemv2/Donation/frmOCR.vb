Imports MySql.Data.MySqlClient
Imports Tesseract

Public Class frmOCR
    Private Sub frmOCR_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        OpenFileDialog1.ShowDialog()
    End Sub

    Private Sub OpenFileDialog1_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk
        PictureBox1.ImageLocation = OpenFileDialog1.FileName
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        PictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        ' Close the form
        Me.Close()
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        ' Get the image path from the PictureBox
        Dim imgPath As String = PictureBox1.ImageLocation
        If String.IsNullOrEmpty(imgPath) Then
            MessageBox.Show("Please select an image first.")
            Return
        End If

        Try
            ' Define the absolute path to the tessdata folder
            Dim tessdataPath As String = "C:\Users\PCG-14\Documents\Portfolio\windowsapp\2024\DRMSystemv2\DRMSystemv2\bin\Debug\tessdata"

            ' Check if tessdata folder exists
            If Not IO.Directory.Exists(tessdataPath) Then
                MessageBox.Show("Tesseract 'tessdata' folder not found!")
                Return
            End If

            ' Initialize the Tesseract engine with the specified path and language (eng)
            Using engine As New TesseractEngine(tessdataPath, "eng", EngineMode.Default)
                ' Load the image using Pix
                Using img = Pix.LoadFromFile(imgPath)
                    ' Process the image with Tesseract
                    Using result = engine.Process(img)
                        ' Get the OCR text result
                        Dim ocrText As String = result.GetText()

                        ' Show the OCR result in a message box
                        MessageBox.Show("OCR Result: " & vbCrLf & ocrText)

                        ' Example parsing logic (adjust this as per your OCR result format)
                        Dim lines As String() = ocrText.Split({vbCrLf}, StringSplitOptions.RemoveEmptyEntries)
                        If lines.Length >= 5 Then
                            ' Populate form fields with parsed data
                            frmProgram.txtFirstname.Text = lines(0)
                            frmProgram.txtMiddlename.Text = lines(1)
                            frmProgram.txtLastname.Text = lines(2)
                            frmProgram.cbxGender.Text = lines(3)
                            frmProgram.dtpBirthdate.Text = lines(4)
                            ' Adjust further as necessary based on your scanned form
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Display any errors that occur during the OCR process
            MessageBox.Show("OCR failed: " & ex.Message)
        End Try
    End Sub
End Class
