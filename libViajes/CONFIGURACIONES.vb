Imports DBUtilidades.Utilidades.Conversiones

Public Class CONFIGURACIONES

    Public Shared Sub Grabar(ByVal pCLAVE As String, ByVal pVALOR As String)

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "REPLACE INTO CONFIGURACIONES(CNF_CLAVE, CNF_VALOR) VALUES(UPPER(?pCLAVE), ?pVALOR)"
        oPar.Add("pCLAVE", pCLAVE)
        oPar.Add("pVALOR", pVALOR)
        AUXILIAR.EjecutarConsulta(sSQL, oPar)

    End Sub

    Public Shared Function Valor(ByVal pCLAVE As String) As Object

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros

        sSQL = "SELECT CNF_VALOR FROM CONFIGURACIONES WHERE UPPER(CNF_CLAVE) = UPPER(?pCLAVE)"
        oPar.Add("pCLAVE", pCLAVE)
        Return AUXILIAR.ObtenerEscalar(sSQL, oPar)

    End Function

End Class
