Public Module Reportes

    Public Function ObtenerReporte(ByVal pReporte As String) As System.IO.Stream

        Dim oCurrentAssembly As System.Reflection.Assembly

        oCurrentAssembly = oCurrentAssembly.GetExecutingAssembly

        Return oCurrentAssembly.GetManifestResourceStream(oCurrentAssembly.GetName.Name & "." & pReporte & ".rdlc")

    End Function

End Module
