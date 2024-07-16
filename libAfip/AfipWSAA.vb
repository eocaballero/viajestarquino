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


Public Class AfipWSAA

    'Private Shared DEFAULT_SERVICIO As String = "wsfe"
    'Private Shared DEFAULT_PROXY As String = Nothing
    'Private Shared DEFAULT_PROXY_USER As String = Nothing
    'Private Shared DEFAULT_PROXY_PASSWORD As String = ""
    'Private Shared DEFAULT_VERBOSE As Boolean = True

    Private oHomologacion As Boolean = False
    Private Shared URL_prod As String = "https://wsaa.afip.gov.ar/ws/services/LoginCms?WSDL"
    Private Shared URL_homo As String = "https://wsaahomo.afip.gov.ar/ws/services/LoginCms?WSDL"
    Private Shared Function URL(pHomologacion As Boolean) As String
        If pHomologacion Then Return URL_homo
        Return URL_prod
    End Function

    Private Shared XmlStrLoginTicketRequestTemplate As String = "<loginTicketRequest><header><uniqueId></uniqueId><generationTime></generationTime><expirationTime></expirationTime></header><service></service></loginTicketRequest>"
    Private sRespuesta As String
    Private oTicket As XmlDocument

    Public ReadOnly Property Respuesta() As String
        Get
            Return sRespuesta
        End Get
    End Property

    Public ReadOnly Property Cuit() As String
        Get
            Dim sRet As String = oTicket.SelectSingleNode("//destination").InnerText
            sRet = sRet.Substring(sRet.IndexOf("CUIT") + 5).Trim
            sRet = sRet.Split(" ")(0)
            sRet = sRet.Split(",")(0)
            Return (sRet)
        End Get
    End Property

    Public ReadOnly Property Token() As String
        Get
            Return oTicket.SelectSingleNode("//token").InnerText
        End Get
    End Property

    Public ReadOnly Property Sign() As String
        Get
            Return oTicket.SelectSingleNode("//sign").InnerText
        End Get
    End Property

    Public ReadOnly Property UniqueId() As UInt32
        Get
            Return UInt32.Parse(oTicket.SelectSingleNode("//uniqueId").InnerText)
        End Get
    End Property

    Public ReadOnly Property GenerationTime() As DateTime
        Get
            Return DateTime.Parse(oTicket.SelectSingleNode("//generationTime").InnerText)
        End Get
    End Property

    Public ReadOnly Property ExpirationTime() As DateTime
        Get
            Try
                Return DateTime.Parse(oTicket.SelectSingleNode("//expirationTime").InnerText)
            Catch ex As Exception
                Return New DateTime(0)
            End Try
        End Get
    End Property

    Private Sub CargarTicket(ByVal pTicket As String)

        pTicket = "" & pTicket
        pTicket = pTicket.Trim

        If pTicket <> "" Then
            Try

                Dim oAux As New XmlDocument()
                oAux.LoadXml(pTicket)

                Dim oVal As Object
                oVal = UInt32.Parse(oAux.SelectSingleNode("//uniqueId").InnerText)
                oVal = DateTime.Parse(oAux.SelectSingleNode("//generationTime").InnerText)
                oVal = DateTime.Parse(oAux.SelectSingleNode("//expirationTime").InnerText)
                oVal = oAux.SelectSingleNode("//sign").InnerText
                oVal = oAux.SelectSingleNode("//token").InnerText

                oTicket = oAux
                sRespuesta = pTicket

            Finally

            End Try

        End If

    End Sub

    Public Shared Function ObtenerTicket(ByVal pTicket As String, pHomologacion As Boolean, pCertificado() As Byte, pClave As String) As AfipWSAA

        Dim oRet As New AfipWSAA
        Dim oAux As New LoginTicket
        Dim oSecure As SecureString

        If ("" & pClave).Trim = "" Then
            oSecure = New SecureString()
        Else
            Dim oCred As NetworkCredential = New NetworkCredential("", pClave)
            oSecure = oCred.SecurePassword()
        End If

        oRet.oHomologacion = pHomologacion
        oRet.CargarTicket(pTicket)
        If oRet.ExpirationTime.ToString("yyyyMMddHH") < Date.Now.AddHours(2).ToString("yyyyMMddHH") Then
            oRet.sRespuesta = oAux.ObtenerLoginTicketResponse("wsfe", URL(pHomologacion), pCertificado, oSecure, Nothing, Nothing, Nothing, False, pHomologacion)
            oRet.oTicket = oAux.XmlLoginTicketResponse
        End If

        Return oRet

    End Function

    Private Class LoginTicket

        Public UniqueId As UInt32 ' Entero de 32 bits sin signo que identifica el requerimiento
        Public GenerationTime As DateTime ' Momento en que fue generado el requerimiento
        Public ExpirationTime As DateTime ' Momento en el que expira la solicitud
        Public Service As String ' Identificacion del WSN para el cual se solicita el TA
        Public Sign As String ' Firma de seguridad recibida en la respuesta
        Public Token As String ' Token de seguridad recibido en la respuesta
        Public XmlLoginTicketRequest As XmlDocument = Nothing
        Public XmlLoginTicketResponse As XmlDocument = Nothing
        'Public RutaDelCertificadoFirmante As String
        Public CertificadoFirmante() As Byte
        Public XmlStrLoginTicketRequestTemplate As String = "<loginTicketRequest><header><uniqueId></uniqueId><generationTime></generationTime><expirationTime></expirationTime></header><service></service></loginTicketRequest>"
        Private _verboseMode As Boolean = True
        Private Shared _globalUniqueID As UInt32 = 0 ' OJO! NO ES THREAD-SAFE
        Private Shared _globalUniqueIDLock As New Object

        ''' <summary>
        ''' Construye un Login Ticket obtenido del WSAA
        ''' </summary>
        ''' <param name="argServicio">Servicio al que se desea acceder</param>
        ''' <param name="argUrlWsaa">URL del WSAA</param>        
        ''' <param name="argPassword">Password del certificado X509 (con clave privada) usado para firmar</param>
        ''' <param name="argProxy">IP:port del proxy</param>
        ''' <param name="argProxyUser">Usuario del proxy</param>''' 
        ''' <param name="argProxyPassword">Password del proxy</param>
        ''' <param name="argVerbose">Nivel detallado de descripcion? true/false</param>
        ''' <remarks></remarks>
        Public Function ObtenerLoginTicketResponse( _
        ByVal argServicio As String, _
        ByVal argUrlWsaa As String, _
        ByVal pCertificado() As Byte, _
        ByVal argPassword As SecureString, _
        ByVal argProxy As String, _
        ByVal argProxyUser As String, _
        ByVal argProxyPassword As String, _
        ByVal argVerbose As Boolean, _
        ByVal pHomologacion As Boolean _
        ) As String

            Const ID_FNC As String = "[ObtenerLoginTicketResponse]"

            Me.CertificadoFirmante = pCertificado
            Me._verboseMode = argVerbose
            CertificadosX509Lib.VerboseMode = argVerbose

            Dim cmsFirmadoBase64 As String
            Dim loginTicketResponse As String
            Dim xmlNodoUniqueId As XmlNode
            Dim xmlNodoGenerationTime As XmlNode
            Dim xmlNodoExpirationTime As XmlNode
            Dim xmlNodoService As XmlNode

            ' PASO 1: Genero el Login Ticket Request
            Try
                SyncLock _globalUniqueIDLock
                    _globalUniqueID += 1
                End SyncLock

                XmlLoginTicketRequest = New XmlDocument()
                XmlLoginTicketRequest.LoadXml(XmlStrLoginTicketRequestTemplate)

                xmlNodoUniqueId = XmlLoginTicketRequest.SelectSingleNode("//uniqueId")
                xmlNodoGenerationTime = XmlLoginTicketRequest.SelectSingleNode("//generationTime")
                xmlNodoExpirationTime = XmlLoginTicketRequest.SelectSingleNode("//expirationTime")
                xmlNodoService = XmlLoginTicketRequest.SelectSingleNode("//service")
                xmlNodoGenerationTime.InnerText = DateTime.Now.AddMinutes(-10).ToString("s")
                xmlNodoExpirationTime.InnerText = DateTime.Now.AddMinutes(+10).ToString("s")
                xmlNodoUniqueId.InnerText = CStr(_globalUniqueID)
                xmlNodoService.InnerText = argServicio
                Me.Service = argServicio

                If Me._verboseMode Then
                    Console.WriteLine(XmlLoginTicketRequest.OuterXml)
                End If

            Catch excepcionAlGenerarLoginTicketRequest As Exception
                Throw New Exception(ID_FNC + "***Error GENERANDO el LoginTicketRequest : " + excepcionAlGenerarLoginTicketRequest.Message + excepcionAlGenerarLoginTicketRequest.StackTrace)
            End Try

            ' PASO 2: Firmo el Login Ticket Request
            Try

                Dim certFirmante As X509Certificate2 = CertificadosX509Lib.ObtieneCertificadoDesdeBytes(CertificadoFirmante, argPassword)

                If Me._verboseMode Then
                    Console.WriteLine(ID_FNC + "***Firmando: ")
                    Console.WriteLine(XmlLoginTicketRequest.OuterXml)
                End If

                ' Convierto el login ticket request a bytes, firmo el msg y convierto a Base64
                Dim EncodedMsg As Encoding = Encoding.UTF8
                Dim msgBytes As Byte() = EncodedMsg.GetBytes(XmlLoginTicketRequest.OuterXml)
                Dim encodedSignedCms As Byte() = CertificadosX509Lib.FirmaBytesMensaje(msgBytes, certFirmante)
                cmsFirmadoBase64 = Convert.ToBase64String(encodedSignedCms)

            Catch excepcionAlFirmar As Exception
                Throw New Exception(ID_FNC + "***Error FIRMANDO el LoginTicketRequest: " + excepcionAlFirmar.Message)

            End Try

            ' PASO 3: Invoco al WSAA para obtener el Login Ticket Response
            Try
                If Me._verboseMode Then
                    Console.WriteLine(ID_FNC + "***Llamando al WSAA en URL: {0}", argUrlWsaa)
                    Console.WriteLine(ID_FNC + "***Argumento en el request:")
                    Console.WriteLine(cmsFirmadoBase64)
                End If



                Dim servicioWsaa As New wsaa.LoginCMSService
                Dim servicioWsaaHomo As New wsaa_homo.LoginCMSService

                servicioWsaa.Url = argUrlWsaa
                servicioWsaaHomo.Url = argUrlWsaa

                ' Veo si hay que salir a traves de un proxy
                If argProxy IsNot Nothing Then
                    servicioWsaa.Proxy = New WebProxy(argProxy, True)
                    servicioWsaaHomo.Proxy = New WebProxy(argProxy, True)
                    If argProxyUser IsNot Nothing Then
                        Dim Credentials As New NetworkCredential(argProxyUser, argProxyPassword)
                        servicioWsaa.Proxy.Credentials = Credentials
                        servicioWsaaHomo.Proxy.Credentials = Credentials
                    End If
                End If

                If pHomologacion Then
                    loginTicketResponse = servicioWsaaHomo.loginCms(cmsFirmadoBase64)
                Else
                    loginTicketResponse = servicioWsaa.loginCms(cmsFirmadoBase64)
                End If

                If Me._verboseMode Then
                    Console.WriteLine(ID_FNC + "***LoguinTicketResponse: ")
                    Console.WriteLine(loginTicketResponse)
                End If

            Catch excepcionAlInvocarWsaa As Exception
                Throw New Exception(ID_FNC + "***Error INVOCANDO al servicio WSAA: " + excepcionAlInvocarWsaa.Message)

            End Try

            ' PASO 4: Analizo el Login Ticket Response recibido del WSAA
            Try
                XmlLoginTicketResponse = New XmlDocument()
                XmlLoginTicketResponse.LoadXml(loginTicketResponse)
                Me.UniqueId = UInt32.Parse(XmlLoginTicketResponse.SelectSingleNode("//uniqueId").InnerText)
                Me.GenerationTime = DateTime.Parse(XmlLoginTicketResponse.SelectSingleNode("//generationTime").InnerText)
                Me.ExpirationTime = DateTime.Parse(XmlLoginTicketResponse.SelectSingleNode("//expirationTime").InnerText)
                Me.Sign = XmlLoginTicketResponse.SelectSingleNode("//sign").InnerText
                Me.Token = XmlLoginTicketResponse.SelectSingleNode("//token").InnerText
            Catch excepcionAlAnalizarLoginTicketResponse As Exception
                Throw New Exception(ID_FNC + "***Error ANALIZANDO el LoginTicketResponse: " + excepcionAlAnalizarLoginTicketResponse.Message)
            End Try

            Return loginTicketResponse

        End Function

    End Class

End Class


