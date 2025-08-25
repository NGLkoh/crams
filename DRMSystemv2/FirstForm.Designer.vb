<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FirstForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FirstForm))
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblUpcoming = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnReload = New System.Windows.Forms.PictureBox()
        Me.lblBulletin = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.PictureBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblAbout = New System.Windows.Forms.Label()
        Me.lblReach = New System.Windows.Forms.Label()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.lblReachout = New System.Windows.Forms.Label()
        Me.btnOn = New System.Windows.Forms.Button()
        Me.btnOff = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.btnReload, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnLogin
        '
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.Location = New System.Drawing.Point(819, 55)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(172, 49)
        Me.btnLogin.TabIndex = 211
        Me.btnLogin.Text = "LOGIN"
        Me.btnLogin.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(16, -122)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 17)
        Me.Label2.TabIndex = 257
        Me.Label2.Text = "UPCOMING EVENTS"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblUpcoming
        '
        Me.lblUpcoming.AutoSize = True
        Me.lblUpcoming.BackColor = System.Drawing.Color.Transparent
        Me.lblUpcoming.Font = New System.Drawing.Font("Century Gothic", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblUpcoming.Location = New System.Drawing.Point(439, 114)
        Me.lblUpcoming.Name = "lblUpcoming"
        Me.lblUpcoming.Size = New System.Drawing.Size(138, 17)
        Me.lblUpcoming.TabIndex = 258
        Me.lblUpcoming.Text = "UPCOMING EVENTS"
        Me.lblUpcoming.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.Panel1.Controls.Add(Me.btnReload)
        Me.Panel1.Controls.Add(Me.lblBulletin)
        Me.Panel1.Controls.Add(Me.btnClose)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1005, 44)
        Me.Panel1.TabIndex = 259
        '
        'btnReload
        '
        Me.btnReload.BackColor = System.Drawing.Color.Transparent
        Me.btnReload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReload.Image = CType(resources.GetObject("btnReload.Image"), System.Drawing.Image)
        Me.btnReload.Location = New System.Drawing.Point(943, 9)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.Size = New System.Drawing.Size(22, 22)
        Me.btnReload.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnReload.TabIndex = 218
        Me.btnReload.TabStop = False
        '
        'lblBulletin
        '
        Me.lblBulletin.AutoSize = True
        Me.lblBulletin.BackColor = System.Drawing.Color.Transparent
        Me.lblBulletin.Font = New System.Drawing.Font("Century Gothic", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblBulletin.Location = New System.Drawing.Point(13, 14)
        Me.lblBulletin.Name = "lblBulletin"
        Me.lblBulletin.Size = New System.Drawing.Size(64, 17)
        Me.lblBulletin.TabIndex = 216
        Me.lblBulletin.Text = "BULLETIN"
        Me.lblBulletin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Transparent
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.Location = New System.Drawing.Point(969, 9)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(22, 22)
        Me.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnClose.TabIndex = 215
        Me.btnClose.TabStop = False
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(26, 55)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(359, 37)
        Me.lblTitle.TabIndex = 260
        Me.lblTitle.Text = "BUKID KABATAAN CENTER"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblAbout
        '
        Me.lblAbout.AutoSize = True
        Me.lblAbout.BackColor = System.Drawing.Color.Transparent
        Me.lblAbout.Font = New System.Drawing.Font("Century Gothic", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAbout.Location = New System.Drawing.Point(8, 114)
        Me.lblAbout.Name = "lblAbout"
        Me.lblAbout.Size = New System.Drawing.Size(73, 17)
        Me.lblAbout.TabIndex = 261
        Me.lblAbout.Text = "ABOUT US"
        Me.lblAbout.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblReach
        '
        Me.lblReach.AutoSize = True
        Me.lblReach.BackColor = System.Drawing.Color.Transparent
        Me.lblReach.Font = New System.Drawing.Font("Century Gothic", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblReach.Location = New System.Drawing.Point(8, 414)
        Me.lblReach.Name = "lblReach"
        Me.lblReach.Size = New System.Drawing.Size(85, 17)
        Me.lblReach.TabIndex = 262
        Me.lblReach.Text = "REACH OUT"
        Me.lblReach.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.BackColor = System.Drawing.SystemColors.Control
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(442, 138)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(549, 494)
        Me.FlowLayoutPanel1.TabIndex = 265
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.SystemColors.Control
        Me.PictureBox1.Enabled = False
        Me.PictureBox1.Location = New System.Drawing.Point(161, 132)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(99, 82)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 372
        Me.PictureBox1.TabStop = False
        '
        'lblDescription
        '
        Me.lblDescription.BackColor = System.Drawing.Color.Transparent
        Me.lblDescription.Font = New System.Drawing.Font("Century Gothic", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblDescription.Location = New System.Drawing.Point(15, 221)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(409, 162)
        Me.lblDescription.TabIndex = 371
        Me.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblReachout
        '
        Me.lblReachout.BackColor = System.Drawing.Color.Transparent
        Me.lblReachout.Font = New System.Drawing.Font("Century Gothic", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblReachout.Location = New System.Drawing.Point(13, 452)
        Me.lblReachout.Name = "lblReachout"
        Me.lblReachout.Size = New System.Drawing.Size(409, 162)
        Me.lblReachout.TabIndex = 373
        Me.lblReachout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnOn
        '
        Me.btnOn.BackColor = System.Drawing.Color.Transparent
        Me.btnOn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOn.FlatAppearance.BorderSize = 0
        Me.btnOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOn.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOn.ForeColor = System.Drawing.Color.White
        Me.btnOn.Image = CType(resources.GetObject("btnOn.Image"), System.Drawing.Image)
        Me.btnOn.Location = New System.Drawing.Point(734, 55)
        Me.btnOn.Name = "btnOn"
        Me.btnOn.Size = New System.Drawing.Size(79, 49)
        Me.btnOn.TabIndex = 374
        Me.btnOn.UseVisualStyleBackColor = False
        Me.btnOn.Visible = False
        '
        'btnOff
        '
        Me.btnOff.BackColor = System.Drawing.Color.Transparent
        Me.btnOff.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOff.FlatAppearance.BorderSize = 0
        Me.btnOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOff.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOff.ForeColor = System.Drawing.Color.White
        Me.btnOff.Image = CType(resources.GetObject("btnOff.Image"), System.Drawing.Image)
        Me.btnOff.Location = New System.Drawing.Point(734, 55)
        Me.btnOff.Name = "btnOff"
        Me.btnOff.Size = New System.Drawing.Size(79, 49)
        Me.btnOff.TabIndex = 375
        Me.btnOff.UseVisualStyleBackColor = False
        '
        'FirstForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1005, 641)
        Me.Controls.Add(Me.btnOff)
        Me.Controls.Add(Me.btnOn)
        Me.Controls.Add(Me.lblReachout)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblDescription)
        Me.Controls.Add(Me.FlowLayoutPanel1)
        Me.Controls.Add(Me.lblReach)
        Me.Controls.Add(Me.lblAbout)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.lblUpcoming)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnLogin)
        Me.Font = New System.Drawing.Font("Century Gothic", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "FirstForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.btnReload, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnLogin As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents lblUpcoming As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblBulletin As Label
    Friend WithEvents btnClose As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblAbout As Label
    Friend WithEvents lblReach As Label
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents btnReload As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblDescription As Label
    Friend WithEvents lblReachout As Label
    Friend WithEvents btnOn As Button
    Friend WithEvents btnOff As Button
End Class
