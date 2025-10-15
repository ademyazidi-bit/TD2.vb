Public Class Form1
    Dim B As Double = 5
    Dim F As Double = 2
    Dim BO As Double = 1.5
    Dim D As Double = 3

    Private Sub CheckedListBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
    Private Sub btncal_click(sender As Object, e As EventArgs) Handles btncal.Click
        Dim S As Double = 0
        If (ChkBurger.Checked = False AndAlso ChkFrites.Checked = False AndAlso ChkBoisson.Checked = False AndAlso ChkDessert.Checked = False) Then
            MsgBox("cochez au moins un élément", MsgBoxStyle.Critical, "Ereur")
            Exit Sub
        End If

        If (ChkBurger.Checked) Then
            S += B
        End If
        If (ChkFrites.Checked) Then
            S += F
        End If
        If (ChkBoisson.Checked) Then
            S += BO
        End If
        If (ChkDessert.Checked) Then
            S += D
        End If

        lblTotal.Text = S

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles ChkBurger.CheckedChanged


    End Sub

    Private Sub btef_Click(sender As Object, e As EventArgs) Handles btef.Click
        ChkBurger.Checked = False
        ChkFrites.Checked = False
        ChkBoisson.Checked = False
        ChkDessert.Checked = False


        lblTotal.Text = ""


    End Sub
End Class
