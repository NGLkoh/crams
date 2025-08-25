<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmForgot
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmForgot))
        Me.panel1 = New System.Windows.Forms.Panel()
        Me.btnClose = New System.Windows.Forms.PictureBox()
        Me.label13 = New System.Windows.Forms.Label()
        Me.panel3 = New System.Windows.Forms.Panel()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.label4 = New System.Windows.Forms.Label()
        Me.txtConfirm = New System.Windows.Forms.TextBox()
        Me.label2 = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.panel2 = New System.Windows.Forms.Panel()
        Me.btnCheck = New System.Windows.Forms.Button()
        Me.btnSelect = New System.Windows.Forms.Button()
        Me.txtQuestion = New System.Windows.Forms.TextBox()
        Me.txtAnswer = New System.Windows.Forms.TextBox()
        Me.label6 = New System.Windows.Forms.Label()
        Me.label5 = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblId = New System.Windows.Forms.Label()
        Me.panel1.SuspendLayout()
        CType(Me.btnClose, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panel3.SuspendLayout()
        Me.panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'panel1
        '
        Me.panel1.BackColor = System.Drawing.SystemColors.Control
        Me.panel1.Controls.Add(Me.btnClose)
        Me.panel1.Controls.Add(Me.label13)
        Me.panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.panel1.Location = New System.Drawing.Point(0, 0)
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New System.Drawing.Size(398, 49)
        Me.panel1.TabIndex = 3
        '
        'btnClose
        '
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.Location = New System.Drawing.Point(359, 10)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(32, 29)
        Me.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.btnClose.TabIndex = 78
        Me.btnClose.TabStop = False
        '
        'label13
        '
        Me.label13.AutoSize = True
        Me.label13.BackColor = System.Drawing.Color.Transparent
        Me.label13.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.label13.Location = New System.Drawing.Point(10, 15)
        Me.label13.Name = "label13"
        Me.label13.Size = New System.Drawing.Size(112, 21)
        Me.label13.TabIndex = 77
        Me.label13.Text = "FORGOT USER"
        '
        'panel3
        '
        Me.panel3.BackColor = System.Drawing.SystemColors.Control
        Me.panel3.Controls.Add(Me.btnReset)
        Me.panel3.Controls.Add(Me.label4)
        Me.panel3.Controls.Add(Me.txtConfirm)
        Me.panel3.Controls.Add(Me.label2)
        Me.panel3.Controls.Add(Me.txtPassword)
        Me.panel3.Location = New System.Drawing.Point(10, 372)
        Me.panel3.Name = "panel3"
        Me.panel3.Size = New System.Drawing.Size(379, 200)
        Me.panel3.TabIndex = 196
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.FlatAppearance.BorderSize = 0
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnReset.ForeColor = System.Drawing.Color.White
        Me.btnReset.Location = New System.Drawing.Point(13, 140)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(351, 45)
        Me.btnReset.TabIndex = 204
        Me.btnReset.Text = "RESET PASSWORD"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'label4
        '
        Me.label4.AutoSize = True
        Me.label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.label4.Location = New System.Drawing.Point(14, 67)
        Me.label4.Name = "label4"
        Me.label4.Size = New System.Drawing.Size(147, 19)
        Me.label4.TabIndex = 203
        Me.label4.Text = "CONFIRM PASSWORD"
        '
        'txtConfirm
        '
        Me.txtConfirm.Location = New System.Drawing.Point(14, 89)
        Me.txtConfirm.Multiline = True
        Me.txtConfirm.Name = "txtConfirm"
        Me.txtConfirm.Size = New System.Drawing.Size(351, 33)
        Me.txtConfirm.TabIndex = 202
        '
        'label2
        '
        Me.label2.AutoSize = True
        Me.label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.label2.Location = New System.Drawing.Point(14, 4)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(115, 19)
        Me.label2.TabIndex = 201
        Me.label2.Text = "NEW PASSWORD"
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(14, 26)
        Me.txtPassword.Multiline = True
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(351, 33)
        Me.txtPassword.TabIndex = 200
        '
        'panel2
        '
        Me.panel2.BackColor = System.Drawing.SystemColors.Control
        Me.panel2.Controls.Add(Me.btnCheck)
        Me.panel2.Controls.Add(Me.btnSelect)
        Me.panel2.Controls.Add(Me.txtQuestion)
        Me.panel2.Controls.Add(Me.txtAnswer)
        Me.panel2.Controls.Add(Me.label6)
        Me.panel2.Controls.Add(Me.label5)
        Me.panel2.Controls.Add(Me.label1)
        Me.panel2.Controls.Add(Me.txtUsername)
        Me.panel2.Location = New System.Drawing.Point(10, 58)
        Me.panel2.Name = "panel2"
        Me.panel2.Size = New System.Drawing.Size(379, 308)
        Me.panel2.TabIndex = 195
        '
        'btnCheck
        '
        Me.btnCheck.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnCheck.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCheck.FlatAppearance.BorderSize = 0
        Me.btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCheck.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnCheck.ForeColor = System.Drawing.Color.White
        Me.btnCheck.Location = New System.Drawing.Point(12, 249)
        Me.btnCheck.Name = "btnCheck"
        Me.btnCheck.Size = New System.Drawing.Size(352, 45)
        Me.btnCheck.TabIndex = 206
        Me.btnCheck.Text = "CHECK ANSWER"
        Me.btnCheck.UseVisualStyleBackColor = False
        '
        'btnSelect
        '
        Me.btnSelect.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnSelect.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelect.FlatAppearance.BorderSize = 0
        Me.btnSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSelect.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSelect.ForeColor = System.Drawing.Color.White
        Me.btnSelect.Location = New System.Drawing.Point(14, 68)
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.Size = New System.Drawing.Size(352, 45)
        Me.btnSelect.TabIndex = 205
        Me.btnSelect.Text = "SELECT"
        Me.btnSelect.UseVisualStyleBackColor = False
        '
        'txtQuestion
        '
        Me.txtQuestion.Location = New System.Drawing.Point(13, 155)
        Me.txtQuestion.Multiline = True
        Me.txtQuestion.Name = "txtQuestion"
        Me.txtQuestion.ReadOnly = True
        Me.txtQuestion.Size = New System.Drawing.Size(352, 33)
        Me.txtQuestion.TabIndex = 201
        '
        'txtAnswer
        '
        Me.txtAnswer.Location = New System.Drawing.Point(12, 210)
        Me.txtAnswer.Multiline = True
        Me.txtAnswer.Name = "txtAnswer"
        Me.txtAnswer.Size = New System.Drawing.Size(352, 33)
        Me.txtAnswer.TabIndex = 200
        '
        'label6
        '
        Me.label6.AutoSize = True
        Me.label6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.label6.Location = New System.Drawing.Point(12, 188)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(116, 19)
        Me.label6.TabIndex = 199
        Me.label6.Text = "SECRET ANSWER "
        '
        'label5
        '
        Me.label5.AutoSize = True
        Me.label5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.label5.Location = New System.Drawing.Point(12, 132)
        Me.label5.Name = "label5"
        Me.label5.Size = New System.Drawing.Size(129, 19)
        Me.label5.TabIndex = 197
        Me.label5.Text = "SECRET QUESTION "
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.label1.Location = New System.Drawing.Point(14, 17)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(80, 19)
        Me.label1.TabIndex = 196
        Me.label1.Text = "USERNAME"
        '
        'txtUsername
        '
        Me.txtUsername.Location = New System.Drawing.Point(14, 39)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(352, 22)
        Me.txtUsername.TabIndex = 195
        '
        'lblId
        '
        Me.lblId.AutoSize = True
        Me.lblId.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblId.Location = New System.Drawing.Point(425, 285)
        Me.lblId.Name = "lblId"
        Me.lblId.Size = New System.Drawing.Size(0, 19)
        Me.lblId.TabIndex = 207
        '
        'frmForgot
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(398, 589)
        Me.Controls.Add(Me.lblId)
        Me.Controls.Add(Me.panel3)
        Me.Controls.Add(Me.panel2)
        Me.Controls.Add(Me.panel1)
        Me.Font = New System.Drawing.Font("Century Gothic", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmForgot"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.panel1.ResumeLayout(False)
        Me.panel1.PerformLayout()
        CType(Me.btnClose, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panel3.ResumeLayout(False)
        Me.panel3.PerformLayout()
        Me.panel2.ResumeLayout(False)
        Me.panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents panel1 As Panel
    Private WithEvents btnClose As PictureBox
    Private WithEvents label13 As Label
    Private WithEvents panel3 As Panel
    Public WithEvents btnReset As Button
    Private WithEvents label4 As Label
    Public WithEvents txtConfirm As TextBox
    Private WithEvents label2 As Label
    Public WithEvents txtPassword As TextBox
    Private WithEvents panel2 As Panel
    Public WithEvents btnCheck As Button
    Public WithEvents btnSelect As Button
    Public WithEvents txtQuestion As TextBox
    Public WithEvents txtAnswer As TextBox
    Private WithEvents label6 As Label
    Private WithEvents label5 As Label
    Private WithEvents label1 As Label
    Public WithEvents txtUsername As TextBox
    Private WithEvents lblId As Label
End Class
