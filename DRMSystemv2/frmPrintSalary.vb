Imports Microsoft.Reporting.WinForms
Imports MySql.Data.MySqlClient
Public Class frmPrintSalary
    Private Sub frmPrintSalary_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.ReportViewer1.RefreshReport()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Sub LoadRecord()
        Dim rptDS As ReportDataSource
        Me.ReportViewer1.RefreshReport()

        Try
            With ReportViewer1.LocalReport
                .ReportPath = Application.StartupPath & "\Reports\Report1.rdlc"
                .DataSources.Clear()
            End With

            ' Create a new dataset for the report
            Dim ds As New DataSet1
            Dim da As New MySqlDataAdapter

            ' Open database connection
            cn.Open()

            ' Assuming lblId contains the salary record ID
            Dim salaryId As Integer = Integer.Parse(lblId.Text)

            ' Update the query to join tblsalary and tblstaff on user_id and id
            Dim query As String = "SELECT s.user_id, st.firstname, st.middlename, st.lastname,st.position, s.from_date, s.to_date, 
                                      s.earning_basic, s.overtime, s.holiday, s.others,  
                                      s.sss, s.philhealth, s.total_earnings, s.total_deductions, s.net_earning,absences,otherdeduction,pagibig
                               FROM tblsalary s
                               INNER JOIN tblstaff st ON s.user_id = st.id
                               WHERE s.id = @salaryId"

            ' Setup the data adapter with the query and parameter
            da.SelectCommand = New MySqlCommand(query, cn)
            da.SelectCommand.Parameters.AddWithValue("@salaryId", salaryId)
            da.Fill(ds.Tables("dtSalary"))

            ' Close database connection
            cn.Close()

            ' If no data is found, show a message and return
            If ds.Tables("dtSalary").Rows.Count = 0 Then
                MsgBox("No data found for the requested salary record.", vbInformation)
                Return
            End If

            ' Get current date for the report
            Dim currentDate As String = DateTime.Now.ToString("MM/dd/yyyy")

            ' Concatenate firstname, middlename, and lastname to create the fullname
            Dim fullname As String = ds.Tables("dtSalary").Rows(0)("firstname").ToString() & " " &
                                 ds.Tables("dtSalary").Rows(0)("middlename").ToString() & " " &
                                 ds.Tables("dtSalary").Rows(0)("lastname").ToString()

            ' Set the parameters for the report from the dataset
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pDate", currentDate))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pFullname", fullname))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pFrom", ds.Tables("dtSalary").Rows(0)("from_date").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pTo", ds.Tables("dtSalary").Rows(0)("to_date").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pBasic", ds.Tables("dtSalary").Rows(0)("earning_basic").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pOvertime", ds.Tables("dtSalary").Rows(0)("overtime").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pHoliday", ds.Tables("dtSalary").Rows(0)("holiday").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pOthers", ds.Tables("dtSalary").Rows(0)("others").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pSSS", ds.Tables("dtSalary").Rows(0)("sss").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pPhilhealth", ds.Tables("dtSalary").Rows(0)("philhealth").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pTotal_earnings", ds.Tables("dtSalary").Rows(0)("total_earnings").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pTotal_deductions", ds.Tables("dtSalary").Rows(0)("total_deductions").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pNet_earning", ds.Tables("dtSalary").Rows(0)("net_earning").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pAbsences", ds.Tables("dtSalary").Rows(0)("absences").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pOtherdeduction", ds.Tables("dtSalary").Rows(0)("otherdeduction").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pPagibig", ds.Tables("dtSalary").Rows(0)("pagibig").ToString()))
            ReportViewer1.LocalReport.SetParameters(New ReportParameter("pPosition", ds.Tables("dtSalary").Rows(0)("position").ToString()))

            ' Create and set the data source for the report
            rptDS = New ReportDataSource("DataSet1", ds.Tables("dtSalary"))
            ReportViewer1.LocalReport.DataSources.Add(rptDS)

            ' Set report display options
            ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
            ReportViewer1.ZoomMode = ZoomMode.Percent
            ReportViewer1.ZoomPercent = 100

        Catch ex As Exception
            cn.Close()
            MsgBox("An error occurred: " & ex.Message, vbCritical)
        End Try
    End Sub

End Class