<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DashBoard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DashBoard))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.navPatientForm = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.LabResults = New System.Windows.Forms.Button()
        Me.PaymentDetails = New System.Windows.Forms.Button()
        Me.PictureBox5 = New System.Windows.Forms.PictureBox()
        Me.Reports = New System.Windows.Forms.Button()
        Me.Appointments = New System.Windows.Forms.Button()
        Me.DrugDischarged = New System.Windows.Forms.Button()
        Me.PatientsAttended = New System.Windows.Forms.Button()
        Me.navDoctorsForm = New System.Windows.Forms.Button()
        Me.navDrugForm = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.navDisease = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Location = New System.Drawing.Point(0, 1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1015, 27)
        Me.Panel1.TabIndex = 0
        '
        'navPatientForm
        '
        Me.navPatientForm.BackColor = System.Drawing.SystemColors.HotTrack
        Me.navPatientForm.Location = New System.Drawing.Point(274, 214)
        Me.navPatientForm.Name = "navPatientForm"
        Me.navPatientForm.Padding = New System.Windows.Forms.Padding(2)
        Me.navPatientForm.Size = New System.Drawing.Size(202, 39)
        Me.navPatientForm.TabIndex = 1
        Me.navPatientForm.Text = "Patient Form"
        Me.navPatientForm.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Cyan
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.LabResults)
        Me.Panel2.Controls.Add(Me.PaymentDetails)
        Me.Panel2.Controls.Add(Me.PictureBox5)
        Me.Panel2.Controls.Add(Me.Reports)
        Me.Panel2.Controls.Add(Me.Appointments)
        Me.Panel2.Controls.Add(Me.DrugDischarged)
        Me.Panel2.Controls.Add(Me.PatientsAttended)
        Me.Panel2.Location = New System.Drawing.Point(0, 1)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(200, 544)
        Me.Panel2.TabIndex = 2
        '
        'LabResults
        '
        Me.LabResults.BackColor = System.Drawing.SystemColors.HotTrack
        Me.LabResults.Location = New System.Drawing.Point(3, 472)
        Me.LabResults.Name = "LabResults"
        Me.LabResults.Padding = New System.Windows.Forms.Padding(2)
        Me.LabResults.Size = New System.Drawing.Size(194, 39)
        Me.LabResults.TabIndex = 13
        Me.LabResults.Text = "Lab Results"
        Me.LabResults.UseVisualStyleBackColor = False
        '
        'PaymentDetails
        '
        Me.PaymentDetails.BackColor = System.Drawing.SystemColors.HotTrack
        Me.PaymentDetails.Location = New System.Drawing.Point(3, 416)
        Me.PaymentDetails.Name = "PaymentDetails"
        Me.PaymentDetails.Padding = New System.Windows.Forms.Padding(2)
        Me.PaymentDetails.Size = New System.Drawing.Size(194, 39)
        Me.PaymentDetails.TabIndex = 12
        Me.PaymentDetails.Text = "Payment Details"
        Me.PaymentDetails.UseVisualStyleBackColor = False
        '
        'PictureBox5
        '
        Me.PictureBox5.BackgroundImage = CType(resources.GetObject("PictureBox5.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox5.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(200, 157)
        Me.PictureBox5.TabIndex = 8
        Me.PictureBox5.TabStop = False
        '
        'Reports
        '
        Me.Reports.BackColor = System.Drawing.SystemColors.HotTrack
        Me.Reports.Location = New System.Drawing.Point(3, 359)
        Me.Reports.Name = "Reports"
        Me.Reports.Padding = New System.Windows.Forms.Padding(2)
        Me.Reports.Size = New System.Drawing.Size(194, 39)
        Me.Reports.TabIndex = 11
        Me.Reports.Text = "Reports"
        Me.Reports.UseVisualStyleBackColor = False
        '
        'Appointments
        '
        Me.Appointments.BackColor = System.Drawing.SystemColors.HotTrack
        Me.Appointments.Location = New System.Drawing.Point(3, 292)
        Me.Appointments.Name = "Appointments"
        Me.Appointments.Padding = New System.Windows.Forms.Padding(2)
        Me.Appointments.Size = New System.Drawing.Size(194, 39)
        Me.Appointments.TabIndex = 10
        Me.Appointments.Text = "Appointments"
        Me.Appointments.UseVisualStyleBackColor = False
        '
        'DrugDischarged
        '
        Me.DrugDischarged.BackColor = System.Drawing.SystemColors.HotTrack
        Me.DrugDischarged.Location = New System.Drawing.Point(4, 230)
        Me.DrugDischarged.Name = "DrugDischarged"
        Me.DrugDischarged.Padding = New System.Windows.Forms.Padding(2)
        Me.DrugDischarged.Size = New System.Drawing.Size(194, 39)
        Me.DrugDischarged.TabIndex = 8
        Me.DrugDischarged.Text = "Drugs Discharged"
        Me.DrugDischarged.UseVisualStyleBackColor = False
        '
        'PatientsAttended
        '
        Me.PatientsAttended.BackColor = System.Drawing.SystemColors.HotTrack
        Me.PatientsAttended.Location = New System.Drawing.Point(3, 168)
        Me.PatientsAttended.Name = "PatientsAttended"
        Me.PatientsAttended.Padding = New System.Windows.Forms.Padding(2)
        Me.PatientsAttended.Size = New System.Drawing.Size(194, 39)
        Me.PatientsAttended.TabIndex = 9
        Me.PatientsAttended.Text = "Patients Attended"
        Me.PatientsAttended.UseVisualStyleBackColor = False
        '
        'navDoctorsForm
        '
        Me.navDoctorsForm.BackColor = System.Drawing.SystemColors.HotTrack
        Me.navDoctorsForm.Location = New System.Drawing.Point(573, 214)
        Me.navDoctorsForm.Name = "navDoctorsForm"
        Me.navDoctorsForm.Padding = New System.Windows.Forms.Padding(2)
        Me.navDoctorsForm.Size = New System.Drawing.Size(218, 39)
        Me.navDoctorsForm.TabIndex = 3
        Me.navDoctorsForm.Text = "Doctors Form"
        Me.navDoctorsForm.UseVisualStyleBackColor = False
        '
        'navDrugForm
        '
        Me.navDrugForm.BackColor = System.Drawing.SystemColors.HotTrack
        Me.navDrugForm.Location = New System.Drawing.Point(274, 493)
        Me.navDrugForm.Name = "navDrugForm"
        Me.navDrugForm.Padding = New System.Windows.Forms.Padding(2)
        Me.navDrugForm.Size = New System.Drawing.Size(211, 39)
        Me.navDrugForm.TabIndex = 4
        Me.navDrugForm.Text = "Drug Form"
        Me.navDrugForm.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.InitialImage = Nothing
        Me.PictureBox1.Location = New System.Drawing.Point(274, 58)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(202, 150)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox2.Location = New System.Drawing.Point(573, 58)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(218, 150)
        Me.PictureBox2.TabIndex = 4
        Me.PictureBox2.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackgroundImage = CType(resources.GetObject("PictureBox3.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox3.Location = New System.Drawing.Point(274, 293)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(211, 186)
        Me.PictureBox3.TabIndex = 5
        Me.PictureBox3.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.BackgroundImage = CType(resources.GetObject("PictureBox4.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox4.Location = New System.Drawing.Point(573, 293)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(218, 186)
        Me.PictureBox4.TabIndex = 6
        Me.PictureBox4.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(339, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Patient Form"
        '
        'navDisease
        '
        Me.navDisease.BackColor = System.Drawing.SystemColors.HotTrack
        Me.navDisease.Location = New System.Drawing.Point(573, 493)
        Me.navDisease.Name = "navDisease"
        Me.navDisease.Padding = New System.Windows.Forms.Padding(2)
        Me.navDisease.Size = New System.Drawing.Size(218, 39)
        Me.navDisease.TabIndex = 5
        Me.navDisease.Text = "Disease Form"
        Me.navDisease.UseVisualStyleBackColor = False
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Aqua
        Me.Panel3.Controls.Add(Me.Button2)
        Me.Panel3.Controls.Add(Me.Button1)
        Me.Panel3.Location = New System.Drawing.Point(824, 24)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(200, 521)
        Me.Panel3.TabIndex = 8
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Crimson
        Me.Button1.Location = New System.Drawing.Point(0, 481)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(200, 41)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "BACK TO LOGIN"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Red
        Me.Button2.Location = New System.Drawing.Point(0, 8)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(200, 42)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "EXIT APP"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'DashBoard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Silver
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1027, 544)
        Me.Controls.Add(Me.navPatientForm)
        Me.Controls.Add(Me.navDrugForm)
        Me.Controls.Add(Me.navDoctorsForm)
        Me.Controls.Add(Me.navDisease)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox4)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel3)
        Me.Name = "DashBoard"
        Me.Text = "DASHBOARD"
        Me.Panel2.ResumeLayout(False)
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents navPatientForm As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents navDoctorsForm As Button
    Friend WithEvents navDrugForm As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents navDisease As Button
    Friend WithEvents Reports As Button
    Friend WithEvents Appointments As Button
    Friend WithEvents DrugDischarged As Button
    Friend WithEvents PatientsAttended As Button
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PaymentDetails As Button
    Friend WithEvents LabResults As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
End Class
