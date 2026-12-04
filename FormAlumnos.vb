Public Class FormAlumnos

    ' Guarda el id del alumno que el usuario eligio en la tabla (0 = ninguno)
    Private idSeleccionado As Integer = 0

    Private Sub FormAlumnos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Estilo.Aplicar(Me)
        ' Configuracion de la cuadricula
        dgvAlumnos.ReadOnly = True
        dgvAlumnos.AllowUserToAddRows = False
        dgvAlumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAlumnos.MultiSelect = False

        CargarAlumnos()
    End Sub

    ' CONSULTAR: trae los alumnos de la base y los muestra en la cuadricula
    Private Sub CargarAlumnos()
        Try
            dgvAlumnos.DataSource = Consultas.ObtenerAlumnos()

            ' Encabezados mas legibles
            dgvAlumnos.Columns("id_alumno").HeaderText = "ID"
            dgvAlumnos.Columns("nombre").HeaderText = "Nombre"
            dgvAlumnos.Columns("correo").HeaderText = "Correo"
            dgvAlumnos.Columns("promedio").HeaderText = "Promedio"
            dgvAlumnos.Columns("creditos_aprobados").HeaderText = "Créditos aprobados"
            dgvAlumnos.Columns("estado").HeaderText = "Estado"

            LimpiarCampos()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' Vacia los cuadros de texto y quita la seleccion
    Private Sub LimpiarCampos()
        txtNombre.Clear()
        txtCorreo.Clear()
        idSeleccionado = 0
        dgvAlumnos.ClearSelection()
    End Sub

    ' Al hacer clic en una fila, sus datos pasan a los cuadros de texto
    Private Sub dgvAlumnos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAlumnos.CellClick
        If e.RowIndex < 0 Then Return ' clic en el encabezado, no en una fila

        Dim fila As DataGridViewRow = dgvAlumnos.Rows(e.RowIndex)
        idSeleccionado = CInt(fila.Cells("id_alumno").Value)
        txtNombre.Text = fila.Cells("nombre").Value.ToString()

        ' El correo puede ser NULL en la base
        If IsDBNull(fila.Cells("correo").Value) Then
            txtCorreo.Text = ""
        Else
            txtCorreo.Text = fila.Cells("correo").Value.ToString()
        End If
    End Sub

    ' INSERTAR
    Private Sub btnInsertar_Click(sender As Object, e As EventArgs) Handles btnInsertar.Click
        If txtNombre.Text.Trim() = "" Then
            MessageBox.Show("El nombre es obligatorio.")
            txtNombre.Focus()
            Return
        End If

        Try
            Inserciones.InsertarAlumno(txtNombre.Text.Trim(), txtCorreo.Text.Trim())
            MessageBox.Show("Alumno guardado.")
            CargarAlumnos() ' refresca la cuadricula
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' MODIFICAR
    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If idSeleccionado = 0 Then
            MessageBox.Show("Selecciona primero un alumno de la tabla.")
            Return
        End If

        If txtNombre.Text.Trim() = "" Then
            MessageBox.Show("El nombre es obligatorio.")
            txtNombre.Focus()
            Return
        End If

        Try
            Modificaciones.ModificarAlumno(idSeleccionado, txtNombre.Text.Trim(), txtCorreo.Text.Trim())
            MessageBox.Show("Alumno modificado.")
            CargarAlumnos()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' ELIMINAR: avisa si hay inscripciones, pregunta, y borra todo o nada
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If idSeleccionado = 0 Then
            MessageBox.Show("Selecciona primero un alumno de la tabla.")
            Return
        End If

        Try
            ' 1. Cuantas inscripciones dependen de este alumno
            Dim total As Integer = Consultas.ContarInscripcionesDeAlumno(idSeleccionado)

            ' 2. Armar el mensaje segun si tiene o no registros relacionados
            Dim mensaje As String
            If total = 0 Then
                mensaje = "¿Deseas eliminar este alumno?"
            Else
                mensaje = "Este alumno tiene " & total & " inscripción(es) registrada(s)." & vbCrLf &
                          "Si continúas, también se eliminarán. Si cancelas, no se borrará nada." & vbCrLf & vbCrLf &
                          "¿Deseas continuar?"
            End If

            ' El boton predeterminado es "No" para evitar borrados accidentales con Enter
            Dim respuesta As DialogResult = MessageBox.Show(mensaje, "Confirmar eliminación",
                                                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                                                            MessageBoxDefaultButton.Button2)

            ' 3. Si no acepta, no se borra nada
            If respuesta <> DialogResult.Yes Then Return

            ' 4. Eliminar (la transaccion esta dentro de esta clase)
            Eliminaciones.EliminarAlumno(idSeleccionado)
            MessageBox.Show("Alumno eliminado.")
            CargarAlumnos()
        Catch ex As Exception
            Errores.Mostrar(ex)
        End Try
    End Sub

    ' LIMPIAR
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
    End Sub

End Class