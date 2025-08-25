Imports MySql.Data.MySqlClient
Public Class frmFinancialSummary
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmFinancialSummary_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connection()
        LoadExpenses()
        LoadMonetary()
        LoadRecord()
        ComputeTotalBalance()
        DataGridView1.DefaultCellStyle.Font = myFont
    End Sub

    Private Sub ComputeTotalBalance()
        Dim monetary As Decimal
        Dim expenses As Decimal

        ' Parse the monetary and expenses label values
        Decimal.TryParse(lblMonetary.Text, monetary)
        Decimal.TryParse(lblExpenses.Text, expenses)

        ' Compute total
        Dim total As Decimal = monetary - expenses

        ' Display the result
        lblTotal.Text = total.ToString("N2")
    End Sub

    Sub LoadRecord()
        Dim i As Integer = 0
        Dim balance As Decimal = 0
        DataGridView1.Rows.Clear()

        Try
            cn.Open()

            Dim query As String = "
            SELECT 
                date,
                name AS donor_purpose,
                amount,
                moded
            FROM tblmonetary

            UNION ALL

            SELECT 
                date,
                purpose AS donor_purpose,
                amount,
                moded
            FROM tblexpenses

            ORDER BY STR_TO_DATE(date, '%Y-%m-%d') ASC;
        "

            cm = New MySqlCommand(query, cn)
            dr = cm.ExecuteReader()

            While dr.Read()
                Dim dateStr As String = dr("date").ToString()
                Dim donorPurpose As String = dr("donor_purpose").ToString()
                Dim amount As Decimal = Convert.ToDecimal(dr("amount"))
                Dim moded As String = dr("moded").ToString().ToUpper()
                Dim credit As String = ""
                Dim debit As String = ""

                If moded = "IN" Then
                    credit = amount.ToString("N2")
                    balance += amount
                ElseIf moded = "OUT" Then
                    debit = amount.ToString("N2")
                    balance -= amount
                End If

                DataGridView1.Rows.Add(dateStr, donorPurpose, debit, credit, balance.ToString("N2"))
            End While

            dr.Close()
            cn.Close()

            For i = 0 To DataGridView1.Rows.Count - 1
                Dim r As DataGridViewRow = DataGridView1.Rows(i)
                r.Height = 60
            Next

            Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
            imageColumn.Width = 100

        Catch ex As Exception
            cn.Close()
            MsgBox("Error loading financial records: " & ex.Message, vbCritical)
        End Try
    End Sub



    'Sub LoadRecord()
    '    Dim i As Integer
    '    DataGridView1.Rows.Clear()
    '    Try
    '        cn.Open()
    '        cm = New MySqlCommand("SELECT name, purpose, amount, moded, date FROM tblexpenses 
    '                           UNION ALL 
    '                           SELECT name, 'Monetary Donation' AS purpose, amount, moded, date FROM tblmonetary 
    '                           ORDER BY date DESC", cn)
    '        dr = cm.ExecuteReader()
    '        While dr.Read()
    '            i += 1
    '            DataGridView1.Rows.Add(i,
    '                               dr("name").ToString(),
    '                               dr("purpose").ToString(),
    '                               Convert.ToDecimal(dr("amount")).ToString("N2"),
    '                               dr("moded").ToString(),
    '                               dr("date").ToString())
    '        End While
    '        dr.Close()
    '        cn.Close()

    '        For i = 0 To DataGridView1.Rows.Count - 1
    '            Dim r As DataGridViewRow = DataGridView1.Rows(i)
    '            r.Height = 60
    '        Next

    '        Dim imageColumn = DirectCast(DataGridView1.Columns("colEdit"), DataGridViewImageColumn)
    '        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
    '        imageColumn.Width = 100
    '    Catch ex As Exception
    '        MsgBox("Error loading financial records: " & ex.Message, vbCritical)
    '        cn.Close()
    '    End Try
    'End Sub



    Sub LoadMonetary()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT IFNULL(SUM(amount), 0) FROM tblmonetary", cn)
            lblMonetary.Text = Convert.ToDecimal(cm.ExecuteScalar()).ToString("N2")
            cn.Close()
        Catch ex As Exception
            MsgBox("Error loading monetary total: " & ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub

    Sub LoadExpenses()
        Try
            cn.Open()
            cm = New MySqlCommand("SELECT IFNULL(SUM(amount), 0) FROM tblexpenses WHERE moded = 'Out'", cn)
            lblExpenses.Text = Convert.ToDecimal(cm.ExecuteScalar()).ToString("N2")
            cn.Close()
        Catch ex As Exception
            MsgBox("Error loading total expenses: " & ex.Message, vbCritical)
            cn.Close()
        End Try
    End Sub


    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        LoadMonetary()
        LoadExpenses()
        LoadRecord()
        ComputeTotalBalance()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name

        If colName = "colEdit" Then
            With frmExpenses
                .lblId.Text = DataGridView1.CurrentRow.Cells(1).Value.ToString()
                .txtFullname.Text = DataGridView1.CurrentRow.Cells(2).Value.ToString()
                .txtPurpose.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString()
                .txtAmount.Text = DataGridView1.CurrentRow.Cells(4).Value.ToString()
                .dtpDate.Text = DataGridView1.CurrentRow.Cells(6).Value.ToString()
                .btnUpdate.Visible = True
                .btnSave.Visible = False
                .ShowDialog()
            End With

        ElseIf colName = "colDelete" Then
            If MsgBox("Are you sure you want to delete this expense record?", vbYesNo + vbQuestion) = vbYes Then
                Try
                    cn.Open()

                    Dim activity As String = "DELETED EXPENSE: " & DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString() & " , " & DataGridView1.Rows(e.RowIndex).Cells(3).Value.ToString() & " , " & DataGridView1.Rows(e.RowIndex).Cells(4).Value.ToString()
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
                    cm = New MySqlCommand("DELETE FROM tblexpenses WHERE id = @id", cn)
                    cm.Parameters.AddWithValue("@id", DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString())
                    cm.ExecuteNonQuery()

                    cn.Close()

                    Dim f As New frmMessageBox
                    f.setAlert("Expense", "Record has been successfully deleted", frmMessageBox.alertTypeEnum.Delete)

                    LoadRecord()

                Catch ex As Exception
                    cn.Close()
                    MsgBox("Error deleting record: " & ex.Message, vbCritical)
                End Try
            End If
        End If
    End Sub
End Class