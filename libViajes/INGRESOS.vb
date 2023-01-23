Imports DBUtilidades.Utilidades.Conversiones

Public Class INGRESOS
    Inherits ABMBase

    Public Sub New()
        MyBase.New("INGRESOS", "ING")
    End Sub

    Public Overrides Function abmINSERT(ByRef pREGISTRO As System.Data.DataRow) As Long
        pREGISTRO("ING_FECHA_CARGA") = AUXILIAR.FechaActual
        Return MyBase.abmINSERT(pREGISTRO)
    End Function

#Region "CONSULTAS"

    Public Shared Function SelGRILLA(ByVal pCONCEPTO As Object, ByVal pDESDE As Object, ByVal pHASTA As Object, ByVal pMPG As Object, ByVal pCARGAD As Object, ByVal pCARGAH As Object) As DataTable

        Dim sSQL As String
        Dim oPar As New Parametros

        sSQL = "SELECT ING.*, MPG_NOMBRE "
        sSQL += "FROM INGRESOS ING "
        sSQL += "INNER JOIN MEDIOS_PAGOS ON ING_MPG_ID = MPG_ID "
        sSQL += "WHERE ING_CONCEPTO LIKE CONCAT('%', COALESCE(?pCONCEPTO, ''), '%') "
        sSQL += "  AND ING_MPG_ID = COALESCE(?pMPG, ING_MPG_ID) "
        sSQL += "  AND DATE(ING_FECHA) BETWEEN DATE(COALESCE(?pDESDE, '1900-01-01')) AND DATE(COALESCE(?pHASTA, '2900-01-01')) "
        sSQL += "  AND DATE(ING_FECHA_CARGA) BETWEEN DATE(COALESCE(?pCARGAD, '1900-01-01')) AND DATE(COALESCE(?pCARGAH, '2900-01-01')) "        
        sSQL += "ORDER BY ING_FECHA DESC, ING_CONCEPTO "

        oPar.Add("pCONCEPTO", pCONCEPTO)
        oPar.Add("pMPG", pMPG)
        oPar.Add("pDESDE", pDESDE)
        oPar.Add("pHASTA", pHASTA)
        oPar.Add("pCARGAD", pCARGAD)
        oPar.Add("pCARGAH", pCARGAH)

        Return AUXILIAR.ObtenerTabla(sSQL, oPar)

    End Function

    Public Shared Function SelID(ByVal pID As Long) As DataTable

        Dim sSQL As String
        Dim oPar As New DBUtilidades.Datos.Parametros
        Dim dtAux As DataTable

        sSQL = "SELECT * "
        sSQL += "FROM INGRESOS ING "
        sSQL += "WHERE ING_ID = ?pID"
        oPar.Add("pID", pID)

        dtAux = AUXILIAR.ObtenerTabla(sSQL, oPar, True)

        Return dtAux

    End Function

#End Region

End Class
