Imports System.IO

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim filePath As String = "saaple.txt"

            Using writer As New StreamWriter(filePath)
                writer.WriteLine("Hello, this is a test file")
                writer.WriteLine("Second line of the text")
            End Using

            MessageBox.Show("Data Written successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
