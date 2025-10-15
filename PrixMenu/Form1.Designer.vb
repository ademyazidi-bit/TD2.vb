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
        ChkBurger = New CheckBox()
        ChkFrites = New CheckBox()
        ChkBoisson = New CheckBox()
        ChkDessert = New CheckBox()
        lblTotal = New Label()
        btncal = New Button()
        btef = New Button()
        SuspendLayout()
        ' 
        ' ChkBurger
        ' 
        ChkBurger.AutoSize = True
        ChkBurger.Location = New Point(86, 134)
        ChkBurger.Name = "ChkBurger"
        ChkBurger.Size = New Size(115, 24)
        ChkBurger.TabIndex = 2
        ChkBurger.Text = "Burger (5 dt)"
        ChkBurger.UseVisualStyleBackColor = True
        ' 
        ' ChkFrites
        ' 
        ChkFrites.AutoSize = True
        ChkFrites.Location = New Point(86, 183)
        ChkFrites.Name = "ChkFrites"
        ChkFrites.Size = New Size(106, 24)
        ChkFrites.TabIndex = 3
        ChkFrites.Text = "Frites (2 dt)"
        ChkFrites.UseVisualStyleBackColor = True
        ' 
        ' ChkBoisson
        ' 
        ChkBoisson.AutoSize = True
        ChkBoisson.Location = New Point(86, 244)
        ChkBoisson.Name = "ChkBoisson"
        ChkBoisson.Size = New Size(133, 24)
        ChkBoisson.TabIndex = 4
        ChkBoisson.Text = "Boisson (1.5 dt)"
        ChkBoisson.UseVisualStyleBackColor = True
        ' 
        ' ChkDessert
        ' 
        ChkDessert.AutoSize = True
        ChkDessert.BackgroundImageLayout = ImageLayout.Zoom
        ChkDessert.Location = New Point(86, 299)
        ChkDessert.Name = "ChkDessert"
        ChkDessert.Size = New Size(120, 24)
        ChkDessert.TabIndex = 5
        ChkDessert.Text = "Dessert (3 dt)"
        ChkDessert.UseVisualStyleBackColor = True
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(656, 147)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(0, 20)
        lblTotal.TabIndex = 8
        ' 
        ' btncal
        ' 
        btncal.Location = New Point(493, 138)
        btncal.Name = "btncal"
        btncal.Size = New Size(94, 29)
        btncal.TabIndex = 9
        btncal.Text = "Calculer Totale"
        btncal.UseVisualStyleBackColor = True
        ' 
        ' btef
        ' 
        btef.Location = New Point(493, 239)
        btef.Name = "btef"
        btef.Size = New Size(94, 29)
        btef.TabIndex = 10
        btef.Text = "Reset"
        btef.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btef)
        Controls.Add(btncal)
        Controls.Add(lblTotal)
        Controls.Add(ChkDessert)
        Controls.Add(ChkBoisson)
        Controls.Add(ChkFrites)
        Controls.Add(ChkBurger)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents ChkBurger As CheckBox
    Friend WithEvents ChkFrites As CheckBox
    Friend WithEvents ChkBoisson As CheckBox
    Friend WithEvents ChkDessert As CheckBox
    Friend WithEvents BtnCalculer As Button
    Friend WithEvents BtnEffacer As Button
    Friend WithEvents lblTotal As Label
    Friend WithEvents btncal As Button
    Friend WithEvents btef As Button

End Class
