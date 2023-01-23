Imports Microsoft.Reporting.WinForms

Public Class frmReportViewer

    Public PDF() As Byte

    Private Sub Cargar()

        Try

            ReportViewer1.CheckForIllegalCrossThreadCalls = False

            AddHandler ReportViewer1.RenderingComplete, AddressOf reportViewer_RenderingComplete

            Try
                Me.ReportViewer1.RefreshReport()
            Catch ex As Exception
                MessageBox.Show("REFRESHREPORT - " & ex.Message)
            End Try

            Me.PDF = Nothing
            Dim deviceInfo As String = ""
            Dim mimeType As String = ""
            Dim encoding As String = ""
            Dim fileNameExtension As String = ""
            Dim streams() As String
            Dim warnings() As Microsoft.Reporting.WinForms.Warning

            Try
                PDF = Me.ReportViewer1.LocalReport.Render("PDF", deviceInfo, mimeType, encoding, fileNameExtension, streams, warnings)
            Catch ex As Exception
                MessageBox.Show("RENDER - " & ex.Message)
            End Try


            Me.WindowState = FormWindowState.Maximized
            Me.BringToFront()
            Me.Focus()

        Catch ex As Exception
            MessageBox.Show("CARGARREPORT - " & ex.Message)

        End Try


    End Sub

    Public Sub reportViewer_RenderingComplete(ByVal sender As Object, ByVal e As RenderingCompleteEventArgs)

        Try
            If (e.Exception Is Nothing) Then
                Dim pageNo As Integer = Me.ReportViewer1.CurrentPage
                Me.ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            End If
        Catch EX As Exception
        End Try

    End Sub

    Public Function ObtenerPDF(ByVal pMostrar As Boolean) As Object

        PDF = Nothing

        Try
            If pMostrar Then
                Me.Show()
            Else
                If Not Me.IsHandleCreated Then
                    Me.Show()
                End If
            End If

            Dim oEspera As Date = Date.Now
            While PDF Is Nothing
                Application.DoEvents()
                If oEspera.AddMinutes(2) > Date.Now() Then
                    Exit While
                End If
            End While

        Catch ex As Exception
            MessageBox.Show("REPORTVIEWEROBTENERPDF - " & ex.Message)
        End Try

        If Not pMostrar Then
            Me.Dispose()
        End If

        Return PDF

    End Function

    Private Sub frmReportViewer_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Cargar()
    End Sub

    Public Function GenerarPDF() As Object

        Dim PDF As Object
        Dim deviceInfo As String = ""
        Dim mimeType As String = ""
        Dim encoding As String = ""
        Dim fileNameExtension As String = ""
        Dim streams() As String
        Dim warnings() As Microsoft.Reporting.WinForms.Warning

        Try
            PDF = Me.ReportViewer1.LocalReport.Render("PDF", deviceInfo, mimeType, encoding, fileNameExtension, streams, warnings)
        Catch ex As Exception
            MessageBox.Show("GenerarPDF - " & ex.Message)
        End Try

        Return PDF

    End Function

End Class