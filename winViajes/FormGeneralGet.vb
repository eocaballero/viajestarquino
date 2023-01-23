Public Class FormGeneralGet
    Inherits FormGeneral

    Private oTXT As New ArrayList
    Private oCBO As New ArrayList
    Private oCMD As New ArrayList
    Private oCHK As New ArrayList

    Public Sub ProcesarControles(ByVal pEditar As Boolean)
        CargarControles(Me.Controls)
        Edicion(pEditar)
    End Sub

    Private Sub CargarControles(ByVal pControles As Control.ControlCollection)

        Dim oControl As Control

        For Each oControl In pControles
            Select Case oControl.Name.Substring(0, 3)
                Case "txt"
                    oTXT.Add(oControl)
                Case "cbo"
                    oCBO.Add(oControl)
                Case "cmd"
                    oCMD.Add(oControl)
                Case "chk"
                    oCHK.Add(oControl)
                Case Else
                    If oControl.Controls.Count > 0 Then
                        CargarControles(oControl.Controls)
                    End If
            End Select
        Next

    End Sub

    Private Sub Edicion(ByVal pEditar As Boolean)

        Dim oControl As Control

        For Each oControl In oTXT
            CType(oControl, TextBox).ReadOnly = Not pEditar
        Next

        For Each oControl In oCBO
            CType(oControl, ComboBox).Enabled = pEditar
        Next

        For Each oControl In oCHK
            CType(oControl, CheckBox).Enabled = pEditar
        Next

        For Each oControl In oCMD
            CType(oControl, Button).Enabled = pEditar
        Next

    End Sub

    Public Sub CargarValores(ByVal pDatos As DataRow)

        Dim oControl As Control

        For Each oControl In oTXT
            If pDatos.Table.Columns.Contains(oControl.Name.Substring(3)) Then
                If oControl.GetType.FullName.ToLower.Contains("abmcontroles") Then
                    CType(oControl, ABMControles.TextBoxBase).A_Valor = pDatos(oControl.Name.Substring(3))
                Else
                    CType(oControl, TextBox).Text = XString(pDatos(oControl.Name.Substring(3)))
                End If
            End If
        Next

    End Sub

    Public Sub DescargarValores(ByVal pDatos As DataRow)

        Dim oControl As Control

        For Each oControl In oTXT
            If pDatos.Table.Columns.Contains(oControl.Name.Substring(3)) Then
                If oControl.GetType.FullName.ToLower.Contains("abmcontroles") Then
                    pDatos(oControl.Name.Substring(3)) = CType(oControl, ABMControles.TextBoxBase).A_Valor(DBNull.Value)
                Else
                    pDatos(oControl.Name.Substring(3)) = XString(CType(oControl, TextBox).Text, DBNull.Value)
                End If
            End If
        Next

    End Sub

End Class

