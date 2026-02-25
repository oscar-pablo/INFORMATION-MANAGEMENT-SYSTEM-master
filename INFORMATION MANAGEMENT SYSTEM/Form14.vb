Imports Microsoft.VisualBasic.Logging

Public Class ResetForm
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Dim Login As New Login
        Login.Show()
    End Sub
End Class