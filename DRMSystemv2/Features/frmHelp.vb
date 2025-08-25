Imports AxAcroPDFLib
Imports System.IO

Public Class frmHelp
    Private WithEvents pdfViewer As AxAcroPDF

    Private Sub frmHelp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializePdfViewer()
        LoadPDF()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub InitializePdfViewer()
        pdfViewer = New AxAcroPDF()
        pdfViewer.Dock = DockStyle.Fill
        Panel2.Controls.Clear()
        Panel2.Controls.Add(pdfViewer)
    End Sub

    Private Sub LoadPDF()
        Dim sourcePath As String = Path.Combine(Application.StartupPath, "help", "usermanual.pdf")

        If File.Exists(sourcePath) Then
            Try
                pdfViewer.LoadFile(sourcePath)
            Catch ex As Exception
                MessageBox.Show("Error loading PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("User manual not found at: " & sourcePath, "File Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
        Dim sourcePath As String = Path.Combine(Application.StartupPath, "help", "usermanual.pdf")

        If File.Exists(sourcePath) Then
            Using saveDialog As New SaveFileDialog()
                saveDialog.Filter = "PDF files (*.pdf)|*.pdf"
                saveDialog.FileName = "UserManual.pdf"

                If saveDialog.ShowDialog() = DialogResult.OK Then
                    Try
                        File.Copy(sourcePath, saveDialog.FileName, True)
                        MessageBox.Show("File successfully downloaded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Catch ex As Exception
                        MessageBox.Show("Error: " & ex.Message)
                    End Try
                End If
            End Using
        Else
            MessageBox.Show("User manual not found at: " & sourcePath, "File Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
End Class
