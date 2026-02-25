Imports System.Data.SqlClient
Public Class Login
    Private Sub btn_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUSERNAME.Text
        Dim password As String = txtPASSWORD.Text

        If AuthenticateUser(username, password) Then
            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' Proceed to main form
            Me.Hide()
            Dim DashBoard As New DashBoard
            DashBoard.Show()
        Else
            MessageBox.Show("Invalid username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Function AuthenticateUser(Username As String, Password As String) As Boolean
        Dim connectionString As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ITTECH ONE\source\repos\oscar-pablo\INFORMATION-MANAGEMENT-SYSTEM-master\INFORMATION MANAGEMENT SYSTEM\IMS.mdf;Integrated Security=True"
        Dim query As String = "SELECT COUNT(*) FROM login WHERE Username=@Username AND Password=@Password"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Username", Username)
                cmd.Parameters.AddWithValue("@Password", Password)
                conn.Open()
                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return result > 0
            End Using
        End Using
    End Function


    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles ShowPassword.CheckedChanged
        If ShowPassword.Checked Then
            txtPASSWORD.PasswordChar = ""
        Else
            txtPASSWORD.PasswordChar = "*"


        End If
    End Sub

    Private Sub txtPASSWORD_TextChanged(sender As Object, e As EventArgs) Handles txtPASSWORD.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Application.Exit()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtUSERNAME_TextChanged(sender As Object, e As EventArgs) Handles txtUSERNAME.TextChanged

    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        Dim CresidentialReset As New CresidentialReset
        CresidentialReset.Show()
        Me.Hide()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub
End Class
