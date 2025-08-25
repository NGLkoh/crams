Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography
Module Module1
    Public cn As New MySqlConnection
    Public cm As New MySqlCommand
    Public dr As MySqlDataReader
    Public str_user, str_pass, str_fname, str_mname, str_lname, str_role, str_active, str_id, str_image, str_employee As String
    Public startid, startdate As String

    Public myFont As New Font("Century Gothic", 12)

    Public title As String = "CRAMS SYSTEM"
    Public currencysymbol As String = "₱"

    Sub Connection()
        With cn
            Dim configLoc As String = Application.StartupPath & "\config.txt"
            Dim config As String() = File.ReadAllLines(configLoc)

            ' Check if the config array has the expected number of lines
            If config.Length < 4 Then
                MsgBox("Configuration file is missing required parameters.", vbCritical)
                Return
            End If

            Dim ConnectionString As String = "datasource=" & config(0) & ";port=" & config(1) & ";username=" & config(2) & ";pwd=" & config(3) & ";database=port_cramsdb;SslMode=none;"
            cn = New MySqlConnection(ConnectionString)
        End With
    End Sub

End Module