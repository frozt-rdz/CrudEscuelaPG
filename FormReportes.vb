Public Class FormReportes

    Private Sub FormReportes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Estilo.Aplicar(Me)

        cmbReporte.DropDownStyle = ComboBoxStyle.DropDownList
        cmbReporte.Items.AddRange(New String() {
            "Inscripciones detalladas (vista)",
            "Promedio por alumno (función)",
            "Bitácora de cambios (triggers 1 y 3)",
            "Historial de calificaciones (trigger 4)"
        })

        dgvReporte.ReadOnly = True
        dgvReporte.AllowUserToAddRows = False
        dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        cmbReporte.SelectedIndex = 0 ' carga el primer reporte
    End Sub

    ' Cada opcion del combo muestra un objeto distinto de la base de datos
    Private Sub cmbReporte_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbReporte.SelectedIndexChanged
        Try
            Select Case cmbReporte.SelectedIndex
                Case 0
                    dgvReporte.DataSource = Consultas.ObtenerVistaInscripciones()
                Case 1
                    dgvReporte.DataSource = Consultas.ObtenerPromediosPorFuncion()
                Case 2
                    dgvReporte.DataSource = Consultas.ObtenerBitacora()
                Case 3
                    dgvReporte.DataSource = Consultas.ObtenerHistorial()
            End Select
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

End Class