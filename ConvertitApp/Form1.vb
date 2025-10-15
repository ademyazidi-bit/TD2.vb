Public Class Form1
    Dim VD As Double
    Dim VE As Double
    Private Sub Form1_Load(sender As Object, e As EventArgs)

    End Sub

    Private Sub BtnConvertir_click(sender As Object, e As EventArgs) Handles BtnConvertir.Click
        If TextEu.Text = "" Then
            MsgBox("entrez une valeur ", MsgBoxStyle.Critical, "erreur")
            Exit Sub
        End If
        VE = Val(TextEu.Text)
        VD = VE / 0.29
        LabelResult.Text = VD.ToString("0.00 DT")
    End Sub

    Private Sub BtnRes_click(sender As Object, e As EventArgs) Handles BtnRes.Click
        TextEu.Text = ""
        LabelResult.Text = ""



    End Sub


End Class
