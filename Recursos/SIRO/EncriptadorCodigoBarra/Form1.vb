Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        txtEncriptado.Text = PrepararCodigoBarra(txtCodigo.Text)
    End Sub

    Public Function PrepararCodigoBarra(ByVal DataToEncode As String) As String

        'NOTE: I2of5 requires an even number of digits
        'Change the next line to connect to your data source; for example:
        'DataToEncode = ({Table.Field})
        ' DataToEncode = "04441001000331112100199800000000000000000000514001234191"
        Dim I As Long
        Dim CurrentCharNum As Long
        Dim StringLength As Long
        Dim OnlyCorrectData As String
        Dim DataToPrint As String = ""
        DataToEncode = RTrim(LTrim(DataToEncode))
        OnlyCorrectData = ""
        StringLength = Len(DataToEncode)
        For I = 1 To StringLength
            If IsNumeric(Mid(DataToEncode, I, 1)) Then OnlyCorrectData = OnlyCorrectData & Mid(DataToEncode, I, 1)
        Next I
        DataToEncode = OnlyCorrectData
        If (Len(DataToEncode) Mod 2) = 1 Then DataToEncode = DataToEncode & "0"
        StringLength = Len(DataToEncode)
        For I = 1 To StringLength Step 2
            CurrentCharNum = Val((Mid(DataToEncode, I, 2)))
            If CurrentCharNum < 94 Then DataToPrint = DataToPrint & Chr(CurrentCharNum + 33)
            If CurrentCharNum > 93 Then DataToPrint = DataToPrint & Chr(CurrentCharNum + 103)
        Next I
        Return Chr(203) & DataToPrint & Chr(204) '& " "

    End Function

End Class
