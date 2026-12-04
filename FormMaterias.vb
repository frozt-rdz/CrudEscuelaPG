Public Class FormMaterias

    ' Guarda el id de la materia que el usuario eligio en la tabla
    Private idSeleccionado As Integer = 0

    Private Sub FormMaterias_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Estilo.Aplicar(Me)
        dgvMaterias.ReadOnly = True
        dgvMaterias.AllowUserToAddRows = False
        dgvMaterias.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMaterias.MultiSelect = False

        CargarMaterias()
    End Sub

    ' CONSULTAR
    Private Sub CargarMaterias()
        Try
            dgvMaterias.DataSource = Consultas.ObtenerMaterias()

            dgvMaterias.Columns("id_materia").HeaderText = "ID"
            dgvMaterias.Columns("nombre").HeaderText = "Nombre"
            dgvMaterias.Columns("creditos").HeaderText = "Créditos"

            LimpiarCampos()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    Private Sub LimpiarCampos()
        txtNombre.Clear()
        txtCreditos.Clear()
        idSeleccionado = 0
        dgvMaterias.ClearSelection()
    End Sub

    ' Al hacer clic en una fila, sus datos pasan a los cuadros de texto
    Private Sub dgvMaterias_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMaterias.CellClick
        If e.RowIndex < 0 Then Return

        Dim fila As DataGridViewRow = dgvMaterias.Rows(e.RowIndex)
        idSeleccionado = CInt(fila.Cells("id_materia").Value)
        txtNombre.Text = fila.Cells("nombre").Value.ToString()
        txtCreditos.Text = fila.Cells("creditos").Value.ToString()
    End Sub

    ' INSERTAR
    Private Sub btnInsertar_Click(sender As Object, e As EventArgs) Handles btnInsertar.Click
        If txtNombre.Text.Trim() = "" Then
            MessageBox.Show("El nombre es obligatorio.")
            txtNombre.Focus()
            Return
        End If

        ' Los creditos deben ser un numero entero
        Dim creditos As Integer
        If Not Integer.TryParse(txtCreditos.Text.Trim(), creditos) Then
            MessageBox.Show("Los créditos deben ser un número entero.")
            txtCreditos.Focus()
            Return
        End If

        Try
            Inserciones.InsertarMateria(txtNombre.Text.Trim(), creditos)
            MessageBox.Show("Materia guardada.")
            CargarMaterias()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' MODIFICAR
    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If idSeleccionado = 0 Then
            MessageBox.Show("Selecciona primero una materia de la tabla.")
            Return
        End If

        If txtNombre.Text.Trim() = "" Then
            MessageBox.Show("El nombre es obligatorio.")
            txtNombre.Focus()
            Return
        End If

        Dim creditos As Integer
        If Not Integer.TryParse(txtCreditos.Text.Trim(), creditos) Then
            MessageBox.Show("Los créditos deben ser un número entero.")
            txtCreditos.Focus()
            Return
        End If

        Try
            Modificaciones.ModificarMateria(idSeleccionado, txtNombre.Text.Trim(), creditos)
            MessageBox.Show("Materia modificada.")
            CargarMaterias()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' ELIMINAR: avisa si hay inscripciones, pregunta, y borra todo o nada
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If idSeleccionado = 0 Then
            MessageBox.Show("Selecciona primero una materia de la tabla.")
            Return
        End If

        Try
            ' 1. Cuantas inscripciones dependen de esta materia
            Dim total As Integer = Consultas.ContarInscripcionesDeMateria(idSeleccionado)

            ' 2. Armar el mensaje segun si tiene o no registros relacionados
            Dim mensaje As String
            If total = 0 Then
                mensaje = "¿Deseas eliminar esta materia?"
            Else
                mensaje = "Esta materia tiene " & total & " inscripción(es) registrada(s)." & vbCrLf &
                          "Si continúas, también se eliminarán. Si cancelas, no se borrará nada." & vbCrLf & vbCrLf &
                          "¿Deseas continuar?"
            End If

            Dim respuesta As DialogResult = MessageBox.Show(mensaje, "Confirmar eliminación",
                                                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                                                            MessageBoxDefaultButton.Button2)

            ' 3. Si no acepta, no se borra nada
            If respuesta <> DialogResult.Yes Then Return

            ' 4. Eliminar (la transaccion esta dentro de la clase Eliminaciones)
            Eliminaciones.EliminarMateria(idSeleccionado)
            MessageBox.Show("Materia eliminada.")
            CargarMaterias()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
    End Sub

End Class