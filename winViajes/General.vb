Imports DBUtilidades.Utilidades.Conversiones
Imports org.pdfbox.pdmodel
Imports org.pdfbox.util
Imports ICSharpCode.SharpZipLib

Module General

    Public ReadOnly Property Sesion() As libViajes.SEGURIDAD_SESION
        Get
            Return libViajes.SEGURIDAD_SESION.Actual
        End Get
    End Property

    Public frmMDI As Form

    Public oColorFilaRojo As Color = Color.FromArgb(255, 128, 128)
    Public oColorFilaVerde As Color = Color.FromArgb(160, 228, 143)
    Public oColorFilaAzul As Color = Color.FromArgb(137, 160, 252)

    Public Function Permiso(ByVal pOPCION As String, Optional ByVal pPERMISO As String = "EJECUTAR") As Boolean
        Return libViajes.SEGURIDAD_SESION.Actual.Permiso(pOPCION, pPERMISO)
    End Function

    Public Function ArmarMenu(ByVal oMenus As ToolStripItemCollection) As Boolean

        Dim oItem As ToolStripItem
        Dim bSeparador As Boolean = True
        Dim bVisible As Boolean
        Dim bPrimero As Boolean = True
        Dim oUltimo As ToolStripItem

        'La variable de retorno de la funcion se utiliza para
        'determinar a lo largo de las llamadas recursivas y al analizar
        'los submenues del item actual si dicho item debe permanecer visible
        'o no dependiendo de si tiene o no submenues visibles
        'Si se trata de un item final (sin submenu) el retorno siempre
        'sera TRUE por lo tanto no se afectará la visibilidad otorgada
        'por permisos.
        Dim bRetorno As Boolean = False

        'Si la cantidad de items es cero retorna true
        'ya que no se trata de un item con submenu
        If oMenus.Count = 0 Then
            Return True
        End If

        For Each oItem In oMenus

            'Por defecto cada item esta visible
            bVisible = True

            'Si es un separador
            If TypeOf oItem Is ToolStripSeparator Then

                If bSeparador = True Or bPrimero = True Then
                    bVisible = False
                End If

                If oMenus.IndexOf(oItem) = oMenus.Count - 1 Then
                    bVisible = False
                End If

                'oItem.Visible = bVisible
                bSeparador = True

            Else 'No es un separador, es un item de menu

                'Si tiene TAG de permiso, entonces valida el permiso
                If CStr("" & oItem.Tag).Trim <> "" Then
                    bVisible = Permiso(oItem.Tag)
                End If

                'Si ha quedado visible
                If bVisible Then
                    'Analiza los submenues (si posee) y establece la visibilidad nuevamente
                    If TypeOf oItem Is ToolStripMenuItem Then
                        bVisible = ArmarMenu(CType(oItem, ToolStripMenuItem).DropDownItems)
                    End If
                End If

                'Si finalmente ha quedado visible
                'oItem.Visible = bVisible
                If bVisible Then
                    bSeparador = False
                    bPrimero = False
                End If

            End If

            'Finalmente, si ha quedado visible, retorno true
            'y toma el item como ultimo item analizado
            oItem.Visible = bVisible
            If bVisible Then
                bRetorno = True
                oUltimo = oItem
            End If

        Next

        'si el ultimo item analizado es un separador, 
        'lo pone invisible
        If TypeOf oUltimo Is ToolStripSeparator Then
            oUltimo.Visible = False
        End If

        Return bRetorno

    End Function

    Public Sub PermisosAMEV(ByVal pOPCION As String, ByVal pAgregar As Button, ByVal pModificar As Button, ByVal pEliminar As Button, ByVal pVer As Button)

        If pAgregar IsNot Nothing Then
            pAgregar.Enabled = Sesion.Permiso(pOPCION, "AGREGAR")
        End If

        If pModificar IsNot Nothing Then
            pModificar.Enabled = Sesion.Permiso(pOPCION, "MODIFICAR")
        End If

        If pEliminar IsNot Nothing Then
            pEliminar.Enabled = Sesion.Permiso(pOPCION, "ELIMINAR")
        End If

        If pVer IsNot Nothing Then
            pVer.Enabled = Sesion.Permiso(pOPCION, "VER")
        Else
            If pModificar IsNot Nothing Then
                If pModificar.Enabled = False Then
                    If Sesion.Permiso(pOPCION, "VER") Then
                        pModificar.Enabled = True
                        pModificar.Image = My.Resources.Ver32
                        pModificar.Text = "Ver"
                    End If
                End If
            End If
        End If

    End Sub

    Public Function Conectar() As Boolean

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim frmAux As New frmCadenaConexion
        Dim oConf As New DBUtilidades.Configuracion.XML
        Dim bRet As Boolean

        oConf.Clave1 = "PixelBytes"
        oConf.Clave2 = "Viajes"

        Try
            If System.IO.File.Exists(System.IO.Path.Combine(My.Application.Deployment.DataDirectory, "CONFIGURACION.XML")) Then
                oConf.Archivo = System.IO.Path.Combine(My.Application.Deployment.DataDirectory, "CONFIGURACION.XML")
            Else
                oConf.Archivo = System.IO.Path.Combine(Application.StartupPath, "CONFIGURACION.XML")
            End If

        Catch ex As Exception
            oConf.Archivo = System.IO.Path.Combine(Application.StartupPath, "CONFIGURACION.XML")

        End Try

        oConf.Abrir()

        While True
            Try
                oDatos.CADENA_CONEXION = oConf.GetValue("ACCESO A DATOS", "CADENA DE CONEXION", True)
                oDatos.CADENA_CONEXION = oDatos.CADENA_CONEXION & ""
                '"database=viajes_db;server=localhost;port=3306;user id=remoto_ver; pwd=PATA123; default command timeout=300;"

                'MsgBox(oDatos.CADENA_CONEXION)

                oDatos.AbrirConexion()
                bRet = True
                Exit While

            Catch ex As Exception
                MessageBox.Show("No se ha podido establecer la conexion con el servidor " & vbCrLf & vbCrLf & ex.Message, "Conexion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                If frmAux.ShowDialog() = DialogResult.Cancel Then
                    bRet = False
                    Exit While
                End If

                oConf.SetValue("ACCESO A DATOS", "CADENA DE CONEXION", "database=" & frmAux.txtBase.Text.Trim & ";server=" & frmAux.txtServidor.Text.Trim & ";port=" & frmAux.txtPuerto.Text.Trim & ";user id=" & frmAux.txtUsuario.Text.Trim & "; pwd=" & frmAux.txtClave.Text.Trim, True)
                oConf.Grabar()

            End Try
        End While

        oConf.Cerrar(False)
        Return bRet

    End Function

    Public ReadOnly Property FechaActual() As Date
        Get
            Return DatosMySQL.UsarThread.ObtenerFechaServidor
        End Get
    End Property

    Public Sub MostrarMensajeError(ByVal pExcepcion As Exception, ByVal pTitulo As String, ByVal pButtons As MessageBoxButtons, ByVal pIcono As MessageBoxIcon)

        If pExcepcion.Message.ToLower.Contains("lock wait") Then
            'MessageBox.Show("En estos momentos el servicio esta ocupado por un proceso intensivo de otro usuario." & vbCrLf & vbCrLf & "Espere unos minutos y vuelvalo a intentar", pTitulo, pButtons, MessageBoxIcon.Information)
            MessageBox.Show(pExcepcion.Message, pTitulo, pButtons, pIcono)
        Else
            MessageBox.Show(pExcepcion.Message, pTitulo, pButtons, pIcono)

        End If

    End Sub

    Public Function GrabarLog(ByVal pLog As String) As Date

        Dim sFileLog As String = Application.StartupPath & "\log_" & Date.Now.ToString("yyyyMMdd") & ".txt"
        Dim oWrt As IO.TextWriter
        Dim oStr As IO.Stream
        Dim dRet As Date = Date.Now

        oStr = IO.File.Open(sFileLog, IO.FileMode.Append, IO.FileAccess.Write)
        oWrt = New IO.StreamWriter(oStr)

        oWrt.WriteLine()
        oWrt.WriteLine()
        oWrt.WriteLine()
        oWrt.WriteLine("--------------------------------------------------------------------------------")
        oWrt.WriteLine("--------------------------------------------------------------------------------")
        oWrt.WriteLine("--------------------------------------------------------------------------------")
        oWrt.WriteLine(dRet.ToString("HH:mm:ss") & "   ###   " & pLog)
        oWrt.Close()

        Return dRet

    End Function

    Public Function Interleaved(ByVal pCadena As String) As String

        Dim nPos As Integer
        Dim sRet As String = ""
        Dim sPar As String

        If (pCadena.Length Mod 2) = 1 Then
            pCadena = "0" & pCadena
        End If

        For nPos = 1 To pCadena.Length Step 2

            sPar = Mid(pCadena, nPos, 2)

            If CInt(sPar) >= 0 And CInt(sPar) <= 49 Then
                sRet += Chr(48 + CInt(sPar))
            Else
                sRet += Chr(192 + CInt(sPar) - 50)
            End If

        Next

        sRet = Chr(40) & sRet & Chr(41)

        Return sRet

    End Function

    Public Function Code128A(ByVal input As String) As String

        Dim code128Chars As String = ""
        For i As Integer = 0 To 106
            code128Chars &= Chr(i)
            'If i <= 94 Then
            '    code128Chars &= Chr(i + 32)
            'Else
            '    code128Chars &= Chr(i + 100)
            'End If

        Next

        Dim values As New List(Of Integer)
        Dim checksum As Integer = 103 ' Start Code A
        Dim position As Integer = 1
        Dim result As String = ""

        'values.Add(MapCode128Char(103)) ' Start Code A

        For Each ch As Char In input
            Dim val As Integer = Asc(ch)
            values.Add(val)
            checksum += val * position
            position += 1
        Next

        Dim checksumVal As Integer = checksum Mod 103

        result &= Chr(MapCode128Char(103))

        For Each val As Integer In values
            result &= code128Chars(val)
        Next



        result &= Chr(MapCode128Char(checksumVal))
        result &= Chr(MapCode128Char(106))

        'values.Add(MapCode128Char(checksumVal))
        'values.Add(MapCode128Char(106)) ' Stop Code



        

        Return result

    End Function

    Function StrTo128A(ByVal input As String) As String
        Dim startChar As Char = Chr(103 + 32) ' Start Code A
        Dim stopChar As Char = Chr(106 + 32)  ' Stop
        Dim result As String = input
        Dim checksum As Integer = Asc(startChar) - 32

        For i As Integer = 1 To result.Length
            Dim currentChar As Char = result(i - 1)
            Dim asciiVal As Integer = Asc(currentChar) - 32

            If asciiVal < 0 OrElse asciiVal > 64 Then
                result = result.Remove(i - 1, 1).Insert(i - 1, Chr(32))
                asciiVal = 0 ' Chr(32) - 32 = 0
            End If

            checksum += asciiVal * i
        Next

        Dim checkChar As Char = Chr((checksum Mod 103) + 32)

        Dim finalResult As String = startChar & result & checkChar & stopChar

        ' Reemplazar caracteres especiales
        finalResult = finalResult.Replace(Chr(32), Chr(232))
        finalResult = finalResult.Replace(Chr(127), Chr(192))

        Return finalResult
    End Function

    Public Function BarCode128(ByVal input As String) As String

        Dim checksum = 203
        Dim position = 1

        For Each ch As Char In input
            Dim val As Integer = Asc(ch)
            checksum += val * position
            position += 1
        Next

        Dim checksumVal As Integer = checksum Mod 103


        Return Chr(203) + input + Chr(checksumVal) + Chr(206)


    End Function

    Function Code128Bueno(ByVal pInput As String) As String
        Dim x As String = pInput
        Dim intWeight, intLength, intWtProd As Integer
        Dim j As Integer
        Dim arrayData As New List(Of Integer)
        Dim arraySubst() As String = {"Ã", "Ä", "Å", "Æ", "Ç", "È", "É", "Ê"}
        Dim nChar As Integer
        Dim chrString As String

        intLength = x.Length
        arrayData.Add(103) ' Start Code B
        intWtProd = 103

        For j = 0 To intLength - 1
            Dim code128Value As Integer = Asc(x(j)) - 32
            arrayData.Add(code128Value)
            intWeight = j + 1
            intWtProd += intWeight * code128Value
        Next

        nChar = intWtProd Mod 103
        arrayData.Add(nChar)
        arrayData.Add(106) ' Stop Code

        If nChar > 94 Then
            chrString = arraySubst(nChar - 95)
        Else
            chrString = Chr(nChar + 32)
        End If

        
        ' Retornar el código 128 como string con caracteres visuales
        Return "Ì" & x & chrString & "Î"

    End Function

    Private Function MapCode128Char(ByVal value As Integer) As Integer
        If value >= 0 AndAlso value <= 94 Then
            ' Mapeo directo: 0-94 -> ASCII 32-126
            Return (value + 32)
        ElseIf value >= 95 AndAlso value <= 106 Then
            ' Mapeo extendido: 95-106 -> ASCII 200-211
            Return (value + 100)
        Else
            Throw New ArgumentOutOfRangeException("El valor de Code128 debe estar entre 0 y 106.")
        End If
    End Function

    


    'Public Function Interleaved2(ByVal cadena As String)
    '    'V 2.0.0
    '    'Paramètres : * une chaine
    '    '             * un drapeau vrai si une clé doit être ajoutée
    '    'Parameters : * a string
    '    '             * a flag true if a key must be added
    '    'Retour : * une chaine qui, affichée avec la police CODE25I.TTF, donne le code barre
    '    '         * une chaine vide si la chaine fournie est incorrecte
    '    'Return : * a string which give the bar code when it is dispayed with CODE25I.TTF font
    '    '         * an empty string if the supplied string is not good
    '    'Dim i%, checksum, dummy
    '    Dim i As Integer
    '    Dim checksum As Integer
    '    Dim dummy As Integer
    '    Dim code25i As String

    '    code25i = ""

    '    If Len(cadena) > 0 Then
    '        'Vérifier si caractères valides
    '        'Check for valid characters
    '        For i% = 1 To Len(cadena)
    '            If Asc(Mid(cadena, i, 1)) < 48 Or Asc(Mid(cadena, i, 1)) > 57 Then
    '                Exit Function
    '            End If

    '        Next
    '        'Ajouter si nécessaire la clé
    '        'Add if necessary the checksum

    '        'Vérifier si la longueur est paire
    '        'Check if the length is odd
    '        If Len(cadena) \ 2 <> Len(cadena) / 2 Then Exit Function
    '        'Calculer la chaine de code
    '        'Calculation of the code string
    '        For i = 1 To Len(cadena) Step 2
    '            dummy = Val(Mid(cadena, i, 2))
    '            dummy = IIf(dummy < 94, dummy + 33, dummy + 101)
    '            code25i = code25i & Chr(dummy)
    '        Next
    '        'Ajoute START et STOP / Add START and STOP
    '        code25i = Chr(201) & code25i & Chr(202)

    '        Return code25i

    '    End If

    'End Function


    Public Function ObtenerCodigoBarras(ByVal pCadena As String) As Byte

        Dim oImg As New Bitmap(800, 10)
        Dim oGra As Graphics = Graphics.FromImage(oImg)
        Dim oImg2 As New Bitmap(600, 75)
        Dim oGra2 As Graphics = Graphics.FromImage(oImg2)
        Dim oFnt As New Font("PF Interleaved 2 of 5 Wide", 48)
        Dim nP1 As Integer
        Dim nP2 As Integer
        Dim nColor As Color = Color.Transparent
        Dim nAncho As Integer = 0
        Dim nActual As Color
        Dim sFile As String = IO.Path.GetTempFileName

        pCadena = Interleaved(pCadena)

        oImg2.SetResolution(72, 72)

        oGra.FillRectangle(Brushes.White, 0, 0, oImg.Width, oImg.Height)
        oGra2.FillRectangle(Brushes.White, 0, 0, oImg2.Width, oImg2.Height)

        oGra.DrawString(pCadena, oFnt, Brushes.Black, 0, 0)



        For nP1 = 0 To 799

            nActual = oImg.GetPixel(nP1, 0)

            If nColor = Color.Transparent Then

                If nActual.R = Color.Black.R Then
                    nColor = nActual
                    nAncho = 1
                End If

            Else

                If nColor.R <> nActual.R Then

                    If nAncho > 3 Then
                        nAncho = 2
                    Else
                        nAncho = 1
                    End If

                    If nColor.R = Color.White.R Then
                        If nAncho = 2 Then nAncho = 3
                        oGra2.FillRectangle(Brushes.White, nP2, 0, nAncho, oImg2.Height)
                    Else
                        nAncho *= 2
                        oGra2.FillRectangle(Brushes.Black, nP2, 0, nAncho, oImg2.Height)
                    End If

                    nP2 += nAncho
                    nAncho = 1
                    nColor = nActual

                Else

                    nAncho += 1

                End If

            End If

        Next


        If nAncho > 3 Then
            nAncho = 2
        Else
            nAncho = 1
        End If

        If nColor.R = Color.White.R Then
            oGra2.FillRectangle(Brushes.White, nP2, 0, nAncho, oImg2.Height)
        Else
            oGra2.FillRectangle(Brushes.Black, nP2, 0, nAncho, oImg2.Height)
        End If

        nP2 += nAncho
        nAncho = 1
        nColor = nActual


        oImg2.Save(sFile.Replace(".tmp", ".jpg"))
        oImg2.Save("c:\ppp.jpg")

    End Function

    'Public Function ObtenerCodigoBarras2(ByVal pCadena As String) As Byte

    '    Dim oImg As New Bitmap(800, 10)
    '    Dim oGra As Graphics = Graphics.FromImage(oImg)
    '    Dim oImg2 As New Bitmap(600, 75)
    '    Dim oGra2 As Graphics = Graphics.FromImage(oImg2)
    '    Dim oFnt As New Font("Code 2 of 5 interleaved", 48)
    '    Dim nP1 As Integer
    '    Dim nP2 As Integer
    '    Dim nColor As Color = Color.Transparent
    '    Dim nAncho As Integer = 0
    '    Dim nActual As Color
    '    Dim sFile As String = IO.Path.GetTempFileName

    '    pCadena = Interleaved(pCadena)

    '    oImg2.SetResolution(72, 72)

    '    oGra.FillRectangle(Brushes.White, 0, 0, oImg.Width, oImg.Height)
    '    oGra2.FillRectangle(Brushes.White, 0, 0, oImg2.Width, oImg2.Height)

    '    oGra.DrawString(pCadena, oFnt, Brushes.Black, 0, 0)



    '    For nP1 = 0 To 799

    '        nActual = oImg.GetPixel(nP1, 0)

    '        If nColor = Color.Transparent Then

    '            If nActual.R = Color.Black.R Then
    '                nColor = nActual
    '                nAncho = 1
    '            End If

    '        Else

    '            If nColor.R <> nActual.R Then

    '                If nAncho > 3 Then
    '                    nAncho = 2
    '                Else
    '                    nAncho = 1
    '                End If

    '                If nColor.R = Color.White.R Then
    '                    If nAncho = 2 Then nAncho = 3
    '                    oGra2.FillRectangle(Brushes.White, nP2, 0, nAncho, oImg2.Height)
    '                Else
    '                    nAncho *= 2
    '                    oGra2.FillRectangle(Brushes.Black, nP2, 0, nAncho, oImg2.Height)
    '                End If

    '                nP2 += nAncho
    '                nAncho = 1
    '                nColor = nActual

    '            Else

    '                nAncho += 1

    '            End If

    '        End If

    '    Next


    '    If nAncho > 3 Then
    '        nAncho = 2
    '    Else
    '        nAncho = 1
    '    End If

    '    If nColor.R = Color.White.R Then
    '        oGra2.FillRectangle(Brushes.White, nP2, 0, nAncho, oImg2.Height)
    '    Else
    '        oGra2.FillRectangle(Brushes.Black, nP2, 0, nAncho, oImg2.Height)
    '    End If

    '    nP2 += nAncho
    '    nAncho = 1
    '    nColor = nActual


    '    oImg2.Save(sFile.Replace(".tmp", ".jpg"))
    '    oImg2.Save("c:\ppp.jpg")

    'End Function

End Module


