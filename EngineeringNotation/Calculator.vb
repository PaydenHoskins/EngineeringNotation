'Payden Hoskins
'Spring 2025
'RCET2265
'SimpleCalulator
'https://github.com/PaydenHoskins/SimpleCalculator.git

Option Strict On
Option Explicit On

Public Class Calculator
    Private Sub ConvertButton_Click(sender As Object, e As EventArgs) Handles ConvertButton.Click
        Dim Number As Double
        Number = CDbl(FirstTextBox.Text)
        DisplayLabel.Text = CStr(ConvertToEngineeringNotation(Number))
    End Sub

    Function ConvertToEngineeringNotation(ByVal Number As Double) As String
        Dim Exponent As Integer
        Dim Coefficient As Double
        Dim EngineeringNotation As String
        If Number = 0 Then
            Return "0.00E+00"
        End If
        Exponent = CInt(Math.Floor(Math.Log10(Math.Abs(Number)) / 3) * 3)
        Coefficient = Number / Math.Pow(10, Exponent)
        EngineeringNotation = String.Format("{0:0.00}E{1:+00;-00}", Coefficient, Exponent)
        Return EngineeringNotation
    End Function
End Class
