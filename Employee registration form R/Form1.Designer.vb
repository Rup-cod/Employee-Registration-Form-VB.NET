<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.btnsubmit = New System.Windows.Forms.Button()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.lblemployeeid = New System.Windows.Forms.Label()
        Me.lblempname = New System.Windows.Forms.Label()
        Me.lblmobile = New System.Windows.Forms.Label()
        Me.lblDOB = New System.Windows.Forms.Label()
        Me.lblgender = New System.Windows.Forms.Label()
        Me.lbldepartment = New System.Windows.Forms.Label()
        Me.lblDesignation = New System.Windows.Forms.Label()
        Me.dtpDOB = New System.Windows.Forms.DateTimePicker()
        Me.rdomale = New System.Windows.Forms.RadioButton()
        Me.txtemployeeid = New System.Windows.Forms.TextBox()
        Me.cmpdepartment = New System.Windows.Forms.ComboBox()
        Me.txtname = New System.Windows.Forms.TextBox()
        Me.txtmobile = New System.Windows.Forms.TextBox()
        Me.rdofemale = New System.Windows.Forms.RadioButton()
        Me.cmbdesignation = New System.Windows.Forms.ComboBox()
        Me.show = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.btn_update = New System.Windows.Forms.Button()
        Me.btn_del = New System.Windows.Forms.Button()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnsubmit
        '
        Me.btnsubmit.Location = New System.Drawing.Point(127, 267)
        Me.btnsubmit.Name = "btnsubmit"
        Me.btnsubmit.Size = New System.Drawing.Size(107, 38)
        Me.btnsubmit.TabIndex = 0
        Me.btnsubmit.Text = "Submit"
        Me.btnsubmit.UseVisualStyleBackColor = True
        '
        'btnclose
        '
        Me.btnclose.Location = New System.Drawing.Point(274, 267)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(107, 38)
        Me.btnclose.TabIndex = 1
        Me.btnclose.Text = "Close"
        Me.btnclose.UseVisualStyleBackColor = True
        '
        'lblemployeeid
        '
        Me.lblemployeeid.AutoSize = True
        Me.lblemployeeid.Location = New System.Drawing.Point(8, 11)
        Me.lblemployeeid.Name = "lblemployeeid"
        Me.lblemployeeid.Size = New System.Drawing.Size(67, 13)
        Me.lblemployeeid.TabIndex = 2
        Me.lblemployeeid.Text = "Employee ID"
        '
        'lblempname
        '
        Me.lblempname.AutoSize = True
        Me.lblempname.Location = New System.Drawing.Point(8, 51)
        Me.lblempname.Name = "lblempname"
        Me.lblempname.Size = New System.Drawing.Size(84, 13)
        Me.lblempname.TabIndex = 3
        Me.lblempname.Text = "Employee Name"
        '
        'lblmobile
        '
        Me.lblmobile.AutoSize = True
        Me.lblmobile.Location = New System.Drawing.Point(8, 88)
        Me.lblmobile.Name = "lblmobile"
        Me.lblmobile.Size = New System.Drawing.Size(93, 13)
        Me.lblmobile.TabIndex = 4
        Me.lblmobile.Text = "Employee Number"
        '
        'lblDOB
        '
        Me.lblDOB.AutoSize = True
        Me.lblDOB.Location = New System.Drawing.Point(8, 129)
        Me.lblDOB.Name = "lblDOB"
        Me.lblDOB.Size = New System.Drawing.Size(68, 13)
        Me.lblDOB.TabIndex = 5
        Me.lblDOB.Text = "Date Of Birth"
        '
        'lblgender
        '
        Me.lblgender.AutoSize = True
        Me.lblgender.Location = New System.Drawing.Point(8, 169)
        Me.lblgender.Name = "lblgender"
        Me.lblgender.Size = New System.Drawing.Size(42, 13)
        Me.lblgender.TabIndex = 6
        Me.lblgender.Text = "Gender"
        '
        'lbldepartment
        '
        Me.lbldepartment.AutoSize = True
        Me.lbldepartment.Location = New System.Drawing.Point(11, 208)
        Me.lbldepartment.Name = "lbldepartment"
        Me.lbldepartment.Size = New System.Drawing.Size(62, 13)
        Me.lbldepartment.TabIndex = 7
        Me.lbldepartment.Text = "Department"
        '
        'lblDesignation
        '
        Me.lblDesignation.AutoSize = True
        Me.lblDesignation.Location = New System.Drawing.Point(11, 248)
        Me.lblDesignation.Name = "lblDesignation"
        Me.lblDesignation.Size = New System.Drawing.Size(63, 13)
        Me.lblDesignation.TabIndex = 8
        Me.lblDesignation.Text = "Designation"
        '
        'dtpDOB
        '
        Me.dtpDOB.Location = New System.Drawing.Point(127, 129)
        Me.dtpDOB.Name = "dtpDOB"
        Me.dtpDOB.Size = New System.Drawing.Size(316, 20)
        Me.dtpDOB.TabIndex = 9
        '
        'rdomale
        '
        Me.rdomale.AutoSize = True
        Me.rdomale.Location = New System.Drawing.Point(127, 169)
        Me.rdomale.Name = "rdomale"
        Me.rdomale.Size = New System.Drawing.Size(48, 17)
        Me.rdomale.TabIndex = 10
        Me.rdomale.TabStop = True
        Me.rdomale.Text = "Male"
        Me.rdomale.UseVisualStyleBackColor = True
        '
        'txtemployeeid
        '
        Me.txtemployeeid.Location = New System.Drawing.Point(126, 11)
        Me.txtemployeeid.Name = "txtemployeeid"
        Me.txtemployeeid.ReadOnly = True
        Me.txtemployeeid.Size = New System.Drawing.Size(317, 20)
        Me.txtemployeeid.TabIndex = 11
        '
        'cmpdepartment
        '
        Me.cmpdepartment.FormattingEnabled = True
        Me.cmpdepartment.Location = New System.Drawing.Point(105, 208)
        Me.cmpdepartment.Name = "cmpdepartment"
        Me.cmpdepartment.Size = New System.Drawing.Size(276, 21)
        Me.cmpdepartment.TabIndex = 12
        '
        'txtname
        '
        Me.txtname.Location = New System.Drawing.Point(127, 48)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(317, 20)
        Me.txtname.TabIndex = 13
        '
        'txtmobile
        '
        Me.txtmobile.Location = New System.Drawing.Point(127, 88)
        Me.txtmobile.Name = "txtmobile"
        Me.txtmobile.Size = New System.Drawing.Size(317, 20)
        Me.txtmobile.TabIndex = 14
        '
        'rdofemale
        '
        Me.rdofemale.AutoSize = True
        Me.rdofemale.Location = New System.Drawing.Point(259, 169)
        Me.rdofemale.Name = "rdofemale"
        Me.rdofemale.Size = New System.Drawing.Size(59, 17)
        Me.rdofemale.TabIndex = 15
        Me.rdofemale.TabStop = True
        Me.rdofemale.Text = "Female"
        Me.rdofemale.UseVisualStyleBackColor = True
        '
        'cmbdesignation
        '
        Me.cmbdesignation.FormattingEnabled = True
        Me.cmbdesignation.Location = New System.Drawing.Point(105, 240)
        Me.cmbdesignation.Name = "cmbdesignation"
        Me.cmbdesignation.Size = New System.Drawing.Size(276, 21)
        Me.cmbdesignation.TabIndex = 16
        '
        'show
        '
        Me.show.Location = New System.Drawing.Point(750, 56)
        Me.show.Name = "show"
        Me.show.Size = New System.Drawing.Size(98, 46)
        Me.show.TabIndex = 17
        Me.show.Text = "show"
        Me.show.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(449, 108)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(645, 354)
        Me.DataGridView1.TabIndex = 18
        '
        'btn_update
        '
        Me.btn_update.Location = New System.Drawing.Point(127, 320)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Size = New System.Drawing.Size(115, 46)
        Me.btn_update.TabIndex = 19
        Me.btn_update.Text = "update"
        Me.btn_update.UseVisualStyleBackColor = True
        '
        'btn_del
        '
        Me.btn_del.Location = New System.Drawing.Point(266, 320)
        Me.btn_del.Name = "btn_del"
        Me.btn_del.Size = New System.Drawing.Size(115, 46)
        Me.btn_del.TabIndex = 20
        Me.btn_del.Text = "Delete"
        Me.btn_del.UseVisualStyleBackColor = True
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(590, 12)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(276, 21)
        Me.ComboBox1.TabIndex = 21
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(463, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(111, 13)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "Department searching"
        '
        'ComboBox2
        '
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(126, 426)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(276, 21)
        Me.ComboBox2.TabIndex = 23
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 429)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 13)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "gender searching"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1131, 501)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.btn_del)
        Me.Controls.Add(Me.btn_update)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.show)
        Me.Controls.Add(Me.cmbdesignation)
        Me.Controls.Add(Me.rdofemale)
        Me.Controls.Add(Me.txtmobile)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.cmpdepartment)
        Me.Controls.Add(Me.txtemployeeid)
        Me.Controls.Add(Me.rdomale)
        Me.Controls.Add(Me.dtpDOB)
        Me.Controls.Add(Me.lblDesignation)
        Me.Controls.Add(Me.lbldepartment)
        Me.Controls.Add(Me.lblgender)
        Me.Controls.Add(Me.lblDOB)
        Me.Controls.Add(Me.lblmobile)
        Me.Controls.Add(Me.lblempname)
        Me.Controls.Add(Me.lblemployeeid)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btnsubmit)
        Me.Name = "Form1"
        Me.Text = "Employee Registration Form"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnsubmit As System.Windows.Forms.Button
    Friend WithEvents btnclose As System.Windows.Forms.Button
    Friend WithEvents lblemployeeid As System.Windows.Forms.Label
    Friend WithEvents lblempname As System.Windows.Forms.Label
    Friend WithEvents lblmobile As System.Windows.Forms.Label
    Friend WithEvents lblDOB As System.Windows.Forms.Label
    Friend WithEvents lblgender As System.Windows.Forms.Label
    Friend WithEvents lbldepartment As System.Windows.Forms.Label
    Friend WithEvents lblDesignation As System.Windows.Forms.Label
    Friend WithEvents dtpDOB As System.Windows.Forms.DateTimePicker
    Friend WithEvents rdomale As System.Windows.Forms.RadioButton
    Friend WithEvents txtemployeeid As System.Windows.Forms.TextBox
    Friend WithEvents cmpdepartment As System.Windows.Forms.ComboBox
    Friend WithEvents txtname As System.Windows.Forms.TextBox
    Friend WithEvents txtmobile As System.Windows.Forms.TextBox
    Friend WithEvents rdofemale As System.Windows.Forms.RadioButton
    Friend WithEvents cmbdesignation As System.Windows.Forms.ComboBox
    Friend WithEvents show As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents btn_update As System.Windows.Forms.Button
    Friend WithEvents btn_del As System.Windows.Forms.Button
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ComboBox2 As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label

End Class
