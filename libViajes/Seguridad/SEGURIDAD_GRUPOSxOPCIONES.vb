Public Class SEGURIDAD_GRUPOSxOPCIONES
    Inherits ABMBase

    Public Sub New()
        MyBase.New("SEGURIDAD_GRUPOSxOPCIONES", "GOP")
    End Sub

#Region "CONSULTAS"

    Public Function SelGRILLA(ByVal pGRUPO As Long) As DataTable

        Dim oPar As New Parametros
        Dim sSQL As String

        sSQL = "SELECT COALESCE(GOP_ID,0) AS GOP_ID, ?pGRUPO AS GOP_GRP_ID, OPC_CLAVE AS GOP_OPC_CLAVE, "
        sSQL += "COALESCE(GOP_EJECUTAR,'N') AS GOP_EJECUTAR, "
        sSQL += "COALESCE(GOP_AGREGAR,'N') AS GOP_AGREGAR, "
        sSQL += "COALESCE(GOP_MODIFICAR,'N') AS GOP_MODIFICAR, "
        sSQL += "COALESCE(GOP_ELIMINAR,'N') AS GOP_ELIMINAR, "
        sSQL += "COALESCE(GOP_VER,'N') AS GOP_VER, "
        sSQL += "OPC_DESCRIPCION "
        sSQL += "FROM SEGURIDAD_OPCIONES "
        sSQL += "LEFT JOIN SEGURIDAD_GRUPOSxOPCIONES ON OPC_CLAVE = GOP_OPC_CLAVE AND GOP_GRP_ID = ?pGRUPO "
        sSQL += "ORDER BY OPC_DESCRIPCION"

        oPar.Add("pGRUPO", pGRUPO)
        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

#End Region

End Class
