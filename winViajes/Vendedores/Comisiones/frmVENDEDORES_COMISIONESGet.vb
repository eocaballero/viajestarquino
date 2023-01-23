Public Class frmVENDEDORES_COMISIONESGet
    Private Shared oDATO As New libViajes.VENDEDORES_COMISIONES

    Private drAux As DataRow
    Private dtDetalle As DataTable


    Public Shared Function Mostrar(ByVal pVENDEDOR As Long, ByVal pANO As Long) As DialogResult

        Dim frmAux As New frmVENDEDORES_COMISIONESGet(pVENDEDOR, pANO)
        Return frmAux.ShowDialog()

    End Function

    Public Sub New(ByVal pVENDEDOR As Long, ByVal pANO As Long)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent()  .
        drAux = oDATO.SelGRILLA(pVENDEDOR, pANO).Rows(0)
        dtDetalle = oDATO.SelDETALLE(pVENDEDOR, pANO)

        Me.dgContratos.AutoGenerateColumns = False
        Me.dgContratos.DataSource = (New DataView(dtDetalle, "TIPO = 'CONTRATO'", "", DataViewRowState.CurrentRows)).ToTable

        Me.dgPagos.AutoGenerateColumns = False
        Me.dgPagos.DataSource = (New DataView(dtDetalle, "TIPO = 'PAGO'", "", DataViewRowState.CurrentRows)).ToTable

        Me.lblComisiones1.Text = XDouble(CType(Me.dgContratos.DataSource, DataTable).Compute("SUM(IMPORTE)", ""), "0,00", "0.00")
        Me.lblPagos1.Text = XDouble(CType(Me.dgPagos.DataSource, DataTable).Compute("SUM(IMPORTE)", ""), "0,00", "0.00")
        Me.lblComisiones2.Text = Me.lblComisiones1.Text
        Me.lblPagos2.Text = Me.lblPagos1.Text
        Me.lblSaldo.Text = CDbl(XDouble(CType(Me.dgContratos.DataSource, DataTable).Compute("SUM(IMPORTE)", ""), 0) - XDouble(CType(Me.dgPagos.DataSource, DataTable).Compute("SUM(IMPORTE)", ""), 0)).ToString("0.00")

        Me.lblVendedor.Text = drAux("VEN_NOMBRE")
        Me.lblAno.Text = CLng(drAux("COM_ANO")).ToString("#,##0")

    End Sub

    Private Sub cmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

End Class