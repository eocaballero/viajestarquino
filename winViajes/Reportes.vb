Module Reportes
    Private oCNF As libViajes.CONFIGURACIONES

    Public Function TextoVertical(ByVal text As String, ByVal pFont As String, ByVal pHint As System.Drawing.Text.TextRenderingHint, ByVal pSize As Single) As Byte()


        Dim bmp As New System.Drawing.Bitmap(1, 1)
        'bmp.SetResolution(150, 150)

        Dim graphic As System.Drawing.Graphics = System.Drawing.Graphics.FromImage(bmp)


        Dim font As New System.Drawing.Font(pFont, pSize)

        Dim width As Integer = graphic.MeasureString(text, font).Width

        Dim height As Integer = graphic.MeasureString(text, font).Height
        Dim ms As New IO.MemoryStream

        Try



            bmp = New System.Drawing.Bitmap(width, height)
            'bmp.SetResolution(150, 150)

            graphic = System.Drawing.Graphics.FromImage(bmp)

            graphic.Clear(System.Drawing.Color.White)

            'graphic.DpiX


            'ACA VER LA CALIDAD DE DIBUJO DE LA FUENTE
            graphic.TextRenderingHint = pHint



            'graphic.TranslateTransform(height, 0)

            'graphic.RotateTransform(90)

            graphic.DrawString(text, font, New System.Drawing.SolidBrush(System.Drawing.Color.Black), 0, 0)


            graphic.Flush()

            bmp.RotateFlip(RotateFlipType.Rotate270FlipNone)



            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Gif)

            Return ms.ToArray()

        Finally
            bmp.Dispose()
            bmp = Nothing
            graphic.Dispose()
            graphic = Nothing
            font.Dispose()
            font = Nothing
            ms.Close()
            ms.Dispose()
            ms = Nothing
            GC.Collect()

        End Try       

    End Function

    Public Sub rptChequera(ByVal pDatos As DataTable, ByVal pMODELO As Object, ByVal pCantidad As Long)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer
        Dim drAux As DataRow

        Dim oPar(1) As Microsoft.Reporting.WinForms.ReportParameter
        oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))
        oPar(1) = New Microsoft.Reporting.WinForms.ReportParameter("CUENTA", CStr(XString(libViajes.CONFIGURACIONES.Valor("SIRO_CUENTA"), "")))
        'oPar(1) = New Microsoft.Reporting.WinForms.ReportParameter("CUENTA", CStr(XString(libViajes.CONFIGURACIONES.Valor("BANCO_CUENTA"), "")))        

        pDatos = pDatos.Copy

        If Not pDatos.Columns.Contains("CUO_CODIGO") Then
            pDatos.Columns.Add("CUO_CODIGO", GetType(String))
            pDatos.Columns.Add("CUO_BARRA", GetType(String))
            pDatos.Columns.Add("CUO_BARRA_IMAGEN1", GetType(Byte()))
            pDatos.Columns.Add("CUO_BARRA_IMAGEN2", GetType(Byte()))
            pDatos.Columns.Add("CUO_BARRA_IMAGEN3", GetType(Byte()))
            pDatos.Columns.Add("CUO_BARRA_TEXTO", GetType(Byte()))
        End If


        For Each drAux In pDatos.Select("ALU_TIPO = 'INDETERMINADA' AND CUO_COBRO_ESTADO = 'PENDIENTE'")

            Dim nBucle As Long = 0
            For nBucle = 1 To pCantidad

                Dim drNew As DataRow = pDatos.NewRow
                drNew.ItemArray = drAux.ItemArray

                drNew("ALU_TIPO") = "CUOTA LIBRE"
                drNew("ALU_CUOTAS") = DBNull.Value
                drNew("CUO_IMPORTE1") = DBNull.Value

                pDatos.Rows.Add(drNew)

            Next
        Next

        Dim drRows = pDatos.Select("ALU_TIPO = 'INDETERMINADA' ")
        For Each drAux In drRows
            drAux.Delete()
        Next

        For Each drAux In pDatos.Select("ALU_TIPO <> 'INDETERMINADA'")

            Dim sCodigoBarras As String = ""
            Dim nSuma As Long = 0
            Dim nChar As Long = 0
            Dim nImporte1 As Double = XDouble(drAux("CUO_IMPORTE1"), 0)
            Dim nImporte2 As Double = XDouble(drAux("CUO_IMPORTE2"), 0)
            Dim nImporte3 As Double = XDouble(drAux("CUO_IMPORTE3"), 0)
            Dim nRecargo2 As Double = ((nImporte2 / nImporte1) - 1) * 100
            Dim nRecargo3 As Double = ((nImporte3 / nImporte1) - 1) * 100

            '--------------------------------------------------------------------------
            'CODIGO BARRAS SIRO....
            '--------------------------------------------------------------------------
            If pMODELO = "SIRO" Or pMODELO = "SIRO_METSER" Then

                sCodigoBarras += "0447" '4
                sCodigoBarras += "1" '1


                sCodigoBarras += "" & XLong(drAux("CUO_ID"), , "00000000") '8 - referencia, el id de cuota
                'sCodigoBarras += "" & XDate(drAux("CUO_VENCIMIENTO1"), "000000", , "yyMMdd") '6 - 1º vencimiento
                'sCodigoBarras += "" & CStr(XDouble(drAux("CUO_IMPORTE1"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") '7 - importe 1º vencimiento 8

                If CStr(XDouble(drAux("CUO_IMPORTE1"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") = "0000000" Then

                    sCodigoBarras += "000000"
                    sCodigoBarras += "0000000"
                    sCodigoBarras += "00"
                    sCodigoBarras += "0000000"
                    sCodigoBarras += "00"
                    sCodigoBarras += "0000000"

                Else

                    sCodigoBarras += "" & XDate(drAux("CUO_VENCIMIENTO1"), "000000", , "yyMMdd") '6 - 1º vencimiento
                    sCodigoBarras += "" & CStr(XDouble(drAux("CUO_IMPORTE1"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") '7 - importe 1º vencimiento 8

                    If Not drAux.IsNull("CUO_VENCIMIENTO2") Then

                        sCodigoBarras += "" & CLng(Math.Abs(DateDiff(DateInterval.Day, drAux("CUO_VENCIMIENTO1"), drAux("CUO_VENCIMIENTO2")))).ToString("00") '2 - dias hasta 2º venc
                        sCodigoBarras += "" & CStr(XDouble(drAux("CUO_IMPORTE2"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") '7 - importe 2º vencimiento 8

                        If Not drAux.IsNull("CUO_VENCIMIENTO3") Then

                            sCodigoBarras += "" & CLng(Math.Abs(DateDiff(DateInterval.Day, drAux("CUO_VENCIMIENTO2"), drAux("CUO_VENCIMIENTO3")))).ToString("00") '2 - dias hasta 3º venc
                            sCodigoBarras += "" & CStr(XDouble(drAux("CUO_IMPORTE3"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") '7 - importe 2º vencimiento 8

                        Else

                            sCodigoBarras += "00"
                            sCodigoBarras += "0000000"

                        End If

                    Else

                        sCodigoBarras += "00"
                        sCodigoBarras += "0000000"

                        sCodigoBarras += "00"
                        sCodigoBarras += "0000000"

                    End If

                End If


                If pMODELO = "SIRO" Then
                    sCodigoBarras += "5150059150" '10 - codigo de cliente en el banco (EMPRENDER)
                Else
                    sCodigoBarras += "5150078994" '10 - codigo de cliente en el banco (METSER)
                End If


                Dim sFactorSIRO As String = "3579357935793579357935793579357935793579357935793579357935793579"

                If sFactorSIRO = "asd" Then
                    sCodigoBarras = "0 4 4 7 1 1 2 3 4 5 6 7 8 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 1 2 3 4 5 6 7 8 9 0".Replace(" ", "")
                End If


                nSuma += XLong(sCodigoBarras.Chars(0))
                For nChar = 1 To sCodigoBarras.Length - 1
                    nSuma += XLong(sCodigoBarras.Chars(nChar)) * XLong(sFactorSIRO.Chars(nChar - 1))
                Next
                nSuma = Math.Floor(nSuma / 2)
                nSuma = nSuma Mod 10
                sCodigoBarras += CStr(nSuma) '1º digito verificador


                nSuma = 0
                nSuma += XLong(sCodigoBarras.Chars(0))
                For nChar = 1 To sCodigoBarras.Length - 1
                    nSuma += XLong(sCodigoBarras.Chars(nChar)) * XLong(sFactorSIRO.Chars(nChar - 1))
                Next
                nSuma = Math.Floor(nSuma / 2)
                nSuma = nSuma Mod 10
                sCodigoBarras += CStr(nSuma) '2º digito verificador

            End If


            drAux("CUO_CODIGO") = sCodigoBarras

            drAux("CUO_BARRA") = SIROEncode(drAux("CUO_CODIGO"))

            drAux("CUO_BARRA_IMAGEN1") = TextoVertical(drAux("CUO_BARRA"), "IDAutomationHI25L", Drawing.Text.TextRenderingHint.AntiAliasGridFit, 72)

        Next

        oReporte = rptViajes.ObtenerReporte("rptChequeras2")        
        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", New DataView(pDatos, "CUO_COBRO_ESTADO = 'PENDIENTE'", "CUO_ALU_ID, CUO_NUMERO", DataViewRowState.CurrentRows)))
        frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    Public Function SIROEncode(ByVal DataToEncode As String) As String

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

    Public Sub rptChequeraPDF(ByVal pDatos As DataTable, ByVal pMODELO As String)

        pDatos = New DataView(pDatos, "", "CUO_ALU_ID", DataViewRowState.CurrentRows).ToTable

        While pDatos.Rows.Count > 0

            Dim dtAlu As DataTable = New DataView(pDatos, "CUO_ALU_ID = " & pDatos.Rows(0)("CUO_ALU_ID"), "CUO_VENCIMIENTO1", DataViewRowState.CurrentRows).ToTable
            rptChequeraPDF2(dtAlu, pMODELO)

            Dim drAux As DataRow
            Dim drRows() As DataRow

            drRows = pDatos.Select("CUO_ALU_ID = " & dtAlu.Rows(0)("CUO_ALU_ID"))
            For Each drAux In drRows
                pDatos.Rows.Remove(drAux)
            Next

        End While

    End Sub

    Private Sub rptChequeraPDF2(ByVal pDatos As DataTable, ByVal pMODELO As String)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer
        Dim drAux As DataRow

        Dim oPar(1) As Microsoft.Reporting.WinForms.ReportParameter
        oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))
        oPar(1) = New Microsoft.Reporting.WinForms.ReportParameter("CUENTA", CStr(XString(libViajes.CONFIGURACIONES.Valor("BANCO_CUENTA"), "")))

        pDatos = pDatos.Copy

        If Not pDatos.Columns.Contains("CUO_CODIGO") Then
            pDatos.Columns.Add("CUO_CODIGO", GetType(String))
            pDatos.Columns.Add("CUO_BARRA", GetType(String))
            pDatos.Columns.Add("CUO_BARRA_IMAGEN_BANCO", GetType(Byte()))
            pDatos.Columns.Add("CUO_BARRA_IMAGEN_PAGOFACIL", GetType(Byte()))
            pDatos.Columns.Add("CUO_BARRA_TEXTO_BANCO", GetType(Byte()))
            pDatos.Columns.Add("CUO_BARRA_TEXTO_PAGOFACIL", GetType(Byte()))
        End If

        For Each drAux In pDatos.Rows

            Dim sCodigoBarras As String = ""            
            Dim nSuma As Long = 0
            Dim nChar As Long = 0
            Dim nImporte1 As Double = XDouble(drAux("CUO_IMPORTE1"), 999999)
            Dim nImporte2 As Double = XDouble(drAux("CUO_IMPORTE2"), 999999)
            Dim nImporte3 As Double = XDouble(drAux("CUO_IMPORTE3"), 999999)
            Dim nRecargo2 As Double = ((nImporte2 / nImporte1) - 1) * 100
            Dim nRecargo3 As Double = ((nImporte3 / nImporte1) - 1) * 100

            sCodigoBarras += "0447" '4
            sCodigoBarras += "1" '1
            sCodigoBarras += "" & XLong(drAux("CUO_ID"), , "00000000") '8 - referencia, el id de cuota

            If CStr(XDouble(drAux("CUO_IMPORTE1"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") = "0000000" Then

                sCodigoBarras += "000000"
                sCodigoBarras += "0000000"
                sCodigoBarras += "00"
                sCodigoBarras += "0000000"
                sCodigoBarras += "00"
                sCodigoBarras += "0000000"

            Else

                sCodigoBarras += "" & XDate(drAux("CUO_VENCIMIENTO1"), "000000", , "yyMMdd") '6 - 1º vencimiento
                sCodigoBarras += "" & CStr(XDouble(drAux("CUO_IMPORTE1"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") '7 - importe 1º vencimiento 8

                If Not drAux.IsNull("CUO_VENCIMIENTO2") Then

                    sCodigoBarras += "" & CLng(Math.Abs(DateDiff(DateInterval.Day, drAux("CUO_VENCIMIENTO1"), drAux("CUO_VENCIMIENTO2")))).ToString("00") '2 - dias hasta 2º venc
                    sCodigoBarras += "" & CStr(XDouble(drAux("CUO_IMPORTE2"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") '7 - importe 2º vencimiento 8

                    If Not drAux.IsNull("CUO_VENCIMIENTO3") Then

                        sCodigoBarras += "" & CLng(Math.Abs(DateDiff(DateInterval.Day, drAux("CUO_VENCIMIENTO2"), drAux("CUO_VENCIMIENTO3")))).ToString("00") '2 - dias hasta 3º venc
                        sCodigoBarras += "" & CStr(XDouble(drAux("CUO_IMPORTE3"), "0000000", "00000.00")).Replace(",", "").Replace(".", "") '7 - importe 2º vencimiento 8

                    Else

                        sCodigoBarras += "00"
                        sCodigoBarras += "0000000"

                    End If

                Else

                    sCodigoBarras += "00"
                    sCodigoBarras += "0000000"

                    sCodigoBarras += "00"
                    sCodigoBarras += "0000000"

                End If

            End If


            If pMODELO = "SIRO" Then
                sCodigoBarras += "5150059150" '10 - codigo de cliente en el banco (EMPRENDER)
            Else
                sCodigoBarras += "5150078994" '10 - codigo de cliente en el banco (METSER)
            End If


            Dim sFactorSIRO As String = "3579357935793579357935793579357935793579357935793579357935793579"

            If sFactorSIRO = "asd" Then
                sCodigoBarras = "0 4 4 7 1 1 2 3 4 5 6 7 8 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 1 2 3 4 5 6 7 8 9 0".Replace(" ", "")
            End If


            nSuma += XLong(sCodigoBarras.Chars(0))
            For nChar = 1 To sCodigoBarras.Length - 1
                nSuma += XLong(sCodigoBarras.Chars(nChar)) * XLong(sFactorSIRO.Chars(nChar - 1))
            Next
            nSuma = Math.Floor(nSuma / 2)
            nSuma = nSuma Mod 10
            sCodigoBarras += CStr(nSuma) '1º digito verificador

            nSuma = 0
            nSuma += XLong(sCodigoBarras.Chars(0))
            For nChar = 1 To sCodigoBarras.Length - 1
                nSuma += XLong(sCodigoBarras.Chars(nChar)) * XLong(sFactorSIRO.Chars(nChar - 1))
            Next
            nSuma = Math.Floor(nSuma / 2)
            nSuma = nSuma Mod 10
            sCodigoBarras += CStr(nSuma) '2º digito verificador


            drAux("CUO_BARRA_IMAGEN_BANCO") = TextoVertical(General.Interleaved(sCodigoBarras), "PF Interleaved 2 of 5", Drawing.Text.TextRenderingHint.AntiAliasGridFit, 72)

            drAux("CUO_BARRA_IMAGEN_PAGOFACIL") = TextoVertical(General.Interleaved(sCodigoBarras), "PF Interleaved 2 of 5", Drawing.Text.TextRenderingHint.AntiAliasGridFit, 72)

            drAux("CUO_BARRA_TEXTO_BANCO") = TextoVertical(sCodigoBarras, "Lucida Sans Unicode", Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit, 7)

            drAux("CUO_BARRA_TEXTO_PAGOFACIL") = TextoVertical(sCodigoBarras, "Lucida Sans Unicode", Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit, 7)

        Next

        If pMODELO = "SIRO" Then
            oReporte = rptViajes.ObtenerReporte("rptChequerasPDF")
        Else
            oReporte = rptViajes.ObtenerReporte("rptChequerasPDFMetSer")
        End If

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", New DataView(pDatos, "CUO_COBRO_ESTADO = 'PENDIENTE'", "CUO_ALU_ID, CUO_NUMERO", DataViewRowState.CurrentRows)))
        frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    'Private Sub rptChequeraPDF2(ByVal pDatos As DataTable, ByVal pMODELO As String)

    '    Dim oReporte As IO.Stream
    '    Dim frmAux As New frmReportViewer
    '    Dim drAux As DataRow

    '    Dim oPar(1) As Microsoft.Reporting.WinForms.ReportParameter
    '    oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))
    '    oPar(1) = New Microsoft.Reporting.WinForms.ReportParameter("CUENTA", CStr(XString(libViajes.CONFIGURACIONES.Valor("BANCO_CUENTA"), "")))

    '    pDatos = pDatos.Copy

    '    If Not pDatos.Columns.Contains("CUO_CODIGO") Then
    '        pDatos.Columns.Add("CUO_CODIGO", GetType(String))
    '        pDatos.Columns.Add("CUO_BARRA", GetType(String))
    '        pDatos.Columns.Add("CUO_BARRA_IMAGEN_BANCO", GetType(Byte()))
    '        pDatos.Columns.Add("CUO_BARRA_IMAGEN_PAGOFACIL", GetType(Byte()))
    '        pDatos.Columns.Add("CUO_BARRA_TEXTO_BANCO", GetType(Byte()))
    '        pDatos.Columns.Add("CUO_BARRA_TEXTO_PAGOFACIL", GetType(Byte()))
    '    End If

    '    For Each drAux In pDatos.Rows

    '        Dim sCodigoBarrasBanco As String = ""
    '        Dim sCodigoBarrasPagofacil As String = ""
    '        Dim sFactorBanco As String = "971397139713971397139713971397139713971397139713971397139713"
    '        Dim sFactorPagoFacil As String = "13579357935793579357935793579357935793579357935793579357935793579357935793579357935793579"
    '        Dim nSuma As Long = 0
    '        Dim nChar As Long = 0
    '        Dim nImporte1 As Double = XDouble(drAux("CUO_IMPORTE1"), 999999)
    '        Dim nImporte2 As Double = XDouble(drAux("CUO_IMPORTE2"), 999999)
    '        Dim nImporte3 As Double = XDouble(drAux("CUO_IMPORTE3"), 999999)
    '        Dim nRecargo2 As Double = ((nImporte2 / nImporte1) - 1) * 100
    '        Dim nRecargo3 As Double = ((nImporte3 / nImporte1) - 1) * 100

    '        '--------------------------------------------------------------------------
    '        'CODIGO BARRAS BANCO....
    '        '--------------------------------------------------------------------------
    '        If drAux("CON_EMPRESA") = "SRL" Then
    '            sCodigoBarrasBanco += XLong(oCNF.Valor("BANCO_NUMERO2"), 0, "0000") 'codigo convenio 4
    '            sCodigoBarrasBanco += XLong(oCNF.Valor("BANCO_TIPO2"), 0, "00") 'grupo convenio 2
    '        Else
    '            sCodigoBarrasBanco += XLong(oCNF.Valor("BANCO_NUMERO"), 0, "0000") 'codigo convenio 4
    '            sCodigoBarrasBanco += XLong(oCNF.Valor("BANCO_TIPO"), 0, "00") 'grupo convenio 2
    '        End If

    '        sCodigoBarrasBanco += "" & XLong(drAux("CUO_ID"), , "0000000000000000") 'referencia, el id de cuota 16
    '        sCodigoBarrasBanco += "" & XDate(drAux("CUO_VENCIMIENTO1"), , , "yyMMdd") 'fecha 1º vencimiento 6
    '        sCodigoBarrasBanco += "" & CStr(XDouble(drAux("CUO_IMPORTE1"), "000000000", "0000000.00")).Replace(",", "").Replace(".", "") 'importe 1º vencimiento 9
    '        sCodigoBarrasBanco += "" & Math.Abs(DateDiff(DateInterval.Day, drAux("CUO_VENCIMIENTO1"), drAux("CUO_VENCIMIENTO2"))).ToString("00") 'dias hasta 2º vencimiento 2
    '        sCodigoBarrasBanco += CStr(XDouble(nRecargo2, 0, "00.00")).Replace(",", "").Replace(".", "") 'porcentaje recargo 2º vencimiento 4
    '        sCodigoBarrasBanco += "" & Math.Abs(DateDiff(DateInterval.Day, drAux("CUO_VENCIMIENTO2"), drAux("CUO_VENCIMIENTO3"))).ToString("00") 'dias hasta 3º vencimiento 2
    '        sCodigoBarrasBanco += CStr(XDouble(nRecargo3, 0, "00.00")).Replace(",", "").Replace(".", "") 'porcentaje recargo 3º vencimiento 4
    '        For nChar = 0 To 48
    '            nSuma += XLong(sCodigoBarrasBanco.Chars(nChar)) * XLong(sFactorBanco.Chars(nChar))
    '        Next
    '        nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))
    '        nSuma = 10 - nSuma
    '        nSuma = XLong(Mid(CStr(nSuma), CStr(nSuma).Length))
    '        sCodigoBarrasBanco += CStr(nSuma) 'digito verificador


    '        '--------------------------------------------------------------------------
    '        'CODIGO BARRAS PAGOFACIL....
    '        '--------------------------------------------------------------------------
    '        nSuma = 0
    '        sCodigoBarrasPagofacil += "1434" '4
    '        sCodigoBarrasPagofacil += "" & CStr(XDouble(drAux("CUO_IMPORTE1"), "00000000", "000000.00")).Replace(",", "").Replace(".", "") 'importe 1º vencimiento 8
    '        sCodigoBarrasPagofacil += "" & CDate(drAux("CUO_VENCIMIENTO1")).ToString("yy") & CLng(Math.Abs(DateDiff(DateInterval.Day, drAux("CUO_VENCIMIENTO1"), New Date(CDate(drAux("CUO_VENCIMIENTO1")).Year, 1, 1))) + 1).ToString("000") 'fecha 1º vencimiento


    '        If drAux("CON_EMPRESA") = "SRL" Then
    '            sCodigoBarrasPagofacil += "" & XLong(oCNF.Valor("PAGOFACIL_EMPRESA2"), "00000", "00000") 'codigo convenio
    '        Else
    '            sCodigoBarrasPagofacil += "" & XLong(oCNF.Valor("PAGOFACIL_EMPRESA"), "00000", "00000") 'codigo convenio
    '        End If



    '        sCodigoBarrasPagofacil += "9"
    '        sCodigoBarrasPagofacil += "" & XLong(drAux("CUO_ID"), , "00000000") 'referencia, el id de cuota
    '        sCodigoBarrasPagofacil += "0"
    '        If Not drAux.IsNull("CUO_VENCIMIENTO3") Then
    '            sCodigoBarrasPagofacil += "" & CDbl(nImporte3 - nImporte1).ToString("0000.00").Replace(",", "").Replace(".", "")
    '            sCodigoBarrasPagofacil += "" & CLng(Math.Abs(DateDiff(DateInterval.Day, drAux("CUO_VENCIMIENTO1"), drAux("CUO_VENCIMIENTO3")))).ToString("00")
    '        Else
    '            sCodigoBarrasPagofacil += "" & "000000"
    '            sCodigoBarrasPagofacil += "" & "00"
    '        End If
    '        For nChar = 0 To 39
    '            nSuma += XLong(sCodigoBarrasPagofacil.Chars(nChar)) * XLong(sFactorPagoFacil.Chars(nChar))
    '        Next
    '        nSuma = Math.Floor(nSuma / 2)
    '        nSuma = nSuma Mod 10
    '        sCodigoBarrasPagofacil += CStr(nSuma) '1º digito verificador

    '        nSuma = 0
    '        For nChar = 0 To 40
    '            nSuma += XLong(sCodigoBarrasPagofacil.Chars(nChar)) * XLong(sFactorPagoFacil.Chars(nChar))
    '        Next
    '        nSuma = Math.Floor(nSuma / 2)
    '        nSuma = nSuma Mod 10
    '        sCodigoBarrasPagofacil += CStr(nSuma) '2º digito verificador


    '        drAux("CUO_BARRA_IMAGEN_BANCO") = TextoVertical(General.Interleaved(sCodigoBarrasBanco), "PF Interleaved 2 of 5", Drawing.Text.TextRenderingHint.AntiAliasGridFit, 72)

    '        drAux("CUO_BARRA_IMAGEN_PAGOFACIL") = TextoVertical(General.Interleaved(sCodigoBarrasPagofacil), "PF Interleaved 2 of 5", Drawing.Text.TextRenderingHint.AntiAliasGridFit, 72)

    '        drAux("CUO_BARRA_TEXTO_BANCO") = TextoVertical(sCodigoBarrasBanco, "Lucida Sans Unicode", Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit, 7)

    '        drAux("CUO_BARRA_TEXTO_PAGOFACIL") = TextoVertical(sCodigoBarrasPagofacil, "Lucida Sans Unicode", Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit, 7)

    '    Next

    '    oReporte = rptViajes.ObtenerReporte("rptChequerasPDF")

    '    frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
    '    frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
    '    frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
    '    frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", New DataView(pDatos, "CUO_COBRO_ESTADO = 'PENDIENTE'", "CUO_ALU_ID, CUO_NUMERO", DataViewRowState.CurrentRows)))
    '    frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

    '    frmAux.Show()

    'End Sub

    Public Sub rptAlumnos(ByVal pDatos As DataTable)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer
        
        'Dim oPar(0) As Microsoft.Reporting.WinForms.ReportParameter
        'oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))

        oReporte = rptViajes.ObtenerReporte("rptAlumnos")

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", pDatos))
        'frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    Public Sub rptAlumnosBaja(ByVal pDatos As DataTable)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer

        'Dim oPar(0) As Microsoft.Reporting.WinForms.ReportParameter
        'oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))

        oReporte = rptViajes.ObtenerReporte("rptAlumnosBaja")

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", pDatos))
        'frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    Public Sub rptCobros(ByVal pDatos As DataTable)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer

        'Dim oPar(0) As Microsoft.Reporting.WinForms.ReportParameter
        'oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))

        oReporte = rptViajes.ObtenerReporte("rptCuotasCobradas")

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", pDatos))
        'frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    Public Sub rptCobrosAFIP(ByVal pDesde As Date, ByVal pHasta As Date, ByVal pEMPRESA As String)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer
        Dim dtDatos As DataTable = libViajes.COBROS.SelRPT_AFIP(pDesde, pHasta, pEMPRESA)
        Dim oPar(2) As Microsoft.Reporting.WinForms.ReportParameter

        oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("pDESDE", pDesde.ToString("dd/MM/yyyy"))
        oPar(1) = New Microsoft.Reporting.WinForms.ReportParameter("pHASTA", pHasta.ToString("dd/MM/yyyy"))
        oPar(2) = New Microsoft.Reporting.WinForms.ReportParameter("pEMPRESA", pEMPRESA)

        oReporte = rptViajes.ObtenerReporte("rptCobrosAFIP")

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", dtDatos))
        frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    Public Sub rptEstadoCuenta(ByVal pCON As Long)

        Dim sFIELDS As String = ""
        Dim sDETAILS1 As String = ""
        Dim sDETAILS2 As String = ""
        Dim sHEADERS As String = ""
        Dim sCOLUMNS As String = ""

        sFIELDS += "<Field Name=""FIELD_CUOTA"">"
        sFIELDS += "  <DataField>FIELD_CUOTA</DataField>"
        sFIELDS += "  <rd:TypeName>System.String</rd:TypeName>"
        sFIELDS += "</Field>"
        sFIELDS += "<Field Name=""FIELD_IMPORTE"">"
        sFIELDS += "  <DataField>FIELD_IMPORTE</DataField>"
        sFIELDS += "  <rd:TypeName>System.String</rd:TypeName>"
        sFIELDS += "</Field>"
        sFIELDS += "<Field Name=""FIELD_COBRADA"">"
        sFIELDS += "  <DataField>FIELD_COBRADA</DataField>"
        sFIELDS += "  <rd:TypeName>System.String</rd:TypeName>"
        sFIELDS += "</Field>"


        sDETAILS1 += "        <TableCell>"
        sDETAILS1 += "          <ReportItems>"
        sDETAILS1 += "            <Textbox Name=""txtFIELD_CUOTA"">"
        sDETAILS1 += "              <rd:DefaultName>txtFIELD_CUOTA</rd:DefaultName>"
        sDETAILS1 += "              <Style>"
        sDETAILS1 += "                <BackgroundColor>= Iif(Fields!ALU_ACOMPANANTE.Value = ""S"", ""#ffe0c0"", IIf(RowNumber(Nothing) Mod 2 = 0, ""White"", ""#DDFFDD""))</BackgroundColor>"
        sDETAILS1 += "                <BorderColor>"
        sDETAILS1 += "                  <Default>#426c62</Default>"
        sDETAILS1 += "                </BorderColor>"
        sDETAILS1 += "                <BorderStyle>"
        sDETAILS1 += "                  <Right>Solid</Right>"
        sDETAILS1 += "                </BorderStyle>"
        sDETAILS1 += "                <BorderWidth>"
        sDETAILS1 += "                  <Default>1.5pt</Default>"
        sDETAILS1 += "                </BorderWidth>"
        sDETAILS1 += "                <FontSize>8pt</FontSize>"

        sDETAILS1 += "                <FontWeight>= IIf(Fields!FIELD_COBRADA.Value = """" AND Fields!FIELD_CUOTA.Value &lt;&gt; """", ""700"", ""500"")</FontWeight>"
        sDETAILS1 += "                <Color>= IIf(Fields!FIELD_COBRADA.Value = """" AND Fields!FIELD_CUOTA.Value &lt;&gt; """", ""Red"", ""Black"")</Color>"

        'sDETAILS1 += "FORMATO_DEUDA"
        'sDETAILS1 += "                <Format>#,##0</Format>"
        sDETAILS1 += "                <TextAlign>Right</TextAlign>"
        sDETAILS1 += "                <PaddingLeft>2pt</PaddingLeft>"
        sDETAILS1 += "                <PaddingRight>2pt</PaddingRight>"
        sDETAILS1 += "                <PaddingTop>1pt</PaddingTop>"
        sDETAILS1 += "                <PaddingBottom>1pt</PaddingBottom>"
        sDETAILS1 += "              </Style>"
        sDETAILS1 += "              <ZIndex>7</ZIndex>"
        sDETAILS1 += "              <CanGrow>true</CanGrow>"
        sDETAILS1 += "              <Value>=Fields!FIELD_CUOTA.Value</Value>"
        sDETAILS1 += "            </Textbox>"
        sDETAILS1 += "          </ReportItems>"
        sDETAILS1 += "        </TableCell>"

        sDETAILS1 += "        <TableCell>"
        sDETAILS1 += "          <ReportItems>"
        sDETAILS1 += "            <Textbox Name=""txtFIELD_IMPORTE"">"
        sDETAILS1 += "              <rd:DefaultName>txtFIELD_IMPORTE</rd:DefaultName>"
        sDETAILS1 += "              <Style>"
        sDETAILS1 += "                <BackgroundColor>= Iif(Fields!ALU_ACOMPANANTE.Value = ""S"", ""#ffe0c0"", IIf(RowNumber(Nothing) Mod 2 = 0, ""White"", ""#DDFFDD""))</BackgroundColor>"
        sDETAILS1 += "                <BorderColor>"
        sDETAILS1 += "                  <Default>#426c62</Default>"
        sDETAILS1 += "                </BorderColor>"
        sDETAILS1 += "                <BorderStyle>"
        sDETAILS1 += "                  <Right>Solid</Right>"
        sDETAILS1 += "                </BorderStyle>"
        sDETAILS1 += "                <BorderWidth>"
        sDETAILS1 += "                  <Default>1.5pt</Default>"
        sDETAILS1 += "                </BorderWidth>"
        sDETAILS1 += "                <FontSize>8pt</FontSize>"

        sDETAILS1 += "                <FontWeight>= IIf(Fields!FIELD_COBRADA.Value = """" AND Fields!FIELD_CUOTA.Value &lt;&gt; """", ""700"", ""500"")</FontWeight>"
        sDETAILS1 += "                <Color>= IIf(Fields!FIELD_COBRADA.Value = """" AND Fields!FIELD_CUOTA.Value &lt;&gt; """", ""Red"", ""Black"")</Color>"

        'sDETAILS1 += "                <Format>#,##0.00</Format>"
        sDETAILS1 += "                <TextAlign>Right</TextAlign>"
        sDETAILS1 += "                <PaddingLeft>2pt</PaddingLeft>"
        sDETAILS1 += "                <PaddingRight>2pt</PaddingRight>"
        sDETAILS1 += "                <PaddingTop>1pt</PaddingTop>"
        sDETAILS1 += "                <PaddingBottom>1pt</PaddingBottom>"
        sDETAILS1 += "              </Style>"
        sDETAILS1 += "              <ZIndex>6</ZIndex>"
        sDETAILS1 += "              <CanGrow>true</CanGrow>"
        sDETAILS1 += "              <Value>=Fields!FIELD_IMPORTE.Value</Value>"
        sDETAILS1 += "            </Textbox>"
        sDETAILS1 += "          </ReportItems>"
        sDETAILS1 += "        </TableCell>"


        sDETAILS2 += "        <TableCell>"
        sDETAILS2 += "          <ColSpan>2</ColSpan>"
        sDETAILS2 += "          <ReportItems>"
        sDETAILS2 += "            <Textbox Name=""txtFIELD_COBRADA"">"
        sDETAILS2 += "              <rd:DefaultName>txtFIELD_COBRADA</rd:DefaultName>"
        sDETAILS2 += "              <Style>"
        sDETAILS2 += "                <BackgroundColor>= Iif(Fields!ALU_ACOMPANANTE.Value = ""S"", ""#ffe0c0"", IIf(RowNumber(Nothing) Mod 2 = 0, ""White"", ""#DDFFDD""))</BackgroundColor>"
        sDETAILS2 += "                <BorderColor>"
        sDETAILS2 += "                  <Default>#426c62</Default>"
        sDETAILS2 += "                </BorderColor>"
        sDETAILS2 += "                <BorderStyle>"
        sDETAILS2 += "                  <Right>Solid</Right>"
        sDETAILS2 += "                </BorderStyle>"
        sDETAILS2 += "                <BorderWidth>"
        sDETAILS2 += "                  <Default>1.5pt</Default>"
        sDETAILS2 += "                </BorderWidth>"
        sDETAILS2 += "                <FontSize>8pt</FontSize>"


        sDETAILS2 += "                <FontWeight>= IIf(Fields!FIELD_COBRADA.Value = """" AND Fields!FIELD_CUOTA.Value &lt;&gt; """", ""700"", ""500"")</FontWeight>"
        sDETAILS2 += "                <Color>= IIf(Fields!FIELD_COBRADA.Value = """" AND Fields!FIELD_CUOTA.Value &lt;&gt; """", ""Red"", ""Black"")</Color>"

        'sDETAILS2 += "                <Format>dd/MM/yyyy</Format>"
        sDETAILS2 += "                <TextAlign>Center</TextAlign>"
        sDETAILS2 += "                <PaddingLeft>2pt</PaddingLeft>"
        sDETAILS2 += "                <PaddingRight>2pt</PaddingRight>"
        sDETAILS2 += "                <PaddingTop>1pt</PaddingTop>"
        sDETAILS2 += "                <PaddingBottom>1pt</PaddingBottom>"
        sDETAILS2 += "              </Style>"
        sDETAILS2 += "              <CanGrow>true</CanGrow>"
        sDETAILS2 += "              <Value>=Fields!FIELD_COBRADA.Value</Value>"
        sDETAILS2 += "            </Textbox>"
        sDETAILS2 += "          </ReportItems>"
        sDETAILS2 += "        </TableCell>"


        sHEADERS += "<TableCell>"
        sHEADERS += "          <ColSpan>2</ColSpan>"
        sHEADERS += "          <ReportItems>"
        sHEADERS += "            <Textbox Name=""headHEADER_NAME"">"
        sHEADERS += "              <rd:DefaultName>headHEADER_NAME</rd:DefaultName>"
        sHEADERS += "              <Style>"
        sHEADERS += "                <BackgroundColor>#b9dd7d</BackgroundColor>"
        sHEADERS += "                <BorderColor>"
        sHEADERS += "                  <Default>#426c62</Default>"
        sHEADERS += "                </BorderColor>"
        sHEADERS += "                <BorderStyle>"
        sHEADERS += "                  <Default>Solid</Default>"
        sHEADERS += "                </BorderStyle>"
        sHEADERS += "                <BorderWidth>"
        sHEADERS += "                  <Default>2.25pt</Default>"
        sHEADERS += "                </BorderWidth>"
        sHEADERS += "                <FontWeight>700</FontWeight>"
        sHEADERS += "                <TextAlign>Center</TextAlign>"
        sHEADERS += "                <VerticalAlign>Middle</VerticalAlign>"
        sHEADERS += "                <PaddingLeft>2pt</PaddingLeft>"
        sHEADERS += "                <PaddingRight>2pt</PaddingRight>"
        sHEADERS += "                <PaddingTop>3pt</PaddingTop>"
        sHEADERS += "                <PaddingBottom>1pt</PaddingBottom>"
        sHEADERS += "              </Style>"
        sHEADERS += "              <ZIndex>12</ZIndex>"
        sHEADERS += "              <CanGrow>true</CanGrow>"
        sHEADERS += "              <Value>CUOTA</Value>"
        sHEADERS += "            </Textbox>"
        sHEADERS += "          </ReportItems>"
        sHEADERS += "</TableCell>"


        sCOLUMNS += "<TableColumn>"
        sCOLUMNS += "    <Width>0.8cm</Width>"
        sCOLUMNS += "  </TableColumn>"
        sCOLUMNS += "  <TableColumn>"
        sCOLUMNS += "    <Width>1.2cm</Width>"
        sCOLUMNS += "</TableColumn>"


        Dim dtAux As DataTable = libViajes.ALUMNOS.SelESTADOCUENTA(pCON)
        Dim nCol As Integer
        Dim sH As String = ""
        Dim sD1 As String = ""
        Dim sD2 As String = ""
        Dim sC As String = ""
        Dim sF As String = ""

        For nCol = 11 To dtAux.Columns.Count - 1 Step 3

            sC += sCOLUMNS
            sH += sHEADERS.Replace("HEADER_NAME", dtAux.Columns(nCol).ColumnName)
            sD1 += sDETAILS1.Replace("FIELD_CUOTA", dtAux.Columns(nCol + 0).ColumnName).Replace("FIELD_IMPORTE", dtAux.Columns(nCol + 1).ColumnName).Replace("FIELD_COBRADA", dtAux.Columns(nCol + 2).ColumnName)
            sD2 += sDETAILS2.Replace("FIELD_CUOTA", dtAux.Columns(nCol + 0).ColumnName).Replace("FIELD_IMPORTE", dtAux.Columns(nCol + 1).ColumnName).Replace("FIELD_COBRADA", dtAux.Columns(nCol + 2).ColumnName)
            sF += sFIELDS.Replace("FIELD_CUOTA", dtAux.Columns(nCol + 0).ColumnName).Replace("FIELD_IMPORTE", dtAux.Columns(nCol + 1).ColumnName).Replace("FIELD_COBRADA", dtAux.Columns(nCol + 2).ColumnName)

        Next


        Dim frmAux As New frmReportViewer
        Dim sReporte As String
        Dim sFile As String

        sReporte = IO.File.ReadAllText(Application.StartupPath.Trim("\") & "\rptEstadoCuenta.rdlc")
        sReporte = sReporte.Replace("###FIELDS###", sF)
        sReporte = sReporte.Replace("###DETAILS1###", sD1)
        sReporte = sReporte.Replace("###DETAILS2###", sD2)
        sReporte = sReporte.Replace("###HEADERS###", sH)
        sReporte = sReporte.Replace("###COLUMNS###", sC)

        sFile = IO.Path.GetTempFileName.Replace(".tmp", ".rdlc")
        IO.File.WriteAllText(sFile, sReporte)


        Dim drCON As DataRow = libViajes.CONTRATOS.SelESTADOCUENTA(pCON).Rows(0)
        Dim oParRpt(4) As Microsoft.Reporting.WinForms.ReportParameter
        oParRpt(0) = New Microsoft.Reporting.WinForms.ReportParameter("pNOMBRE", CStr(drCON("CON_NOMBRE")))
        oParRpt(1) = New Microsoft.Reporting.WinForms.ReportParameter("pANO", CStr(drCON("CON_ANO")))
        oParRpt(2) = New Microsoft.Reporting.WinForms.ReportParameter("pCOLEGIO", CStr(drCON("COL_NOMBRE")))
        oParRpt(3) = New Microsoft.Reporting.WinForms.ReportParameter("pLOCALIDAD", CStr(drCON("COL_LOCALIDAD")))
        oParRpt(4) = New Microsoft.Reporting.WinForms.ReportParameter("pALUMNOS", dtAux.Rows.Count.ToString("#,##0"))

        With frmAux.ReportViewer1
            .LocalReport.EnableExternalImages = True
            .ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
            .LocalReport.LoadReportDefinition(New IO.FileStream(sFile, IO.FileMode.Open))
            .LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", dtAux))
            .LocalReport.SetParameters(oParRpt)
        End With

        frmAux.Show()

    End Sub

    Public Sub rptVouchersEgresosFicha(ByVal pDatos As DataTable)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer

        'Dim oPar(0) As Microsoft.Reporting.WinForms.ReportParameter
        'oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))

        oReporte = rptViajes.ObtenerReporte("rptVouchersEgresosFicha")

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", pDatos))
        'frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    Public Sub rptProductosArqueo(ByVal pDatos As DataTable)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer

        'Dim oPar(0) As Microsoft.Reporting.WinForms.ReportParameter
        'oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))

        oReporte = rptViajes.ObtenerReporte("rptProductosArqueo")

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", pDatos))
        'frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    Public Sub rptContratos(ByVal pDatos As DataTable)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer

        'Dim oPar(0) As Microsoft.Reporting.WinForms.ReportParameter
        'oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("RPT_IMAGENES_PATH", Application.StartupPath.Trim("\").Replace("\", "/"))

        oReporte = rptViajes.ObtenerReporte("rptContratos")

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", pDatos))
        'frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

    Public Sub rptVendedoresComisiones(ByVal pVendedor As Long, ByVal pAno As Long)

        Dim oReporte As IO.Stream
        Dim frmAux As New frmReportViewer

        Dim drAux As DataRow = libViajes.VENDEDORES_COMISIONES.SelGRILLA(pVendedor, pAno).Rows(0)
        Dim dtDatos As DataTable = libViajes.VENDEDORES_COMISIONES.SelDETALLE(pVendedor, pAno)

        Dim oPar(4) As Microsoft.Reporting.WinForms.ReportParameter
        oPar(0) = New Microsoft.Reporting.WinForms.ReportParameter("pVENDEDOR", CStr(drAux("VEN_NOMBRE")))
        oPar(1) = New Microsoft.Reporting.WinForms.ReportParameter("pANO", pAno.ToString("#,##0"))
        oPar(2) = New Microsoft.Reporting.WinForms.ReportParameter("pCOMISIONES", CStr(XDouble(dtDatos.Compute("SUM(IMPORTE)", "TIPO = 'CONTRATO'"), "0,00", "#,##0.00")))
        oPar(3) = New Microsoft.Reporting.WinForms.ReportParameter("pPAGOS", CStr(XDouble(dtDatos.Compute("SUM(IMPORTE)", "TIPO = 'PAGO'"), "0,00", "#,##0.00")))
        oPar(4) = New Microsoft.Reporting.WinForms.ReportParameter("pSALDO", CDbl(XDouble(dtDatos.Compute("SUM(IMPORTE)", "TIPO = 'CONTRATO'"), 0) - XDouble(dtDatos.Compute("SUM(IMPORTE)", "TIPO = 'PAGO'"), 0)).ToString("#,##0.00"))

        oReporte = rptViajes.ObtenerReporte("rptVendedoresComisiones")

        frmAux.ReportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local
        frmAux.ReportViewer1.LocalReport.LoadReportDefinition(oReporte)
        frmAux.ReportViewer1.LocalReport.EnableExternalImages = True
        frmAux.ReportViewer1.LocalReport.DataSources.Add(New Microsoft.Reporting.WinForms.ReportDataSource("DATOS", dtDatos))
        frmAux.ReportViewer1.LocalReport.SetParameters(oPar)

        frmAux.Show()

    End Sub

End Module
