Imports MySql.Data.MySqlClient
Imports System.IO
Public Class frmBackUp
    Private Sub frmBackUp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click
        Try
            SaveFileDialog1.Filter = "SQL Files (*.sql)|*.sql|All Files (*.*)|*.*"
            SaveFileDialog1.Title = "Save Backup File"
            SaveFileDialog1.FileName = "backup_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".sql"

            If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
                txtBackupFilePath.Text = SaveFileDialog1.FileName

                Dim databaseName As String = txtDatabase.Text
                Dim backupFilePath As String = txtBackupFilePath.Text

                If String.IsNullOrEmpty(databaseName) Then
                    MsgBox("Please specify the database name.", vbExclamation)
                    Return
                End If

                Dim mysqlUsername As String = "rec12"
                Dim mysqlPassword As String = "recrec"

                Dim processInfo As New ProcessStartInfo()
                processInfo.FileName = "C:\Server\laragon\bin\mysql\mysql-8.0.30-winx64\bin\mysqldump.exe"
                processInfo.Arguments = $"-u {mysqlUsername} -p{mysqlPassword} --add-drop-table --no-create-info --routines --triggers --databases {databaseName}" ' Includes database and necessary options
                processInfo.RedirectStandardOutput = True
                processInfo.RedirectStandardError = True
                processInfo.UseShellExecute = False
                processInfo.CreateNoWindow = True

                Using process As Process = Process.Start(processInfo)
                    Using outputStream As New IO.StreamWriter(backupFilePath)
                        ' Read standard output and write to file
                        outputStream.Write(process.StandardOutput.ReadToEnd())
                    End Using
                    process.WaitForExit()

                    ' Check exit code after waiting for the process to exit
                    If process.ExitCode = 0 Then
                        MsgBox("Backup completed successfully!", vbInformation)
                    Else
                        ' Read standard error output
                        Dim errorMessage As String = process.StandardError.ReadToEnd()
                        MsgBox("Backup failed: " & errorMessage, vbCritical)
                    End If
                End Using
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub btnRestore_Click(sender As Object, e As EventArgs) Handles btnRestore.Click
        Try
            OpenFileDialog1.Filter = "SQL Files (*.sql)|*.sql|All Files (*.*)|*.*"
            OpenFileDialog1.Title = "Select Backup File"

            If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
                txtFilePath.Text = OpenFileDialog1.FileName

                Dim databaseName As String = txtDatabase.Text
                Dim restoreFilePath As String = txtFilePath.Text

                If String.IsNullOrEmpty(databaseName) Then
                    MsgBox("Please specify the database name.", vbExclamation)
                    Return
                End If

                Dim mysqlUsername As String = "rec12"
                Dim mysqlPassword As String = "recrec"

                If Not IO.File.Exists(restoreFilePath) Then
                    MsgBox("The selected backup file does not exist.", vbCritical)
                    Return
                End If

                ' Step 1: Check if the database exists
                Dim checkDbProcess As New ProcessStartInfo()
                checkDbProcess.FileName = "cmd.exe"
                checkDbProcess.RedirectStandardInput = True
                checkDbProcess.RedirectStandardOutput = True
                checkDbProcess.RedirectStandardError = True
                checkDbProcess.UseShellExecute = False
                checkDbProcess.CreateNoWindow = True

                Using checkDb As Process = Process.Start(checkDbProcess)
                    Using writer As StreamWriter = checkDb.StandardInput
                        If writer.BaseStream.CanWrite Then
                            ' Command to check if the database exists
                            Dim checkDbCommand As String = $"""{Application.StartupPath}\Server\laragon\bin\mysql\mysql-8.0.30-winx64\bin\mysql.exe"" -u {mysqlUsername} -p{mysqlPassword} -e ""SHOW DATABASES LIKE '{databaseName}';"""
                            writer.WriteLine(checkDbCommand)
                        End If
                    End Using

                    checkDb.WaitForExit()

                    If checkDb.ExitCode = 0 Then
                        ' Database exists, do nothing
                    Else
                        ' Database doesn't exist, create it
                        Dim createDbProcess As New ProcessStartInfo()
                        createDbProcess.FileName = "cmd.exe"
                        createDbProcess.RedirectStandardInput = True
                        createDbProcess.RedirectStandardOutput = True
                        createDbProcess.RedirectStandardError = True
                        createDbProcess.UseShellExecute = False
                        createDbProcess.CreateNoWindow = True

                        Using createDb As Process = Process.Start(createDbProcess)
                            Using writer As StreamWriter = createDb.StandardInput
                                If writer.BaseStream.CanWrite Then
                                    ' Command to create the database
                                    Dim createDbCommand As String = $"""{Application.StartupPath}\Server\laragon\bin\mysql\mysql-8.0.30-winx64\bin\mysql.exe"" -u {mysqlUsername} -p{mysqlPassword} -e ""CREATE DATABASE {databaseName};"""
                                    writer.WriteLine(createDbCommand)
                                End If
                            End Using
                            createDb.WaitForExit()

                            If createDb.ExitCode = 0 Then
                                MsgBox("Database created successfully.", vbInformation)
                            Else
                                MsgBox("Failed to create the database.", vbCritical)
                                Return
                            End If
                        End Using
                    End If
                End Using

                ' Step 2: Restore the database from the backup
                Dim restoreProcessInfo As New ProcessStartInfo()
                restoreProcessInfo.FileName = "cmd.exe"
                restoreProcessInfo.RedirectStandardInput = True
                restoreProcessInfo.RedirectStandardOutput = True
                restoreProcessInfo.RedirectStandardError = True
                restoreProcessInfo.UseShellExecute = False
                restoreProcessInfo.CreateNoWindow = True

                Using restoreProcess As Process = Process.Start(restoreProcessInfo)
                    Using writer As StreamWriter = restoreProcess.StandardInput
                        If writer.BaseStream.CanWrite Then
                            Dim restoreCommand As String = $"""{Application.StartupPath}\Server\laragon\bin\mysql\mysql-8.0.30-winx64\bin\mysql.exe"" -u {mysqlUsername} -p{mysqlPassword} {databaseName} < ""{restoreFilePath}"""
                            writer.WriteLine(restoreCommand)
                        End If
                    End Using

                    restoreProcess.WaitForExit()

                    If restoreProcess.ExitCode = 0 Then
                        MsgBox("Database restored successfully!", vbInformation)
                    Else
                        Dim errorMessage As String = restoreProcess.StandardError.ReadToEnd()
                        MsgBox("Restore failed: " & errorMessage, vbCritical)
                    End If
                End Using
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub
End Class