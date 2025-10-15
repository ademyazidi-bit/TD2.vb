<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        LabelMT = New Label()
        TextEu = New TextBox()
        BtnConvertir = New Button()
        BtnRes = New Button()
        LabelMnt = New Label()
        LabelResult = New Label()
        SuspendLayout()
        ' 
        ' LabelMT
        ' 
        LabelMT.AutoSize = True
        LabelMT.Location = New Point(88, 114)
        LabelMT.Name = "LabelMT"
        LabelMT.Size = New Size(125, 20)
        LabelMT.TabIndex = 0
        LabelMT.Text = "Montant en euros"
        ' 
        ' TextEu
        ' 
        TextEu.Location = New Point(232, 111)
        TextEu.Name = "TextEu"
        TextEu.Size = New Size(125, 27)
        TextEu.TabIndex = 1
        ' 
        ' BtnConvertir
        ' 
        BtnConvertir.Location = New Point(498, 114)
        BtnConvertir.Name = "BtnConvertir"
        BtnConvertir.Size = New Size(94, 29)
        BtnConvertir.TabIndex = 2
        BtnConvertir.Text = "Convertir"
        BtnConvertir.UseVisualStyleBackColor = True
        ' 
        ' BtnRes
        ' 
        BtnRes.Location = New Point(498, 194)
        BtnRes.Name = "BtnRes"
        BtnRes.Size = New Size(94, 29)
        BtnRes.TabIndex = 3
        BtnRes.Text = "Reset"
        BtnRes.UseVisualStyleBackColor = True
        ' 
        ' LabelMnt
        ' 
        LabelMnt.AutoSize = True
        LabelMnt.BackColor = SystemColors.ControlLight
        LabelMnt.Location = New Point(88, 203)
        LabelMnt.Name = "LabelMnt"
        LabelMnt.Size = New Size(123, 20)
        LabelMnt.TabIndex = 4
        LabelMnt.Text = "Montant en dinar"
        ' 
        ' LabelResult
        ' 
        LabelResult.AutoSize = True
        LabelResult.Location = New Point(349, 267)
        LabelResult.Name = "LabelResult"
        LabelResult.Size = New Size(0, 20)
        LabelResult.TabIndex = 5
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(LabelResult)
        Controls.Add(LabelMnt)
        Controls.Add(BtnRes)
        Controls.Add(BtnConvertir)
        Controls.Add(TextEu)
        Controls.Add(LabelMT)
        Name = "Form1"
        Text = " "
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LabelMT As Label
    Friend WithEvents TextEu As TextBox
    Friend WithEvents BtnConvertir As Button
    Friend WithEvents BtnRes As Button
    Friend WithEvents LabelMnt As Label
    Friend WithEvents LabelRes As Label
    Friend WithEvents LabelResult As Label

End Class
