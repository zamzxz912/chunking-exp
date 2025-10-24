Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MinzButton.FlatAppearance.BorderSize = 0
        MinzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MinzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        CloseButton.FlatAppearance.BorderSize = 0
        CloseButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        CloseButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        MaxzButton.FlatAppearance.BorderSize = 0
        MaxzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MaxzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        AddHandler MinzButton.MouseEnter, AddressOf IconButtonMinimize_MouseEnter
        AddHandler MinzButton.MouseLeave, AddressOf IconButtonMinimize_MouseLeave
        AddHandler MinzButton.MouseDown, AddressOf IconButtonMinimize_MouseDown
        AddHandler MinzButton.MouseUp, AddressOf IconButtonMinimize_MouseUp
        AddHandler CloseButton.MouseEnter, AddressOf IconButtonClose_MouseEnter
        AddHandler CloseButton.MouseLeave, AddressOf IconButtonClose_MouseLeave
        AddHandler CloseButton.MouseDown, AddressOf IconButtonClose_MouseDown
        AddHandler CloseButton.MouseUp, AddressOf IconButtonClose_MouseUp
        AddHandler MinzButton.Click, AddressOf IconButtonMinimize_Click
        AddHandler CloseButton.Click, AddressOf IconButtonClose_Click
        AddHandler MaxzButton.MouseEnter, AddressOf IconButtonMaximize_MouseEnter
        AddHandler MaxzButton.MouseLeave, AddressOf IconButtonMaximize_MouseLeave
        AddHandler MaxzButton.MouseDown, AddressOf IconButtonMaximize_MouseDown
        AddHandler MaxzButton.MouseUp, AddressOf IconButtonMaximize_MouseUp
        AddHandler MaxzButton.Click, AddressOf IconButtonMaximize_Click
    End Sub

    Private Sub CharPlayBtn_Click(sender As Object, e As EventArgs) Handles CharPlayBtn.Click
        Me.Hide()
        Dim f2 As New Form2()
        f2.Show()
    End Sub

    Private Sub ColPlayBtn_Click(sender As Object, e As EventArgs) Handles ColPlayBtn.Click
        Me.Hide()
        Dim f3 As New Form3()
        f3.Show()
    End Sub

    Private Sub ImgPlayBtn_Click(sender As Object, e As EventArgs) Handles ImgPlayBtn.Click
        Me.Hide()
        Dim f4 As New Form4()
        f4.Show()
    End Sub

    Private Sub IconButtonMinimize_Click(sender As Object, e As EventArgs)
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub IconButtonClose_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub IconButtonMinimize_MouseEnter(sender As Object, e As EventArgs)
        MinzButton.IconColor = Color.LightGreen
    End Sub

    Private Sub IconButtonMinimize_MouseLeave(sender As Object, e As EventArgs)
        MinzButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonMinimize_MouseDown(sender As Object, e As MouseEventArgs)
        MinzButton.IconColor = Color.DarkGreen
    End Sub

    Private Sub IconButtonMinimize_MouseUp(sender As Object, e As MouseEventArgs)
        MinzButton.IconColor = Color.Green
    End Sub

    Private Sub IconButtonClose_MouseEnter(sender As Object, e As EventArgs)
        CloseButton.IconColor = Color.Red
    End Sub

    Private Sub IconButtonClose_MouseLeave(sender As Object, e As EventArgs)
        CloseButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonClose_MouseDown(sender As Object, e As MouseEventArgs)
        CloseButton.IconColor = Color.DarkRed
    End Sub

    Private Sub IconButtonClose_MouseUp(sender As Object, e As MouseEventArgs)
        CloseButton.IconColor = Color.Red
    End Sub

    Private Sub IconButtonMaximize_MouseEnter(sender As Object, e As EventArgs)
        MaxzButton.IconColor = Color.LightBlue
    End Sub

    Private Sub IconButtonMaximize_MouseLeave(sender As Object, e As EventArgs)
        MaxzButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonMaximize_MouseDown(sender As Object, e As MouseEventArgs)
        MaxzButton.IconColor = Color.DarkBlue
    End Sub

    Private Sub IconButtonMaximize_MouseUp(sender As Object, e As MouseEventArgs)
        MaxzButton.IconColor = Color.Blue
    End Sub

    Private Sub IconButtonMaximize_Click(sender As Object, e As EventArgs)
        If Me.WindowState = FormWindowState.Normal Then
            Me.WindowState = FormWindowState.Maximized
            MaxzButton.IconColor = Color.DarkBlue
        Else
            Me.WindowState = FormWindowState.Normal
            MaxzButton.IconColor = Color.Blue
        End If
    End Sub
End Class
