Public MustInherit Class ABMBase
    Protected oTABLA As String
    'Protected oPREFIJO As String
    Protected oCAMPOCLAVE As String
    Protected oNOAUDITAR As New ArrayList
    Protected oAUDITAR As Boolean = True

    Public Sub New(ByVal pTABLA As String, ByVal pPREFIJO As String, Optional ByVal pCAMPOCLAVE As String = Nothing)
        oTABLA = pTABLA
        'oPREFIJO = pPREFIJO
        oCAMPOCLAVE = IIf(pCAMPOCLAVE Is Nothing, pPREFIJO & "_ID", pCAMPOCLAVE)
    End Sub

    'Protected ReadOnly Property CAMPOCLAVE() As String
    '    Get
    '        Return oPREFIJO & "_ID"
    '    End Get
    'End Property

#Region "ABM"

    'Realiza el reemplazo de todas las filas de la tabla indicada
    'Si falla en algun punto vuelve atrás los cambios realizados
    'Si tiene exito devuelve un array con el ID de los registros
    Public Overridable Function abmREPLACE(ByRef pDATOS As DataTable) As Object

        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bTrans As Boolean
        Dim oRow As DataRow
        Dim oRet As New ArrayList

        Try
            oDatos.AbrirConexion()
            bTrans = oDatos.IniciarTransaccion

            For Each oRow In pDATOS.Select("", "", DataViewRowState.CurrentRows)
                oRet.Add(abmREPLACE(oRow))
            Next

            oDatos.TerminarTransaccion(True, bTrans)
            pDATOS.AcceptChanges()
            Return oRet

        Catch ex As Exception
            oDatos.TerminarTransaccion(False, bTrans)
            Throw ex

        Finally
            oDatos.CerrarConexion()
            oDatos.TerminarTransaccion(False, bTrans)

        End Try

    End Function

    'Reemplaza un registro individual (pasado como datarow)
    'Si el estado es ADDED o el ID es cero, INSERTA... en caso contrario ACTUALIZA
    Public Overridable Function abmREPLACE(ByRef pREGISTRO As DataRow) As Long
        If pREGISTRO.RowState = DataRowState.Added Then
            Return abmINSERT(pREGISTRO)
        ElseIf XLong(pREGISTRO(oCAMPOCLAVE), 0) = 0 Then
            Return abmINSERT(pREGISTRO)
        Else
            Return abmUPDATE(pREGISTRO)
        End If
    End Function

    'Inserta un nuevo registro en la tabla y devuelve el ID
    'Si corresponde, genera AUDITORIA 
    'Si falla hace rollback de todo y lanza excepción
    Public Overridable Function abmINSERT(ByRef pREGISTRO As DataRow) As Long

        Dim nRet As Long = 0
        Dim sSQL As String = ""
        Dim sSQLClaves As String = ""
        Dim sSQLValores As String = ""
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bCerrar As Boolean = False
        Dim bTrans As Boolean = False
        Dim oCol As DataColumn
        Dim pCAMPOS As DataTable

        Try
            oDatos.AbrirConexion()
            bTrans = oDatos.IniciarTransaccion

            'Obtiene la estructura de la tabla, 
            'nunca va a devolver un registro porque la clave nunca seria nula en una tabla
            pCAMPOS = oDatos.ObtenerTabla("SELECT * FROM " & oTABLA & " WHERE " & oCAMPOCLAVE & " IS NULL")

            'Para cada columna de los datos pasados por parametro
            'si la columna pertenece a la tabla bajo proceso
            'agrega en la sentencia el campo y el valor a procesar
            For Each oCol In pREGISTRO.Table.Columns
                'Si la columna pertenece a la tabla
                'Tiene valor asignado
                'pero no es CLAVE
                If pCAMPOS.Columns.Contains(oCol.ColumnName) And _
                XString(pREGISTRO(oCol.ColumnName), "") <> "" And _
                oCol.ColumnName <> oCAMPOCLAVE Then
                    sSQLClaves += ", " & oCol.ColumnName
                    sSQLValores += ", ?p" & oCol.ColumnName
                    oPar.Add("p" & oCol.ColumnName, pREGISTRO(oCol.ColumnName), Not oNOAUDITAR.Contains(oCol.ColumnName))
                End If
            Next

            'Si hay campos a procesar
            If oPar.Count > 0 Then

                'Arma y ejecuta la consulta de INSERCION con los campos en cuestion
                sSQLClaves = sSQLClaves.Substring(2)
                sSQLValores = sSQLValores.Substring(2)
                sSQL = "INSERT INTO " & oTABLA & " (" & sSQLClaves & ") VALUES (" & sSQLValores & ")"
                oDatos.EjecutarConsulta(sSQL, oPar)

                'Obtiene el ID del nuevo registro
                nRet = oDatos.ObtenerEscalar("SELECT LAST_INSERT_ID() FROM " & oTABLA & " LIMIT 1")
                pREGISTRO(oCAMPOCLAVE) = nRet

                'Registra la auditoría, si corresponde
                If oAUDITAR Then

                    Dim oAUD As New SEGURIDAD_AUDITORIAS
                    Dim drAUD As DataRow

                    drAUD = oAUD.SelID(0).Rows(0)
                    drAUD("AUD_MOTIVO") = "REGISTRO CREADO"
                    drAUD("AUD_TABLA") = oTABLA
                    drAUD("AUD_TABLA_ID") = nRet
                    drAUD("AUD_OBSERVACIONES") = oPar.ToString
                    oAUD.abmINSERT(drAUD)

                End If

                'Actualiza el ID de la fila
                pREGISTRO(oCAMPOCLAVE) = nRet

            End If

            oDatos.TerminarTransaccion(True, bTrans)
            Return nRet

        Catch ex As Exception
            oDatos.TerminarTransaccion(False, bTrans)
            Throw ex

        Finally
            oDatos.TerminarTransaccion(False, bTrans)
            oDatos.CerrarConexion()

        End Try

    End Function

    'Actualiza un registro en la tabla y devuelve el ID
    'Solo actualiza si algun campo ha cambiado de valor
    'Si corresponde, genera AUDITORIA 
    'Si falla hace rollback de todo y lanza excepción
    Public Overridable Function abmUPDATE(ByVal pREGISTRO As DataRow) As Long

        Dim nRet As Long = 0
        Dim sSQL As String = ""
        Dim sSQLClaves As String = ""
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bCerrar As Boolean = False
        Dim bTrans As Boolean = False
        Dim oCol As DataColumn
        Dim pCAMPOS As DataTable

        Try
            oDatos.AbrirConexion()
            bTrans = oDatos.IniciarTransaccion

            'Obtiene la estructura de la tabla, 
            'nunca va a devolver un registro porque la clave nunca seria nula en una tabla
            pCAMPOS = oDatos.ObtenerTabla("SELECT * FROM " & oTABLA & " WHERE " & oCAMPOCLAVE & " IS NULL")

            'Obtiene el ID del registro actual
            nRet = pREGISTRO(oCAMPOCLAVE)

            'Para cada columna de los datos pasados por parametro
            'si la columna pertenece a la tabla bajo proceso
            'agrega en la sentencia el campo y el valor a procesar
            For Each oCol In pREGISTRO.Table.Columns
                'Si la columna pertenece a la tabla
                'pero no es CLAVE
                'y ha cambiado de valor
                If pCAMPOS.Columns.Contains(oCol.ColumnName) And _
                oCol.ColumnName <> oCAMPOCLAVE And _
                XString(pREGISTRO.Item(oCol.ColumnName, DataRowVersion.Current), "") <> XString(pREGISTRO.Item(oCol.ColumnName, DataRowVersion.Original), "") Then
                    sSQLClaves += ", " & oCol.ColumnName & " = ?p" & oCol.ColumnName
                    oPar.Add("p" & oCol.ColumnName, pREGISTRO(oCol.ColumnName), Not oNOAUDITAR.Contains(oCol.ColumnName))
                End If
            Next

            'Si hay campos a procesar
            If oPar.Count > 0 Then

                'Arma y ejecuta la consulta de ACTUALIZACION con los campos en cuestion
                sSQLClaves = sSQLClaves.Substring(2)
                sSQL = "UPDATE " & oTABLA & " SET " & sSQLClaves & " WHERE " & oCAMPOCLAVE & " = " & nRet
                oDatos.EjecutarConsulta(sSQL, oPar)

                If oAUDITAR Then

                    Dim oAUD As New SEGURIDAD_AUDITORIAS
                    Dim drAUD As DataRow

                    drAUD = oAUD.SelID(0).Rows(0)
                    drAUD("AUD_MOTIVO") = "REGISTRO MODIFICADO"
                    drAUD("AUD_TABLA") = oTABLA
                    drAUD("AUD_TABLA_ID") = nRet
                    drAUD("AUD_OBSERVACIONES") = oPar.ToString
                    oAUD.abmINSERT(drAUD)

                End If

            Else

                nRet = -nRet

            End If

            oDatos.TerminarTransaccion(True, bTrans)
            Return nRet

        Catch ex As Exception
            oDatos.TerminarTransaccion(False, bTrans)
            Throw ex

        Finally
            oDatos.TerminarTransaccion(False, bTrans)
            oDatos.CerrarConexion()

        End Try

    End Function

    'Elimina un registro en la tabla 
    'Si corresponde, genera AUDITORIA 
    'Si falla hace rollback de todo y lanza excepción    
    Public Overridable Sub abmDELETE(ByVal pVALORCLAVE As Long)

        Dim sSQL As String = ""
        Dim sSQLClaves As String = ""
        Dim oPar As New Parametros
        Dim oDatos As DatosMySQL = DatosMySQL.UsarThread()
        Dim bCerrar As Boolean = False
        Dim bTrans As Boolean = False

        Try
            oDatos.AbrirConexion()
            bTrans = oDatos.IniciarTransaccion

            'Elimina el registro actual
            sSQL = "DELETE FROM " & oTABLA & " WHERE " & oCAMPOCLAVE & " = " & pVALORCLAVE
            oDatos.EjecutarConsulta(sSQL)

            If oAUDITAR Then

                Dim oAUD As New SEGURIDAD_AUDITORIAS
                Dim drAUD As DataRow

                drAUD = oAUD.SelID(0).Rows(0)
                drAUD("AUD_MOTIVO") = "REGISTRO ELIMINADO"
                drAUD("AUD_TABLA") = oTABLA
                drAUD("AUD_TABLA_ID") = pVALORCLAVE
                oAUD.abmINSERT(drAUD)

            End If

            oDatos.TerminarTransaccion(True, bTrans)

        Catch ex As Exception
            oDatos.TerminarTransaccion(False, bTrans)
            Throw ex

        Finally
            oDatos.TerminarTransaccion(False, bTrans)
            oDatos.CerrarConexion()

        End Try

    End Sub

#End Region

End Class
