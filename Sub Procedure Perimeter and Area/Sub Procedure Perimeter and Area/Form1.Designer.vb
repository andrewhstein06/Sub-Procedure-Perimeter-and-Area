<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lblShapeselection = New System.Windows.Forms.Label()
        Me.lblwidth = New System.Windows.Forms.Label()
        Me.lblPentagon = New System.Windows.Forms.Label()
        Me.lbllength = New System.Windows.Forms.Label()
        Me.lblradius = New System.Windows.Forms.Label()
        Me.lblTriangle1 = New System.Windows.Forms.Label()
        Me.lblTriangle2 = New System.Windows.Forms.Label()
        Me.lblTriangle3 = New System.Windows.Forms.Label()
        Me.cmbshapeselection = New System.Windows.Forms.ComboBox()
        Me.lblTriangletitle = New System.Windows.Forms.Label()
        Me.lblPentagontitle = New System.Windows.Forms.Label()
        Me.lblCircletitle = New System.Windows.Forms.Label()
        Me.lblRectangle = New System.Windows.Forms.Label()
        Me.txtWidth = New System.Windows.Forms.TextBox()
        Me.txtLength = New System.Windows.Forms.TextBox()
        Me.txtSideonetri = New System.Windows.Forms.TextBox()
        Me.txtSidetwotri = New System.Windows.Forms.TextBox()
        Me.txtSidethreetri = New System.Windows.Forms.TextBox()
        Me.txtPentagon = New System.Windows.Forms.TextBox()
        Me.txtCircleradius = New System.Windows.Forms.TextBox()
        Me.btnGO = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.txtTriangleheight = New System.Windows.Forms.TextBox()
        Me.lbltriangleheight = New System.Windows.Forms.Label()
        Me.lblpentagonmidtooutside = New System.Windows.Forms.Label()
        Me.txtApothem = New System.Windows.Forms.TextBox()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblShapeselection
        '
        Me.lblShapeselection.AutoSize = True
        Me.lblShapeselection.ForeColor = System.Drawing.Color.PeachPuff
        Me.lblShapeselection.Location = New System.Drawing.Point(167, 38)
        Me.lblShapeselection.Name = "lblShapeselection"
        Me.lblShapeselection.Size = New System.Drawing.Size(166, 13)
        Me.lblShapeselection.TabIndex = 0
        Me.lblShapeselection.Text = "Please select the shape you want"
        '
        'lblwidth
        '
        Me.lblwidth.AutoSize = True
        Me.lblwidth.Location = New System.Drawing.Point(12, 53)
        Me.lblwidth.Name = "lblwidth"
        Me.lblwidth.Size = New System.Drawing.Size(112, 13)
        Me.lblwidth.TabIndex = 1
        Me.lblwidth.Text = "Please enter the width"
        '
        'lblPentagon
        '
        Me.lblPentagon.AutoSize = True
        Me.lblPentagon.Location = New System.Drawing.Point(168, 113)
        Me.lblPentagon.Name = "lblPentagon"
        Me.lblPentagon.Size = New System.Drawing.Size(129, 13)
        Me.lblPentagon.TabIndex = 2
        Me.lblPentagon.Text = "Please enter a side length"
        '
        'lbllength
        '
        Me.lbllength.AutoSize = True
        Me.lbllength.ForeColor = System.Drawing.Color.Snow
        Me.lbllength.Location = New System.Drawing.Point(12, 88)
        Me.lbllength.Name = "lbllength"
        Me.lbllength.Size = New System.Drawing.Size(116, 13)
        Me.lbllength.TabIndex = 3
        Me.lbllength.Text = "Please enter the length"
        '
        'lblradius
        '
        Me.lblradius.AutoSize = True
        Me.lblradius.ForeColor = System.Drawing.Color.Snow
        Me.lblradius.Location = New System.Drawing.Point(168, 215)
        Me.lblradius.Name = "lblradius"
        Me.lblradius.Size = New System.Drawing.Size(97, 13)
        Me.lblradius.TabIndex = 4
        Me.lblradius.Text = "Please enter radius"
        '
        'lblTriangle1
        '
        Me.lblTriangle1.AutoSize = True
        Me.lblTriangle1.Location = New System.Drawing.Point(12, 147)
        Me.lblTriangle1.Name = "lblTriangle1"
        Me.lblTriangle1.Size = New System.Drawing.Size(161, 13)
        Me.lblTriangle1.TabIndex = 5
        Me.lblTriangle1.Text = "Please enter side length 1 (base)"
        '
        'lblTriangle2
        '
        Me.lblTriangle2.AutoSize = True
        Me.lblTriangle2.Location = New System.Drawing.Point(12, 185)
        Me.lblTriangle2.Name = "lblTriangle2"
        Me.lblTriangle2.Size = New System.Drawing.Size(129, 13)
        Me.lblTriangle2.TabIndex = 6
        Me.lblTriangle2.Text = "Please enter side length 2"
        '
        'lblTriangle3
        '
        Me.lblTriangle3.AutoSize = True
        Me.lblTriangle3.Location = New System.Drawing.Point(12, 221)
        Me.lblTriangle3.Name = "lblTriangle3"
        Me.lblTriangle3.Size = New System.Drawing.Size(129, 13)
        Me.lblTriangle3.TabIndex = 7
        Me.lblTriangle3.Text = "Please enter side length 3"
        '
        'cmbshapeselection
        '
        Me.cmbshapeselection.FormattingEnabled = True
        Me.cmbshapeselection.Items.AddRange(New Object() {"Square / Rectangle", "Triangle", "Regular Pentagon", "Circle"})
        Me.cmbshapeselection.Location = New System.Drawing.Point(170, 55)
        Me.cmbshapeselection.Name = "cmbshapeselection"
        Me.cmbshapeselection.Size = New System.Drawing.Size(121, 21)
        Me.cmbshapeselection.TabIndex = 8
        '
        'lblTriangletitle
        '
        Me.lblTriangletitle.AutoSize = True
        Me.lblTriangletitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTriangletitle.ForeColor = System.Drawing.Color.PeachPuff
        Me.lblTriangletitle.Location = New System.Drawing.Point(12, 128)
        Me.lblTriangletitle.Name = "lblTriangletitle"
        Me.lblTriangletitle.Size = New System.Drawing.Size(60, 18)
        Me.lblTriangletitle.TabIndex = 9
        Me.lblTriangletitle.Text = "Triangle"
        '
        'lblPentagontitle
        '
        Me.lblPentagontitle.AutoSize = True
        Me.lblPentagontitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPentagontitle.ForeColor = System.Drawing.Color.PeachPuff
        Me.lblPentagontitle.Location = New System.Drawing.Point(168, 91)
        Me.lblPentagontitle.Name = "lblPentagontitle"
        Me.lblPentagontitle.Size = New System.Drawing.Size(126, 18)
        Me.lblPentagontitle.TabIndex = 10
        Me.lblPentagontitle.Text = "Regular Pentagon"
        '
        'lblCircletitle
        '
        Me.lblCircletitle.AutoSize = True
        Me.lblCircletitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCircletitle.ForeColor = System.Drawing.Color.PeachPuff
        Me.lblCircletitle.Location = New System.Drawing.Point(168, 193)
        Me.lblCircletitle.Name = "lblCircletitle"
        Me.lblCircletitle.Size = New System.Drawing.Size(46, 18)
        Me.lblCircletitle.TabIndex = 11
        Me.lblCircletitle.Text = "Circle"
        '
        'lblRectangle
        '
        Me.lblRectangle.AutoSize = True
        Me.lblRectangle.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRectangle.ForeColor = System.Drawing.Color.PeachPuff
        Me.lblRectangle.Location = New System.Drawing.Point(12, 33)
        Me.lblRectangle.Name = "lblRectangle"
        Me.lblRectangle.Size = New System.Drawing.Size(133, 18)
        Me.lblRectangle.TabIndex = 12
        Me.lblRectangle.Text = "Square / Rectangle"
        '
        'txtWidth
        '
        Me.txtWidth.Location = New System.Drawing.Point(16, 69)
        Me.txtWidth.Name = "txtWidth"
        Me.txtWidth.Size = New System.Drawing.Size(100, 20)
        Me.txtWidth.TabIndex = 13
        '
        'txtLength
        '
        Me.txtLength.Location = New System.Drawing.Point(16, 104)
        Me.txtLength.Name = "txtLength"
        Me.txtLength.Size = New System.Drawing.Size(100, 20)
        Me.txtLength.TabIndex = 14
        '
        'txtSideonetri
        '
        Me.txtSideonetri.Location = New System.Drawing.Point(15, 163)
        Me.txtSideonetri.Name = "txtSideonetri"
        Me.txtSideonetri.Size = New System.Drawing.Size(100, 20)
        Me.txtSideonetri.TabIndex = 15
        '
        'txtSidetwotri
        '
        Me.txtSidetwotri.Location = New System.Drawing.Point(15, 201)
        Me.txtSidetwotri.Name = "txtSidetwotri"
        Me.txtSidetwotri.Size = New System.Drawing.Size(100, 20)
        Me.txtSidetwotri.TabIndex = 16
        '
        'txtSidethreetri
        '
        Me.txtSidethreetri.Location = New System.Drawing.Point(15, 237)
        Me.txtSidethreetri.Name = "txtSidethreetri"
        Me.txtSidethreetri.Size = New System.Drawing.Size(100, 20)
        Me.txtSidethreetri.TabIndex = 17
        '
        'txtPentagon
        '
        Me.txtPentagon.Location = New System.Drawing.Point(171, 132)
        Me.txtPentagon.Name = "txtPentagon"
        Me.txtPentagon.Size = New System.Drawing.Size(100, 20)
        Me.txtPentagon.TabIndex = 18
        '
        'txtCircleradius
        '
        Me.txtCircleradius.Location = New System.Drawing.Point(171, 235)
        Me.txtCircleradius.Name = "txtCircleradius"
        Me.txtCircleradius.Size = New System.Drawing.Size(100, 20)
        Me.txtCircleradius.TabIndex = 19
        '
        'btnGO
        '
        Me.btnGO.BackColor = System.Drawing.Color.PaleGreen
        Me.btnGO.ForeColor = System.Drawing.Color.Black
        Me.btnGO.Location = New System.Drawing.Point(171, 268)
        Me.btnGO.Name = "btnGO"
        Me.btnGO.Size = New System.Drawing.Size(100, 23)
        Me.btnGO.TabIndex = 20
        Me.btnGO.Text = "GO"
        Me.btnGO.UseVisualStyleBackColor = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(358, 24)
        Me.MenuStrip1.TabIndex = 21
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClearToolStripMenuItem, Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'txtTriangleheight
        '
        Me.txtTriangleheight.Location = New System.Drawing.Point(15, 276)
        Me.txtTriangleheight.Name = "txtTriangleheight"
        Me.txtTriangleheight.Size = New System.Drawing.Size(100, 20)
        Me.txtTriangleheight.TabIndex = 22
        '
        'lbltriangleheight
        '
        Me.lbltriangleheight.AutoSize = True
        Me.lbltriangleheight.Location = New System.Drawing.Point(12, 260)
        Me.lbltriangleheight.Name = "lbltriangleheight"
        Me.lbltriangleheight.Size = New System.Drawing.Size(116, 13)
        Me.lbltriangleheight.TabIndex = 23
        Me.lbltriangleheight.Text = "Please enter the height"
        '
        'lblpentagonmidtooutside
        '
        Me.lblpentagonmidtooutside.AutoSize = True
        Me.lblpentagonmidtooutside.Location = New System.Drawing.Point(167, 158)
        Me.lblpentagonmidtooutside.Name = "lblpentagonmidtooutside"
        Me.lblpentagonmidtooutside.Size = New System.Drawing.Size(128, 13)
        Me.lblpentagonmidtooutside.TabIndex = 24
        Me.lblpentagonmidtooutside.Text = "Please enter the apothem"
        '
        'txtApothem
        '
        Me.txtApothem.Location = New System.Drawing.Point(170, 173)
        Me.txtApothem.Name = "txtApothem"
        Me.txtApothem.Size = New System.Drawing.Size(100, 20)
        Me.txtApothem.TabIndex = 25
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(358, 308)
        Me.Controls.Add(Me.txtApothem)
        Me.Controls.Add(Me.lblpentagonmidtooutside)
        Me.Controls.Add(Me.lbltriangleheight)
        Me.Controls.Add(Me.txtTriangleheight)
        Me.Controls.Add(Me.btnGO)
        Me.Controls.Add(Me.txtCircleradius)
        Me.Controls.Add(Me.txtPentagon)
        Me.Controls.Add(Me.txtSidethreetri)
        Me.Controls.Add(Me.txtSidetwotri)
        Me.Controls.Add(Me.txtSideonetri)
        Me.Controls.Add(Me.txtLength)
        Me.Controls.Add(Me.txtWidth)
        Me.Controls.Add(Me.lblRectangle)
        Me.Controls.Add(Me.lblCircletitle)
        Me.Controls.Add(Me.lblPentagontitle)
        Me.Controls.Add(Me.lblTriangletitle)
        Me.Controls.Add(Me.cmbshapeselection)
        Me.Controls.Add(Me.lblTriangle3)
        Me.Controls.Add(Me.lblTriangle2)
        Me.Controls.Add(Me.lblTriangle1)
        Me.Controls.Add(Me.lblradius)
        Me.Controls.Add(Me.lbllength)
        Me.Controls.Add(Me.lblPentagon)
        Me.Controls.Add(Me.lblwidth)
        Me.Controls.Add(Me.lblShapeselection)
        Me.Controls.Add(Me.MenuStrip1)
        Me.ForeColor = System.Drawing.Color.Snow
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Perimeter and Area"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblShapeselection As Label
    Friend WithEvents lblwidth As Label
    Friend WithEvents lblPentagon As Label
    Friend WithEvents lbllength As Label
    Friend WithEvents lblradius As Label
    Friend WithEvents lblTriangle1 As Label
    Friend WithEvents lblTriangle2 As Label
    Friend WithEvents lblTriangle3 As Label
    Friend WithEvents cmbshapeselection As ComboBox
    Friend WithEvents lblTriangletitle As Label
    Friend WithEvents lblPentagontitle As Label
    Friend WithEvents lblCircletitle As Label
    Friend WithEvents lblRectangle As Label
    Friend WithEvents txtWidth As TextBox
    Friend WithEvents txtLength As TextBox
    Friend WithEvents txtSideonetri As TextBox
    Friend WithEvents txtSidetwotri As TextBox
    Friend WithEvents txtSidethreetri As TextBox
    Friend WithEvents txtPentagon As TextBox
    Friend WithEvents txtCircleradius As TextBox
    Friend WithEvents btnGO As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtTriangleheight As TextBox
    Friend WithEvents lbltriangleheight As Label
    Friend WithEvents lblpentagonmidtooutside As Label
    Friend WithEvents txtApothem As TextBox
End Class
