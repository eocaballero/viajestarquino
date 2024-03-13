Imports DBUtilidades.Utilidades.Conversiones

Public Class CUOTAS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("CUOTAS", "CUO")
    End Sub

#Region "CONSULTAS"

    Public Shared Function SelCUOTAUNICA(ByVal pALU As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT CUO.*, ALU_NOMBRE, ALU_CUOTAS, COL_NOMBRE, COALESCE(ALU_TIPO, CON_TIPO) AS CON_TIPO, "
        sSQL += "CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ')') AS CHAR) AS CON_NOMBRE, "
        sSQL += "CAST(CONCAT(CON_NUMERO, '-', COALESCE(RIGHT(CON_ANO_CONTRATO, 2), '##'), '-', LPAD(COALESCE(ALU_ORDEN, '##'), 2, '0'), '-', COALESCE(COL_CODIGO, '####'), '-', COALESCE(COL_CODIGO_LOCALIDAD, '####'), '-', RIGHT(CON_ANO, 2)) AS CHAR) AS ALU_CODIGO "
        sSQL += "FROM CUOTAS CUO "
        sSQL += "INNER JOIN ALUMNOS ON CUO_ALU_ID = ALU_ID AND ALU_ID = ?pALU AND CUO_COBRO_ESTADO = 'PENDIENTE' AND ALU_TIPO = 'INDETERMINADA' "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "        
        oPar.Add("pALU", pALU)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

    Public Shared Function SelGRILLA(ByVal pCUOTA As Object, ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object, ByVal pALUMNO As Object, ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pESTADO As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT CUO.*, CAST(CONCAT(COL_NOMBRE, ' (', COALESCE(COL_CODIGO_LOCALIDAD, ''), ')') AS CHAR) AS COL_NOMBRE, CON_NOMBRE, ALU_NOMBRE, ALU_CUOTAS, ALU_DNI, CON_ANO, COALESCE(IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO1), CUO_IMPORTE1, IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO2), CUO_IMPORTE2, CUO_IMPORTE3)), CUO_IMPORTE1) - COALESCE(CUO_COBRO_IMPORTE, 0) AS CUO_SALDO, "

        sSQL += "CAST(CONCAT(CON_NUMERO, '-', COALESCE(RIGHT(CON_ANO_CONTRATO, 2), '##'), '-', LPAD(COALESCE(ALU_ORDEN, '##'), 2, '0'), '-', COALESCE(COL_CODIGO, '####'), '-', COALESCE(COL_CODIGO_LOCALIDAD, '####'), '-', RIGHT(CON_ANO, 2)) AS CHAR) AS ALU_CODIGO, CON_EMPRESA, COALESCE(ALU_TIPO, CON_TIPO) AS ALU_TIPO, CUO_COBRO_ESTADO "

        sSQL += "FROM CUOTAS CUO "
        sSQL += "INNER JOIN ALUMNOS ON CUO_ALU_ID = ALU_ID "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE COALESCE(CUO_NUMERO, 0) = COALESCE(?pCUOTA, CUO_NUMERO, 0) "
        sSQL += "  AND COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ID = COALESCE(?pCONTRATO, CON_ID) "
        sSQL += "  AND ALU_NOMBRE LIKE CONCAT('%', COALESCE(?pALUMNO, ''), '%') "

        If XDate(pDESDE) IsNot Nothing Or XDate(pHASTA) IsNot Nothing Then
            sSQL += "  AND DATE(LAST_DAY(CUO_VENCIMIENTO1)) BETWEEN DATE(LAST_DAY(COALESCE(?pDESDE, '1900-01-01'))) AND DATE(LAST_DAY(COALESCE(?pHASTA, '2900-01-01'))) "
        End If

        sSQL += "  AND CUO_COBRO_ESTADO = COALESCE(?pESTADO, CUO_COBRO_ESTADO) "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'N' "

        sSQL += "ORDER BY CUO_VENCIMIENTO1 DESC "

        oPar.Add("pCUOTA", pCUOTA)
        oPar.Add("pCOLEGIO", pCOLEGIO)
        oPar.Add("pCONTRATO", pCONTRATO)
        oPar.Add("pALUMNO", pALUMNO)
        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)
        oPar.Add("pESTADO", pESTADO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelREVISAR(ByVal pCUOTA As Object, ByVal pCOLEGIO As Object, ByVal pCONTRATO As Object, ByVal pALUMNO As Object, ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pESTADO As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT CUO.*, CAST(CONCAT(COL_NOMBRE, ' (', COALESCE(COL_CODIGO_LOCALIDAD, ''), ')') AS CHAR) AS COL_NOMBRE, CON_NOMBRE, ALU_NOMBRE, ALU_CUOTAS, ALU_DNI, CON_ANO, COALESCE(IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO1), CUO_IMPORTE1, IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO2), CUO_IMPORTE2, CUO_IMPORTE3)), CUO_IMPORTE1) - COALESCE(CUO_COBRO_IMPORTE, 0) AS CUO_SALDO, "

        sSQL += "CAST(CONCAT(CON_NUMERO, '-', COALESCE(RIGHT(CON_ANO_CONTRATO, 2), '##'), '-', LPAD(COALESCE(ALU_ORDEN, '##'), 2, '0'), '-', COALESCE(COL_CODIGO, '####'), '-', COALESCE(COL_CODIGO_LOCALIDAD, '####'), '-', RIGHT(CON_ANO, 2)) AS CHAR) AS ALU_CODIGO, CON_EMPRESA, COALESCE(ALU_TIPO, CON_TIPO) AS ALU_TIPO, CUO_COBRO_ESTADO "

        sSQL += "FROM CUOTAS CUO "
        sSQL += "INNER JOIN ALUMNOS ON CUO_ALU_ID = ALU_ID "

        sSQL += "  AND CUO_COBRO_ESTADO = 'PENDIENTE' "
        sSQL += "  AND CUO_REVISAR IS NULL "
        sSQL += "  AND DATE(DATE_ADD(CUO_VENCIMIENTO1, INTERVAL 60 DAY)) < DATE(CURRENT_TIMESTAMP) "

        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "


        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "

        sSQL += "WHERE COALESCE(CUO_NUMERO, 0) = COALESCE(?pCUOTA, CUO_NUMERO, 0) "
        sSQL += "  AND COL_ID = COALESCE(?pCOLEGIO, COL_ID) "
        sSQL += "  AND CON_ID = COALESCE(?pCONTRATO, CON_ID) "
        sSQL += "  AND ALU_NOMBRE LIKE CONCAT('%', COALESCE(?pALUMNO, ''), '%') "

        If XDate(pDESDE) IsNot Nothing Or XDate(pHASTA) IsNot Nothing Then
            sSQL += "  AND DATE(LAST_DAY(CUO_VENCIMIENTO1)) BETWEEN DATE(LAST_DAY(COALESCE(?pDESDE, '1900-01-01'))) AND DATE(LAST_DAY(COALESCE(?pHASTA, '2900-01-01'))) "
        End If

        sSQL += "  AND CUO_COBRO_ESTADO = COALESCE(?pESTADO, CUO_COBRO_ESTADO) "
        sSQL += "  AND COALESCE(ALU_BAJA, 'N') = 'N' "

        sSQL += "ORDER BY CUO_VENCIMIENTO1 DESC "

        oPar.Add("pCUOTA", pCUOTA)
        oPar.Add("pCOLEGIO", pCOLEGIO)
        oPar.Add("pCONTRATO", pCONTRATO)
        oPar.Add("pALUMNO", pALUMNO)
        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)
        oPar.Add("pESTADO", pESTADO)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT CUO.*, ALU_NOMBRE, ALU_CUOTAS, COL_NOMBRE, COALESCE(ALU_TIPO, CON_TIPO) AS CON_TIPO, "
        sSQL += "CAST(CONCAT(CON_NOMBRE, ' (', CON_ANO, ')') AS CHAR) AS CON_NOMBRE, "
        sSQL += "CAST(CONCAT(CON_NUMERO, '-', COALESCE(RIGHT(CON_ANO_CONTRATO, 2), '##'), '-', LPAD(COALESCE(ALU_ORDEN, '##'), 2, '0'), '-', COALESCE(COL_CODIGO, '####'), '-', COALESCE(COL_CODIGO_LOCALIDAD, '####'), '-', RIGHT(CON_ANO, 2)) AS CHAR) AS ALU_CODIGO "
        sSQL += "FROM CUOTAS CUO "
        sSQL += "INNER JOIN ALUMNOS ON CUO_ALU_ID = ALU_ID "
        sSQL += "INNER JOIN CONTRATOS ON ALU_CON_ID = CON_ID "
        sSQL += "INNER JOIN COLEGIOS ON CON_COL_ID = COL_ID "
        sSQL += "WHERE CUO_ID = ?pID"
        oPar.Add("pID", pID)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

    Public Shared Function SelCBOCOBROS(ByVal pALU As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT CUO_ID, CAST(CUO_NUMERO AS CHAR) AS CUO_NUMERO, 'N' AS SELECCIONADA, "
        sSQL += "CUO_COBRO_IMPORTE, CUO_COBRO_FECHA, CUO_COBRO_MEDIO, CUO_COBRO_ESTADO, CUO_COBRO_OBSERVACIONES, "
        sSQL += "CUO_IMPORTE1, CUO_IMPORTE2, CUO_IMPORTE3, "
        sSQL += "CUO_VENCIMIENTO1, CUO_VENCIMIENTO2, CUO_VENCIMIENTO3, "
        sSQL += "IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO1), CUO_IMPORTE1, IF(DATE(CURRENT_DATE()) <= DATE(CUO_VENCIMIENTO2), CUO_IMPORTE2, CUO_IMPORTE3)) - COALESCE(CUO_COBRO_IMPORTE, 0) AS CUO_SALDO "
        sSQL += "FROM CUOTAS CUO "
        sSQL += "WHERE CUO_ALU_ID = ?pALU AND COALESCE(CUO_COBRO_ESTADO, '') NOT IN ('COBRADO', 'REFINANCIADO') "
        oPar.Add("pALU", pALU)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

#End Region

#Region "TRANSACCIONES"

    Public Shared Sub TraQuitarCobro(ByVal pID As Long)

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "UPDATE CUOTAS SET CUO_COBRO_FECHA = NULL, CUO_COBRO_IMPORTE = NULL, CUO_COBRO_OBSERVACIONES = NULL, CUO_COBRO_MEDIO = NULL, CUO_COBRO_ESTADO = 'PENDIENTE' "
        sSQL += "WHERE CUO_ID = ?pID"
        oPar.Add("pID", pID)

        AUXILIAR.EjecutarConsulta(sSQL, oPar)

    End Sub

    Public Shared Sub TraGenerar(ByVal pALUMNO As Long, ByVal pIMPORTE As Double, ByVal pCANTIDAD As Long, ByVal pMES As Date, ByVal pOBSERVACIONES As Object)

        Dim drAux As DataRow
        Dim oCUO As New CUOTAS
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean = False
        Dim nMes As Long
        Dim dVenc1 As Date
        Dim dVenc2 As Date
        Dim dVenc3 As Date
        Dim nImporte1 As Double
        Dim nImporte2 As Double
        Dim nImporte3 As Double

        pMES = pMES.AddDays(1 - pMES.Day)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            For nMes = 1 To pCANTIDAD

                dVenc1 = pMES.AddDays(9)
                dVenc2 = pMES.AddDays(19)
                dVenc3 = pMES.AddDays(27)

                nImporte1 = pIMPORTE
                nImporte2 = pIMPORTE * (100 + XDouble(CONFIGURACIONES.Valor("RECARGO2"), 0)) / 100
                nImporte3 = pIMPORTE * (100 + XDouble(CONFIGURACIONES.Valor("RECARGO3"), 0)) / 100

                drAux = SelID(0).Rows(0)
                drAux("CUO_ALU_ID") = pALUMNO
                drAux("CUO_NUMERO") = nMes
                drAux("CUO_VENCIMIENTO1") = dVenc1
                drAux("CUO_VENCIMIENTO2") = dVenc2
                drAux("CUO_VENCIMIENTO3") = dVenc3
                drAux("CUO_IMPORTE1") = nImporte1
                drAux("CUO_IMPORTE2") = nImporte2
                drAux("CUO_IMPORTE3") = nImporte3
                drAux("CUO_OBSERVACIONES") = pOBSERVACIONES
                drAux("CUO_COBRO_ESTADO") = "PENDIENTE"
                oCUO.abmINSERT(drAux)

                pMES = pMES.AddMonths(1)

            Next

            oPar.Add("pCANTIDAD", pCANTIDAD)
            oPar.Add("pIMPORTE", pIMPORTE)
            oPar.Add("pALUMNO", pALUMNO)
            oDatos.EjecutarConsulta("UPDATE ALUMNOS SET ALU_CUOTAS = ?pCANTIDAD, ALU_IMPORTE = ?pCANTIDAD * ?pIMPORTE WHERE ALU_ID = ?pALUMNO", oPar)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Public Shared Sub TraGenerar(ByVal pALUMNO As Long, ByVal pCUOTAS As DataTable, ByVal pSENA As Object)

        Dim drAux As DataRow
        Dim oCUO As New CUOTAS
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean = False

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            Dim nMes As Long = 0
            Dim dMes As Date
            Dim nNumero As Long
            Dim drCUO As DataRow
            For Each drCUO In pCUOTAS.Rows

                dMes = CDate(drCUO("CUO_DESDE"))
                dMes = dMes.AddDays(1 - dMes.Day)

                Dim nCuotaInicial As Double = drCUO("CUO_IMPORTE1")
                Dim nInteresTotal As Double = drCUO("CUO_TOTALPLAN") - drCUO("CUO_TOTAL")
                Dim nCuota As Integer = drCUO("CUO_CANTIDAD")


                Dim nPartes As Integer = 0
                While nCuota >= 1

                    nPartes += nCuota - 1
                    nCuota -= 1

                End While


                For nMes = 1 To drCUO("CUO_CANTIDAD")

                    nNumero += 1
                    drAux = SelID(0).Rows(0)
                    drAux("CUO_ALU_ID") = pALUMNO
                    drAux("CUO_NUMERO") = nNumero
                    drAux("CUO_VENCIMIENTO1") = dMes.AddDays(drCUO("CUO_VENC1") - 1)
                    drAux("CUO_VENCIMIENTO2") = dMes.AddDays(drCUO("CUO_VENC2") - 1)
                    drAux("CUO_VENCIMIENTO3") = dMes.AddDays(drCUO("CUO_VENC3") - 1)
                    drAux("CUO_COBRO_ESTADO") = "PENDIENTE"

                    If drCUO("CUO_ESCALONADAS") = "S" Then
                        drAux("CUO_IMPORTE1") = nCuotaInicial + (nInteresTotal / nPartes) * (nMes - 1)                        
                    Else
                        drAux("CUO_IMPORTE1") = nCuotaInicial + (nInteresTotal / drCUO("CUO_CANTIDAD"))
                    End If

                    drAux("CUO_IMPORTE2") = drAux("CUO_IMPORTE1") * drCUO("CUO_IMPORTE2") / drCUO("CUO_IMPORTE1")
                    drAux("CUO_IMPORTE3") = drAux("CUO_IMPORTE1") * drCUO("CUO_IMPORTE3") / drCUO("CUO_IMPORTE1")

                    oCUO.abmINSERT(drAux)
                    dMes = dMes.AddMonths(1)

                Next

            Next

            oPar.Add("pCANTIDAD", pCUOTAS.Compute("SUM(CUO_CANTIDAD)", ""))
            oPar.Add("pIMPORTE", pCUOTAS.Compute("SUM(CUO_TOTAL)", ""))
            oPar.Add("pALUMNO", pALUMNO)
            oPar.Add("pSENA", pSENA)
            oDatos.EjecutarConsulta("UPDATE ALUMNOS SET ALU_CUOTAS = ?pCANTIDAD, ALU_IMPORTE = ?pIMPORTE + COALESCE(?pSENA, 0), ALU_SENA = ?pSENA WHERE ALU_ID = ?pALUMNO", oPar)

        Catch ex As Exception
            Throw ex

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Public Shared Sub TraGenerarLIBRE(ByVal pALUMNO As Long, ByVal pTOTAL As Double, ByVal pCANTIDAD As Long, ByVal pMES As Date, ByVal pOBSERVACIONES As Object, ByVal pSENA As Object)

        Dim drAux As DataRow
        Dim oCUO As New CUOTAS
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean = False
        Dim nMes As Long
        Dim dVenc1 As Date
        Dim dVenc2 As Date
        Dim dVenc3 As Date

        pMES = pMES.AddDays(1 - pMES.Day)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            For nMes = 1 To pCANTIDAD

                dVenc1 = pMES.AddDays(9)
                dVenc2 = pMES.AddDays(19)
                dVenc3 = pMES.AddDays(27)

                drAux = SelID(0).Rows(0)
                drAux("CUO_ALU_ID") = pALUMNO
                drAux("CUO_NUMERO") = nMes
                drAux("CUO_VENCIMIENTO1") = dVenc1
                drAux("CUO_VENCIMIENTO2") = dVenc2
                drAux("CUO_VENCIMIENTO3") = dVenc3
                drAux("CUO_OBSERVACIONES") = pOBSERVACIONES
                drAux("CUO_COBRO_ESTADO") = "PENDIENTE"
                oCUO.abmINSERT(drAux)

                pMES = pMES.AddMonths(1)

            Next

            oPar.Add("pSENA", pSENA)
            oPar.Add("pCANTIDAD", pCANTIDAD)
            oPar.Add("pTOTAL", pTOTAL)
            oPar.Add("pALUMNO", pALUMNO)
            oDatos.EjecutarConsulta("UPDATE ALUMNOS SET ALU_SENA = ?pSENA, ALU_CUOTAS = ?pCANTIDAD, ALU_IMPORTE = ?pTOTAL WHERE ALU_ID = ?pALUMNO", oPar)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Public Shared Sub TraGenerarINDETERMINADA(ByVal pALUMNO As Long, ByVal pTOTAL As Double, ByVal pSENA As Object)

        Dim drAux As DataRow
        Dim oCUO As New CUOTAS
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean = False

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            drAux = SelID(0).Rows(0)
            drAux("CUO_ALU_ID") = pALUMNO
            drAux("CUO_NUMERO") = DBNull.Value
            drAux("CUO_IMPORTE1") = pTOTAL - pSENA
            drAux("CUO_VENCIMIENTO1") = DBNull.Value
            drAux("CUO_COBRO_ESTADO") = "PENDIENTE"
            oCUO.abmINSERT(drAux)

            oPar.Add("pSENA", pSENA)
            oPar.Add("pTOTAL", pTOTAL)
            oPar.Add("pALUMNO", pALUMNO)
            oDatos.EjecutarConsulta("UPDATE ALUMNOS SET ALU_SENA = ?pSENA, ALU_IMPORTE = ?pTOTAL WHERE ALU_ID = ?pALUMNO", oPar)

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Public Shared Sub TraRefinanciar(ByVal pALUMNO As Long, ByVal pTOTAL As Double, ByVal pCUOTA As Double, ByVal pCANTIDAD As Long, ByVal pMES As Date, ByVal pOBSERVACIONES As Object)

        Dim drAux As DataRow
        Dim oCUO As New CUOTAS
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean = False
        Dim nMes As Long
        Dim dVenc1 As Date
        Dim dVenc2 As Date
        Dim dVenc3 As Date
        Dim nImporte1 As Double
        Dim nImporte2 As Double
        Dim nImporte3 As Double
        Dim sSQL As String

        pMES = pMES.AddDays(1 - pMES.Day)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            sSQL = "UPDATE CUOTAS SET CUO_COBRO_ESTADO = 'REFINANCIADO' WHERE CUO_COBRO_ESTADO <> 'COBRADO' AND CUO_ALU_ID = " & pALUMNO
            oDatos.EjecutarConsulta(sSQL)

            oPar.Add("pTOTAL", pTOTAL)
            oPar.Add("pCANTIDAD", pCANTIDAD)
            sSQL = "UPDATE ALUMNOS SET ALU_IMPORTE = ?pTOTAL, ALU_CUOTAS = ?pCANTIDAD WHERE ALU_ID = " & pALUMNO
            oDatos.EjecutarConsulta(sSQL, oPar)

            For nMes = 1 To pCANTIDAD

                dVenc1 = pMES.AddDays(9)
                dVenc2 = pMES.AddDays(19)
                dVenc3 = pMES.AddDays(27)

                nImporte1 = pCUOTA
                nImporte2 = pCUOTA * (100 + XDouble(CONFIGURACIONES.Valor("RECARGO2"), 0)) / 100
                nImporte3 = pCUOTA * (100 + XDouble(CONFIGURACIONES.Valor("RECARGO3"), 0)) / 100

                drAux = SelID(0).Rows(0)
                drAux("CUO_ALU_ID") = pALUMNO
                drAux("CUO_NUMERO") = nMes
                drAux("CUO_VENCIMIENTO1") = dVenc1
                drAux("CUO_VENCIMIENTO2") = dVenc2
                drAux("CUO_VENCIMIENTO3") = dVenc3
                drAux("CUO_IMPORTE1") = nImporte1
                drAux("CUO_IMPORTE2") = nImporte2
                drAux("CUO_IMPORTE3") = nImporte3
                drAux("CUO_OBSERVACIONES") = pOBSERVACIONES
                drAux("CUO_COBRO_ESTADO") = "PENDIENTE"
                oCUO.abmINSERT(drAux)

                pMES = pMES.AddMonths(1)

            Next

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

    Public Shared Sub TraRefinanciarLIBRE(ByVal pALUMNO As Long, ByVal pTOTAL As Double, ByVal pCANTIDAD As Long, ByVal pMES As Date, ByVal pOBSERVACIONES As Object)

        Dim drAux As DataRow
        Dim oCUO As New CUOTAS
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean = False
        Dim nMes As Long
        Dim dVenc1 As Date
        Dim dVenc2 As Date
        Dim dVenc3 As Date
        Dim sSQL As String

        pMES = pMES.AddDays(1 - pMES.Day)

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            sSQL = "UPDATE CUOTAS SET CUO_COBRO_ESTADO = 'REFINANCIADO' WHERE CUO_COBRO_ESTADO <> 'COBRADO' AND CUO_ALU_ID = " & pALUMNO
            oDatos.EjecutarConsulta(sSQL)

            oPar.Add("pTOTAL", pTOTAL)
            oPar.Add("pCANTIDAD", pCANTIDAD)
            sSQL = "UPDATE ALUMNOS SET ALU_IMPORTE = ?pTOTAL, ALU_CUOTAS = ?pCANTIDAD WHERE ALU_ID = " & pALUMNO
            oDatos.EjecutarConsulta(sSQL, oPar)

            For nMes = 1 To pCANTIDAD

                dVenc1 = pMES.AddDays(9)
                dVenc2 = pMES.AddDays(19)
                dVenc3 = pMES.AddDays(27)

                drAux = SelID(0).Rows(0)
                drAux("CUO_ALU_ID") = pALUMNO
                drAux("CUO_NUMERO") = nMes
                drAux("CUO_VENCIMIENTO1") = dVenc1
                drAux("CUO_VENCIMIENTO2") = dVenc2
                drAux("CUO_VENCIMIENTO3") = dVenc3
                drAux("CUO_OBSERVACIONES") = pOBSERVACIONES
                drAux("CUO_COBRO_ESTADO") = "PENDIENTE"
                oCUO.abmINSERT(drAux)

                pMES = pMES.AddMonths(1)

            Next

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub


    Public Shared Sub TraRefinanciarINDETERMINADA(ByVal pALUMNO As Long, ByVal pADICIONAL As Double, ByVal pOBSERVACIONES As Object)

        Dim drAux As DataRow
        Dim oCUO As New CUOTAS
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTra As Boolean = False
        Dim nMes As Long
        Dim dVenc1 As Date
        Dim dVenc2 As Date
        Dim dVenc3 As Date
        Dim sSQL As String

        Dim drUNICA As DataRow

        Try
            oDatos.AbrirConexion()
            bTra = oDatos.IniciarTransaccion()

            drUNICA = libViajes.CUOTAS.SelCUOTAUNICA(pALUMNO).Rows(0)
            drUNICA("CUO_IMPORTE1") += pADICIONAL
            drUNICA("CUO_OBSERVACIONES") += vbCrLf & pOBSERVACIONES
            oCUO.abmUPDATE(drUNICA)

            sSQL = "UPDATE ALUMNOS SET ALU_IMPORTE = ALU_IMPORTE + ?pADICIONAL WHERE ALU_ID = " & pALUMNO
            oPar.Add("pADICIONAL", pADICIONAL)
            oDatos.EjecutarConsulta(sSQL, oPar)

            

        Finally
            oDatos.TerminarTransaccion(False, bTra)
            oDatos.CerrarConexion()

        End Try

    End Sub

#End Region

End Class
