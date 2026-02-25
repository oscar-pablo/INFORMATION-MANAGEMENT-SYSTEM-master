Public Class DashBoard
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub navPatientForm_Click(sender As Object, e As EventArgs) Handles navPatientForm.Click
        Dim PatientForm As New PatientForm
        PatientForm.Show()
        Me.Hide()
    End Sub

    Private Sub navDoctorsForm_Click(sender As Object, e As EventArgs) Handles navDoctorsForm.Click
        Dim DoctorsForm As New DoctorsForm
        DoctorsForm.Show()
        Me.Hide()
    End Sub

    Private Sub navDisease_Click(sender As Object, e As EventArgs) Handles navDisease.Click
        Dim DiseaseForm As New DiseaseForm
        DiseaseForm.Show()
        Me.Hide()
    End Sub

    Private Sub navDrugForm_Click(sender As Object, e As EventArgs) Handles navDrugForm.Click
        Dim DrugForm As New DrugForm
        DrugForm.Show()
        Me.Hide()
    End Sub

    Private Sub PatientsAttended_Click(sender As Object, e As EventArgs) Handles PatientsAttended.Click
        Dim PatientsAttendedForm As New PatientsAttendedForm
        PatientsAttendedForm.Show()
    End Sub

    Private Sub DrugDischarged_Click(sender As Object, e As EventArgs) Handles DrugDischarged.Click
        Dim DrugsDischargedForm As New DrugsDischargedForm
        DrugsDischargedForm.Show()
    End Sub

    Private Sub Appointments_Click(sender As Object, e As EventArgs) Handles Appointments.Click
        Dim AppointmentForm As New AppointmentForm
        AppointmentForm.Show()
    End Sub

    Private Sub Reports_Click(sender As Object, e As EventArgs) Handles Reports.Click
        Dim Reports As New Reports
        Reports.Show()
    End Sub

    Private Sub PaymentDetails_Click(sender As Object, e As EventArgs) Handles PaymentDetails.Click
        Dim PaymentDetails As New PaymentDetails
        PaymentDetails.Show()
    End Sub

    Private Sub LabResults_Click(sender As Object, e As EventArgs) Handles LabResults.Click
        Dim LabResults As New LabResults
        LabResults.Show()
    End Sub

    Private Sub DashBoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Dim Login As New Login
        Login.Show()
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Application.Exit()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        Dim login As New Login
        login.Show()
    End Sub
End Class