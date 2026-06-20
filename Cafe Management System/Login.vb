Public Class Login
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'If Username.Text = "" Or Password.Text = "" Then
        '    MsgBox("Enter UserName and Password")
        'ElseIf Username.Text = "Admin" And Password.Text = "Password" Then
        Dim obj = New Items
        obj.Show()
        Me.Hide()

        'Else
        '    MsgBox("Wrong UserName or Password")
        '    Username.Text = ""
        '    Password.Text = ""


        'End If
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        Dim obj = New Orders
        obj.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint
        'Application.Exit()
    End Sub
End Class
