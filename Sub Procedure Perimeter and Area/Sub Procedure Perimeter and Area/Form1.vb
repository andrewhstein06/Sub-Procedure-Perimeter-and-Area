'Andrew Stein 
'5/17/2022
'The purpose of this program is to allow the user to choose one of 4 shapes and provide its perimeter and area
Option Strict On
Public Class Form1
    Sub Rectangle(dblwidth As Double, dbllength As Double)
        Dim dblperimeter As Double
        Dim dblarea As Double
        dblperimeter = 2 * dbllength + 2 * dblwidth
        dblarea = dbllength * dblwidth
        MsgBox("The area of your shape is " + dblarea.ToString + ". The perimeter of your shape is " + dblperimeter.ToString + ".")
    End Sub
    Sub Triangle(dblsidelength1 As Double, dblsidelength2 As Double, dblsidelength3 As Double, dbltriangleheight As Double)
        Dim dblperimeter As Double
        Dim dblarea As Double
        dblperimeter = dblsidelength1 + dblsidelength2 + dblsidelength3
        dblarea = dblsidelength1 * dbltriangleheight / 2
        MsgBox("The area of your shape is " + dblarea.ToString + ". The perimeter of your shape is " + dblperimeter.ToString + ".")
    End Sub
    Sub Pentagon(dblsidelength As Double, dblapothem As Double)
        Dim dblperimeter As Double
        Dim dblarea As Double
        dblperimeter = dblsidelength * 5
        dblarea = 0.5 * dblperimeter * dblapothem
        MsgBox("The area of your shape is " + dblarea.ToString + ". The perimeter of your shape is " + dblperimeter.ToString + ".")
    End Sub
    Sub Circle(dblradius As Double)
        Dim dblperimeter As Double
        Dim dblarea As Double
        dblperimeter = 2 * 3.14 * dblradius
        dblarea = 3.14 * (dblradius ^ 2)
        MsgBox("The area of your shape is " + dblarea.ToString + ". The perimeter of your shape is " + dblperimeter.ToString + ".")
    End Sub

    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Try
            If cmbshapeselection.SelectedIndex() = 0 Then 'square/rectangle
                Dim dblwidth As Double
                Dim dbllength As Double
                Dim strwidth As String
                Dim strlength As String

                strwidth = txtWidth.Text
                dblwidth = Convert.ToDouble(strwidth)
                strlength = txtLength.Text
                dbllength = Convert.ToDouble(strlength)

                Rectangle(dblwidth, dbllength)
            End If
            If cmbshapeselection.SelectedIndex() = 1 Then 'triangle
                Dim dblsidelength1 As Double
                Dim dblsidelength2 As Double
                Dim dblsidelength3 As Double
                Dim dbltriangleheight As Double
                Dim strsidelength1 As String
                Dim strsidelength2 As String
                Dim strsidelength3 As String
                Dim strtriangleheight As String

                strsidelength1 = txtSideonetri.Text
                dblsidelength1 = Convert.ToDouble(strsidelength1)
                strsidelength2 = txtSidetwotri.Text
                dblsidelength2 = Convert.ToDouble(strsidelength2)
                strsidelength3 = txtSidethreetri.Text
                dblsidelength3 = Convert.ToDouble(strsidelength3)
                strtriangleheight = txtTriangleheight.Text
                dbltriangleheight = Convert.ToDouble(strtriangleheight)

                Triangle(dblsidelength1, dblsidelength2, dblsidelength3, dbltriangleheight)
            End If
            If cmbshapeselection.SelectedIndex() = 2 Then 'pentagon
                Dim dblsidelength As Double
                Dim dblapothem As Double
                Dim strsidelength As String
                Dim strapothem As String

                strsidelength = txtPentagon.Text
                dblsidelength = Convert.ToDouble(strsidelength)
                strapothem = txtApothem.Text
                dblapothem = Convert.ToDouble(strapothem)

                Pentagon(dblsidelength, dblapothem)
            End If
            If cmbshapeselection.SelectedIndex() = 3 Then 'circle
                Dim dblradius As Double
                Dim strradius As String

                strradius = txtCircleradius.Text
                dblradius = Convert.ToDouble(strradius)

                Circle(dblradius)
            End If
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a whole number")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub

    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        txtCircleradius.Clear()
        txtLength.Clear()
        txtPentagon.Clear()
        txtSideonetri.Clear()
        txtSidethreetri.Clear()
        txtSidetwotri.Clear()
        txtWidth.Clear()
        txtApothem.Clear()
        txtTriangleheight.Clear()
    End Sub

    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
End Class

'Square/rectangle: 3,4          area = 12           perimeter = 14
'Triangle: 3,4,5,4          area = 6           perimeter = 12
'Pentagon: 5,4          area = 50           perimeter = 25
'Circle: 10          area = 314           perimeter = 62.8