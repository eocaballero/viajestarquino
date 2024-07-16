Imports System
Imports System.Collections.Generic
Imports System.Text
Imports System.Xml
Imports System.Net
Imports System.Security
Imports System.Security.Cryptography
Imports System.Security.Cryptography.Pkcs
Imports System.Security.Cryptography.X509Certificates
Imports System.IO
Imports System.Runtime.InteropServices

'https://www.afip.gob.ar/ws/documentacion/ws-factura-electronica.asp

Public Class AfipWSFE

    Public Class Receptor

        Public Enum DocTipos
            CUIT = 80
            DNI = 96
            OTROS = 99
        End Enum
        Public DocTipo As DocTipos = DocTipos.OTROS

        Public DocNro As String = "0"

        Public CBU As String = ""

        Public [ALIAS] As String = ""

    End Class

    Public Class Comprobante

        Public Tipo As String = "FACTURA"
        Public Letra As String
        Public PtoVta As Long
        Public Nro As Long
        Public ImpTotal As Double
        Public ImpNeto As Double
        Public ImpIva As Double
        Public Fecha As Date = Date.Now
        Public Vencimiento As Date = Date.Now
        Public FCE As Boolean = False
        Public IVAS As ArrayList

    End Class

    Public Class ComprobanteAsociado

        Public Tipo As String = "FACTURA"
        Public PtoVta As Long
        Public Nro As Long
        Public Fecha As Date = Date.Now
        Public CUIT As String

    End Class

    Private oHomologacion As Boolean
    Private oWSAA As libAfip.AfipWSAA
    Public Sub New(pWSAA As libAfip.AfipWSAA, pHomologacion As Boolean)
        oWSAA = pWSAA
        oHomologacion = pHomologacion
    End Sub

    Public Function CAESolicitar(pReceptor As Receptor, pComprobante As Comprobante, pCbtesAsoc As ComprobanteAsociado) As String()

        Dim oCAEReqCab As New wsfe_homo.FECAECabRequest
        Dim oCAEReqDet As New wsfe_homo.FECAEDetRequest

        If pReceptor Is Nothing Then pReceptor = New Receptor

        'CbteTipo 1=Fact A, 3=NC A, 6=Fact B, 8=NC B, 11=Fact C, 13=NC C 
        Dim nCbteTipo As Long = 1
        If pComprobante.Tipo = "FA" Then
            If pComprobante.FCE Then
                Select Case pComprobante.Letra
                    Case "A"
                        nCbteTipo = 201   '201 si es PYME
                    Case "B"
                        nCbteTipo = 206   '206 si es PYME
                    Case "C"
                        nCbteTipo = 211   '206 si es PYME
                    Case Else
                End Select
            Else
                Select Case pComprobante.Letra
                    Case "A"
                        nCbteTipo = 1   '201 si es PYME
                    Case "B"
                        nCbteTipo = 6   '206 si es PYME
                    Case "C"
                        nCbteTipo = 11   '206 si es PYME
                    Case Else
                End Select
            End If
        ElseIf pComprobante.Tipo = "NC" Then
            If pComprobante.FCE Then
                Select Case pComprobante.Letra
                    Case "A"
                        nCbteTipo = 203   '203
                    Case "B"
                        nCbteTipo = 208   '208
                    Case "C"
                        nCbteTipo = 213
                    Case Else
                End Select
            Else
                Select Case pComprobante.Letra
                    Case "A"
                        nCbteTipo = 3   '203
                    Case "B"
                        nCbteTipo = 8   '208
                    Case "C"
                        nCbteTipo = 13
                    Case Else
                End Select
            End If
        End If

        With oCAEReqCab
            .CantReg = 1
            .CbteTipo = nCbteTipo
            .PtoVta = pComprobante.PtoVta
        End With

        With oCAEReqDet

            .Concepto = 2 '(1-productos  2-servicios  3-productos y servicios)
            .DocTipo = pReceptor.DocTipo  'codigo del documento...
            .DocNro = pReceptor.DocNro  'nro documento
            .CbteDesde = pComprobante.Nro 'nro de comprobante desde
            .CbteHasta = pComprobante.Nro 'nro de comprobante hasta
            .CbteFch = pComprobante.Fecha.ToString("yyyyMMdd") 'fecha del comprobante
            .ImpTotal = pComprobante.ImpTotal.ToString("N2") 'importe total
            .ImpTotConc = 0 'importe neto no gravado
            .ImpNeto = pComprobante.ImpNeto.ToString("N2") 'importe neto gravado
            .ImpOpEx = 0 'importe exento
            .ImpIVA = pComprobante.ImpIva.ToString("N2") 'suma de los importes de iva
            .ImpTrib = 0 'suma de los importes de tributos
            .FchServDesde = pComprobante.Fecha.ToString("yyyyMMdd") 'yyyyMMdd obligatorio para los tipos de concepto 2 y 3
            .FchServHasta = pComprobante.Fecha.ToString("yyyyMMdd") 'yyyyMMdd obligatorio para los tipos de concepto 2 y 3
            .FchVtoPago = pComprobante.Fecha.ToString("yyyyMMdd") 'yyyyMMdd obligatorio para los tipos de concepto 2 y 3
            .MonId = "PES" 'codigo de moneda (consultar FEParamGetTiposMonedas para valores posibles)
            .MonCotiz = 1 'cotizacion de la moneda informada
            .CbtesAsoc = Nothing 'array para informar comprobantes asociados
            .Tributos = Nothing 'array para informar los tributos


            If pCbtesAsoc IsNot Nothing Then

                Dim oCbtesAsoc(0) As wsfe_homo.CbteAsoc
                oCbtesAsoc(0) = New wsfe_homo.CbteAsoc

                nCbteTipo = 1
                If pCbtesAsoc.Tipo = "FA" Then
                    If pComprobante.FCE Then
                        Select Case pComprobante.Letra
                            Case "A"
                                nCbteTipo = 201   '201 si es PYME
                            Case "B"
                                nCbteTipo = 206   '206 si es PYME
                            Case "C"
                                nCbteTipo = 211   '206 si es PYME
                            Case Else
                        End Select
                    Else
                        Select Case pComprobante.Letra
                            Case "A"
                                nCbteTipo = 1   '201 si es PYME
                            Case "B"
                                nCbteTipo = 6   '206 si es PYME
                            Case "C"
                                nCbteTipo = 11   '206 si es PYME
                            Case Else
                        End Select
                    End If
                ElseIf pCbtesAsoc.Tipo = "NC" Then
                    If pComprobante.FCE Then
                        Select Case pComprobante.Letra
                            Case "A"
                                nCbteTipo = 203   '203
                            Case "B"
                                nCbteTipo = 208   '208
                            Case "C"
                                nCbteTipo = 213
                            Case Else
                        End Select
                    Else
                        Select Case pComprobante.Letra
                            Case "A"
                                nCbteTipo = 3   '203
                            Case "B"
                                nCbteTipo = 8   '208
                            Case "C"
                                nCbteTipo = 13
                            Case Else
                        End Select
                    End If
                End If


                'oCbtesAsoc(0).Cuit = pCbtesAsoc.CUIT
                oCbtesAsoc(0).CbteFch = pCbtesAsoc.Fecha.ToString("yyyyMMdd")
                oCbtesAsoc(0).Nro = pCbtesAsoc.Nro
                oCbtesAsoc(0).PtoVta = pCbtesAsoc.PtoVta
                oCbtesAsoc(0).Tipo = nCbteTipo


                .CbtesAsoc = oCbtesAsoc
            End If


            If pComprobante.Letra <> "C" Then
                Dim oIVAS(pComprobante.IVAS.Count - 1) As wsfe_homo.AlicIva
                For i As Integer = 0 To pComprobante.IVAS.Count - 1
                    Dim oIVA As New wsfe_homo.AlicIva
                    oIVA.BaseImp = CDbl(pComprobante.IVAS(i)(0)).ToString("N2")
                    oIVA.Importe = CDbl(pComprobante.IVAS(i)(1)).ToString("N2")
                    oIVA.Id = pComprobante.IVAS(i)(2)
                    oIVAS(i) = oIVA
                Next
                .Iva = oIVAS
            End If

            If pComprobante.FCE Then

                Dim oOPCIONALES(1) As wsfe_homo.Opcional
                Dim oOPC As wsfe_homo.Opcional

                oOPC = New wsfe_homo.Opcional
                oOPC.Id = 2101
                oOPC.Valor = pReceptor.CBU
                oOPCIONALES(0) = oOPC

                oOPC = New wsfe_homo.Opcional
                oOPC.Id = 2102
                oOPC.Valor = pReceptor.ALIAS
                oOPCIONALES(1) = oOPC

                .Opcionales = oOPCIONALES

            End If

        End With

        If oHomologacion Then
            Return CAESolicitarHomologacion(oCAEReqCab, oCAEReqDet)
        Else
            Return CAESolicitarProduccion(oCAEReqCab, oCAEReqDet)
        End If

    End Function

    Private Function CAESolicitarProduccion(pCAEReqCab As wsfe_homo.FECAECabRequest, pCAEReqDet As wsfe_homo.FECAEDetRequest) As String()

        Dim oWS As New wsfe.Service
        Dim oAut As New wsfe.FEAuthRequest
        Dim oCAEReq As New wsfe.FECAERequest
        Dim oCAEResp As wsfe.FECAEResponse
        Dim oCAEReqCab As New wsfe.FECAECabRequest
        Dim oCAEReqDet As New wsfe.FECAEDetRequest
        Dim oRet(1) As String
        Dim sErrores As String = ""

        oAut.Cuit = oWSAA.Cuit
        oAut.Sign = oWSAA.Sign
        oAut.Token = oWSAA.Token

        With oCAEReqCab
            .CantReg = 1
            .CbteTipo = pCAEReqCab.CbteTipo
            .PtoVta = pCAEReqCab.PtoVta
        End With



        With oCAEReqDet

            .Concepto = pCAEReqDet.Concepto
            .DocTipo = pCAEReqDet.DocTipo
            .DocNro = pCAEReqDet.DocNro
            .CbteDesde = pCAEReqDet.CbteDesde
            .CbteHasta = pCAEReqDet.CbteHasta
            .CbteFch = pCAEReqDet.CbteFch
            .ImpTotal = pCAEReqDet.ImpTotal
            .ImpTotConc = pCAEReqDet.ImpTotConc
            .ImpNeto = pCAEReqDet.ImpNeto
            .ImpOpEx = pCAEReqDet.ImpOpEx
            .ImpIVA = pCAEReqDet.ImpIVA
            .ImpTrib = pCAEReqDet.ImpTrib
            .FchServDesde = pCAEReqDet.FchServDesde
            .FchServHasta = pCAEReqDet.FchServHasta
            .FchVtoPago = pCAEReqDet.FchVtoPago
            .MonId = pCAEReqDet.MonId
            .MonCotiz = pCAEReqDet.MonCotiz


            '.CbtesAsoc = pCAEReqDet.CbtesAsoc 'array para informar comprobantes asociados
            If pCAEReqDet.CbtesAsoc IsNot Nothing Then

                Dim oCbtesAsoc(0) As wsfe.CbteAsoc
                oCbtesAsoc(0) = New wsfe.CbteAsoc

                oCbtesAsoc(0).Cuit = pCAEReqDet.CbtesAsoc(0).Cuit
                oCbtesAsoc(0).CbteFch = pCAEReqDet.CbtesAsoc(0).CbteFch
                oCbtesAsoc(0).Nro = pCAEReqDet.CbtesAsoc(0).Nro
                oCbtesAsoc(0).PtoVta = pCAEReqDet.CbtesAsoc(0).PtoVta
                oCbtesAsoc(0).Tipo = pCAEReqDet.CbtesAsoc(0).Tipo


                .CbtesAsoc = oCbtesAsoc
            End If


            .Tributos = Nothing 'array para informar los tributos

            If pCAEReqDet.Iva IsNot Nothing Then

                Dim oIVAS(pCAEReqDet.Iva.Length - 1) As wsfe.AlicIva
                Dim i As Integer = 0
                For Each oAux As wsfe_homo.AlicIva In pCAEReqDet.Iva
                    Dim oIVA As New wsfe.AlicIva
                    oIVA.BaseImp = oAux.BaseImp
                    oIVA.Importe = oAux.Importe
                    oIVA.Id = oAux.Id
                    oIVAS(i) = oIVA
                    i += 1
                Next

                .Iva = oIVAS

            End If

            If pCAEReqDet.Opcionales IsNot Nothing Then

                Dim oOPCIONALES(pCAEReqDet.Opcionales.Length) As wsfe.Opcional
                Dim i As Integer = 0
                For Each oAux As wsfe_homo.Opcional In pCAEReqDet.Opcionales
                    Dim oOPC As New wsfe.Opcional
                    oOPC.Id = oAux.Id
                    oOPC.Valor = oAux.Valor
                    oOPCIONALES(i) = oOPC
                    i += 1
                Next

                .Opcionales = oOPCIONALES

            End If

        End With

        oCAEReq.FeCabReq = oCAEReqCab
        oCAEReq.FeDetReq = New wsfe.FECAEDetRequest() {oCAEReqDet}
        oCAEResp = oWS.FECAESolicitar(oAut, oCAEReq)

        'Captura de observaciones y errores
        If oCAEResp.FeCabResp Is Nothing OrElse oCAEResp.FeDetResp(0).CAE = "" Then

            Dim oObs As libAfip.wsfe.Obs
            If oCAEResp.FeCabResp IsNot Nothing AndAlso oCAEResp.FeDetResp(0).Observaciones IsNot Nothing Then
                For Each oObs In oCAEResp.FeDetResp(0).Observaciones
                    sErrores += "Código: " & oObs.Code & vbCrLf
                    sErrores += "Descripción: " & oObs.Msg & vbCrLf
                    sErrores += "----------------------------------------" & vbCrLf
                Next
            End If

            Dim oErr As libAfip.wsfe.Err
            If oCAEResp.Errors IsNot Nothing Then
                For Each oErr In oCAEResp.Errors
                    sErrores += "Código: " & oErr.Code & vbCrLf
                    sErrores += "Descripción: " & oErr.Msg & vbCrLf
                    sErrores += "----------------------------------------" & vbCrLf
                Next
            End If

            Throw New Exception(sErrores)

        End If

        oRet(0) = oCAEResp.FeDetResp(0).CAE
        oRet(1) = oCAEResp.FeDetResp(0).CAEFchVto

        Return oRet

    End Function

    Private Function CAESolicitarHomologacion(pCAEReqCab As wsfe_homo.FECAECabRequest, pCAEReqDet As wsfe_homo.FECAEDetRequest) As String()

        Dim oWS As New wsfe_homo.Service
        Dim oAut As New wsfe_homo.FEAuthRequest
        Dim oCAEReq As New wsfe_homo.FECAERequest
        Dim oCAEResp As wsfe_homo.FECAEResponse
        Dim oRet(1) As String
        Dim sErrores As String = ""

        oAut.Cuit = oWSAA.Cuit
        oAut.Sign = oWSAA.Sign
        oAut.Token = oWSAA.Token

        oCAEReq.FeCabReq = pCAEReqCab
        oCAEReq.FeDetReq = New wsfe_homo.FECAEDetRequest() {pCAEReqDet}
        oCAEResp = oWS.FECAESolicitar(oAut, oCAEReq)

        'Captura de observaciones y errores
        If oCAEResp.FeCabResp Is Nothing OrElse oCAEResp.FeDetResp(0).CAE = "" Then

            Dim oObs As libAfip.wsfe_homo.Obs
            If oCAEResp.FeDetResp IsNot Nothing AndAlso oCAEResp.FeDetResp(0).Observaciones IsNot Nothing Then
                For Each oObs In oCAEResp.FeDetResp(0).Observaciones
                    sErrores += "Código: " & oObs.Code & vbCrLf
                    sErrores += "Descripción: " & oObs.Msg & vbCrLf
                    sErrores += "----------------------------------------" & vbCrLf
                Next
            End If

            Dim oErr As libAfip.wsfe_homo.Err
            If oCAEResp.Errors IsNot Nothing Then
                For Each oErr In oCAEResp.Errors
                    sErrores += "Código: " & oErr.Code & vbCrLf
                    sErrores += "Descripción: " & oErr.Msg & vbCrLf
                    sErrores += "----------------------------------------" & vbCrLf
                Next
            End If

            Throw New Exception(sErrores)

        End If

        oRet(0) = oCAEResp.FeDetResp(0).CAE
        oRet(1) = oCAEResp.FeDetResp(0).CAEFchVto

        Return oRet

    End Function

    Public Function UltimoComprobante(ByVal pPTO As Long, ByVal pLETRA As String, ByVal pTIPO As String, pFCE As Boolean) As Integer
        If oHomologacion Then
            Return UltimoComprobanteHomologacion(pPTO, pLETRA, pTIPO, pFCE)
        Else
            Return UltimoComprobanteProduccion(pPTO, pLETRA, pTIPO, pFCE)
        End If
    End Function

    Private Function UltimoComprobanteHomologacion(ByVal pPTO As Long, ByVal pLETRA As String, ByVal pTIPO As String, pFCE As Boolean) As Integer

        Dim oWS As New wsfe_homo.Service
        Dim oAut As New wsfe_homo.FEAuthRequest
        Dim oResp As wsfe_homo.FERecuperaLastCbteResponse
        Dim nCbteTipo As Long = 1
        Dim nFCE As Long = IIf(pFCE, 200, 0)

        If pTIPO = "FA" Then
            Select Case pLETRA
                Case "A"
                    nCbteTipo = 1 + nFCE
                Case "B"
                    nCbteTipo = 6 + nFCE
                Case "C"
                    nCbteTipo = 11 + nFCE
                Case Else

            End Select

        ElseIf pTIPO = "NC" Then
            Select Case pLETRA
                Case "A"
                    nCbteTipo = 3
                Case "B"
                    nCbteTipo = 8
                Case "C"
                    nCbteTipo = 13
                Case Else

            End Select
        End If


        oAut.Cuit = oWSAA.Cuit
        oAut.Sign = oWSAA.Sign
        oAut.Token = oWSAA.Token
        oResp = oWS.FECompUltimoAutorizado(oAut, pPTO, nCbteTipo)

        If oResp.Errors Is Nothing OrElse oResp.Errors.Length = 0 Then
            Return oResp.CbteNro
        End If

        Return 0

    End Function

    Private Function UltimoComprobanteProduccion(ByVal pPTO As Long, ByVal pLETRA As String, ByVal pTIPO As String, pFCE As Boolean) As Integer

        Dim oWS As New wsfe.Service
        Dim oAut As New wsfe.FEAuthRequest
        Dim oResp As wsfe.FERecuperaLastCbteResponse
        Dim nCbteTipo As Long = 1
        Dim nFCE As Long = IIf(pFCE, 200, 0)

        If pTIPO = "FA" Then
            Select Case pLETRA
                Case "A"
                    nCbteTipo = 1 + nFCE
                Case "B"
                    nCbteTipo = 6 + nFCE
                Case "C"
                    nCbteTipo = 11 + nFCE
                Case Else

            End Select

        ElseIf pTIPO = "NC" Then
            Select Case pLETRA
                Case "A"
                    nCbteTipo = 3
                Case "B"
                    nCbteTipo = 8
                Case "C"
                    nCbteTipo = 13
                Case Else

            End Select
        End If

        oAut.Cuit = oWSAA.Cuit
        oAut.Sign = oWSAA.Sign
        oAut.Token = oWSAA.Token
        oResp = oWS.FECompUltimoAutorizado(oAut, pPTO, nCbteTipo)

        If oResp.Errors Is Nothing OrElse oResp.Errors.Length = 0 Then
            Return oResp.CbteNro
        End If

        Return 0

    End Function

    Public Class ConsultaComprobante

        Public MONEDA As Int32
        Public COTIZACION As Double
        Public FECHA As String

        Private oHomologacion As Boolean
        Private oWSAA As libAfip.AfipWSAA
        Public Sub New(pWSAA As libAfip.AfipWSAA, pHomologacion As Boolean)
            oWSAA = pWSAA
            oHomologacion = pHomologacion
        End Sub

        Public Sub Consultar(ByVal pNRO As Long, ByVal pTIPO As Long, ByVal pPTO As Long)
            If oHomologacion Then
                ConsultarHomologacion(pNRO, pTIPO, pPTO)
            Else
                ConsultarProduccion(pNRO, pTIPO, pPTO)
            End If
        End Sub

        Private Sub ConsultarHomologacion(ByVal pNRO As Long, ByVal pTIPO As Long, ByVal pPTO As Long)

            Dim oWS As New wsfe_homo.Service
            Dim oAut As New wsfe_homo.FEAuthRequest

            Dim oReq As New wsfe_homo.FECompConsultaReq
            Dim oResp As wsfe_homo.FECompConsultaResponse
            Dim oAux As wsfe_homo.FECompConsResponse

            oAut.Cuit = oWSAA.Cuit
            oAut.Sign = oWSAA.Sign
            oAut.Token = oWSAA.Token

            oReq.CbteNro = pNRO
            oReq.CbteTipo = pTIPO
            oReq.PtoVta = pPTO

            oResp = oWS.FECompConsultar(oAut, oReq)

            If oResp.Errors Is Nothing OrElse oResp.Errors.Length = 0 Then
                oAux = oResp.ResultGet
                Me.MONEDA = oAux.MonId
                Me.COTIZACION = oAux.MonCotiz
                Me.FECHA = oAux.FchProceso
            End If

        End Sub

        Private Sub ConsultarProduccion(ByVal pNRO As Long, ByVal pTIPO As Long, ByVal pPTO As Long)

            Dim oWS As New wsfe.Service
            Dim oAut As New wsfe.FEAuthRequest

            Dim oReq As New wsfe.FECompConsultaReq
            Dim oResp As wsfe.FECompConsultaResponse
            Dim oAux As wsfe.FECompConsResponse

            oAut.Cuit = oWSAA.Cuit
            oAut.Sign = oWSAA.Sign
            oAut.Token = oWSAA.Token

            oReq.CbteNro = pNRO
            oReq.CbteTipo = pTIPO
            oReq.PtoVta = pPTO

            oResp = oWS.FECompConsultar(oAut, oReq)

            If oResp.Errors Is Nothing OrElse oResp.Errors.Length = 0 Then
                oAux = oResp.ResultGet
                Me.MONEDA = oAux.MonId
                Me.COTIZACION = oAux.MonCotiz
                Me.FECHA = oAux.FchProceso
            End If

        End Sub

    End Class

End Class
