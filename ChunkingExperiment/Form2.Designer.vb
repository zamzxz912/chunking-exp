<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.S1 = New System.Windows.Forms.Label()
        Me.S2 = New System.Windows.Forms.Label()
        Me.DiffBtn = New Guna.UI2.WinForms.Guna2Button()
        Me.SameBtn = New Guna.UI2.WinForms.Guna2Button()
        Me.TimeLbl = New System.Windows.Forms.Label()
        Me.TestLbl = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.StartBtn = New Guna.UI2.WinForms.Guna2Button()
        Me.PlayAgainBtn = New Guna.UI2.WinForms.Guna2Button()
        Me.ResultBtn = New Guna.UI2.WinForms.Guna2Button()
        Me.MaxzButton = New FontAwesome.Sharp.IconButton()
        Me.CloseButton = New FontAwesome.Sharp.IconButton()
        Me.MinzButton = New FontAwesome.Sharp.IconButton()
        Me.BackButton = New FontAwesome.Sharp.IconButton()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Guna2BorderlessForm1
        '
        Me.Guna2BorderlessForm1.BorderRadius = 20
        Me.Guna2BorderlessForm1.ContainerControl = Me
        Me.Guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2BorderlessForm1.TransparentWhileDrag = True
        '
        'S1
        '
        Me.S1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.S1.AutoSize = True
        Me.S1.Font = New System.Drawing.Font("Century Gothic", 80.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.S1.Location = New System.Drawing.Point(244, 195)
        Me.S1.Name = "S1"
        Me.S1.Size = New System.Drawing.Size(132, 126)
        Me.S1.TabIndex = 1
        Me.S1.Text = "A"
        Me.S1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'S2
        '
        Me.S2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.S2.AutoSize = True
        Me.S2.Font = New System.Drawing.Font("Century Gothic", 80.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.S2.Location = New System.Drawing.Point(454, 195)
        Me.S2.Name = "S2"
        Me.S2.Size = New System.Drawing.Size(124, 126)
        Me.S2.TabIndex = 2
        Me.S2.Text = "a"
        Me.S2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DiffBtn
        '
        Me.DiffBtn.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.DiffBtn.Animated = True
        Me.DiffBtn.BackColor = System.Drawing.Color.Transparent
        Me.DiffBtn.BorderRadius = 20
        Me.DiffBtn.BorderThickness = 2
        Me.DiffBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.DiffBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.DiffBtn.DisabledState.FillColor = System.Drawing.SystemColors.GrayText
        Me.DiffBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.DiffBtn.FillColor = System.Drawing.Color.Honeydew
        Me.DiffBtn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.DiffBtn.ForeColor = System.Drawing.Color.Black
        Me.DiffBtn.HoverState.FillColor = System.Drawing.Color.Green
        Me.DiffBtn.HoverState.ForeColor = System.Drawing.Color.White
        Me.DiffBtn.Location = New System.Drawing.Point(414, 384)
        Me.DiffBtn.Name = "DiffBtn"
        Me.DiffBtn.Padding = New System.Windows.Forms.Padding(2)
        Me.DiffBtn.ShadowDecoration.BorderRadius = 20
        Me.DiffBtn.ShadowDecoration.Depth = 10
        Me.DiffBtn.ShadowDecoration.Enabled = True
        Me.DiffBtn.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(4, 3, 4, 8)
        Me.DiffBtn.Size = New System.Drawing.Size(114, 46)
        Me.DiffBtn.TabIndex = 51
        Me.DiffBtn.Text = "DIFFERENT"
        '
        'SameBtn
        '
        Me.SameBtn.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.SameBtn.Animated = True
        Me.SameBtn.BackColor = System.Drawing.Color.Transparent
        Me.SameBtn.BorderRadius = 20
        Me.SameBtn.BorderThickness = 2
        Me.SameBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.SameBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.SameBtn.DisabledState.FillColor = System.Drawing.SystemColors.GrayText
        Me.SameBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.SameBtn.FillColor = System.Drawing.Color.Honeydew
        Me.SameBtn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.SameBtn.ForeColor = System.Drawing.Color.Black
        Me.SameBtn.HoverState.FillColor = System.Drawing.Color.Green
        Me.SameBtn.HoverState.ForeColor = System.Drawing.Color.White
        Me.SameBtn.Location = New System.Drawing.Point(294, 384)
        Me.SameBtn.Name = "SameBtn"
        Me.SameBtn.Padding = New System.Windows.Forms.Padding(2)
        Me.SameBtn.ShadowDecoration.BorderRadius = 20
        Me.SameBtn.ShadowDecoration.Depth = 10
        Me.SameBtn.ShadowDecoration.Enabled = True
        Me.SameBtn.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(4, 3, 4, 8)
        Me.SameBtn.Size = New System.Drawing.Size(114, 46)
        Me.SameBtn.TabIndex = 52
        Me.SameBtn.Text = "SAME"
        '
        'TimeLbl
        '
        Me.TimeLbl.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TimeLbl.BackColor = System.Drawing.Color.Transparent
        Me.TimeLbl.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TimeLbl.ForeColor = System.Drawing.Color.Red
        Me.TimeLbl.Location = New System.Drawing.Point(760, 471)
        Me.TimeLbl.Name = "TimeLbl"
        Me.TimeLbl.Size = New System.Drawing.Size(50, 36)
        Me.TimeLbl.TabIndex = 53
        Me.TimeLbl.Text = "00"
        Me.TimeLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TestLbl
        '
        Me.TestLbl.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TestLbl.BackColor = System.Drawing.Color.Transparent
        Me.TestLbl.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TestLbl.ForeColor = System.Drawing.Color.Red
        Me.TestLbl.Location = New System.Drawing.Point(653, 471)
        Me.TestLbl.Name = "TestLbl"
        Me.TestLbl.Size = New System.Drawing.Size(101, 36)
        Me.TestLbl.TabIndex = 54
        Me.TestLbl.Text = "Test 1/12"
        Me.TestLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(11, 488)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 16)
        Me.Label1.TabIndex = 56
        Me.Label1.Text = "Zamiel Mahoro"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'StartBtn
        '
        Me.StartBtn.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.StartBtn.Animated = True
        Me.StartBtn.BackColor = System.Drawing.Color.Transparent
        Me.StartBtn.BorderRadius = 20
        Me.StartBtn.BorderThickness = 2
        Me.StartBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.StartBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.StartBtn.DisabledState.FillColor = System.Drawing.SystemColors.GrayText
        Me.StartBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.StartBtn.FillColor = System.Drawing.Color.Honeydew
        Me.StartBtn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.StartBtn.ForeColor = System.Drawing.Color.Black
        Me.StartBtn.HoverState.FillColor = System.Drawing.Color.Green
        Me.StartBtn.HoverState.ForeColor = System.Drawing.Color.White
        Me.StartBtn.Location = New System.Drawing.Point(354, 116)
        Me.StartBtn.Name = "StartBtn"
        Me.StartBtn.Padding = New System.Windows.Forms.Padding(2)
        Me.StartBtn.ShadowDecoration.BorderRadius = 20
        Me.StartBtn.ShadowDecoration.Depth = 10
        Me.StartBtn.ShadowDecoration.Enabled = True
        Me.StartBtn.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(4, 3, 4, 8)
        Me.StartBtn.Size = New System.Drawing.Size(114, 46)
        Me.StartBtn.TabIndex = 77
        Me.StartBtn.Text = "PLAY"
        '
        'PlayAgainBtn
        '
        Me.PlayAgainBtn.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PlayAgainBtn.Animated = True
        Me.PlayAgainBtn.BackColor = System.Drawing.Color.Transparent
        Me.PlayAgainBtn.BorderRadius = 20
        Me.PlayAgainBtn.BorderThickness = 2
        Me.PlayAgainBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.PlayAgainBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.PlayAgainBtn.DisabledState.FillColor = System.Drawing.SystemColors.GrayText
        Me.PlayAgainBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.PlayAgainBtn.FillColor = System.Drawing.Color.Honeydew
        Me.PlayAgainBtn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.PlayAgainBtn.ForeColor = System.Drawing.Color.Black
        Me.PlayAgainBtn.HoverState.FillColor = System.Drawing.Color.Green
        Me.PlayAgainBtn.HoverState.ForeColor = System.Drawing.Color.White
        Me.PlayAgainBtn.Location = New System.Drawing.Point(294, 455)
        Me.PlayAgainBtn.Name = "PlayAgainBtn"
        Me.PlayAgainBtn.Padding = New System.Windows.Forms.Padding(2)
        Me.PlayAgainBtn.ShadowDecoration.BorderRadius = 20
        Me.PlayAgainBtn.ShadowDecoration.Depth = 10
        Me.PlayAgainBtn.ShadowDecoration.Enabled = True
        Me.PlayAgainBtn.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(4, 3, 4, 8)
        Me.PlayAgainBtn.Size = New System.Drawing.Size(114, 46)
        Me.PlayAgainBtn.TabIndex = 76
        Me.PlayAgainBtn.Text = "PLAY AGAIN"
        '
        'ResultBtn
        '
        Me.ResultBtn.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ResultBtn.Animated = True
        Me.ResultBtn.BackColor = System.Drawing.Color.Transparent
        Me.ResultBtn.BorderRadius = 20
        Me.ResultBtn.BorderThickness = 2
        Me.ResultBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.ResultBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.ResultBtn.DisabledState.FillColor = System.Drawing.SystemColors.GrayText
        Me.ResultBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.ResultBtn.FillColor = System.Drawing.Color.Honeydew
        Me.ResultBtn.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.ResultBtn.ForeColor = System.Drawing.Color.Black
        Me.ResultBtn.HoverState.FillColor = System.Drawing.Color.Green
        Me.ResultBtn.HoverState.ForeColor = System.Drawing.Color.White
        Me.ResultBtn.Location = New System.Drawing.Point(414, 455)
        Me.ResultBtn.Name = "ResultBtn"
        Me.ResultBtn.Padding = New System.Windows.Forms.Padding(2)
        Me.ResultBtn.ShadowDecoration.BorderRadius = 20
        Me.ResultBtn.ShadowDecoration.Depth = 10
        Me.ResultBtn.ShadowDecoration.Enabled = True
        Me.ResultBtn.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(4, 3, 4, 8)
        Me.ResultBtn.Size = New System.Drawing.Size(114, 46)
        Me.ResultBtn.TabIndex = 75
        Me.ResultBtn.Text = "RESULT"
        '
        'MaxzButton
        '
        Me.MaxzButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MaxzButton.BackColor = System.Drawing.Color.Transparent
        Me.MaxzButton.FlatAppearance.BorderSize = 0
        Me.MaxzButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MaxzButton.ForeColor = System.Drawing.Color.Transparent
        Me.MaxzButton.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize
        Me.MaxzButton.IconColor = System.Drawing.Color.Black
        Me.MaxzButton.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.MaxzButton.IconSize = 15
        Me.MaxzButton.Location = New System.Drawing.Point(743, 6)
        Me.MaxzButton.Name = "MaxzButton"
        Me.MaxzButton.Size = New System.Drawing.Size(35, 22)
        Me.MaxzButton.TabIndex = 114
        Me.MaxzButton.UseVisualStyleBackColor = False
        '
        'CloseButton
        '
        Me.CloseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton.BackColor = System.Drawing.Color.Transparent
        Me.CloseButton.FlatAppearance.BorderSize = 0
        Me.CloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CloseButton.ForeColor = System.Drawing.Color.Transparent
        Me.CloseButton.IconChar = FontAwesome.Sharp.IconChar.Remove
        Me.CloseButton.IconColor = System.Drawing.Color.Black
        Me.CloseButton.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.CloseButton.IconSize = 20
        Me.CloseButton.Location = New System.Drawing.Point(781, 7)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(35, 22)
        Me.CloseButton.TabIndex = 113
        Me.CloseButton.UseVisualStyleBackColor = False
        '
        'MinzButton
        '
        Me.MinzButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MinzButton.BackColor = System.Drawing.Color.Transparent
        Me.MinzButton.FlatAppearance.BorderSize = 0
        Me.MinzButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MinzButton.ForeColor = System.Drawing.Color.Transparent
        Me.MinzButton.IconChar = FontAwesome.Sharp.IconChar.WindowMinimize
        Me.MinzButton.IconColor = System.Drawing.Color.Black
        Me.MinzButton.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.MinzButton.IconSize = 15
        Me.MinzButton.Location = New System.Drawing.Point(706, 2)
        Me.MinzButton.Name = "MinzButton"
        Me.MinzButton.Size = New System.Drawing.Size(35, 22)
        Me.MinzButton.TabIndex = 112
        Me.MinzButton.UseVisualStyleBackColor = False
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Transparent
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.ForeColor = System.Drawing.Color.Transparent
        Me.BackButton.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft
        Me.BackButton.IconColor = System.Drawing.Color.Black
        Me.BackButton.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.BackButton.IconSize = 15
        Me.BackButton.Location = New System.Drawing.Point(8, 7)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(35, 22)
        Me.BackButton.TabIndex = 116
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(45, 9)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(96, 16)
        Me.Label4.TabIndex = 115
        Me.Label4.Text = "Character Set"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(822, 516)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.MaxzButton)
        Me.Controls.Add(Me.CloseButton)
        Me.Controls.Add(Me.MinzButton)
        Me.Controls.Add(Me.StartBtn)
        Me.Controls.Add(Me.PlayAgainBtn)
        Me.Controls.Add(Me.ResultBtn)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TestLbl)
        Me.Controls.Add(Me.TimeLbl)
        Me.Controls.Add(Me.SameBtn)
        Me.Controls.Add(Me.DiffBtn)
        Me.Controls.Add(Me.S2)
        Me.Controls.Add(Me.S1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents S1 As Label
    Friend WithEvents S2 As Label
    Friend WithEvents SameBtn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents DiffBtn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents TimeLbl As Label
    Friend WithEvents TestLbl As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents StartBtn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents PlayAgainBtn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents ResultBtn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents BackButton As FontAwesome.Sharp.IconButton
    Friend WithEvents Label4 As Label
    Friend WithEvents MaxzButton As FontAwesome.Sharp.IconButton
    Friend WithEvents CloseButton As FontAwesome.Sharp.IconButton
    Friend WithEvents MinzButton As FontAwesome.Sharp.IconButton
End Class
