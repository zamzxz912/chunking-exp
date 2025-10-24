Public Class Form2
    Dim random As New Random()
    Dim timer As New Timer()
    Dim stopwatch As New Stopwatch()
    Dim count As Integer = 0
    Dim max_count As Integer = 12
    Dim experiment_end As Boolean = False
    Dim current_char1 As Char
    Dim current_char2 As Char
    Dim end_delay As New Timer()
    Private result_list As New List(Of String())
    Dim expect_same As Boolean

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        timer.Interval = 1000
        AddHandler timer.Tick, AddressOf Timer_Tick
        stopwatch.Start()
        timer.Start()
        New_Pair()

        StartBtn.Visible = True
        PlayAgainBtn.Visible = False
        ResultBtn.Visible = False

        S1.Visible = False
        S2.Visible = False
        SameBtn.Visible = False
        DiffBtn.Visible = False
        TestLbl.Visible = False
        TimeLbl.Text = "00"

        timer.Interval = 1000
        AddHandler timer.Tick, AddressOf Timer_Tick

        end_delay.Interval = 1000
        AddHandler end_delay.Tick, AddressOf EndDelay_Tick

        MinzButton.FlatAppearance.BorderSize = 0
        MinzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MinzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        CloseButton.FlatAppearance.BorderSize = 0
        CloseButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        CloseButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        MaxzButton.FlatAppearance.BorderSize = 0
        MaxzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MaxzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        BackButton.FlatAppearance.BorderSize = 0
        BackButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        BackButton.FlatAppearance.MouseDownBackColor = Color.Transparent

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
        AddHandler BackButton.MouseEnter, AddressOf IconButtonBack_MouseEnter
        AddHandler BackButton.MouseLeave, AddressOf IconButtonBack_MouseLeave
        AddHandler BackButton.MouseDown, AddressOf IconButtonBack_MouseDown
        AddHandler BackButton.MouseUp, AddressOf IconButtonBack_MouseUp
        AddHandler BackButton.Click, AddressOf BackButton_Click
    End Sub

    Private Sub StartBtn_Click(sender As Object, e As EventArgs) Handles StartBtn.Click
        StartBtn.Visible = False
        S1.Visible = True
        S2.Visible = True
        SameBtn.Visible = True
        DiffBtn.Visible = True
        TestLbl.Visible = True
        PlayAgainBtn.Visible = False
        ResultBtn.Visible = False

        count = 0
        experiment_end = False
        TestLbl.Text = "0/12"
        TimeLbl.Text = "00"

        stopwatch.Reset()
        stopwatch.Start()
        timer.Start()

        New_Pair()
    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        TimeLbl.Text = (stopwatch.Elapsed.TotalSeconds).ToString("00")
    End Sub

    Private Sub EndDelay_Tick(sender As Object, e As EventArgs)
        end_delay.Stop()
        PlayAgainBtn.Visible = True
        ResultBtn.Visible = True
    End Sub

    Private Sub Check_End()
        If count >= max_count Then
            timer.Stop()
            stopwatch.Stop()
            experiment_end = True

            S1.Visible = False
            S2.Visible = False
            SameBtn.Visible = False
            DiffBtn.Visible = False

            TestLbl.Text = "END"
            end_delay.Start()
        End If
    End Sub


    Private Function AreSame(c1 As Char, c2 As Char) As Boolean
        Return Char.ToLower(c1) = Char.ToLower(c2) AndAlso Char.IsUpper(c1) = Char.IsUpper(c2)
    End Function

    Private Sub New_Pair()
        If count >= max_count Then
            timer.Stop()
            stopwatch.Stop()
            experiment_end = True
            MessageBox.Show("Eksperimen selesai.")
            Return
        End If

        Dim isSame As Boolean = (random.Next(100) < 20)

        If isSame Then
            Dim baseChar As Char = GetRandomChar()
            If random.Next(2) = 0 Then
                current_char1 = Char.ToUpper(baseChar)
                current_char2 = Char.ToLower(baseChar)
            Else
                current_char1 = Char.ToLower(baseChar)
                current_char2 = Char.ToUpper(baseChar)
            End If
        Else
            Do
                current_char1 = GetRandomChar()
                current_char2 = GetRandomChar()
            Loop While AreSame(current_char1, current_char2)
        End If

        S1.Text = current_char1
        S2.Text = current_char2

        count += 1
        TestLbl.Text = $"{count}/12"
    End Sub

    Private Function GetRandomChar() As Char
        Dim chars As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
        Return chars(random.Next(chars.Length))
    End Function

    Private Sub SameBtn_Click(sender As Object, e As EventArgs) Handles SameBtn.Click
        If experiment_end Then Return
        Check_Pair(True)
        Check_End()

        Dim answer As String = "SAME"
        Dim is_correct As Boolean = expect_same = True
        Dim time_taken As String = stopwatch.Elapsed.TotalSeconds.ToString("0.00")

        result_list.Add(New String() {
            (count + 1).ToString(),
            "Character",
            S1.Text,
            S2.Text,
            answer,
            If(is_correct, "✔", "✘"),
            time_taken
        })
    End Sub

    Private Sub DiffBtn_Click(sender As Object, e As EventArgs) Handles DiffBtn.Click
        If experiment_end Then Return
        Check_Pair(False)
        Check_End()

        Dim answer As String = "DIFFERENT"
        Dim is_correct As Boolean = expect_same = False
        Dim time_taken As String = stopwatch.Elapsed.TotalSeconds.ToString("0.00")

        result_list.Add(New String() {
            (count + 1).ToString(),
            "Character",
            S1.Text,
            S2.Text,
            answer,
            If(is_correct, "✔", "✘"),
            time_taken
        })

    End Sub

    Private Sub ResultBtn_Click(sender As Object, e As EventArgs) Handles ResultBtn.Click
        Form5.result_data = result_list
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub Check_Pair(isSameSelected As Boolean)
        If count > max_count Then Exit Sub

        expect_same = (Char.ToLower(current_char1) = Char.ToLower(current_char2)) AndAlso
                                      (Char.IsUpper(current_char1) = Char.IsUpper(current_char2))

        New_Pair()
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

    Private Sub IconButtonBack_MouseEnter(sender As Object, e As EventArgs)
        BackButton.IconColor = Color.Cyan
    End Sub

    Private Sub IconButtonBack_MouseLeave(sender As Object, e As EventArgs)
        BackButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonBack_MouseDown(sender As Object, e As MouseEventArgs)
        BackButton.IconColor = Color.DarkCyan
    End Sub

    Private Sub IconButtonBack_MouseUp(sender As Object, e As MouseEventArgs)
        BackButton.IconColor = Color.LightCyan

    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs)
        For Each form As Form In Application.OpenForms
            If TypeOf form Is Form1 Then
                form.Show()
                Me.Close()
                Return
            End If
        Next

        Dim form1 As New Form1()
        form1.Show()
        Me.Close()
    End Sub
End Class
