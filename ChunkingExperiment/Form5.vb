Imports Guna.UI2.WinForms

Public Class Form5
    Public result_data As New List(Of String())

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ResultGV.Rows.Clear()

        If ResultGV.Columns.Count = 0 Then
            With ResultGV.Columns
                .Add("No", "No")
                .Add("Set", "Set")
                .Add("Item1", "Item 1")
                .Add("Item2", "Item 2")
                .Add("Answer", "Answer")
                .Add("Correct", "Correct")
                .Add("TimeTaken", "Time Taken (s)")
            End With
        End If

        For Each row As String() In result_data
            ResultGV.Rows.Add(row)
        Next
    End Sub

End Class