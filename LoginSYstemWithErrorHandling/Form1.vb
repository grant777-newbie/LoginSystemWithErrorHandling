Public Class Form1
    Public Class EmptyFieldException
        Inherits ApplicationException

        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class

    Private Sub btnClick_Click(sender As Object, e As EventArgs) Handles btnClick.Click

        Try
            Dim username As String = txtName.Text.Trim()
            Dim password As String = txtPassword.Text.Trim()

            If username = "" OrElse password = "" Then
                Throw New EmptyFieldException("Username and password cannot be empty")
            End If
            lblResult.Text = "Login Successful! " & username

        Catch ex As EmptyFieldException
            lblResult.Text = ex.message
        End Try
    End Sub



End Class
