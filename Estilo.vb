' Da el mismo aspecto a todas las pantallas del sistema
Public Class Estilo

    ' Se llama desde el Load de cada formulario: Estilo.Aplicar(Me)
    Public Shared Sub Aplicar(f As Form)
        f.BackColor = Color.FromArgb(245, 247, 250)
        f.Font = New Font("Segoe UI", 10.0F)

        ' Recorre los controles del formulario y estiliza los botones y las tablas
        For Each c As Control In f.Controls
            If TypeOf c Is Button Then
                EstiloBoton(DirectCast(c, Button))
            ElseIf TypeOf c Is DataGridView Then
                EstiloTabla(DirectCast(c, DataGridView))
            End If
        Next
    End Sub

    ' Boton plano con color segun su funcion
    Private Shared Sub EstiloBoton(b As Button)
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 0
        b.ForeColor = Color.White
        b.Cursor = Cursors.Hand
        b.Height = 36

        Select Case b.Name
            Case "btnEliminar"
                b.BackColor = Color.FromArgb(91, 42, 134)
            Case "btnLimpiar"
                b.BackColor = Color.FromArgb(177, 74, 237)
            Case Else
                b.BackColor = Color.FromArgb(46, 26, 99)
        End Select
    End Sub

    ' Cuadricula con encabezado morado y filas alternadas
    Private Shared Sub EstiloTabla(dgv As DataGridView)
        dgv.BorderStyle = BorderStyle.None
        dgv.BackgroundColor = Color.White
        dgv.GridColor = Color.FromArgb(226, 232, 240)
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.RowHeadersVisible = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.RowTemplate.Height = 28

        ' EnableHeadersVisualStyles debe ser False para que apliquen los colores del encabezado
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersHeight = 36

        Dim morado As Color = Color.FromArgb(177, 74, 237)
        dgv.ColumnHeadersDefaultCellStyle.BackColor = morado
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = morado
        dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)

        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 250)
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(229, 184, 255)
        dgv.DefaultCellStyle.SelectionForeColor = Color.Black
    End Sub

End Class