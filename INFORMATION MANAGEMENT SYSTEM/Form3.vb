Imports System.Data.SqlClient
Imports System.Linq.Expressions
Imports System.Net.NetworkInformation
Public Class PatientForm
    Dim connectionsString As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ITTECH ONE\source\repos\oscar-pablo\INFORMATION-MANAGEMENT-SYSTEM-master\INFORMATION MANAGEMENT SYSTEM\IMS.mdf;Integrated Security=True"
    Private txtFirstName As Object

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub TextBox4_TextChanged_1(sender As Object, e As EventArgs) Handles TextBox4.TextChanged

    End Sub

    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles TextBox7.TextChanged

    End Sub

    Private Sub TextBox27_TextChanged(sender As Object, e As EventArgs) Handles EmergencyContact.TextChanged

    End Sub

    Private Sub TextBox26_TextChanged(sender As Object, e As EventArgs) Handles RelationToEmergence.TextChanged

    End Sub

    Private Sub PatientForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        Dim Dashboard As New DashBoard
        Dashboard.Show()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Using conn As New SqlConnection(connectionsString)
            conn.Open()
            Dim query As String = "INSERT INTO patient (PatientID,FirstName,MiddleName,LastName,DOB,Age,Gender,MaritalStatus,Occupations,BloodGroup,PhoneNumber,EmailAddress,PhysicallAddress,NextOfKin,EmergencyContact,RelationToEmergence,NameToEmergenceContact,NationalID,Date) VALUES (@PatientID,@FirstName,@MiddleName,@LastName,@DOB,@Age,@Gender,@MaritalStatus,@Occupations,@BloodGroup,@PhoneNumber,@EmailAddress,@PhysicallAddress,@NextOfKin,@EmergencyContact,@RelationToEmergence,@NameToEmergenceContact,@NationalID,@Date)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@FirstName", FirstName.Text)
            cmd.Parameters.AddWithValue("@MiddleName", MiddleName.Text)
            cmd.Parameters.AddWithValue("@LastName", LastName.Text)
            cmd.Parameters.AddWithValue("@PatientID", PatientID.Text)
            cmd.Parameters.AddWithValue("@DOB", DOB.Text)
            cmd.Parameters.AddWithValue("@Age", Age.Text)
            cmd.Parameters.AddWithValue("@Gender", Gender.Text)
            cmd.Parameters.AddWithValue("@MaritalStatus", MaritalStatus.Text)
            cmd.Parameters.AddWithValue("@Occupations", Occupations.Text)
            cmd.Parameters.AddWithValue("@BloodGroup", BloodGroup.Text)
            cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber.Text)
            cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress.Text)
            cmd.Parameters.AddWithValue("@PhysicallAddress", PhysicallAddress.Text)
            cmd.Parameters.AddWithValue("@NextOfKin", NextOfKin.Text)
            cmd.Parameters.AddWithValue("@EmergencyContact", EmergencyContact.Text)
            cmd.Parameters.AddWithValue("@RelationToEmergence", RelationToEmergence.Text)
            cmd.Parameters.AddWithValue("@NameToEmergenceContact", NameToEmergenceContact.Text)
            cmd.Parameters.AddWithValue("@NationalID", NationalID.Text)
            cmd.Parameters.AddWithValue("@Date", DateTime.Now)
            cmd.ExecuteNonQuery()

        End Using
        MessageBox.Show("Data saved successfully!!")
        ClearForm()
        'CatchBlock ex As Excemption)
        'MessageBox.Show("Error: " & Exception.Message)
        ' End Try
    End Sub
    Private Sub ClearForm()



        FirstName.Text = ""
        'dtpDOB.Value = DateTime.Now
        'txtAddress.Text = ""
    End Sub

    Private Sub rbFemale_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Age_TextChanged(sender As Object, e As EventArgs) Handles Age.TextChanged

    End Sub

    Private Sub Gender_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Gender.SelectedIndexChanged
        Gender.Items.Add("Male")
        Gender.Items.Add("Female")
    End Sub
End Class