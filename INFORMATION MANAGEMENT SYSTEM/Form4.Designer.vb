<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AppointmentForm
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
        Me.Back = New System.Windows.Forms.Button()
        Me.Proceed = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Back
        '
        Me.Back.BackColor = System.Drawing.Color.Crimson
        Me.Back.Location = New System.Drawing.Point(545, 362)
        Me.Back.Name = "Back"
        Me.Back.Size = New System.Drawing.Size(99, 40)
        Me.Back.TabIndex = 0
        Me.Back.Text = "BACK"
        Me.Back.UseVisualStyleBackColor = False
        '
        'Proceed
        '
        Me.Proceed.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.Proceed.Location = New System.Drawing.Point(690, 362)
        Me.Proceed.Name = "Proceed"
        Me.Proceed.Size = New System.Drawing.Size(107, 40)
        Me.Proceed.TabIndex = 1
        Me.Proceed.Text = "PROCEED"
        Me.Proceed.UseVisualStyleBackColor = False
        '
        'AppointmentForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Proceed)
        Me.Controls.Add(Me.Back)
        Me.Name = "AppointmentForm"
        Me.Text = "Appointment Form"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Back As Button
    Friend WithEvents Proceed As Button
End Class
