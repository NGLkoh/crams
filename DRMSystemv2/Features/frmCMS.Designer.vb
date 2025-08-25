<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCMS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCMS))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.PictureBox()
        Me.txtAboutUs = New System.Windows.Forms.RichTextBox()
        Me.txtReachOut = New System.Windows.Forms.RichTextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnEdit2 = New System.Windows.Forms.Button()
        Me.btnSave2 = New System.Windows.Forms.Button()
        Me.cmbFontSize3 = New System.Windows.Forms.ComboBox()
        Me.cmbFont3 = New System.Windows.Forms.ComboBox()
        Me.cmbFontSize2 = New System.Windows.Forms.ComboBox()
        Me.cmbFont2 = New System.Windows.Forms.ComboBox()
        Me.cmbFontSize = New System.Windows.Forms.ComboBox()
        Me.cmbFont = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblReachOut = New System.Windows.Forms.Label()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.btnClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.btnClose)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1048, 44)
        Me.Panel1.TabIndex = 258
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.Location = New System.Drawing.Point(13, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(39, 17)
        Me.Label4.TabIndex = 216
        Me.Label4.Text = "CMS"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnClose
        '
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.Location = New System.Drawing.Point(1014, 12)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(22, 22)
        Me.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnClose.TabIndex = 215
        Me.btnClose.TabStop = False
        '
        'txtAboutUs
        '
        Me.txtAboutUs.Enabled = False
        Me.txtAboutUs.Location = New System.Drawing.Point(525, 325)
        Me.txtAboutUs.Name = "txtAboutUs"
        Me.txtAboutUs.Size = New System.Drawing.Size(443, 187)
        Me.txtAboutUs.TabIndex = 374
        Me.txtAboutUs.Text = resources.GetString("txtAboutUs.Text")
        '
        'txtReachOut
        '
        Me.txtReachOut.Enabled = False
        Me.txtReachOut.Location = New System.Drawing.Point(525, 518)
        Me.txtReachOut.Name = "txtReachOut"
        Me.txtReachOut.Size = New System.Drawing.Size(443, 138)
        Me.txtReachOut.TabIndex = 375
        Me.txtReachOut.Text = resources.GetString("txtReachOut.Text")
        '
        'btnBrowse
        '
        Me.btnBrowse.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBrowse.Enabled = False
        Me.btnBrowse.FlatAppearance.BorderSize = 0
        Me.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBrowse.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnBrowse.ForeColor = System.Drawing.Color.White
        Me.btnBrowse.Location = New System.Drawing.Point(744, 223)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(159, 42)
        Me.btnBrowse.TabIndex = 377
        Me.btnBrowse.Text = "BROWSE"
        Me.btnBrowse.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.SystemColors.Control
        Me.PictureBox1.Location = New System.Drawing.Point(563, 160)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(175, 159)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 376
        Me.PictureBox1.TabStop = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'txtTitle
        '
        Me.txtTitle.Enabled = False
        Me.txtTitle.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTitle.Location = New System.Drawing.Point(525, 119)
        Me.txtTitle.Multiline = True
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(443, 35)
        Me.txtTitle.TabIndex = 380
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(522, 98)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(33, 17)
        Me.Label5.TabIndex = 379
        Me.Label5.Text = "TITLE"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.btnSave.Enabled = False
        Me.btnSave.FlatAppearance.BorderSize = 0
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(735, 662)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(233, 51)
        Me.btnSave.TabIndex = 381
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.BackColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.btnEdit.FlatAppearance.BorderSize = 0
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.ForeColor = System.Drawing.Color.White
        Me.btnEdit.Location = New System.Drawing.Point(525, 662)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(200, 51)
        Me.btnEdit.TabIndex = 382
        Me.btnEdit.Text = "EDIT"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnEdit2)
        Me.Panel3.Controls.Add(Me.btnSave2)
        Me.Panel3.Controls.Add(Me.cmbFontSize3)
        Me.Panel3.Controls.Add(Me.cmbFont3)
        Me.Panel3.Controls.Add(Me.cmbFontSize2)
        Me.Panel3.Controls.Add(Me.cmbFont2)
        Me.Panel3.Controls.Add(Me.cmbFontSize)
        Me.Panel3.Controls.Add(Me.cmbFont)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.lblReachOut)
        Me.Panel3.Controls.Add(Me.lblDescription)
        Me.Panel3.Controls.Add(Me.lblTitle)
        Me.Panel3.Location = New System.Drawing.Point(42, 78)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(455, 635)
        Me.Panel3.TabIndex = 383
        '
        'btnEdit2
        '
        Me.btnEdit2.BackColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.btnEdit2.FlatAppearance.BorderSize = 0
        Me.btnEdit2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit2.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit2.ForeColor = System.Drawing.Color.White
        Me.btnEdit2.Location = New System.Drawing.Point(53, 458)
        Me.btnEdit2.Name = "btnEdit2"
        Me.btnEdit2.Size = New System.Drawing.Size(165, 51)
        Me.btnEdit2.TabIndex = 396
        Me.btnEdit2.Text = "EDIT"
        Me.btnEdit2.UseVisualStyleBackColor = False
        '
        'btnSave2
        '
        Me.btnSave2.BackColor = System.Drawing.Color.FromArgb(CType(CType(66, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.btnSave2.FlatAppearance.BorderSize = 0
        Me.btnSave2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave2.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave2.ForeColor = System.Drawing.Color.White
        Me.btnSave2.Location = New System.Drawing.Point(224, 458)
        Me.btnSave2.Name = "btnSave2"
        Me.btnSave2.Size = New System.Drawing.Size(165, 51)
        Me.btnSave2.TabIndex = 395
        Me.btnSave2.Text = "SAVE"
        Me.btnSave2.UseVisualStyleBackColor = False
        '
        'cmbFontSize3
        '
        Me.cmbFontSize3.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbFontSize3.FormattingEnabled = True
        Me.cmbFontSize3.Location = New System.Drawing.Point(233, 388)
        Me.cmbFontSize3.Name = "cmbFontSize3"
        Me.cmbFontSize3.Size = New System.Drawing.Size(156, 28)
        Me.cmbFontSize3.TabIndex = 393
        '
        'cmbFont3
        '
        Me.cmbFont3.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbFont3.FormattingEnabled = True
        Me.cmbFont3.Location = New System.Drawing.Point(62, 389)
        Me.cmbFont3.Name = "cmbFont3"
        Me.cmbFont3.Size = New System.Drawing.Size(165, 28)
        Me.cmbFont3.TabIndex = 392
        '
        'cmbFontSize2
        '
        Me.cmbFontSize2.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbFontSize2.FormattingEnabled = True
        Me.cmbFontSize2.Location = New System.Drawing.Point(233, 281)
        Me.cmbFontSize2.Name = "cmbFontSize2"
        Me.cmbFontSize2.Size = New System.Drawing.Size(156, 28)
        Me.cmbFontSize2.TabIndex = 390
        '
        'cmbFont2
        '
        Me.cmbFont2.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbFont2.FormattingEnabled = True
        Me.cmbFont2.Location = New System.Drawing.Point(62, 282)
        Me.cmbFont2.Name = "cmbFont2"
        Me.cmbFont2.Size = New System.Drawing.Size(165, 28)
        Me.cmbFont2.TabIndex = 389
        '
        'cmbFontSize
        '
        Me.cmbFontSize.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbFontSize.FormattingEnabled = True
        Me.cmbFontSize.Location = New System.Drawing.Point(233, 163)
        Me.cmbFontSize.Name = "cmbFontSize"
        Me.cmbFontSize.Size = New System.Drawing.Size(156, 28)
        Me.cmbFontSize.TabIndex = 387
        '
        'cmbFont
        '
        Me.cmbFont.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbFont.FormattingEnabled = True
        Me.cmbFont.Location = New System.Drawing.Point(62, 163)
        Me.cmbFont.Name = "cmbFont"
        Me.cmbFont.Size = New System.Drawing.Size(165, 28)
        Me.cmbFont.TabIndex = 386
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(163, 49)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(126, 17)
        Me.Label6.TabIndex = 383
        Me.Label6.Text = "FONT AND FONT SIZE"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblReachOut
        '
        Me.lblReachOut.AutoSize = True
        Me.lblReachOut.Location = New System.Drawing.Point(176, 346)
        Me.lblReachOut.Name = "lblReachOut"
        Me.lblReachOut.Size = New System.Drawing.Size(70, 17)
        Me.lblReachOut.TabIndex = 382
        Me.lblReachOut.Text = "REACHOUT"
        Me.lblReachOut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Location = New System.Drawing.Point(166, 235)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(83, 17)
        Me.lblDescription.TabIndex = 381
        Me.lblDescription.Text = "DESCRIPTION"
        Me.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Location = New System.Drawing.Point(185, 114)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(33, 17)
        Me.lblTitle.TabIndex = 380
        Me.lblTitle.Text = "TITLE"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmCMS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1048, 758)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtTitle)
        Me.Controls.Add(Me.txtAboutUs)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtReachOut)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Century Gothic", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmCMS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.btnClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents btnClose As PictureBox
    Friend WithEvents txtAboutUs As RichTextBox
    Friend WithEvents txtReachOut As RichTextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents lblReachOut As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents cmbFontSize As ComboBox
    Friend WithEvents cmbFont As ComboBox
    Friend WithEvents cmbFontSize2 As ComboBox
    Friend WithEvents cmbFont2 As ComboBox
    Friend WithEvents cmbFontSize3 As ComboBox
    Friend WithEvents cmbFont3 As ComboBox
    Friend WithEvents btnSave2 As Button
    Friend WithEvents btnEdit2 As Button
End Class
